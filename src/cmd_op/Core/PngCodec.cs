// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

using System.IO.Compression;

namespace CmdOp.Core;

/// <summary>Decoded 8-bit RGBA raster. Channels are non-premultiplied.</summary>
internal sealed class PngImage
{
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required byte[] Rgba { get; init; }

    public static PngImage Create(int width, int height) =>
        new() { Width = width, Height = height, Rgba = new byte[checked(width * height * 4)] };
}

/// <summary>
/// Minimal PNG reader/writer for the visual-diff pipeline: 8-bit,
/// non-interlaced, colour types 0/2/4/6 — the subset headless Chrome emits
/// and the same subset we write back. Kept dependency-free so the trimmed
/// single-file build does not grow a native image library.
/// </summary>
internal static class PngCodec
{
    private static readonly byte[] Signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private const long MaxPixels = 64_000_000; // ~256MB RGBA; far above any capped screenshot

    public static PngImage DecodeFile(string path) => Decode(File.ReadAllBytes(path));

    public static PngImage Decode(byte[] data)
    {
        if (data.Length < 8 || !data.AsSpan(0, 8).SequenceEqual(Signature))
            throw BadPng("not a PNG file");

        int width = 0, height = 0;
        byte bitDepth = 0, colorType = 0, interlace = 0;
        using var idat = new MemoryStream();
        var pos = 8;
        while (pos + 12 <= data.Length)
        {
            var len = (int)ReadBE32(data, pos);
            if (len < 0 || pos + 12 + len > data.Length) throw BadPng("truncated chunk");
            var type = System.Text.Encoding.ASCII.GetString(data, pos + 4, 4);
            var payload = pos + 8;
            switch (type)
            {
                case "IHDR":
                    if (len < 13) throw BadPng("short IHDR");
                    width = (int)ReadBE32(data, payload);
                    height = (int)ReadBE32(data, payload + 4);
                    bitDepth = data[payload + 8];
                    colorType = data[payload + 9];
                    interlace = data[payload + 12];
                    break;
                case "IDAT":
                    idat.Write(data, payload, len);
                    break;
                case "IEND":
                    pos = data.Length;
                    continue;
            }
            pos = payload + len + 4; // skip payload + CRC
        }

        if (width <= 0 || height <= 0) throw BadPng("missing IHDR");
        if ((long)width * height > MaxPixels) throw BadPng($"image too large ({width}x{height})");
        if (bitDepth != 8) throw BadPng($"unsupported bit depth {bitDepth}");
        if (interlace != 0) throw BadPng("interlaced PNGs are not supported");
        var bpp = colorType switch { 0 => 1, 2 => 3, 4 => 2, 6 => 4, _ => 0 };
        if (bpp == 0) throw BadPng($"unsupported colour type {colorType}");

        var stride = width * bpp;
        var filtered = Inflate(idat.ToArray(), (long)height * (stride + 1));
        Unfilter(filtered, height, stride, bpp);

        var rgba = new byte[width * height * 4];
        var dst = 0;
        for (var row = 0; row < height; row++)
        {
            var srcRow = row * (stride + 1) + 1; // skip filter byte
            var src = 0;
            for (var x = 0; x < width; x++)
            {
                switch (colorType)
                {
                    case 0:
                        rgba[dst] = rgba[dst + 1] = rgba[dst + 2] = filtered[srcRow + src];
                        rgba[dst + 3] = 255;
                        src += 1;
                        break;
                    case 2:
                        rgba[dst] = filtered[srcRow + src];
                        rgba[dst + 1] = filtered[srcRow + src + 1];
                        rgba[dst + 2] = filtered[srcRow + src + 2];
                        rgba[dst + 3] = 255;
                        src += 3;
                        break;
                    case 4:
                        rgba[dst] = rgba[dst + 1] = rgba[dst + 2] = filtered[srcRow + src];
                        rgba[dst + 3] = filtered[srcRow + src + 1];
                        src += 2;
                        break;
                    default:
                        rgba[dst] = filtered[srcRow + src];
                        rgba[dst + 1] = filtered[srcRow + src + 1];
                        rgba[dst + 2] = filtered[srcRow + src + 2];
                        rgba[dst + 3] = filtered[srcRow + src + 3];
                        src += 4;
                        break;
                }
                dst += 4;
            }
        }
        return new PngImage { Width = width, Height = height, Rgba = rgba };
    }

