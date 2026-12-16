using System.Buffers.Binary;

namespace Zion.ADF
{
    internal static class StreamExtensions
    {
        extension(Stream Stream)
        {
            public void Write(StreamGroup Group)
            {
                foreach (var ArenaStream in Group)
                {
                    ArenaStream.CopyTo(Stream);
                }
            }

            public void WriteChecksums(StreamGroup Group)
            {
                var Checksums = CRC32Sums.Calculate(Group);

                Span<byte> Sums = stackalloc byte[sizeof(uint)];
                BinaryPrimitives.WriteUInt32LittleEndian(Sums, Checksums);

                Stream.Write(Sums);
            }
        }
    }
}