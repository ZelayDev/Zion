using System.Collections;
using System.Diagnostics;
using System.Reflection;

namespace Zion.Diagnostics
{
    public static class Trace
    {
        private const string AssemblyTag = "DEBUG";

        private static string? LastMethodName;
        private static int     LastDepth = -1;

        private static readonly Dictionary<Type, string> TypeAliases = new()
        {
            { typeof(bool), "bool" },
            { typeof(byte), "byte" },
            { typeof(sbyte), "sbyte" },
            { typeof(short), "short" },
            { typeof(int), "int" },
            { typeof(long), "long" },
            { typeof(ushort), "ushort" },
            { typeof(uint), "uint" },
            { typeof(ulong), "ulong" },
            { typeof(char), "char" },
            { typeof(float), "float" },
            { typeof(double), "double" },
            { typeof(decimal), "decimal" },
            { typeof(string), "string" }
        };


        public static Action<string>? Output = static Text => Debug.WriteLine(Text);
        

        [Conditional(AssemblyTag)]
        public static void Enter(params object?[] Arguments)
        {
            LastMethodName = null!;
            LastDepth      = -1;

            var Frames = GetRelevantFrames();
            if (Frames.Length == 0)
            {
                return;
            }

            var MethodName    = GetMethodName(Frames[0]);
            var ArgumentsPart = Arguments.Length == 0 ? "" : FormatArguments(Arguments);

            WriteLine($"{MethodName}({ArgumentsPart})");

            LastMethodName = MethodName;
            LastDepth      = 0;
        }

        [Conditional(AssemblyTag)]
        public static void Point(params object?[] Arguments)
        {
            var Frames = GetRelevantFrames();
            if (Frames.Length == 0)
            {
                return;
            }

            var MethodName = GetMethodName(Frames[0]);
            var Depth      = Frames.Length - 1;

            if (MethodName == LastMethodName && Depth == LastDepth)
            {
                return;
            }

            WriteSkippedFrames(Frames);

            WriteLine($"{GetPrefix(Depth)}{MethodName}({FormatArguments(Arguments)})");
            LastMethodName = MethodName;
            LastDepth      = Depth;
        }

        [Conditional(AssemblyTag)]
        public static void Write(object Message)
        {
            var Frames = GetRelevantFrames();
            if (Frames.Length == 0)
            {
                return;
            }

            var MethodName = GetMethodName(Frames[0]);
            var Depth      = Frames.Length - 1;

            if (MethodName != LastMethodName || Depth != LastDepth)
            {
                WriteSkippedFrames(Frames);

                var UnknownArguments = FormatUnknownArguments(Frames[0].GetMethod()!);
                WriteLine($"{GetPrefix(Depth)}{MethodName}({UnknownArguments})");
                LastMethodName = MethodName;
                LastDepth      = Depth;
            }

            var MessagePrefix = Depth == 0 ? "> " : GetPrefix(Depth - 1) + "> ";
            WriteLine($"{MessagePrefix}{Message}");
        }


        private static string GetPrefix(int Depth)
        {
            return string.Concat(Enumerable.Repeat("│ ", Depth));
        }

        private static string GetMethodName(StackFrame Frame)
        {
            var Method = Frame.GetMethod();

            if (Method is null)
            {
                return "Unknown";
            }

            return $"{GetTypeName(Method.DeclaringType)}.{Method.Name}";
        }

        private static string GetTypeName(Type? Type)
        {
            return Type is null ? "Unknown" : TypeAliases.GetValueOrDefault(Type, Type.Name);
        }


        private static string FormatArguments(object?[] Arguments)
        {
            return string.Join(", ", Arguments.Select(static X => FormatObject(X)));
        }

        private static string FormatObject(object? Value)
        {
            if (Value is null)
            {
                return "null";
            }

            var TypeName = GetTypeName(Value.GetType());
            var Text     = Value.ToString() ?? "";

            if (Value is string)
            {
                Text = "\"" + Text + "\"";
            }
            else if (Value is char)
            {
                Text = "'" + Text + "'";
            }
            else if (Value is IEnumerable Enumerable)
            {
                Text = $"[{String.Join(", ", Enumerable)}]";
            }

            return $"{TypeName}: {Text}";
        }

        private static string FormatUnknownArguments(MethodBase Method)
        {
            var Parameters = Method.GetParameters();
            if (Parameters.Length == 0)
            {
                return "";
            }

            var Parts = new List<string>();
            foreach (var Parameter in Parameters)
            {
                var TypeName = GetTypeName(Parameter.ParameterType);
                Parts.Add($"{TypeName}: _");
            }

            return string.Join(", ", Parts);
        }


        private static void WriteSkippedFrames(StackFrame[] Frames)
        {
            if (LastMethodName is null)
            {
                return;
            }

            var LastIndex = -1;
            for (var i = 1; i < Frames.Length; i++)
            {
                if (GetMethodName(Frames[i]) == LastMethodName)
                {
                    LastIndex = i;
                    break;
                }
            }

            if (LastIndex < 0)
            {
                return;
            }

            for (var i = LastIndex - 1; i >= 1; i--)
            {
                var SkippedMethod = Frames[i].GetMethod()!;
                var SkippedName   = GetMethodName(Frames[i]);
                var SkippedDepth  = Frames.Length - 1 - i;
                var SkippedArgs   = FormatUnknownArguments(SkippedMethod);

                WriteLine($"{GetPrefix(SkippedDepth)}{SkippedName}({SkippedArgs})");
            }
        }

        private static void WriteLine(string Text)
        {
            Output?.Invoke(Text);
        }


        private static StackFrame[] GetRelevantFrames()
        {
            var Trace     = new StackTrace(true);
            var AllFrames = Trace.GetFrames();
            var Result    = new List<StackFrame>();

            foreach (var Frame in AllFrames)
            {
                var Method = Frame.GetMethod();

                if (Method is null || Method.DeclaringType == typeof(Debug))
                {
                    continue;
                }

                Result.Add(Frame);
            }

            return Result.ToArray();
        }
    }
}