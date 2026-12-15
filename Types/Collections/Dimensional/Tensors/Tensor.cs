using System.Collections;
using Zion.Geometry;
using Zion.Serialization;

namespace Zion
{
    public class Tensor<T> : IBinarySerializable<Tensor<T>, T>, IEnumerable<T>
    {
        #region Data
        private readonly T[,,]      Data;
        public readonly  Vector3Int Size;
        #endregion

        #region Properties
        public int Width  => Size.X;
        public int Height => Size.Y;
        public int Depth  => Size.Z;
        #endregion

        #region Constructors
        public Tensor(int Width, int Height, int Depth)
        {
            Data = new T[Width, Height, Depth];
            Size = new Vector3Int(Width, Height, Depth);
        }

        public Tensor(Vector3Int Size)
        {
            Data      = new T[Size.X, Size.Y, Size.Z];
            this.Size = Size;
        }
        #endregion

        #region Indexers
        public virtual T this[in int X, in int Y, in int Z]
        {
            get => Data[X, Y, Z];
            set => Data[X, Y, Z] = value;
        }

        public virtual T this[in Vector3Int Position]
        {
            get => this[Position.X, Position.Y, Position.Z];
            set => this[Position.X, Position.Y, Position.Z] = value;
        }
        #endregion

        #region PublicMethods
        public bool IsInside(in Vector3Int Position)
        {
            return Vector3Int.IsPositive(Position) && Position < Size;
        }

        public bool IsInside(in int X, in int Y, in int Z)
        {
            return int.IsPositive(X) && int.IsPositive(Y) && int.IsPositive(Z)
                && X < Size.X && Y < Size.Y && Z < Size.Z;
        }


        public bool IsEdge(in Vector3Int Position)
        {
            return IsEdge(Position.X, Position.Y, Position.Z);
        }

        public bool IsEdge(in int X, in int Y, in int Z)
        {
            return X == 0 || Y == 0 || Z == 0
                || X == Size.X - 1 || Y == Size.Y - 1 || Z == Size.Z - 1;
        }


        public Tensor<T> Clone()
        {
            var Result = new Tensor<T>(Size);

            for (var x = 0; x < Size.X; x++)
            {
                for (var y = 0; y < Size.Y; y++)
                {
                    for (var z = 0; z < Size.Z; z++)
                    {
                        Result[x, y, z] = this[x, y, z];
                    }
                }
            }

            return Result;
        }

        public Tensor<T> GetSubMatrix(Vector3Int Start, Vector3Int End)
        {
            if (!IsInside(Start))
            {
                throw new ArgumentOutOfRangeException($"Start(={Start}) is not inside of matrix(size={Size})");
            }
            if (!IsInside(End))
            {
                throw new ArgumentOutOfRangeException($"End(={End}) is not inside of matrix(size={Size})");
            }
            if (Start == Vector3Int.Zero && End == Size)
            {
                return Clone();
            }

            var MatrixSize = End - Start;
            var Result     = new Tensor<T>(MatrixSize);

            for (var x = 0; x < MatrixSize.X; x++)
            {
                for (var y = 0; y < MatrixSize.Y; y++)
                {
                    for (var z = 0; z < MatrixSize.Z; z++)
                    {
                        Result[x, y, z] = this[Start.X + x, Start.Y + y, Start.Z + z];
                    }
                }
            }

            return Result;
        }

        public Tensor<T> Resize(Vector3Int NewSize)
        {
            var Result = new Tensor<T>(NewSize);

            var MinX = Math.Min(Width, NewSize.X);
            var MinY = Math.Min(Height, NewSize.Y);
            var MinZ = Math.Min(Depth, NewSize.Z);
            
            for (int x = 0; x < MinX; x++)
            {
                for (int y = 0; y < MinY; y++)
                {
                    for (int z = 0; z < MinZ; z++)
                    {
                        Result[x, y, z] = this[x, y, z];
                    }
                }
            }

            return Result;
        }


        public void Fill(T Value)
        {
            var Size = this.Size;
            for (var x = 0; x < Size.X; x++)
            {
                for (var y = 0; y < Size.Y; y++)
                {
                    for (var z = 0; z < Size.Z; z++)
                    {
                        Data[x, y, z] = Value;
                    }
                }
            }
        }

        public void Fill(Func<T> Value)
        {
            var Size = this.Size;
            for (var x = 0; x < Size.X; x++)
            {
                for (var y = 0; y < Size.Y; y++)
                {
                    for (var z = 0; z < Size.Z; z++)
                    {
                        Data[x, y, z] = Value();
                    }
                }
            }
        }

        public void Fill(Func<int, int, int, T> Function)
        {
            var Size = this.Size;
            for (var x = 0; x < Size.X; x++)
            {
                for (var y = 0; y < Size.Y; y++)
                {
                    for (var z = 0; z < Size.Z; z++)
                    {
                        Data[x, y, z] = Function(x, y, z);
                    }
                }
            }
        }

        public void Fill(Func<T, T> Function)
        {
            var Size = this.Size;
            for (var x = 0; x < Size.X; x++)
            {
                for (var y = 0; y < Size.Y; y++)
                {
                    for (var z = 0; z < Size.Z; z++)
                    {
                        Data[x, y, z] = Function(Data[x, y, z]);
                    }
                }
            }
        }


        public void ForEach(Action<T> Action)
        {
            foreach (var Item in this)
            {
                Action(Item);
            }
        }


        public Tensor<I> Convert<I>(Converter<T, I> Converter)
        {
            var Size   = this.Size;
            var Result = new Tensor<I>(Size);

            for (var x = 0; x < Size.X; x++)
            {
                for (var y = 0; y < Size.Y; y++)
                {
                    for (var z = 0; z < Size.Z; z++)
                    {
                        Result[x, y, z] = Converter(Data[x, y, z]);
                    }
                }
            }

            return Result;
        }
        #endregion

        #region IBinarySerializable
        public void Write(BinaryWriter Writer, Action<T> Write)
        {
            Writer.Write(Size);
            foreach (var Item in this)
            {
                Write(Item);
            }
        }

        public static Tensor<T> Read(BinaryReader Reader, Func<T> Read)
        {
            var Result = new Tensor<T>(Reader.Read<Vector3Int>());

            Result.Fill(Read);

            return Result;
        }
        #endregion

        #region IEnumerable
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public IEnumerator<T> GetEnumerator()
        {
            var Size = this.Size;

            for (var x = 0; x < Size.X; x++)
            {
                for (var y = 0; y < Size.Y; y++)
                {
                    for (var z = 0; z < Size.Z; z++)
                    {
                        yield return Data[x, y, z];
                    }
                }
            }
        }
        #endregion
    }
}