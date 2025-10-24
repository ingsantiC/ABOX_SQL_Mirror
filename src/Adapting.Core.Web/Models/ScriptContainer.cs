namespace Adapting.Core.Web.Models
{
    using System.Data;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;

    public class ScriptContainer
    {
        private const string ResourceKey = "_Scripts";
        private readonly StringBuilder script;
        private string resourceKey;

        public ScriptContainer(HttpContextBase context)
        {
            this.script = (StringBuilder)context.Items[ResourceKey];

            if (this.script == null)
            {
                this.script = new StringBuilder();
                context.Items[ResourceKey] = this.script;
            }
        }


        public ScriptContainer(HttpContextBase context, string resourceKey)
        {
            if (string.IsNullOrEmpty(resourceKey))
            {
                throw new NoNullAllowedException("Debe especificar la clave donde se van a guardar los scripts");
            }

            this.script = (StringBuilder)context.Items[resourceKey];

            if (this.script == null)
            {
                this.script = new StringBuilder();
                context.Items[resourceKey] = this.script;
            }

            this.resourceKey = resourceKey;
        }

        public void Add(string scriptPart)
        {
            if (!string.IsNullOrEmpty(scriptPart))
            {
                this.script.AppendLine(scriptPart);
            }
        }

        public override string ToString()
        {
            if (this.script.Length == 0)
            {
                return string.Empty;
            }

            return string.Format(
                "<script type=\"text/javascript\">\n{0}\n</script>\n",
                this.script.ToString());
        }

        public MvcHtmlString Render()
        {
            return new MvcHtmlString(this.ToString());
        }

        public MvcHtmlString RenderInFunction()
        {
            var sbscript = new StringBuilder();

            sbscript.Append("<script type=\"text/javascript\">\n");

            sbscript.AppendFormat("function {0}Scripts()", this.resourceKey);

            sbscript.Append("{");

            sbscript.Append(this.script.ToString());

            sbscript.Append("}");

            sbscript.Append("$(document).ready(function () {");

            sbscript.AppendFormat("{0}Scripts();", this.resourceKey);

            sbscript.Append("});");


            sbscript.Append("\n</script>\n");

            return MvcHtmlString.Create(sbscript.ToString());
        }
    }
}
