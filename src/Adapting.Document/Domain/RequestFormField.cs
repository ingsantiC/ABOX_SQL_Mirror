using System.Text.RegularExpressions;

namespace Adapting.Document.Domain
{
    using System;
    using System.Collections.Generic;
    using Common;
    using Core.Metadata;

    public class RequestFormField : PersistentObject
    {
        
        public virtual string Name { get; set; }
        public virtual string Type { get; set; }
        public virtual int Position { get; set; }
        public virtual Field Field { get; set; }
        public virtual string HtmlText { get; set; }
        public virtual string HtmlCode { get; set; }
        public virtual bool IsDeveloped { get; set; }
        public virtual bool IsRequired { get; set; }

        public virtual IDictionary<EntityTypeBase, Field> DocTypeFieldCode { get; set; }

        public virtual RequestForm RequestForm { get; set; }


        public virtual string GetHtmlToEdit()
        {
            return HtmlText.Replace("\"", "\\\"").Replace("</script>", "<\\/script>").Replace("\n","\\n");
        }

        public virtual string GetHtmlText()
        {
            return Regex.Replace(HtmlText.Replace("\"", "\\\"").Replace("</script>","<\\/script>"),@"\n(\s)*","");
        }

    }
}
