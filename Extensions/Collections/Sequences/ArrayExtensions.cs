using JetBrains.Annotations;

namespace Zion
{
    public static class ArrayExtensions
    {
        extension<T>(T[] Value)
        {
            public T[] Add(T Item)
            {
                var Result = new T[Value.Length + 1];
                Array.Copy(Value, 0, Result, 0, Value.Length);
                Result[Value.Length] = Item;

                return Result;
            }

            public T[] Insert(int Index, T Item)
            {
                ArgumentOutOfRangeException.ThrowIfBeyond(Index, Value.Length);

                var Result = new T[Value.Length + 1];
                Result[Index] = Item;

                Array.Copy(Value, 0, Result, 0, Index);
                Array.Copy(Value, Index, Result, Index + 1, Value.Length - Index);

                return Result;
            }

            public T[] RemoveAt(int Index)
            {
                ArgumentNullException.ThrowIfNull(Value);
                ArgumentOutOfRangeException.ThrowIfWithout(Index, Value);

                var Result = new T[Value.Length - 1];

                Array.Copy(Value, 0, Result, 0, Index);
                Array.Copy(Value, Index + 1, Result, Index, Value.Length - Index - 1);

                return Result;
            }

            public T[] Copy()
            {
                return Value.AsSpan().ToArray();
            }
            
            
            [MustDisposeResource]
            public IEnumerator<T> Enumerate()
            {
                return ((IEnumerable<T>)Value).GetEnumerator();
            }
        }

        extension(Array Value)
        {
            public static T[] Concat<T>(params T[][] Arrays)
            {
                if (Arrays.Length == 0)
                {
                    return [];
                }

                var TotalLength = 0;
                foreach (var Array in Arrays)
                {
                    TotalLength += Array.NotNull().Length;
                }

                var Result = new T[TotalLength];
                var Offset = 0;

                foreach (var Array in Arrays)
                {
                    System.Array.Copy(Array, 0, Result, Offset, Array.Length);
                    Offset += Array.Length;
                }

                return Result;
            }
            
            public static T[] FromCollection<T>(ICollection<T> Collection)
            {
                ArgumentNullException.ThrowIfNull(Collection);

                var Result = new T[Collection.Count];
                Collection.CopyTo(Result, 0);
                return Result;
            }
            
            public TOut[] ConvertAll<TIn, TOut>(ICollection<TIn> Source, SafeConverter<TIn, TOut> Converter)
            {
                ArgumentNullException.ThrowIfNull(Source);
                ArgumentNullException.ThrowIfNull(Converter);

                var Count     = Source.Count;
                var Converted = 0;

                var Result = new TOut[Count];

                foreach (var Item in Source)
                {
                    if (Converter(Item, out var ConvertedItem))
                    {
                        Result[Converted++] = ConvertedItem;
                    }
                }

                return Converted == Count ? Result : Result[..Converted];
            }
        }
    }
}