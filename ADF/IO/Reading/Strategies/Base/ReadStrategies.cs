namespace Zion.ADF
{
    internal sealed class ReadStrategies
    {
        #region Data
        private readonly Dictionary<Type, ReadEntry> Strategies;
        #endregion

        #region Constructors
        public ReadStrategies()
        {
            Strategies = new(256);
            ADFPrimitives.AddTo(Strategies);
        }
        #endregion

        #region PublicMethods
        public ReadEntry<T> GetEntry<T>(ADFReadingContext Context, Type Type)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}