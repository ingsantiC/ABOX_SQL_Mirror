namespace Adapting.Core.Web.Extensions.Inputs
{
    using System;
    using System.Reflection;
    using System.Web.Mvc;

    internal class InputGenerator
    {
        private PropertyInfo info;
        private HtmlHelper helper;

        public InputGenerator(HtmlHelper helper, PropertyInfo info)
        {
            this.helper = helper;
            this.info = info;
        }

        public string RenderInput()
        {
            IInputRenderer renderer = null;

            if (this.info.PropertyType == typeof(string))
            {
                renderer = new InputTextRenderer();
            }

            if (renderer == null)
            {
                throw new Exception(string.Format("No existe un IInputRenderer para el tipo {0}.", this.info.PropertyType));
            }

            return renderer.Render(this.helper, this.info);
        }
    }
}