using System.Collections.ObjectModel;
using Zion.Serialization;

namespace Zion
{
    public static class CharExtensions
    {
        public static readonly IBinarySerializer<char> _Serializer = new BinarySerializer<char>
        (
            static (Writer, Value) => Writer.Write(Value),
            static Reader => Reader.ReadChar()
        );
        
        public static readonly ReadOnlyDictionary<char, (char Normal, char Index, char Degree)> Digits = new
        (
            new Dictionary<char, (char Normal, char Index, char Degree)>
            {
                { '-', ('-', '\u208B', '\u207B') },
                { '+', ('+', '\u208A', '\u207A') },

                { '\u208B', ('-', '\u208B', '\u207B') },
                { '\u208A', ('+', '\u208A', '\u207A') },

                { '\u207B', ('-', '\u208B', '\u207B') },
                { '\u207A', ('+', '\u208A', '\u207A') },

                { '0', ('0', '\u2080', '\u2070') },
                { '1', ('1', '\u2081', '\u00B9') },
                { '2', ('2', '\u2082', '\u00B2') },
                { '3', ('3', '\u2083', '\u00B3') },
                { '4', ('4', '\u2084', '\u2074') },
                { '5', ('5', '\u2085', '\u2075') },
                { '6', ('6', '\u2086', '\u2076') },
                { '7', ('7', '\u2087', '\u2077') },
                { '8', ('8', '\u2088', '\u2078') },
                { '9', ('9', '\u2089', '\u2079') },

                { '\u2070', ('0', '\u2080', '\u2070') },
                { '\u00B9', ('1', '\u2081', '\u00B9') },
                { '\u00B2', ('2', '\u2082', '\u00B2') },
                { '\u00B3', ('3', '\u2083', '\u00B3') },
                { '\u2074', ('4', '\u2084', '\u2074') },
                { '\u2075', ('5', '\u2085', '\u2075') },
                { '\u2076', ('6', '\u2086', '\u2076') },
                { '\u2077', ('7', '\u2087', '\u2077') },
                { '\u2078', ('8', '\u2088', '\u2078') },
                { '\u2079', ('9', '\u2089', '\u2079') },

                { '\u2080', ('0', '\u2080', '\u2070') },
                { '\u2081', ('1', '\u2081', '\u00B9') },
                { '\u2082', ('2', '\u2082', '\u00B2') },
                { '\u2083', ('3', '\u2083', '\u00B3') },
                { '\u2084', ('4', '\u2084', '\u2074') },
                { '\u2085', ('5', '\u2085', '\u2075') },
                { '\u2086', ('6', '\u2086', '\u2076') },
                { '\u2087', ('7', '\u2087', '\u2077') },
                { '\u2088', ('8', '\u2088', '\u2078') },
                { '\u2089', ('9', '\u2089', '\u2079') }
            }
        );

        extension(char Char)
        {
            public static IBinarySerializer<char> Serializer => _Serializer;

            public bool IsBinaryDigit()
            {
                return Char == '0' || Char == '1';
            }

            public bool IsOctalDigit()
            {
                return Char >= '0' && Char <= '7';
            }

            public bool IsDigit()
            {
                return Char >= '0' && Char <= '9';
            }

            public bool IsHexadecimalDigit()
            {
                return (Char >= '0' && Char <= '9')
                    || (Char >= 'a' && Char <= 'f')
                    || (Char >= 'A' && Char <= 'F');
            }


            public bool IsBinaryDigit(out int Digit)
            {
                if (Char == '0')
                {
                    Digit = 0;
                    return true;
                }
                if (Char == '1')
                {
                    Digit = 1;
                    return true;
                }
                Digit = default;
                return false;
            }

            public bool IsOctalDigit(out int Digit)
            {
                if (Char >= '0' && Char <= '7')
                {
                    Digit = Char - '0';
                    return true;
                }
                Digit = default;
                return false;
            }

            public bool IsDigit(out int Digit)
            {
                if (Char >= '0' && Char <= '9')
                {
                    Digit = Char - '0';
                    return true;
                }
                Digit = default;
                return false;
            }

            public bool IsHexadecimalDigit(out int Digit)
            {
                if (Char >= '0' && Char <= '9')
                {
                    Digit = Char - '0';
                    return true;
                }
                if (Char >= 'a' && Char <= 'f')
                {
                    Digit = Char - 'a' + 10;
                    return true;
                }
                if (Char >= 'A' && Char <= 'F')
                {
                    Digit = Char - 'A' + 10;
                    return true;
                }
                Digit = default;
                return false;
            }
            
            
            public char ToIndexDigit()
            {
                return GetChar(Char, Group => Group.Index);
            }

            public char NormalizeDigit()
            {
                return GetChar(Char, Group => Group.Normal);
            }

            public char ToDegreeDigit()
            {
                return GetChar(Char, Group => Group.Degree);
            }


            private char GetChar(Func<(char Normal, char Index, char Degree), char> GetValue)
            {
                return Digits.TryGetValue(Char, out var Value) ? GetValue(Value) : Char;
            }
        }
    }
}