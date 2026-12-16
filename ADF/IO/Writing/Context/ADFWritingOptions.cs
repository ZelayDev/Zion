namespace Zion
{
    public sealed class ADFWritingOptions
    {
        public static readonly ADFWritingOptions Default = new();

        public int  MinPageSize   { get; init; } = 2 * 1024;
        public bool Compression   { get; init; } = false;
        public bool CanWriteNull  { get; init; } = true;
    }
}