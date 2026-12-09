// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

using System.IO.Compression;
using System.Xml.Linq;

namespace CmdOp.Core.Plugins;

/// <summary>
/// Structural verification of an exporter plugin's output, used by
/// `plugins lint` (the protocol's exporter contract has no command
/// vocabulary to validate, so the artifact itself is the contract).
/// Checks are per-target: `.epub` gets the EPUB 3 container rules, `.pdf`
/// gets header/EOF; unknown targets get an existence + non-empty check only.
/// </summary>
public static class ExportOutputCheck
{
    public sealed record Check(string Name, bool Ok, string? Detail = null);

    public static List<Check> Validate(string outputPath, string targetExt)
    {
        var checks = new List<Check>();
        if (!File.Exists(outputPath))
        {
            checks.Add(new Check("output written", false, $"no file at {outputPath}"));
            return checks;
        }

        var length = new FileInfo(outputPath).Length;
        checks.Add(new Check("output written", length > 0, $"{length} bytes"));
        if (length == 0) return checks;

        var ext = targetExt.StartsWith('.') ? targetExt.ToLowerInvariant() : "." + targetExt.ToLowerInvariant();
        switch (ext)
        {
            case ".epub": CheckEpub(outputPath, checks); break;
            case ".pdf": CheckPdf(outputPath, checks); break;
        }
        return checks;
    }

    private static void CheckPdf(string path, List<Check> checks)
    {
        var head = new byte[5];
        using (var fs = File.OpenRead(path))
        {
            _ = fs.Read(head, 0, head.Length);
            var tailLen = (int)Math.Min(1024, fs.Length);
            fs.Seek(-tailLen, SeekOrigin.End);
            var tail = new byte[tailLen];
            _ = fs.Read(tail, 0, tailLen);
            var tailText = System.Text.Encoding.ASCII.GetString(tail);
            checks.Add(new Check("pdf header", System.Text.Encoding.ASCII.GetString(head) == "%PDF-"));
            checks.Add(new Check("pdf EOF marker", tailText.Contains("%%EOF")));
        }
    }

