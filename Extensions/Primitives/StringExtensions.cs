using System.Text;
using Zion.Serialization;

namespace Zion
{
    public static class StringExtensions
    {
        private static readonly HashSet<char> _ClosingBrackets = [')', ']', '}'];

        private static readonly Dictionary<char, char> _Brackets = new(3)
        {
            { '(', ')' },
            { '[', ']' },
            { '{', '}' }
        };

        private static readonly IBinarySerializer<string> _Serializer = new BinarySerializer<string>
        (
            static (Writer, Value) => Writer.Write(Value),
            static Reader => Reader.ReadString()
        );


        extension(string String)
        {
            public static IBinarySerializer<string> Serializer => _Serializer;

            private static HashSet<char> ClosingBrackets => _ClosingBrackets;

            private static Dictionary<char, char> Brackets => _Brackets;


            public string RemoveChars(Predicate<char> Condition)
            {
                ArgumentException.ThrowIfNullOrEmpty(String);

                var Result = new List<char>(String.Length);

                foreach (var Char in String)
                {
                    if (Condition(Char))
                    {
                        continue;
                    }
                    Result.Add(Char);
                }

                return string.Create(Result);
            }

            public string RemoveChars(params IEnumerable<char> RemovingChars)
            {
                return String.RemoveChars(RemovingChars.Contains);
            }

            public string RemoveSpaces()
            {
                return String.RemoveChars(char.IsWhiteSpace);
            }

            public string RemoveEmptyLines()
            {
                ArgumentNullException.ThrowIfNull(String);

                var Builder = new StringBuilder(String.Length);

                using (var Reader = new StringReader(String))
                {
                    while (Reader.ReadLine() is { } Line)
                    {
                        if (!string.IsNullOrWhiteSpace(Line))
                        {
                            Builder.AppendLine(Line);
                        }
                    }
                }

                return Builder.ToString();
            }

            public string RemovePrefix(string Prefix)
            {
                ArgumentNullException.ThrowIfNull(String);
                ArgumentNullException.ThrowIfNull(Prefix);

                return String.Length == 0 || String.Length < Prefix.Length ? String :
                    String.StartsWith(Prefix) ? String[Prefix.Length..] : String;
            }

            public string RemoveSuffix(string Suffix)
            {
                ArgumentNullException.ThrowIfNull(String);
                ArgumentNullException.ThrowIfNull(Suffix);

                return String.EndsWith(Suffix) ? String[Suffix.Length..] : String;
            }

            public string EnsurePrefix(string Prefix)
            {
                ArgumentNullException.ThrowIfNull(String);
                ArgumentNullException.ThrowIfNull(Prefix);

                return Prefix.Length == 0 ? String : String.StartsWith(Prefix) ? String : Prefix + String;
            }

            public string EnsureSuffix(string Suffix)
            {
                ArgumentNullException.ThrowIfNull(String);
                ArgumentNullException.ThrowIfNull(Suffix);

                return Suffix.Length == 0 ? String : String.EndsWith(Suffix) ? String : String + Suffix;
            }

            public string Duplicate(int Count)
            {
                ArgumentNullException.ThrowIfNull(String);

                if (Count < 0)
                {
                    throw new ArgumentException($"Count(={Count}) < 0");
                }
                if (Count == 0)
                {
                    return string.Empty;
                }

                var Result = new char[String.Length * Count];
                var Index  = 0;

                while (Index < Result.Length)
                {
                    for (var i = 0; i < String.Length; i++)
                    {
                        Result[Index++] = String[i];
                    }
                }
                return new string(Result);
            }

            public string Minimize()
            {
                ArgumentException.ThrowIfNullOrEmpty(String);

                var Result = new List<char>(String.Length);

                foreach (var Char in String)
                {
                    if (!char.IsWhiteSpace(Char))
                    {
                        Result.Add(char.ToLower(Char));
                    }
                }

                return string.Create(Result);
            }

