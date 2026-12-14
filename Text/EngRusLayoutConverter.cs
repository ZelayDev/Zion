namespace Zion
{
    public static class EngRusLayoutConverter
    {
        private static readonly Dictionary<char, char> RusEngLayout;
        private static readonly Dictionary<char, char> EngRusLayout;

        static EngRusLayoutConverter()
        {
            EngRusLayout = new Dictionary<char, char>
            {
                { ' ', ' ' }, { '1', '1' }, { '2', '2' }, { '3', '3' }, { '4', '4' }, { '5', '5' }, { '6', '6' },
                { '7', '7' }, { '8', '8' }, { '9', '9' }, { '0', '0' }, { '!', '!' }, { '%', '%' }, { '*', '*' },
                { '(', '(' }, { ')', ')' }, { '_', '_' }, { '+', '+' }, { '-', '-' }, { '=', '=' }, { '\\', '\\' },

                { 'q', 'й' }, { 'w', 'ц' }, { 'e', 'у' }, { 'r', 'к' }, { 't', 'е' }, { 'y', 'н' }, { 'u', 'г' },
                { 'i', 'ш' }, { 'o', 'щ' }, { 'p', 'з' },
                { 'a', 'ф' }, { 's', 'ы' }, { 'd', 'в' }, { 'f', 'а' }, { 'g', 'п' }, { 'h', 'р' }, { 'j', 'о' },
                { 'k', 'л' }, { 'l', 'д' },
                { 'z', 'я' }, { 'x', 'ч' }, { 'c', 'с' }, { 'v', 'м' }, { 'b', 'и' }, { 'n', 'т' }, { 'm', 'ь' },
                
                { 'Q', 'Й' }, { 'W', 'Ц' }, { 'E', 'У' }, { 'R', 'К' }, { 'T', 'Е' }, { 'Y', 'Н' }, { 'U', 'Г' },
                { 'I', 'Ш' }, { 'O', 'Щ' }, { 'P', 'З' },
                { 'A', 'Ф' }, { 'S', 'Ы' }, { 'D', 'В' }, { 'F', 'А' }, { 'G', 'П' }, { 'H', 'Р' }, { 'J', 'О' },
                { 'K', 'Л' }, { 'L', 'Д' },
                { 'Z', 'Я' }, { 'X', 'Ч' }, { 'C', 'С' }, { 'V', 'М' }, { 'B', 'И' }, { 'N', 'Т' }, { 'M', 'Ь' },

                { '@', '\"' }, { '#', '№' }, { '$', ';' }, { '^', ':' }, { '&', '?' },
                { '`', 'ё' }, { '[', 'х' }, { ']', 'ъ' }, { ';', 'ж' }, { '\'', 'э' }, { ',', 'б' }, { '.', 'ю' },
                { '/', '.' },
                { '~', 'Ё' }, { '{', 'Х' }, { '}', 'Ъ' }, { ':', 'Ж' }, { '\"', 'Э' }, { '<', 'Б' }, { '>', 'Ю' },
                { '?', ',' }
            };
            RusEngLayout = EngRusLayout.Reverse();
        }


        public static string ToEnglish(string Input)
        {
            var InputToChar = Input.ToCharArray();

            for (var i = 0; i < Input.Length; i++)
            {
                InputToChar[i] = ToEnglish(InputToChar[i]);
            }
            return new string(InputToChar);
        }

        public static string ToRussian(string Input)
        {
            var InputToChar = Input.ToCharArray();

            for (var i = 0; i < Input.Length; i++)
            {
                InputToChar[i] = ToRussian(InputToChar[i]);
            }
            return new string(InputToChar);
        }


        public static string Translate(string Input)
        {
            var Words = Input.Split(' ');

            for (var i = 0; i < Words.Length; i++)
            {
                Words[i] = TranslateWord(Words[i]);
            }

            return string.Join(" ", Words);
        }

        public static string[] Translate(string[] Lines)
        {
            for (var i = 0; i < Lines.Length; i++)
            {
                Lines[i] = Translate(Lines[i]);
            }
            return Lines;
        }

        public static string TranslateWord(string Word)
        {
            if (string.IsNullOrWhiteSpace(Word))
            {
                return Word;
            }

            for (var i = 0; i < Word.Length; i++)
            {
                if (Word[i].IsEnglish())
                {
                    return ToRussian(Word);
                }
                if (Word[i].IsRussian())
                {
                    return ToEnglish(Word);
                }
            }
            return Word;
        }


        public static char ToEnglish(char Char)
        {
            return RusEngLayout.GetValueOrDefault(Char, Char);
        }

        public static char ToRussian(char Char)
        {
            return EngRusLayout.GetValueOrDefault(Char, Char);
        }

        public static char Translate(char String)
        {
            return String.IsEnglish() ? ToRussian(String) : ToEnglish(String);
        }


        public static bool IsEnglish(this char Char)
        {
            int CharIndex = Char;
            return (65 <= CharIndex && CharIndex <= 90) || (97 <= CharIndex && CharIndex <= 122);
        }

        public static bool IsRussian(this char Char)
        {
            int CharIndex = Char;
            return 1040 <= CharIndex && CharIndex <= 1103;
        }
    }
}