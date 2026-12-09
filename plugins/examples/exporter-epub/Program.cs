// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

using System.IO.Compression;
using System.Security;
using System.Text;
using System.Xml.Linq;

namespace CmdOpEpubExample;

/// <summary>
/// Reference `exporter` plugin (plugins/plugin-protocol.md §2.2, §5.2):
/// converts a .docx to an EPUB 3 file. Deliberately dependency-free — the
/// point is to be small enough to copy, not to cover every Word feature.
///
///   plugin --info
///   plugin export <source.docx> --out <target.epub>
///
/// Exit codes follow §6.5: 0 ok, 1 usage, 2 corrupt input, 3 unsupported.
/// </summary>
internal static class Program
{
    private const string ManifestJson = """
    {
      "name": "cmd_op-epub",
      "description": "Reference exporter: .docx to EPUB 3 (headings become chapters).",
      "version": "1.0.0",
      "protocol": 1,
      "kinds": ["exporter"],
      "extensions": [".epub"],
      "runtime": "dotnet",
      "tier": "basic",
      "idle_timeout_seconds": { "default": 60, "verbs": { "export": 120 } },
      "supports": ["from:docx"],
      "license": "Apache-2.0"
    }
    """;

    private const string WNs = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    private static int Main(string[] args)
    {
        if (args.Length == 1 && args[0] is "--info" or "-i")
        {
            Console.WriteLine(ManifestJson);
            return 0;
        }

        if (args.Length >= 4 && args[0] == "export")
        {
            var source = args[1];
            string? outPath = null;
            for (int i = 2; i < args.Length; i++)
            {
                if (args[i] == "--out" && i + 1 < args.Length)
                    outPath = args[++i];
            }
            if (outPath is null)
                return Usage("missing --out <target.epub>");
            return Export(source, outPath);
        }

        return Usage(null);
    }

    private static int Usage(string? detail)
    {
        if (detail is not null) Console.Error.WriteLine($"error: {detail}");
        Console.Error.WriteLine("usage: plugin --info | plugin export <source.docx> --out <target.epub>");
        return 1;
    }

    private static int Export(string source, string outPath)
    {
        if (!File.Exists(source))
        {
            Console.Error.WriteLine($"error: source not found: {source}");
            return 2;
        }

        var ext = Path.GetExtension(source).ToLowerInvariant();
        if (ext != ".docx")
        {
            Console.Error.WriteLine($"error: unsupported source format '{ext}'; this example only converts .docx");
            return 3;
        }

        Book book;
        try
        {
            book = ReadWordDocument(source);
        }
        catch (InvalidDataException ex)
        {
            Console.Error.WriteLine($"error: '{source}' is not a valid docx package: {ex.Message}");
            return 2;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"error: cannot read '{source}': {ex.Message}");
            return 2;
        }

        if (book.Chapters.Count == 0)
        {
            // Nothing importable is better reported than silently producing an
            // empty book.
            Console.Error.WriteLine("error: document has no importable paragraphs");
            return 3;
        }

