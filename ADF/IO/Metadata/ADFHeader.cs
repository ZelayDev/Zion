using Zion.Serialization;

namespace Zion.ADF
{
    public readonly struct ADFHeader
    {
        public const ulong MagicNumber   = 0x41_44_46_00_0D_0A_1A_0AUL;
        public const int   LatestVersion = 0;

        public int  Version     { get; init; }
        public bool Compression { get; init; }


        public void Write(ArenaStream Stream)
        {
            Stream.Write(MagicNumber);
            Stream.Write(Version);
            Stream.Write(Compression);
        }

        public static ADFHeader Read(ArenaStream Stream)
        {
            // var Magic = Stream.ReadUInt64();
            //
            // if (Magic != MagicNumber)
            // {
            //     throw new ADFFormatException($"Uncorrected ADF magic number: {Magic:x8}");
            // }
            //
            // return new ADFHeader
            // {
            //     Version     = Stream.ReadInt32(),
            //     Compression = Stream.ReadBoolean()
            // };
            throw new NotImplementedException();
        }
    }
}