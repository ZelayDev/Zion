namespace Zion.ADF
{
    public sealed class EnumReadStrategy<T>// : IReadStrategy<T>
    {
        public EnumReadStrategy()
        {
            if (!typeof(T).IsEnum)
            {
                throw new InvalidCastException($"{typeof(T)} is not Enum");
            }
        }
    }
}