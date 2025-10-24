namespace Adapting.Document.Domain
{
    using System.Collections.Generic;
    using Core.Contents;

    public class Volume : StaticContent
    {
        public Volume()
        {
        }

        public virtual string Name { get; set; }
        public override string Reference
        {
            get
            {
                return this.Name;
            }
        }

        public virtual bool Opened { get; set; }

        public virtual IList<Document> Documents
        {
            get
            {
                return this.GetContents<Document>();
            }
        }

    }
}
