using System.Runtime.InteropServices;

namespace Zion
{
    public static class ListExtensions
    {
        extension<T>(IList<T> List)
        {
            public T[] ToReversedArray()
            {
                ArgumentNullException.ThrowIfNull(List);

                var Result = new T[List.Count];

                var Start = 0;
                var End   = List.Count - 1;

                while (End >= 0)
                {
                    Result[Start++] = List[End--];
                }
                return Result;
            }


            public int LastIndexOf(Func<T, bool> Condition)
            {
                ArgumentNullException.ThrowIfNull(List);
                ArgumentNullException.ThrowIfNull(Condition);

                for (var i = List.Count - 1; i >= 0; i--)
                {
                    if (Condition(List[i]))
                    {
                        return i;
                    }
                }

                return -1;
            }

            public int IndexOf(Func<T, bool> Condition)
            {
                ArgumentNullException.ThrowIfNull(List);
                ArgumentNullException.ThrowIfNull(Condition);

                for (var i = 0; i < List.Count; i++)
                {
                    if (Condition(List[i]))
                    {
                        return i;
                    }
                }

                return -1;
            }


            public List<T> ToList()
            {
                ArgumentNullException.ThrowIfNull(List);
                var Result = new List<T>(List.Count);
                foreach (var Item in List)
                {
                    Result.Add(Item);
                }
                return Result;
            }


            public IEnumerable<T> Bounce()
            {
                ArgumentNullException.ThrowIfNull(List);

                if (List.Count == 0)
                {
                    yield break;
                }

                var End = List.Count - 1;

                for (var i = 0; i < End; i++)
                {
                    yield return List[i];
                }
                for (var j = End; j >= 0; j--)
                {
                    yield return List[j];
                }
            }

            public IEnumerable<T> Range(int Start)
            {
                ArgumentOutOfRangeException.ThrowIfNegative(Start);

                var Count = List.Count;

                for (var i = Start; i < Count; i++)
                {
                    yield return List[i];
                }
            }


            public TOut[] ConvertToArray<TOut>(Func<T, TOut> Converter)
            {
                var Result = new TOut[List.Count];
                var Index = 0;
                
                foreach (var Item in List)
                {
                    Result[Index++] = Converter(Item);
                }

                return Result;
            }

            public List<TOut> ConvertAll<TOut>(Func<T, TOut> Converter)
            {
                var Count = List.Count;

                var Result = new List<TOut>(Count);
                CollectionsMarshal.SetCount(Result, Count);

                var Span  = CollectionsMarshal.AsSpan(Result);
                var Index = 0;

                foreach (var Item in List)
                {
                    Span[Index++] = Converter(Item);
                }

                return Result;
            }
        }

        extension<T>(List<T> List)
        {
            public void RemoveAt(params int[] Indexes)
            {
                if (Indexes.Length == 0 || List.Count == 0)
                {
                    return;
                }

                Array.Sort(Indexes);

                var UniqueCount = 1;
                for (var i = 1; i < Indexes.Length; i++)
                {
                    if (Indexes[i] != Indexes[UniqueCount - 1])
                    {
                        Indexes[UniqueCount++] = Indexes[i];
                    }
                }

                if (Indexes[0] < 0 || Indexes[^1] >= List.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(Indexes), "One or more indexes are out of range");
                }

                var WritePosition = 0;
                var ReadPosition  = 0;
                var DeletedIndex  = 0;

                while (ReadPosition < List.Count && DeletedIndex < Indexes.Length)
                {
                    if (ReadPosition == Indexes[DeletedIndex])
                    {
                        ReadPosition++;
                        DeletedIndex++;
                    }
                    else
                    {
                        if (WritePosition != ReadPosition)
                        {
                            List[WritePosition] = List[ReadPosition];
                        }
                        WritePosition++;
                        ReadPosition++;
                    }
                }

                while (ReadPosition < List.Count)
                {
                    List[WritePosition++] = List[ReadPosition++];
                }

                List.RemoveRange(WritePosition, List.Count - WritePosition);
            }

            public TOut[] ConvertToArray<TOut>(Func<T, TOut> Converter)
            {
                var Result = new TOut[List.Count];
                for (var i = 0; i < List.Count; i++)
                {
                    Result[i] = Converter(List[i]);
                }
                return Result;
            }
        }
    }
}