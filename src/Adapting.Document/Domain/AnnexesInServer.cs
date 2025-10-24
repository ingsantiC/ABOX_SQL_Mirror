using System;
using System.Web;

namespace Adapting.Document.Domain
{
    public class AnnexesInServer
    {
        public AnnexesInServerValue Value { get; set; }

        public HtmlString FieldViewValue { get; set; }

        public string FieldName { get; set; }
    }
    public class AnnexesInServerValue
    {
        public virtual string Name { get; set; }

        public virtual string Author { get; set; }

        public virtual DateTime DateCreation { get; set; }

        public virtual string Path { get; set; }

        public virtual string Route { get; set; }

        public virtual string InfoRecord { get; set; }

        public virtual string Record { get; set; }

        public virtual bool HashYes{ get; set; }

    }
}
