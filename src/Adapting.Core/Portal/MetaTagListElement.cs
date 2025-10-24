namespace Adapting.Core.Portal
{
    using Metadata;

    public class MetaTagListElement : ListElementBase
    {
        public override object Clone()
        {
            var copy = new MetaTagListElement { Value = this.Value, Position = this.Position, Code = this.Code};

            return copy;
        }
    }
}
