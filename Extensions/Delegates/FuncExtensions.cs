namespace Zion
{
    public static class FuncExtensions
    {
        public static bool Try<T>(this Func<T> Function, out T Result)
        {
            try
            {
                Result = Function();
                return true;
            }
            catch
            {
                Result = default!;
                return false;
            }
        }

        public static bool Try<TIn, TOut>(this Func<TIn, TOut> Function, TIn In, out TOut Result)
        {
            try
            {
                Result = Function(In);
                return true;
            }
            catch
            {
                Result = default!;
                return false;
            }
        }


        public static Func<bool> Not(this Func<bool> Function)
        {
            return () => !Function();
        }

        public static Func<T1, bool> Not<T1>(this Func<T1, bool> Function)
        {
            return Item => !Function(Item);
        }

        public static Func<T1, T2, bool> Not<T1, T2>(this Func<T1, T2, bool> Function)
        {
            return (Item1, Item2) => !Function(Item1, Item2);
        }

        public static Func<T1, T2, T3, bool> Not<T1, T2, T3>(this Func<T1, T2, T3, bool> Function)
        {
            return (Item1, Item2, Item3) => !Function(Item1, Item2, Item3);
        }

        public static Func<T1, T2, T3, T4, bool> Not<T1, T2, T3, T4>(this Func<T1, T2, T3, T4, bool> Function)
        {
            return (Item1, Item2, Item3, Item4) => !Function(Item1, Item2, Item3, Item4);
        }

        public static Func<T1, T2, T3, T4, T5, bool> Not<T1, T2, T3, T4, T5>(this Func<T1, T2, T3, T4, T5, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5) => !Function(Item1, Item2, Item3, Item4, Item5);
        }

        public static Func<T1, T2, T3, T4, T5, T6, bool> Not<T1, T2, T3, T4, T5, T6>(this Func<T1, T2, T3, T4, T5, T6, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6) => !Function(Item1, Item2, Item3, Item4, Item5, Item6);
        }

        public static Func<T1, T2, T3, T4, T5, T6, T7, bool> Not<T1, T2, T3, T4, T5, T6, T7>(this Func<T1, T2, T3, T4, T5, T6, T7, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6, Item7) => !Function(Item1, Item2, Item3, Item4, Item5, Item6, Item7);
        }

        public static Func<T1, T2, T3, T4, T5, T6, T7, T8, bool> Not<T1, T2, T3, T4, T5, T6, T7, T8>(this Func<T1, T2, T3, T4, T5, T6, T7, T8, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8) => !Function(Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8);
        }

        public static Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, bool> Not<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9) => !Function(Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9);
        }

        public static Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, bool> Not<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9, Item10) => !Function(Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9, Item10);
        }

        public static Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, bool> Not<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9, Item10, Item11) =>
                !Function(Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9, Item10, Item11);
        }

        public static Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, bool> Not<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9, Item10, Item11, Item12) => !Function(Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9,
                Item10, Item11, Item12);
        }

        public static Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, bool> Not<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>( this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9, Item10, Item11, Item12, Item13) => !Function(Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8,
                Item9, Item10, Item11, Item12, Item13);
        }

        public static Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, bool> Not<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>( this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9, Item10, Item11, Item12, Item13, Item14) => !Function(Item1, Item2, Item3, Item4, Item5, Item6,
                Item7, Item8, Item9, Item10, Item11, Item12, Item13, Item14);
        }

        public static Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, bool> Not<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>( this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9, Item10, Item11, Item12, Item13, Item14, Item15) => !Function(Item1, Item2, Item3, Item4, Item5,
                Item6, Item7, Item8, Item9, Item10, Item11, Item12, Item13, Item14, Item15);
        }

        public static Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, bool> Not<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>( this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, bool> Function)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6, Item7, Item8, Item9, Item10, Item11, Item12, Item13, Item14, Item15, Item16) => !Function(Item1, Item2, Item3, Item4,
                Item5, Item6, Item7, Item8, Item9, Item10, Item11, Item12, Item13, Item14, Item15, Item16);
        }
    }
}