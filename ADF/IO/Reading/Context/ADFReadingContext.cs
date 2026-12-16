namespace Zion.ADF
{
    internal sealed class ADFReadingContext
    {
        public readonly ADFReadingOptions Options;
        
        public ADFReadingContext(ADFReadingOptions? ReadingOptions)
        {
            Options = ReadingOptions ?? ADFReadingOptions.Default;
        }
    }
}