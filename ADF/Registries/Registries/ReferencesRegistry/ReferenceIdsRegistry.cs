namespace Zion.ADF
{
    internal sealed class ReferenceIdsRegistry : IWritableRegistry
    {
        private static readonly Reference Null = new(0, new DataDefinition(ADFPrimitives.Object, 0u, -1u));

        private readonly Dictionary<object, Reference> References; //Optimize: Заменить на слабую ссылку
        private readonly List<Reference>               NewItems;

        private uint LastId = 1;

        public bool IsChanged => NewItems.Count > 0;


        public ReferenceIdsRegistry()
        {
            References = new Dictionary<object, Reference>(ReferenceEqualityComparer.Instance);
            NewItems = new List<Reference>();
        }


        public void Write(ADFObjectWriter Writer)
        {
            Writer.Write("Items", NewItems);
            NewItems.Clear();
        }


        public void Add(object Value, DataDefinition Definition)
        {
            var Reference = new Reference(LastId, Definition);

            References.Add(Value, Reference);
            NewItems.Add(Reference);
            LastId++;
        }

        public bool TryGetReference(object? Value, out uint ReferenceId)
        {
            if (Value is null)
            {
                ReferenceId = Null.Id;
                return true;
            }
            if (References.TryGetValue(Value, out var Reference))
            {
                ReferenceId = Reference.Id;
                return true;
            }

            ReferenceId = 0u;
            return false;
        }
    }
}