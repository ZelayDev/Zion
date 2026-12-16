using System.Numerics;
using Zion.Geometry;
using Vector2 = Zion.Geometry.Vector2;

namespace Zion.ADF
{
    internal sealed class PrimitivesReadStrategy
        : IReadStrategy<bool>,
          IReadStrategy<byte>,
          IReadStrategy<sbyte>,
          IReadStrategy<short>,
          IReadStrategy<int>,
          IReadStrategy<long>,
          IReadStrategy<ushort>,
          IReadStrategy<uint>,
          IReadStrategy<ulong>,
          IReadStrategy<char>,
          IReadStrategy<float>,
          IReadStrategy<double>,
          IReadStrategy<decimal>,
          IReadStrategy<string>,
          IReadStrategy<Half>,
          IReadStrategy<Index>,
          IReadStrategy<Range>,
          IReadStrategy<BigInteger>,
          IReadStrategy<RGBColor>,
          IReadStrategy<RGBAColor>,
          IReadStrategy<Vector2Int>,
          IReadStrategy<Vector3Int>,
          IReadStrategy<Vector2>,
          IReadStrategy<Geometry.Vector3>
    {
        public static readonly PrimitivesReadStrategy Instance = new();
    }
}