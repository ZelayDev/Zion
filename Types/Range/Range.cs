namespace Zion
{
    public readonly record struct Range<T>(T Start, T End) : IRange<T> where T : IComparable<T>
    {
        public override string ToString()
        {
            return $"[{Start}..{End})";
        }
        
        
        public bool IsInside(T Value)
        {
            return Value.CompareTo(Start) >= 0 && Value.CompareTo(End) < 0;
        }

        public bool IsInside<R>(R Range) where R : IRange<T>
        {
            return IsInside(Range.Start) && Range.End.CompareTo(End) <= 0;
        }

        public bool Overlap<R>(R Range) where R : IRange<T>
        {
            return Range.End.CompareTo(Start) > 0 && Range.Start.CompareTo(End) < 0;
        }
    }
}