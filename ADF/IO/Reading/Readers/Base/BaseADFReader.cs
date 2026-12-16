namespace Zion.ADF
{
    public abstract partial class BaseADFReader : IDisposable
    {
        #region Data
        private protected readonly ADFReadingContext Context;
        private protected readonly ArenaStream       Data;
        #endregion

        #region Properties
        public bool IsDisposed { get; private set; }
        #endregion

        #region Constructors
        internal BaseADFReader(ADFReadingContext Context)
        {
            this.Context = Context;
        }
        #endregion

        #region AbstractMethods
        protected virtual void OnDisposed() { }
        #endregion

        #region PublicMethods
        
        #endregion

        #region ProtectedMethods
        
        #endregion

        #region Reading
        public T Read<T>(string Name)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region IDisposable
        public void Dispose()
        {
            if (!IsDisposed)
            {
                IsDisposed = true;
                OnDisposed();
            }
        }
        #endregion

        #region PrivateMethods
        
        #endregion
    }
}