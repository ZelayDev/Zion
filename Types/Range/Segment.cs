using System.Collections;
using System.Runtime.InteropServices;
using Zion.Serialization;

namespace Zion
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly record struct Segment(int Start, int Length) : IBinarySerializable<Segment>
    {
        public static readonly Segment            Empty            = new(0, 0);
        public static readonly IComparer<Segment> ByLengthComparer = new ByLengthSegmentComparer();
        public static readonly IComparer<Segment> ByStartComparer  = new ByStartSegmentComparer();
        public static readonly IComparer<Segment> ByEndComparer    = new ByEndSegmentComparer();

        public readonly int Start;
        public readonly int Length;

        public int End => Start + Length;


        public override string ToString()
        {
            return $"[{Start}..{Length})";
        }


        public bool IsWithin(ICollection Collection)
        {
            return End < Collection.NotNull().Count;
        }

        public bool IsWithout(ICollection Collection)
        {
            return End >= Collection.NotNull().Count;
        }


        public void ThrowIfWithout(ICollection Collection)
        {
            if (IsWithout(Collection))
            {
                throw new IndexOutOfRangeException("Range out of Collection range");
            }
        }


        public void Write(BinaryWriter Writer)
        {
            Writer.Write(Start);
            Writer.Write(Length);
        }

        public static Segment Read(BinaryReader Reader)
        {
            return new Segment
            (
                Reader.ReadInt32(),
                Reader.ReadInt32()
            );
        }


        private sealed class ByLengthSegmentComparer : IComparer<Segment>
        {
            public int Compare(Segment A, Segment B)
            {
                return A.Length.CompareTo(B.Length);
            }
        }

        private sealed class ByStartSegmentComparer : IComparer<Segment>
        {
            public int Compare(Segment A, Segment B)
            {
                return A.Start.CompareTo(B.Start);
            }
        }

        private sealed class ByEndSegmentComparer : IComparer<Segment>
        {
            public int Compare(Segment A, Segment B)
            {
                return A.End.CompareTo(B.End);
            }
        }
    }
}