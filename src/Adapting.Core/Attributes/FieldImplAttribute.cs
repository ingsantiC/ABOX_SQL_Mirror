namespace Adapting.Core.Attributes
{
    using System;
    using System.ComponentModel.Composition;
    using Common.Interfaces;
    using Metadata;

    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class FieldImplAttribute : ExportAttribute, IFieldImplMetadata
    {
        public FieldImplAttribute(string fieldType) : base(typeof(Field))
        {
            this.FieldType = fieldType;
        }

        public string FieldType { get; private set; }

        public string Description { get; set; }

        public bool Searchable { get; set; }
    }
}
