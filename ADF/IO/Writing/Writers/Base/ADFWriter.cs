using Zion.Diagnostics;

namespace Zion.ADF
{
    public sealed class ADFWriter : BaseADFWriter
    {
        #region Data
        private readonly Stream BaseStream;

        private int LastPosition;
        #endregion

        #region Constructors
        public ADFWriter(Stream Stream, ADFWritingOptions? Options = null)
            : base(new ADFWritingContext(Options))
        {
            Trace.Enter(Stream.GetType(), Options);

            if (!Stream.NotNull().CanWrite)
            {
                throw new InvalidOperationException("Stream can not write");
            }

            BaseStream = Stream;
        }
        #endregion

        #region PublicMethods
        public void Flush()
        {
            Trace.Point();

            var Group = new StreamGroup(Context.Arena.GetStream(0));

            TryWriteHeader();
            WritePage(Group);

            BaseStream.WriteByte(1);
            BaseStream.WriteChecksums(Group);
            BaseStream.Write(Group);
        }
        #endregion

        #region OverrideMethods
        protected override StreamGroup GetWriteTarget(string Name, in uint NameId, in uint FormatId)
        {
            Trace.Point();

            return DataRegistry.Contains(NameId)
                ? throw new ADFRepeatedNameException(Name)
                : base.GetWriteTarget(Name, in NameId, in FormatId);
        }

        protected override void OnWritten(string Name, in uint NameId, in uint FormatId)
        {
            Trace.Point();

            var Definition = new DataDefinition
            (
                FormatId,
                Context.CurrentPage,
                LastPosition
            );

            LastPosition = CurrentPosition;
            DataRegistry.Add(Name, NameId, Definition);

            if (TotalLength >= Options.MinPageSize)
            {
                Flush();
            }
        }

        protected override void OnDisposed()
        {
            Trace.Point();

            Flush();
            BaseStream.WriteByte(0);
            BaseStream.Dispose();
        }
        #endregion

        #region PrivateMethods
        private void TryWriteHeader()
        {
            Trace.Point();

            if (Context.CurrentPage == 0)
            {
                return;
            }

            var Stream = Context.Arena.GetStream(32);
            var Header = new ADFHeader
            {
                Version     = ADFHeader.LatestVersion,
                Compression = Options.Compression
            };

            Header.Write(Stream);
            Stream.Write(CRC32Sums.Calculate(Stream));

            Stream.CopyTo(BaseStream);
        }

        private void WritePage(StreamGroup MainGroup)
        {
            Trace.Point();

            WriteRegistries(MainGroup);
            
            var Conclusion = Context.Arena.GetStream(10);
            Conclusion.Write((ushort)0);
            Conclusion.Write(TotalLength);

            MainGroup.Add(Conclusion);
            MainGroup.Add(Data);

            Context.NextPage();
        }

        private void WriteRegistries(StreamGroup MainGroup)
        {
            Trace.Point();

            var Context = this.Context;

            foreach (var Info in Registries)
            {
                var Registry = Info.Registry;

                if (Registry.IsChanged)
                {
                    var Entry = WriteStrategies.GetEntry<IWritableRegistry>(Context, Registry.GetType());
                    var Group = new StreamGroup(Context.Arena);

                    Group.BaseStream.Write(Info.Id);
                    Entry.Strategy.Write(Context, Group, Registry);

                    MainGroup.Add(Group);
                }
            }
        }
        #endregion
    }
}