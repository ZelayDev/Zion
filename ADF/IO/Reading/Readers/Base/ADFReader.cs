namespace Zion.ADF
{
    public sealed class ADFReader : BaseADFReader
    {
        #region Data
        private readonly Stream BaseStream;
        #endregion

        #region Constructors
        public ADFReader(Stream Stream, ADFReadingOptions? Options = null)
            : base(new ADFReadingContext(Options))
        {
            if (!Stream.NotNull().CanRead)
            {
                throw new InvalidOperationException("Stream can not read");
            }

            BaseStream = Stream;
        }
        #endregion
    }
}