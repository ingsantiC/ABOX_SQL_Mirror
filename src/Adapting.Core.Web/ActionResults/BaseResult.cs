namespace Adapting.Core.Web.ActionResults
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Web.Mvc;

    public abstract class BaseResult : ActionResult
    {
        protected IEnumerable Items { get; set; }
        protected IList<string> ExcludedProperties { get; set; }

        protected PropertyInfo[] ExtractProperties()
        {
            var listType = this.Items.GetType().GetGenericArguments()[0];

            var properties = listType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // TODO :: el método GetProperties no devuelve las propiedades siempre en el mismo orden,
            // se debería establecer el orden en que queremos obtener estas propiedades

            return properties;
        }
    }
}