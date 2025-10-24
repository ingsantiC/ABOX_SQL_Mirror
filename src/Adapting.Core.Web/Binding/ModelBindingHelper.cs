namespace Adapting.Core.Web.Binding
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Threading;
    using System.Web.Mvc;
    using Common.Culture;
    using Microsoft.Practices.ServiceLocation;
    using Settings;
    using Common.Util;
    using Adapting.Core.Workflow;

    public class ModelBindingHelper
    {
        private readonly ModelBindingContext bindingContext;

        public ModelBindingHelper(ModelBindingContext bindingContext)
        {
            this.bindingContext = bindingContext;
        }

        public string BindUrl(string key)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return string.Empty;
            }

            string url = result.AttemptedValue;

            url = url.Contains("://") ? url : string.Format("http://{0}", url);
            
            bindingContext.ModelState.SetModelValue(key,new ValueProviderResult(url,url,CultureInfo.InvariantCulture));

            return url;
        }

        public int BindInt(string key)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return 0;
            }

            bindingContext.ModelState.SetModelValue(key, result);

            if (result.RawValue.GetType() == typeof(int))
            {
                return (int)result.RawValue;
            }

            int value;

            if (int.TryParse(result.AttemptedValue, out value))
            {
                return value;
            }

            return 0;
        }

        public Guid BindGuid(string key)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return Guid.Empty;
            }

            bindingContext.ModelState.SetModelValue(key, result);

            if (result.RawValue.GetType() == typeof(Guid))
            {
                return (Guid)result.RawValue;
            }

            try
            {
                var guidValue = new Guid(result.AttemptedValue);

                return guidValue;
            }
            catch
            {
                return Guid.Empty;
            }
        }

        public string BindText(string key)
        {
            ValueProviderResult result = null;
            try
            {
                result = bindingContext.ValueProvider.GetValue(key);
            }
            catch (Exception)
            {
                return string.Empty;
            }

            if (result == null)
            {
                return string.Empty;
            }

            bindingContext.ModelState.SetModelValue(key, result);

            var value = result.AttemptedValue.StripHtml();
            return Microsoft.Security.Application.Encoder.HtmlEncode(value);

        }

        public string BindHtmlText(string key)
        {
            ValueProviderResult result = null;
            try
            {
                result = bindingContext.ValueProvider.GetValue(key);
            }
            catch (Exception)
            {
                return string.Empty;
            }

            if (result == null)
            {
                return string.Empty;
            }

            bindingContext.ModelState.SetModelValue(key, result);

            return result.AttemptedValue;
        }

        [Obsolete("Usar BindText")]
        public string BindRadionButton(string key)
        {
            return BindText(key);
        }

        public CultureString BindCultureString(string key)
        {
            return BindCultureString(key, bindingContext.ValueProvider);
        }

        public static CultureString BindCultureString(string key, IValueProvider valueProvider)
        {
            var cultures = new Dictionary<string, string>();

            var settings = ServiceLocator.Current.GetInstance<IGlobalSettings>();

            foreach (string culture in GlobalSettings.Current.AvailableCultures)
            {
                var result = valueProvider.GetValue(culture + "-" + key);
                if (result != null && !string.IsNullOrWhiteSpace(result.AttemptedValue))
                {
                    cultures.Add(culture, result.AttemptedValue.Trim(' '));
                }
            }

            // Si no esta el valor del idioma por defecto de la aplicación (no del usuario), 
            // lo rellenamos con el valor del idioma de la interfaz (el del usuario)
            // o en su defecto por cualquier otro valor insertado
            if (!cultures.ContainsKey(settings.AvailableCultures[0]))
            {
                if (cultures.ContainsKey(Thread.CurrentThread.CurrentUICulture.Name))
                {
                    // Añadimos valor del idioma del usuario
                    cultures.Add(settings.AvailableCultures[0], cultures[Thread.CurrentThread.CurrentUICulture.Name]);
                }
                else
                {
                    // Añadimos cualquier otro valor insertado
                    foreach (var culture in cultures)
                    {
                        cultures.Add(settings.AvailableCultures[0], culture.Value);
                        break;
                    }
                }
            }

            return new CultureString(cultures, settings.AvailableCultures[0]);
        }

        [Obsolete("Usar BindBool")]
        public bool BindCheckbox(string key)
        {
            return BindBool(key);
        }

        public bool BindBool(string key)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return false;
            }

            bool value;

            if (string.IsNullOrEmpty(result.RawValue.ToString()))
            {
                return false;
            }

            if (result.RawValue.ToString().ToLower() == "false" || result.RawValue.ToString().ToLower() == "true")
            {
                if (bool.TryParse(((string)result.RawValue), out value))
                {
                    return value;
                }
            }
            
            if (bool.TryParse(((string[])result.RawValue)[0], out value))
            {
                return value;
            }
           
            return false;
        }


        public DateTime? BindNullableDateTime(string key)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(result.AttemptedValue))
            {
                return null;
            }

            DateTime value;

            if (DateTime.TryParse(result.AttemptedValue, out value))
            {
                return value;
            }

            return null;
        }

        public DateTime? BindDateAndTime(string key)
        {
            var value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            var result = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

            double hour = 0;
            double minute = 0;

            var resultDate = bindingContext.ValueProvider.GetValue(key);
            var resultHour = bindingContext.ValueProvider.GetValue(string.Format("{0}_hour",key));
            var resultMinute = bindingContext.ValueProvider.GetValue(string.Format("{0}_minute", key));

            if (resultDate == null && resultHour == null && resultMinute == null)
            {
                return null;
            }

            if (resultDate != null && string.IsNullOrEmpty(resultDate.AttemptedValue))
            {
                return null;
            }

            if (resultDate != null && DateTime.TryParse(resultDate.AttemptedValue, out value))
            {
                result = new DateTime(value.Year,value.Month,value.Day);
            }

            if (resultHour != null && string.IsNullOrEmpty(resultHour.AttemptedValue))
            {
                return null;
            }

            if (resultHour != null && double.TryParse(resultHour.AttemptedValue, out hour))
            {
                result = result.AddHours(hour);
            }

            if (resultMinute != null && string.IsNullOrEmpty(resultMinute.AttemptedValue))
            {
                return null;
            }

            if (resultMinute != null && double.TryParse(resultMinute.AttemptedValue, out minute))
            {
               result =result.AddMinutes(minute);
            }

            return result;
        }


        public T BindEntityByGuidOrString<T>(string key, Func<Guid, T> func, Func<string, T> func2)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return default(T);
            }

            bindingContext.ModelState.SetModelValue(key, result);

            if (string.IsNullOrEmpty(result.AttemptedValue))
            {
                return default(T);
            }

            try
            {
                var value = result.AttemptedValue;

                if (value.IsGuid())
                {
                    var id = new Guid(result.AttemptedValue);

                    return func(id);
                }
                
                return func2(result.AttemptedValue);
            }
            catch (FormatException)
            {
                return default(T);
            }
        }


        public IList<T> BindGuidAndStringList<T>(string key, Func<Guid, T> func, Func<string, T> func2)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return new List<T>();
            }

            bindingContext.ModelState.SetModelValue(key, result);

            var guids = result.AttemptedValue.Split(',');

            var list = new List<T>();

            foreach (var id in guids)
            {
                Guid oId;

                if (!string.IsNullOrEmpty(id))
                {
                    if (id.IsGuid())
                    {
                        oId = new Guid(id);
                        list.Add(func(oId));
                    }
                    else
                    {
                        //Se ha realizado la comprabación id.Substring(2) porque esto se utiliza para roles de organizaciones, usuarios y rol-rol.
                        //El formato que viene es r_GUID, o_GUID, u_GUID esto no afecta el funcionamiento normal. (Excatamente se utiliza para la vista de popups para
                        //selección de roles (RoleLink) que se ha colocado en Menus y Submenus
                        list.Add(Guid.TryParse(id.Substring(2), out oId) ? func(oId) : func2(id));
                    }
                }
            }

            return list;
        }


        public IList<T> BindGuidList<T>(string key, Func<Guid, T> func) where T : class
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return new List<T>();
            }

            bindingContext.ModelState.SetModelValue(key, result);

            var guids = result.AttemptedValue.Split(',');

            var list = new List<T>();

            foreach (var id in guids)
            {
                Guid oId;

                if (!string.IsNullOrEmpty(id))
                {
                    oId = new Guid(id);

                    var obj = func(oId);

                    if (obj != null)
                    {
                        list.Add(func(oId));
                    }
                }
            }

            return list;
        }

        public IEnumerable<Guid> BindRawGuidList(string key)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return new List<Guid>();
            }

            bindingContext.ModelState.SetModelValue(key, result);

            var guids = result.AttemptedValue.Split(',');

            var list = new List<Guid>();

            foreach (var id in guids)
            {
                if (string.IsNullOrEmpty(id)) continue;
                Guid oId;
                if(Guid.TryParse(id, out oId))
                {
                    list.Add(oId);
                }
            }

            return list;
        }

        public IList<T> BindIdList<T>(string key, Func<int, T> func)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return new List<T>();
            }

            bindingContext.ModelState.SetModelValue(key, result);

            var ids = result.AttemptedValue.Split(',');

            var list = new List<T>();

            foreach (var id in ids)
            {
                int oId;

                if (int.TryParse(id, out oId))
                {
                    list.Add(func(oId));
                }
            }

            return list;
        }

        [Obsolete("Usar BindIdList")]
        public IList<T> BindCheckboxList<T>(string key, Func<int, T> func)
        {
            return BindIdList(key, func);
        }


        [Obsolete("Usar BindGuidList")]
        public IList<T> BindCheckboxList<T>(string key, Func<Guid, T> func) where T : class
        {
            return BindGuidList(key, func);
        }

        [Obsolete("Usar BindEntityByGuid")]
        public T BindDropDownList<T>(string key, Func<Guid, T> func)
        {
            return BindEntityByGuid(key, func);
        }


        public T BindEntityByGuid<T>(string key, Func<Guid, T> func)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return default(T);
            }

            bindingContext.ModelState.SetModelValue(key, result);

            if (string.IsNullOrEmpty(result.AttemptedValue))
            {
                return default(T);
            }

            try
            {
                Guid id = new Guid(result.AttemptedValue);

                return func(id);
            }
            catch (FormatException)
            {
                return default(T);
            }
        }

        [Obsolete("Usar BindEntityById")]
        public T BindDropDownList<T>(string key, Func<int, T> func)
        {
            return BindEntityById(key, func);
        }

        public T BindEntityById<T>(string key, Func<int, T> func)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null || string.IsNullOrEmpty(result.AttemptedValue))
            {
                return default(T);
            }

            bindingContext.ModelState.SetModelValue(key, result);

            int id;

            return int.TryParse(result.AttemptedValue, out id) ? func(id) : default(T);
        }

        public T BindEntityByString<T>(string key, Func<string, T> func)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null || string.IsNullOrEmpty(result.AttemptedValue))
            {
                return default(T);
            }

            bindingContext.ModelState.SetModelValue(key, result);


            return func(result.AttemptedValue);
        }

        public T BindEnum<T>(string key)
        {
            var result = bindingContext.ValueProvider.GetValue(key);

            if (result == null)
            {
                return default(T);
            }

            bindingContext.ModelState.SetModelValue(key, result);

            try
            {
                var value = (T)Enum.Parse(typeof(T), result.AttemptedValue);

                return value;
            }
            catch (Exception)
            {
                return default(T);
            }

        }
        /// <summary>
        /// Asigna el workflow al tipo correspondiente apartir de la opción ingresada en el formulario.
        /// </summary>
        public void AssignWorkflow(string option, Core.Metadata.EntityTypeBase item, IWorkflowService workflowService)
        {
            if (option == WorkflowMode.NoWorkflow)
            {
                item.NoInheritWorkflow = true;
                item.Workflow = null;
            }
            else if (option == WorkflowMode.InheritWorkflow)
            {
                item.NoInheritWorkflow = false;
            }
            else if (option == WorkflowMode.OwnWorkflow)
            {
                item.NoInheritWorkflow = true;
                item.Workflow = this.BindEntityByGuid("workflow", x => workflowService.GetWorkflow(x));
            }
            else
            {
                //Para ningún caso
            }
        }

    }
}