            public string Capitalize()
            {
                ArgumentException.ThrowIfNullOrEmpty(String);

                var Result = String.ToCharArray();

                Result[0] = char.ToUpper(Result[0]);
                for (var i = 1; i < Result.Length; i++)
                {
                    Result[i] = char.ToLower(Result[i]);
                }

                return new string(Result);
            }

            public string Centering(int TotalLength, char PaddingChar = ' ')
            {
                ArgumentNullException.ThrowIfNull(String);

                if (TotalLength <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(TotalLength), $"TotalLength(={TotalLength}) <= 0");
                }

                if (String.Length >= TotalLength)
                {
                    return String;
                }

                var TotalPadding = TotalLength - String.Length;
                var LeftPadding  = TotalPadding / 2;
                var RightPadding = TotalPadding - LeftPadding;

                return new StringBuilder(TotalLength)
                       .Append(PaddingChar, LeftPadding)
                       .Append(String)
                       .Append(PaddingChar, RightPadding)
                       .ToString();
            }

            public string Truncate(int TotalLength)
            {
                ArgumentNullException.ThrowIfNull(String);

                return TotalLength <= 3
                    ? throw new ArgumentOutOfRangeException(nameof(TotalLength), $"TotalLength(={TotalLength}) <= 0")
                    : String.Length <= TotalLength
                        ? String
                        : String[..(TotalLength - 3)] + "...";
            }

            public string ConvertAll(Func<char, char> Convert)
            {
                return string.Create
                (
                    String.Length,
                    (String, Convert),
                    static (Destination, State) =>
                    {
                        var Source  = State.String.AsSpan();
                        var Convert = State.Convert;

                        for (var i = 0; i < Source.Length; i++)
                        {
                            Destination[i] = Convert(Source[i]);
                        }
                    }
                );
            }

            public string JoinTrimEnd(IList<string> Strings, string Separator)
            {
                ArgumentNullException.ThrowIfNull(Strings);
                ArgumentNullException.ThrowIfNull(Separator);

                var End = Strings.LastIndexOf(static String => !string.IsNullOrWhiteSpace(String));
                if (End == -1)
                {
                    return string.Empty;
                }

                var Builder = new StringBuilder(Strings.Sum(static String => String.Length) + Separator.Length * End);

                Builder.Append(Strings[0]);
                for (var i = 1; i <= End; i++)
                {
                    Builder.Append(Separator);
                    Builder.Append(Strings[i]);
                }

                return Builder.ToString();
            }

            public string GetExpressionWithinBrackets(int Start, out int End)
            {
                //TODO: Rename method
                var OpenBrackets  = 0;
                var CloseBrackets = 0;

                for (var i = Start; i < String.Length; i++)
                {
                    switch (String[i])
                    {
                        case '(':
                            OpenBrackets++;
                            break;
                        case ')':
                            CloseBrackets++;
                            if (OpenBrackets == CloseBrackets)
                            {
                                End = i + 1;
                                return String[(Start + 1)..i];
                            }
                            break;
                    }
                }
                throw new Exception("The string does not contain the expression");
            }


            public string[] SplitIdentifier()
            {
                if (string.IsNullOrEmpty(String))
                {
                    return Array.Empty<string>();
                }

                var   Result       = new List<string>();
                var   CurrentWord  = new StringBuilder();
                bool? LastWasUpper = null;
                var   LastWasDigit = false;

                void AddWord()
                {
                    if (CurrentWord.Length > 0)
                    {
                        Result.Add(CurrentWord.ToString());
                        CurrentWord.Clear();
                    }
                }

                for (var i = 0; i < String.Length; i++)
                {
                    var Char = String[i];

                    if (Char == '_' || Char == ' ' || Char == '-')
                    {
                        AddWord();
                        LastWasUpper = null;
                        LastWasDigit = false;
                        continue;
                    }

                    if (char.IsDigit(Char))
                    {
                        if (!LastWasDigit && CurrentWord.Length > 0)
                        {
                            AddWord();
                        }
                        CurrentWord.Append(Char);
                        LastWasDigit = true;
                        LastWasUpper = false;
                        continue;
                    }

                    if (char.IsUpper(Char))
                    {
                        if (CurrentWord.Length > 0 && LastWasUpper == false)
                        {
                            AddWord();
                        }
                        else if (CurrentWord.Length > 0 && LastWasUpper == true &&
                                 i < String.Length - 1 && char.IsLower(String[i + 1]))
                        {
                            AddWord();
                        }

                        CurrentWord.Append(Char);
                        LastWasUpper = true;
                        LastWasDigit = false;
                    }
                    else
                    {
                        if (LastWasDigit)
                        {
                            AddWord();
                        }
                        CurrentWord.Append(Char);

                        LastWasUpper = false;
                        LastWasDigit = false;
                    }
                }

                AddWord();

                return Result.ToArray();
            }

