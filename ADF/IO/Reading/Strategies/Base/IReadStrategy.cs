namespace Zion.ADF
{
    internal interface IReadStrategy { }

    internal interface IReadStrategy<out T> : IReadStrategy
    {
        //TODO
        public void Read(ADFWritingContext Context, StreamGroup Target)
        {
            
        }

        //public T ReadData(ADFWritingContext Context, StreamGroup Target);
    }
}