namespace Zion.ADF
{
    public static class CRC32Sums
    {
        private static readonly uint[] CRC32Table = BuildCRC32Table();
        
        
        public static uint Calculate(StreamGroup Data)
        {
            var Crc = 0xFFFFFFFFu;

            foreach (var Stream in Data)
            {
                Crc = Stream.UseSpan(Crc, Calculate);
            }

            return Crc ^ 0xFFFFFFFFu;
        }

        public static uint Calculate(ArenaStream Data)
        {
            return Data.UseSpan(0xFFFFFFFFu, Calculate) ^ 0xFFFFFFFFu;
        }
        
        
        private static uint Calculate(ArenaSpan<byte> Span, uint Crc)
        {
            foreach (var Byte in Span)
            {
                Crc = (Crc >> 8) ^ CRC32Table[(Crc ^ Byte) & 0xFF];
            }

            return Crc;
        }

        private static uint[] BuildCRC32Table()
        {
            const uint Poly = 0xEDB88320u;
            
            var Table = new uint[256];

            for (uint i = 0; i < 256; i++)
            {
                var Current = i;

                for (var b = 0; b < 8; b++)
                {
                    if ((Current & 1) != 0)
                    {
                        Current = (Current >> 1) ^ Poly;
                    }
                    else
                    {
                        Current >>= 1;
                    }
                }

                Table[i] = Current;
            }

            return Table;
        }
    }
}