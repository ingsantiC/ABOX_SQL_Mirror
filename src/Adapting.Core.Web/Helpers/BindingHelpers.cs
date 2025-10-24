namespace Adapting.Core.Web.Helpers
{    
    using System.Globalization;
    using System.Web.Mvc;
    using Common.Culture;    
    using Settings;

    public static class BindingHelpers
    {
        public static CultureString BindCultureString(CultureString field, string key, FormCollection form, Controller controller)
        {
            if (field == null)
            {
                field = new CultureString(CultureInfo.CurrentCulture.TwoLetterISOLanguageName, form[key]);
            }
            else
            {
                field.AddValue(CultureInfo.CurrentCulture.TwoLetterISOLanguageName, form[key]);
            }

            controller.ModelState.SetModelValue(key, form.GetValue(key));

            return field;
        }

        public static CultureString BindTagCultureString(CultureString field, string key, FormCollection form, Controller controller)
        {
            // TODO: Definir el idioma por defecto, en este momento se usa el primer idioma del listado.
            var cultureinfoDefault = new CultureInfo(CoreSettings.Current.Culture);
            var strvalDefault = form[string.Format("{0}-{1}", cultureinfoDefault.Name, key)];
            field = !string.IsNullOrEmpty(strvalDefault) ? new CultureString(cultureinfoDefault.Name, strvalDefault) : new CultureString(cultureinfoDefault.Name, string.Empty);

            foreach (string culture in GlobalSettings.Current.AvailableCultures)
            {
                if (culture.Equals(CoreSettings.Current.Culture)) { continue; }

                var cultureinfo = new CultureInfo(culture);
                var strval = form[string.Format("{0}-{1}", cultureinfo.Name, key)];

                if (!string.IsNullOrEmpty(strval))
                {
                    field.AddValue(cultureinfo.Name, strval);
                }
                else
                {
                    field.AddValue(cultureinfo.Name, string.Empty);
                }
            }

            controller.ModelState.SetModelValue(key, form.GetValue(string.Format(key)));

            return field;
        }        
    }
}