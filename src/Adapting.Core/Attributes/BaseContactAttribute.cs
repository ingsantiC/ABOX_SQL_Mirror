using Adapting.Core.Membership;

namespace Adapting.Core.Attributes
{
    using System;
    using System.ComponentModel.Composition;
    using Common.Interfaces;

    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class BaseContactImplAttribute : ExportAttribute, IBaseContactMetadata
    {
        public BaseContactImplAttribute(string type) : base(typeof(BaseContact))
        {
            this.Type = type;
        }
        public string Type { get; private set; }

        public string Description { get; set; }


    }
}
