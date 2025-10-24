namespace Adapting.Core.Web.Metadata
{
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    [FieldImpl("Memo", Description = "Campo de tipo texto largo", Searchable = true)]
    public class MemoField : StringField
    {
        public override string Type
        {
            get { return FieldType.Memo; }
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            return new MvcHtmlString($"<p style=\"padding:0px; white-space: pre-wrap\">{value}</p>");
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            return helper.TextArea("field" + field.Id + "_" + field.Schema.Id, fieldValue.Value, 5, 20, new { style = "width:400px" });
        }

        public override object Clone()
        {
            var copy = new MemoField();

            return this.CloneValues(copy);
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            return value;
        }
    }

    public class MemoFieldMap : SubclassMap<MemoField>
    {
        public MemoFieldMap()
        {
            DiscriminatorValue("Memo");
        }
    }
}