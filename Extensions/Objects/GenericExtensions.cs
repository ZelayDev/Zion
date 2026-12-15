using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Zion
{
    public static class GenericExtensions
    {
        extension<T>(T Value)
        {
            [return: NotNull]
            public T NotNull([CallerArgumentExpression(nameof(Value))] string? ParameterName = null)
            {
                ArgumentNullException.ThrowIfNull(Value, ParameterName);
                return Value;
            }

            public T Out(out T Out)
            {
                Out = Value;
                return Value;
            }
        }

        public static bool IsBetween<T>(this T Value, T Min, T Max) where T : IComparable<T>
        {
            return Value.CompareTo(Min) >= 0 && Value.CompareTo(Max) <= 0;
        }

        public static bool IsInRange<T>(this T Value, T Min, T Max) where T : IComparable<T>
        {
            return Value.CompareTo(Min) >= 0 && Value.CompareTo(Max) < 0;
        }
    }
}