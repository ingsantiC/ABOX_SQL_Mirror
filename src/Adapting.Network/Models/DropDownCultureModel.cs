namespace Adapting.Network.Models
{
    using System.Collections.Generic;
    using System.Globalization;
    using Core.Web.Settings;
    using System.Linq;

    public class DropDownCultureModel
    {
        /// <summary>
        /// Diccionario con cuya clave es el identificador del idioma y valor el nombre a mostrar
        /// </summary>
        public Dictionary<string, string> Cultures
        {
            get
            {
                var cultures = new Dictionary<string, string>();

                foreach (var culture in GlobalSettings.Current.AvailableCultures)
                {
                    var cultureInfo = CultureInfo.GetCultureInfo(culture);

                    if (!string.IsNullOrEmpty(cultureInfo.DisplayName))
                    {
                        cultures.Add(culture, cultureInfo.DisplayName);
                    }
                }

                return cultures.OrderBy(x => x.Value).ToDictionary(orderedCulture => orderedCulture.Key, orderedCulture => orderedCulture.Value);
            }
        }
    }
}
