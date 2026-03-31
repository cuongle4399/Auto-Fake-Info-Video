using System;
using System.Buffers.Binary;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace FakeInfoVideoTool
{
    public static class Patcher
    {
        private const int ReadLimit = 16 * 1024 * 1024;

        public static bool Run(string path, double fakeSec)
        {
            if (fakeSec <= 0) return true;

            try
            {
                using var fs = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.Read, 65536);
                long fileLen = fs.Length;
                
                byte[] buf = new byte[ReadLimit];
                int bytesRead = fs.Read(buf, 0, (int)Math.Min(fileLen, ReadLimit));
                
                int mvhdOffInBuf = IndexOf(buf.AsSpan(0, bytesRead), "mvhd"u8);
                bool foundAtEnd = false;

                if (mvhdOffInBuf < 0 && fileLen > ReadLimit)
                {
                    long endPos = Math.Max(0, fileLen - ReadLimit);
                    fs.Position = endPos;
                    bytesRead = fs.Read(buf, 0, (int)(fileLen - endPos));
                    mvhdOffInBuf = IndexOf(buf.AsSpan(0, bytesRead), "mvhd"u8);
                    if (mvhdOffInBuf >= 0) foundAtEnd = true;
                }

                if (mvhdOffInBuf < 0) return false;

                long absoluteMvhdOff = (foundAtEnd ? (fileLen - bytesRead) : 0) + mvhdOffInBuf;

                fs.Position = absoluteMvhdOff + 4; 
                int version = fs.ReadByte();
                fs.Position += 3;

                uint timescale;
                if (version == 0)
                {
                    fs.Position += 8;
                    timescale = ReadUInt32Be(fs);
                    if (timescale == 0) timescale = 1000;
                    WriteUInt32Be(fs, (uint)(fakeSec * timescale));
                }
                else
                {
                    fs.Position += 16;
                    timescale = ReadUInt32Be(fs);
                    if (timescale == 0) timescale = 1000;
                    WriteUInt64Be(fs, (ulong)(fakeSec * timescale));
                }

                int searchFrom = 0;
                while (true)
                {
                    int tkhdOffInBuf = IndexOf(buf.AsSpan(0, bytesRead), "tkhd"u8, searchFrom);
                    if (tkhdOffInBuf < 0) break;

                    long absoluteTkhdOff = (foundAtEnd ? (fileLen - bytesRead) : 0) + tkhdOffInBuf;
                    fs.Position = absoluteTkhdOff + 4;
                    int tv = fs.ReadByte();
                    fs.Position += 3;

                    if (tv == 0)
                    {
                        fs.Position += 16;
                        WriteUInt32Be(fs, (uint)(fakeSec * timescale));
                    }
                    else
                    {
                        fs.Position += 24;
                        WriteUInt64Be(fs, (ulong)(fakeSec * timescale));
                    }
                    searchFrom = tkhdOffInBuf + 4;
                }

                return true;
            }
            catch { return false; }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int IndexOf(ReadOnlySpan<byte> haystack, ReadOnlySpan<byte> needle, int start = 0)
        {
            if (needle.Length == 0 || haystack.Length - start < needle.Length) return -1;
            var slice = haystack.Slice(start);
            int idx = slice.IndexOf(needle);
            return idx < 0 ? -1 : start + idx;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static uint ReadUInt32Be(Stream s)
        {
            Span<byte> buf = stackalloc byte[4];
            s.ReadExactly(buf);
            return BinaryPrimitives.ReadUInt32BigEndian(buf);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void WriteUInt32Be(Stream s, uint value)
        {
            Span<byte> buf = stackalloc byte[4];
            BinaryPrimitives.WriteUInt32BigEndian(buf, value);
            s.Write(buf);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void WriteUInt64Be(Stream s, ulong value)
        {
            Span<byte> buf = stackalloc byte[8];
            BinaryPrimitives.WriteUInt64BigEndian(buf, value);
            s.Write(buf);
        }
    }
}