            public string[] Chunk(int ChunkLength)
            {
                if (string.IsNullOrEmpty(String) || ChunkLength <= 0)
                {
                    return Array.Empty<string>();
                }

                var Chunks = new string[(String.Length + ChunkLength - 1) / ChunkLength];

                var End        = Chunks.Length - 1;
                var ChunkIndex = 0;
                var Index      = 0;

                while (ChunkIndex < End)
                {
                    var EndIndex = Index + ChunkLength;
                    Chunks[ChunkIndex] = String.Substring(Index, ChunkLength);
                    Index              = EndIndex;
                    ChunkIndex++;
                }

                Chunks[End] = String.Substring(Index);

                return Chunks;
            }

            public string[] ChunkFromRight(int ChunkLength)
            {
                if (string.IsNullOrEmpty(String) || ChunkLength <= 0)
                {
                    return Array.Empty<string>();
                }

                var Chunks = new string[(String.Length + ChunkLength - 1) / ChunkLength];

                var End        = Chunks.Length - 1;
                var ChunkIndex = End;
                var Index      = String.Length;

                while (ChunkIndex > 0)
                {
                    var StartIndex = Index - ChunkLength;
                    Chunks[ChunkIndex] = String.Substring(StartIndex, ChunkLength);
                    Index              = StartIndex;
                    ChunkIndex--;
                }

                Chunks[0] = String.Substring(0, Index);

                return Chunks;
            }


