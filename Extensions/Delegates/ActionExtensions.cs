namespace Zion
{
    public static class ActionExtensions
    {
        public static AsyncAction ToAsync(Action Action)
        {
            return () => Task.Run(Action);
        }

        public static AsyncAction<T> ToAsync<T>(this Action<T> Action)
        {
            return Item => Task.Run(() => Action(Item));
        }

        public static AsyncAction<T1, T2> ToAsync<T1, T2>(this Action<T1, T2> Action)
        {
            return (Item1, Item2) => Task.Run(() => Action(Item1, Item2));
        }

        public static AsyncAction<T1, T2, T3> ToAsync<T1, T2, T3>(this Action<T1, T2, T3> Action)
        {
            return (Item1, Item2, Item3) => Task.Run(() => Action(Item1, Item2, Item3));
        }

        public static AsyncAction<T1, T2, T3, T4> ToAsync<T1, T2, T3, T4>(this Action<T1, T2, T3, T4> Action)
        {
            return (Item1, Item2, Item3, Item4) => Task.Run(() => Action(Item1, Item2, Item3, Item4));
        }

        public static AsyncAction<T1, T2, T3, T4, T5> ToAsync<T1, T2, T3, T4, T5>(this Action<T1, T2, T3, T4, T5> Action)
        {
            return (Item1, Item2, Item3, Item4, Item5) => Task.Run(() => Action(Item1, Item2, Item3, Item4, Item5));
        }

        public static AsyncAction<T1, T2, T3, T4, T5, T6> ToAsync<T1, T2, T3, T4, T5, T6>(this Action<T1, T2, T3, T4, T5, T6> Action)
        {
            return (Item1, Item2, Item3, Item4, Item5, Item6) => Task.Run(() => Action(Item1, Item2, Item3, Item4, Item5, Item6));
        }
    }
}