    /// <summary>Encode as 8-bit RGBA, no interlacing, filter type 0.</summary>
    public static byte[] Encode(PngImage image)
    {
        var stride = image.Width * 4;
        var raw = new byte[(long)image.Height * (stride + 1)];
        for (var row = 0; row < image.Height; row++)
        {
            var dst = row * (stride + 1);
            raw[dst] = 0; // filter: none
            // Alpha is emitted as-is; Chrome PNGs are opaque so this matches.
            Array.Copy(image.Rgba, row * stride, raw, dst + 1, stride);
        }

        using var ms = new MemoryStream();
        ms.Write(Signature);
        Span<byte> ihdr = stackalloc byte[13];
        WriteBE32(ihdr, 0, (uint)image.Width);
        WriteBE32(ihdr, 4, (uint)image.Height);
        ihdr[8] = 8;  // bit depth
        ihdr[9] = 6;  // RGBA
        ihdr[10] = 0; // deflate
        ihdr[11] = 0; // adaptive filtering
        ihdr[12] = 0; // no interlace
        WriteChunk(ms, "IHDR", ihdr.ToArray());

        byte[] compressed;
        using (var z = new MemoryStream())
        {
            using (var zs = new ZLibStream(z, CompressionLevel.Optimal, leaveOpen: true)) zs.Write(raw);
            compressed = z.ToArray();
        }
        WriteChunk(ms, "IDAT", compressed);
        WriteChunk(ms, "IEND", []);
        return ms.ToArray();
    }

    private static byte[] Inflate(byte[] compressed, long expected)
    {
        try
        {
            using var input = new MemoryStream(compressed);
            using var zlib = new ZLibStream(input, CompressionMode.Decompress);
            using var output = new MemoryStream();
            zlib.CopyTo(output);
            var bytes = output.ToArray();
            if (bytes.Length < expected)
                throw BadPng($"pixel data truncated ({bytes.Length} of {expected} bytes)");
            return bytes;
        }
        catch (InvalidDataException)
        {
            throw BadPng("corrupt zlib stream");
        }
    }

    private static void Unfilter(byte[] raw, int height, int stride, int bpp)
    {
        for (var row = 0; row < height; row++)
        {
            var baseIdx = row * (stride + 1);
            var filter = raw[baseIdx];
            var cur = baseIdx + 1;
            var prev = cur - (stride + 1);
            switch (filter)
            {
                case 0:
                    break;
                case 1: // Sub
                    for (var i = bpp; i < stride; i++) raw[cur + i] = (byte)(raw[cur + i] + raw[cur + i - bpp]);
                    break;
                case 2: // Up
                    if (row > 0)
                        for (var i = 0; i < stride; i++) raw[cur + i] = (byte)(raw[cur + i] + raw[prev + i]);
                    break;
                case 3: // Average
                    for (var i = 0; i < stride; i++)
                    {
                        var left = i >= bpp ? raw[cur + i - bpp] : 0;
                        var up = row > 0 ? raw[prev + i] : 0;
                        raw[cur + i] = (byte)(raw[cur + i] + ((left + up) >> 1));
                    }
                    break;
                case 4: // Paeth
                    for (var i = 0; i < stride; i++)
                    {
                        var left = i >= bpp ? raw[cur + i - bpp] : 0;
                        var up = row > 0 ? raw[prev + i] : 0;
                        var upLeft = row > 0 && i >= bpp ? raw[prev + i - bpp] : 0;
                        raw[cur + i] = (byte)(raw[cur + i] + Paeth(left, up, upLeft));
                    }
                    break;
                default:
                    throw BadPng($"unknown filter type {filter}");
            }
        }
    }

    private static int Paeth(int a, int b, int c)
    {
        var p = a + b - c;
        var pa = Math.Abs(p - a);
        var pb = Math.Abs(p - b);
        var pc = Math.Abs(p - c);
        return pa <= pb && pa <= pc ? a : pb <= pc ? b : c;
    }

    private static void WriteChunk(Stream stream, string type, byte[] data)
    {
        Span<byte> len = stackalloc byte[4];
        WriteBE32(len, 0, (uint)data.Length);
        stream.Write(len);
        var typeBytes = System.Text.Encoding.ASCII.GetBytes(type);
        stream.Write(typeBytes);
        stream.Write(data);
        var crcInput = new byte[4 + data.Length];
        Array.Copy(typeBytes, crcInput, 4);
        Array.Copy(data, 0, crcInput, 4, data.Length);
        Span<byte> crc = stackalloc byte[4];
        WriteBE32(crc, 0, Crc32(crcInput));
        stream.Write(crc);
    }

    private static uint Crc32(byte[] data)
    {
        var crc = 0xFFFF_FFFFu;
        foreach (var b in data)
        {
            crc ^= b;
            for (var k = 0; k < 8; k++)
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB8_8320u : crc >> 1;
        }
        return crc ^ 0xFFFF_FFFFu;
    }

    private static uint ReadBE32(byte[] data, int offset) =>
        (uint)(data[offset] << 24 | data[offset + 1] << 16 | data[offset + 2] << 8 | data[offset + 3]);

    private static void WriteBE32(Span<byte> data, int offset, uint value)
    {
        data[offset] = (byte)(value >> 24);
        data[offset + 1] = (byte)(value >> 16);
        data[offset + 2] = (byte)(value >> 8);
        data[offset + 3] = (byte)value;
    }

    private static CliException BadPng(string reason) =>
        new($"Cannot read rendered image: {reason}.") { Code = "bad_image" };
}
