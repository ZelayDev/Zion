namespace Zion.ADF
{
    internal readonly record struct ReadEntry(uint FormatId, IReadStrategy Strategy);

    internal readonly record struct ReadEntry<T>(uint FormatId, IReadStrategy<T> Strategy)
    {
        public static implicit operator ReadEntry<T>(ReadEntry Entry)
        {
            return new(Entry.FormatId, (IReadStrategy<T>)Entry.Strategy);
        }

        public static implicit operator ReadEntry(ReadEntry<T> Entry)
        {
            return new(Entry.FormatId, Entry.Strategy);
        }
    }
}