        try
        {
            WriteEpub(outPath, book);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"error: cannot write '{outPath}': {ex.Message}");
            return 2;
        }

        Console.WriteLine($"wrote {outPath} ({book.Chapters.Count} chapter(s))");
        return 0;
    }

    // ---------------------------------------------------------------- reading

    private sealed record Chapter(string Title, List<(string Tag, string Text)> Blocks);

    private sealed record Book(string Title, List<Chapter> Chapters);

    private static Book ReadWordDocument(string source)
    {
        using var stream = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var zip = new ZipArchive(stream, ZipArchiveMode.Read);

        var documentEntry = zip.GetEntry("word/document.xml")
            ?? throw new InvalidDataException("package has no word/document.xml");

        XDocument xml;
        using (var entryStream = documentEntry.Open())
            xml = XDocument.Load(entryStream);

        XNamespace w = WNs;
        var body = xml.Root?.Element(w + "body")
            ?? throw new InvalidDataException("document.xml has no w:body");

        var bookTitle = Path.GetFileNameWithoutExtension(source);
        var blocks = new List<(string Tag, string Text)>();
        var titleTaken = false;

        foreach (var node in body.Elements())
        {
            if (node.Name == w + "tbl")
            {
                // Tables are flattened to one paragraph per row so the example
                // stays small; a production exporter would emit real <table>.
                foreach (var row in node.Elements(w + "tr"))
                {
                    var cells = row.Elements(w + "tc")
                        .Select(tc => string.Concat(tc.Descendants(w + "t").Select(t => t.Value)).Trim())
                        .Where(s => s.Length > 0);
                    var line = string.Join(" | ", cells);
                    if (line.Length > 0) blocks.Add(("p", line));
                }
                continue;
            }

            if (node.Name != w + "p") continue;

            var text = string.Concat(node.Descendants(w + "t").Select(t => t.Value)).Trim();
            if (text.Length == 0) continue;

            var style = node.Element(w + "pPr")?.Element(w + "pStyle")?.Attribute(w + "val")?.Value;

            // A leading Title paragraph names the book instead of becoming body text.
            if (!titleTaken && style is not null
                && style.Equals("Title", StringComparison.OrdinalIgnoreCase))
            {
                bookTitle = text;
                titleTaken = true;
                continue;
            }
            titleTaken = true;

            var level = HeadingLevel(style);
            blocks.Add(level > 0 ? ($"h{level}", text) : ("p", text));
        }

        // Split at h1: every h1 opens a chapter, and text before the first h1
        // becomes a leading chapter under the book title.
        var chapters = new List<Chapter>();
        Chapter? current = null;
        foreach (var (tag, text) in blocks)
        {
            if (tag == "h1")
            {
                current = new Chapter(text, new List<(string, string)>());
                chapters.Add(current);
            }
            else if (current is null)
            {
                current = new Chapter(bookTitle, new List<(string, string)>());
                chapters.Add(current);
            }
            current!.Blocks.Add((tag, text));
        }

        if (chapters.Count == 0)
            chapters.Add(new Chapter(bookTitle, blocks));

        return new Book(bookTitle, chapters);
    }

    private static int HeadingLevel(string? style)
    {
        if (string.IsNullOrEmpty(style)) return 0;
        if (style.StartsWith("Heading", StringComparison.OrdinalIgnoreCase))
        {
            var digits = style.SkipWhile(c => !char.IsDigit(c)).TakeWhile(char.IsDigit).ToArray();
            if (digits.Length > 0 && int.TryParse(new string(digits), out var n) && n is >= 1 and <= 6)
                return n;
        }
        if (style.Equals("Title", StringComparison.OrdinalIgnoreCase))
            return 1;
        return 0;
    }

    // ---------------------------------------------------------------- writing

    private static void WriteEpub(string outPath, Book book)
    {
        var dir = Path.GetDirectoryName(Path.GetFullPath(outPath));
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        if (File.Exists(outPath)) File.Delete(outPath);

        var bookId = "urn:uuid:" + Guid.NewGuid().ToString("D");

        using var stream = new FileStream(outPath, FileMode.CreateNew, FileAccess.Write);
        using var zip = new ZipArchive(stream, ZipArchiveMode.Create);

        // OCF requires `mimetype` to be the first entry and stored (uncompressed).
        var mimetype = zip.CreateEntry("mimetype", CompressionLevel.NoCompression);
        using (var s = mimetype.Open())
        {
            var bytes = Encoding.ASCII.GetBytes("application/epub+zip");
            s.Write(bytes, 0, bytes.Length);
        }

        WriteEntry(zip, "META-INF/container.xml", """
        <?xml version="1.0" encoding="UTF-8"?>
        <container version="1.0" xmlns="urn:oasis:names:tc:opendocument:xmlns:container">
          <rootfiles>
            <rootfile full-path="OEBPS/content.opf" media-type="application/oebps-package+xml"/>
          </rootfiles>
        </container>
        """);

        WriteEntry(zip, "OEBPS/style.css", """
        body { font-family: serif; line-height: 1.5; margin: 1em; }
        h1 { font-size: 1.6em; margin-top: 1.4em; }
        h2 { font-size: 1.3em; margin-top: 1.2em; }
        p { margin: 0.6em 0; }
        """);

        var navItems = new StringBuilder();
        var manifestItems = new StringBuilder();
        var spineItems = new StringBuilder();

        for (int i = 0; i < book.Chapters.Count; i++)
        {
            var n = i + 1;
            var file = $"chapter-{n}.xhtml";
            var chapter = book.Chapters[i];

            var body = new StringBuilder();
            foreach (var (tag, text) in chapter.Blocks)
                body.Append('<').Append(tag).Append('>').Append(Escape(text)).Append("</").Append(tag).Append(">\n");

            WriteEntry(zip, "OEBPS/" + file, $"""
            <?xml version="1.0" encoding="UTF-8"?>
            <!DOCTYPE html>
            <html xmlns="http://www.w3.org/1999/xhtml" xml:lang="en">
              <head>
                <title>{Escape(chapter.Title)}</title>
                <link rel="stylesheet" type="text/css" href="style.css"/>
              </head>
              <body>
            {body}  </body>
            </html>
            """);

            navItems.Append($"      <li><a href=\"{file}\">{Escape(chapter.Title)}</a></li>\n");
            manifestItems.Append($"    <item id=\"chapter-{n}\" href=\"{file}\" media-type=\"application/xhtml+xml\"/>\n");
            spineItems.Append($"    <itemref idref=\"chapter-{n}\"/>\n");
        }

        WriteEntry(zip, "OEBPS/nav.xhtml", $"""
        <?xml version="1.0" encoding="UTF-8"?>
        <!DOCTYPE html>
        <html xmlns="http://www.w3.org/1999/xhtml" xmlns:epub="http://www.idpf.org/2007/ops" xml:lang="en">
          <head>
            <title>Contents</title>
          </head>
          <body>
            <nav epub:type="toc" id="toc">
              <h1>Contents</h1>
              <ol>
        {navItems}      </ol>
            </nav>
          </body>
        </html>
        """);

        WriteEntry(zip, "OEBPS/content.opf", $"""
        <?xml version="1.0" encoding="UTF-8"?>
        <package xmlns="http://www.idpf.org/2007/opf" version="3.0" unique-identifier="bookid" xml:lang="en">
          <metadata xmlns:dc="http://purl.org/dc/elements/1.1/">
            <dc:identifier id="bookid">{bookId}</dc:identifier>
            <dc:title>{Escape(book.Title)}</dc:title>
            <dc:language>en</dc:language>
            <dc:creator>cmd_op epub exporter example</dc:creator>
            <meta property="dcterms:modified">{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ssZ}</meta>
          </metadata>
          <manifest>
            <item id="nav" href="nav.xhtml" media-type="application/xhtml+xml" properties="nav"/>
            <item id="css" href="style.css" media-type="text/css"/>
        {manifestItems}  </manifest>
          <spine>
        {spineItems}  </spine>
        </package>
        """);
    }

    private static void WriteEntry(ZipArchive zip, string name, string content)
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        using var s = entry.Open();
        var bytes = new UTF8Encoding(false).GetBytes(content);
        s.Write(bytes, 0, bytes.Length);
    }

    private static string Escape(string s) => SecurityElement.Escape(s) ?? string.Empty;
}
