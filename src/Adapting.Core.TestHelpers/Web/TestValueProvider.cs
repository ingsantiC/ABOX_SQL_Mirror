namespace Adapting.Core.TestHelpers.Web
{
    using System.Collections.Generic;
    using System.Web.Mvc;

    /// <summary>
    /// Esta clase se usa para simular los POSTs del formulario como si se hubieran hecho realmente a través de MVC
    /// con el ValueProviderResult completo.
    /// </summary>
    public class TestValueProvider : IValueProvider
    {
        private IDictionary<string, ValueProviderResult> results = new Dictionary<string, ValueProviderResult>();

        public bool ContainsPrefix(string prefix)
        {
            return false;
        }

        public ValueProviderResult GetValue(string key)
        {
            if (results.ContainsKey(key))
            {
                return results[key];
            }

            return null;
        }

        public void Add(string key, ValueProviderResult result)
        {
            results.Add(key, result);
        }
    }
}