    private static void CheckEpub(string path, List<Check> checks)
    {
        ZipArchive zip;
        try
        {
            zip = ZipFile.OpenRead(path);
        }
        catch (Exception ex)
        {
            checks.Add(new Check("zip archive readable", false, ex.Message));
            return;
        }

        using (zip)
        {
            var entries = zip.Entries;
            checks.Add(new Check("zip archive readable", true, $"{entries.Count} entries"));

            // EPUB OCF: first entry MUST be `mimetype`, uncompressed, and its
            // content is exactly `application/epub+zip`. Readers (and stores)
            // sniff this without reading the rest of the archive.
            var first = entries.Count > 0 ? entries[0] : null;
            checks.Add(new Check("mimetype is the first entry", first?.FullName == "mimetype",
                first?.FullName));
            if (first?.FullName == "mimetype")
            {
                checks.Add(new Check("mimetype is stored (uncompressed)", first.CompressedLength == first.Length,
                    $"compressed={first.CompressedLength} raw={first.Length}"));
                var text = ReadEntryText(first);
                checks.Add(new Check("mimetype content", text == "application/epub+zip", text));
            }

            // META-INF/container.xml → rootfile → OPF package.
            var container = entries.FirstOrDefault(e => e.FullName == "META-INF/container.xml");
            checks.Add(new Check("META-INF/container.xml present", container != null));
            if (container is null) return;

            XDocument containerXml;
            try { containerXml = XDocument.Parse(ReadEntryText(container)); }
            catch (Exception ex)
            {
                checks.Add(new Check("container.xml parses", false, ex.Message));
                return;
            }
            checks.Add(new Check("container.xml parses", true));

            XNamespace cns = "urn:oasis:names:tc:opendocument:xmlns:container";
            var rootfile = containerXml.Descendants(cns + "rootfile")
                .FirstOrDefault(r => (string?)r.Attribute("media-type") == "application/oebps-package+xml");
            var opfPath = (string?)rootfile?.Attribute("full-path");
            checks.Add(new Check("container declares an OPF rootfile", opfPath is { Length: > 0 }, opfPath));
            if (opfPath is null) return;

            var opfEntry = entries.FirstOrDefault(e => e.FullName == opfPath);
            checks.Add(new Check("OPF package present", opfEntry != null, opfPath));
            if (opfEntry is null) return;

            XDocument opf;
            try { opf = XDocument.Parse(ReadEntryText(opfEntry)); }
            catch (Exception ex)
            {
                checks.Add(new Check("OPF package parses", false, ex.Message));
                return;
            }
            checks.Add(new Check("OPF package parses", true));

            XNamespace opfNs = "http://www.idpf.org/2007/opf";
            XNamespace dc = "http://purl.org/dc/elements/1.1/";

            var pkg = opf.Root;
            var metadata = pkg?.Element(opfNs + "metadata");
            bool HasDc(string name) => metadata?.Element(dc + name) is { } el && !string.IsNullOrWhiteSpace(el.Value);
            checks.Add(new Check("metadata title", HasDc("title")));
            checks.Add(new Check("metadata identifier", HasDc("identifier")));
            checks.Add(new Check("metadata language", HasDc("language")));

            var opfDir = Path.GetDirectoryName(opfPath)?.Replace('\\', '/') ?? "";
            string ResolveHref(string href)
            {
                var clean = Uri.UnescapeDataString(href.Split('#')[0]);
                var combined = string.IsNullOrEmpty(opfDir) ? clean : $"{opfDir}/{clean}";
                var parts = new List<string>();
                foreach (var seg in combined.Split('/'))
                {
                    if (seg == "..") { if (parts.Count > 0) parts.RemoveAt(parts.Count - 1); }
                    else if (seg != "." && seg.Length > 0) parts.Add(seg);
                }
                return string.Join('/', parts);
            }

            var manifest = pkg?.Element(opfNs + "manifest");
            var items = manifest?.Elements(opfNs + "item").ToList() ?? new List<XElement>();
            checks.Add(new Check("manifest is not empty", items.Count > 0, $"{items.Count} items"));

            var missing = items
                .Select(i => (string?)i.Attribute("href"))
                .Where(h => !string.IsNullOrEmpty(h))
                .Select(h => ResolveHref(h!))
                .Where(p => !p.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                            && entries.All(e => e.FullName != p))
                .Distinct()
                .ToList();
            checks.Add(new Check("manifest hrefs resolve", missing.Count == 0,
                missing.Count == 0 ? null : "missing: " + string.Join(", ", missing.Take(5))));

            var ids = items.Select(i => (string?)i.Attribute("id")).Where(id => id != null).ToHashSet();
            var spine = pkg?.Element(opfNs + "spine");
            var itemrefs = spine?.Elements(opfNs + "itemref").ToList() ?? new List<XElement>();
            checks.Add(new Check("spine has entries", itemrefs.Count > 0, $"{itemrefs.Count} itemrefs"));
            var danglingRefs = itemrefs
                .Select(r => (string?)r.Attribute("idref"))
                .Where(id => id != null && !ids.Contains(id))
                .ToList();
            checks.Add(new Check("spine idrefs resolve", danglingRefs.Count == 0,
                danglingRefs.Count == 0 ? null : "unknown: " + string.Join(", ", danglingRefs)));

            // EPUB 3 requires a navigation document; EPUB 2 uses toc.ncx.
            var hasNav = items.Any(i => ((string?)i.Attribute("properties") ?? "")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains("nav"));
            var hasNcx = entries.Any(e => e.FullName.EndsWith(".ncx", StringComparison.OrdinalIgnoreCase));
            checks.Add(new Check("navigation document (nav or NCX)", hasNav || hasNcx));

            var hasContentDoc = items.Any(i =>
                (string?)i.Attribute("media-type") == "application/xhtml+xml");
            checks.Add(new Check("xhtml content document declared", hasContentDoc));
            checks.Add(new Check("OPF declares the epub version", pkg?.Attribute("version") is { Value.Length: > 0 },
                (string?)pkg?.Attribute("version")));
        }
    }

    private static string ReadEntryText(ZipArchiveEntry entry)
    {
        using var stream = entry.Open();
        using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);
        return reader.ReadToEnd();
    }
}