            public bool Begins(int Start, string Target, bool IgnoreCase = false)
            {
                ArgumentNullException.ThrowIfNull(String);
                ArgumentNullException.ThrowIfNull(Target);

                if (Start >= String.Length || String.Length - Start < Target.Length)
                {
                    return false;
                }

                if (IgnoreCase)
                {
                    for (var i = 0; i < Target.Length; i++)
                    {
                        if (char.ToLower(String[Start + i]) != char.ToLower(Target[i]))
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    for (var i = 0; i < Target.Length; i++)
                    {
                        if (String[Start + i] != Target[i])
                        {
                            return false;
                        }
                    }
                }

                return true;
            }

            public bool TrueFor(int Start, int End, Predicate<char> Condition)
            {
                ArgumentNullException.ThrowIfNull(String);
                ArgumentOutOfRangeException.ThrowIfNegative(Start);

                if (End > String.Length)
                {
                    throw new ArgumentOutOfRangeException($"End(={End}) >= String.Length(={String.Length})");
                }

                for (var i = Start; i < End; i++)
                {
                    if (!Condition(String[i]))
                    {
                        return false;
                    }
                }

                return true;
            }

            public bool Contains(string Target, out int StartIndex)
            {
                ArgumentNullException.ThrowIfNull(String);
                ArgumentNullException.ThrowIfNull(Target);

                StartIndex = -1;

                if (String.Length == 0 && Target.Length == 0)
                {
                    return true;
                }
                if (Target.Length > String.Length)
                {
                    return false;
                }

                StartIndex = 0;
                var End = String.Length - Target.Length;

                while (StartIndex <= End)
                {
                    var Founded = true;

                    for (var j = 0; j < Target.Length; j++)
                    {
                        if (String[StartIndex + j] != Target[j])
                        {
                            Founded = false;
                            break;
                        }
                    }

                    if (Founded)
                    {
                        return true;
                    }

                    StartIndex++;
                }

                StartIndex = -1;
                return false;
            }

            public bool Contains(Predicate<char> Condition)
            {
                foreach (var Char in String.NotNull())
                {
                    if (Condition(Char))
                    {
                        return true;
                    }
                }
                return false;
            }

            public bool Contains(HashSet<char> Chars)
            {
                ArgumentNullException.ThrowIfNull(Chars);

                foreach (var Char in String.NotNull())
                {
                    if (Chars.Contains(Char))
                    {
                        return true;
                    }
                }
                return false;
            }

            public bool IsIdentifier()
            {
                ArgumentNullException.ThrowIfNull(String);

                if (String.Length == 0 ||
                    char.IsNumber(String[0])
                   )
                {
                    return false;
                }

                for (var i = 1; i < String.Length; i++)
                {
                    var Char = String[i];

                    if (!(Char.IsEnglish() || Char == '_' || char.IsDigit(Char)))
                    {
                        return false;
                    }
                }

                return true;
            }

            public bool IsOpenBracket(char Char)
            {
                return _Brackets.ContainsKey(Char);
            }

            public bool IsOpenBracket(char Char, out char ClosingBracket)
            {
                return _Brackets.TryGetValue(Char, out ClosingBracket);
            }

            public bool CheckBrackets()
            {
                return String.CheckBrackets(_Brackets, _ClosingBrackets);
            }

            public bool CheckBrackets(Dictionary<char, char> Brackets)
            {
                return String.CheckBrackets(Brackets, Brackets.Values.ToHashSet());
            }

            public bool CheckBrackets(Dictionary<char, char> Brackets, HashSet<char> ClosedBrackets)
            {
                if (string.IsNullOrEmpty(String) || Brackets.Count == 0)
                {
                    return true;
                }

                var Stack   = new Stack<char>(String.Length / 2 + 1);
                var Current = '\0';

                for (var i = 0; i < String.Length; i++)
                {
                    Current = String[i];

                    if (Brackets.TryGetValue(Current, out var ClosedBracket))
                    {
                        Stack.Push(ClosedBracket);
                    }
                    else if (ClosedBrackets.Contains(Current) && (Stack.Count == 0 || Current != Stack.Pop()))
                    {
                        return false;
                    }
                }
                return Stack.Count == 0;
            }


            public int IndexOf(Predicate<char> Condition)
            {
                ArgumentNullException.ThrowIfNull(String);
                ArgumentNullException.ThrowIfNull(Condition);

                for (var i = 0; i < String.Length; i++)
                {
                    if (Condition(String[i]))
                    {
                        return i;
                    }
                }
                return -1;
            }

            public int CountOf(char Target)
            {
                var Count = 0;

                foreach (var Char in String)
                {
                    if (Char == Target)
                    {
                        Count++;
                    }
                }
                return Count;
            }


            public string ToCamelCase(bool Underlining = false)
            {
                return string.ToCamelCase(String.NotNull().SplitIdentifier());
            }

            public string ToPascalCase(bool Underlining = false)
            {
                return string.ToPascalCase(String.NotNull().SplitIdentifier(), Underlining);
            }

            public string ToSnakeCase(bool Underlining = false)
            {
                return string.ToSnakeCase(String.NotNull().SplitIdentifier(), Underlining);
            }

            public string ToKebabCase(bool Underlining = false)
            {
                return string.ToKebabCase(String.NotNull().SplitIdentifier(), Underlining);
            }


            public static string ToCamelCase(IList<string> Strings, bool Underlining = false)
            {
                ArgumentNullException.ThrowIfNull(Strings);

                if (Strings.Count == 0)
                {
                    return string.Empty;
                }

                var Builder = new StringBuilder(Strings.Sum(static String => String.Length) + (Underlining ? 1 : 0));

                Builder.Append(Strings[0].ToLower());
                for (var i = 1; i < Strings.Count; i++)
                {
                    Builder.Append(Strings[i].Capitalize());
                }

                var Result = Builder.ToString();
                return Underlining ? '_' + Result : Result;
            }

            public static string ToPascalCase(ICollection<string> Strings, bool Underlining = false)
            {
                ArgumentNullException.ThrowIfNull(Strings);

                if (Strings.Count == 0)
                {
                    return string.Empty;
                }

                var Builder = new StringBuilder(Strings.Sum(static String => String.Length) + (Underlining ? 1 : 0));

                foreach (var Word in Strings)
                {
                    Builder.Append(Word.Capitalize());
                }

                var Result = Builder.ToString();
                return Underlining ? '_' + Result : Result;
            }

            public static string ToSnakeCase(ICollection<string> Strings, bool Underlining = false)
            {
                ArgumentNullException.ThrowIfNull(Strings);

                if (Strings.Count == 0)
                {
                    return string.Empty;
                }

                var Result = string.Join('_', Strings.Select(String => String.ToLower()));
                return Underlining ? '_' + Result : Result;
            }

            public static string ToKebabCase(ICollection<string> Strings, bool Underlining = false)
            {
                ArgumentNullException.ThrowIfNull(Strings);

                if (Strings.Count == 0)
                {
                    return string.Empty;
                }

                var Result = string.Join('-', Strings.Select(String => String.ToLower()));
                return Underlining ? '_' + Result : Result;
            }

            public static string GetCommonStart(IEnumerable<string> Strings)
            {
                ArgumentNullException.ThrowIfNull(Strings);

                using var Enumerator = Strings.GetEnumerator();

                if (!Enumerator.MoveNext())
                {
                    return string.Empty;
                }

                var First = Enumerator.Current;

                if (string.IsNullOrEmpty(First))
                {
                    return string.Empty;
                }

                var Common = First.Length;

                while (Enumerator.MoveNext())
                {
                    var Line = Enumerator.Current;
                    if (string.IsNullOrEmpty(Line))
                    {
                        return string.Empty;
                    }

                    Common = First.AsSpan(0, Common).CommonPrefixLength(Line);

                    if (Common == 0)
                    {
                        return string.Empty;
                    }
                }

                return First[..Common];
            }

            public static string Create(ICollection<char> Collection)
            {
                ArgumentNullException.ThrowIfNull(Collection);

                return string.Create(Collection.Count, Collection, (Span, List) =>
                {
                    var Index = 0;
                    foreach (var Char in List)
                    {
                        Span[Index++] = Char;
                    }
                });
            }

            public static IEnumerable<char> JoinLines(IList<IEnumerable<char>> Lines)
            {
                if (Lines.Count == 0)
                {
                    yield break;
                }

                if (Lines.Count == 1)
                {
                    foreach (var Char in Lines.First())
                    {
                        yield return Char;
                    }
                    yield break;
                }

                foreach (var Char in Lines[0])
                {
                    yield return Char;
                }

                var NewLine = Environment.NewLine;

                for (var i = 1; i < Lines.Count; i++)
                {
                    foreach (var Char in NewLine)
                    {
                        yield return Char;
                    }
                    foreach (var Char in Lines[i])
                    {
                        yield return Char;
                    }
                }
            }
            
            
            public int Skip(int Start, Predicate<char> Condition)
            {
                ArgumentNullException.ThrowIfNull(String);

                var Index = Start;
                while (Index < String.Length && Condition(String[Index]))
                {
                    Index++;
                }
                return Index;
            }

            public int Skip(int Start, params IEnumerable<char> SkipChars)
            {
                ArgumentNullException.ThrowIfNull(String);

                var Chars = SkipChars.ToHashSet();
                var Index = Start;

                while (Index < String.Length && Chars.Contains(String[Index]))
                {
                    Index++;
                }

                return Index;
            }
        }
    }
}