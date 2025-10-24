using Adapting.Network.Utils;

namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Globalization;
    using System.Threading;
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.Portal;
    using Adapting.Core.Web.Helpers;
    using Common.Attributes;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Network.Models;

    [IsProtected]
    [ValidateInput(false)]
    public class CultureController : Controller
    {
        private IConfigurationService ConfigurationService { get; set; }
        private ICoreSettings CoreSettings { get; set; }
        
        /// <summary>
        /// Cambia el idioma de la Web 
        /// </summary>
        /// <param name="formcollection">Formulario de entrada</param>
        /// <returns>Resultado de la acción</returns>
        public virtual ActionResult SwitchCulture(FormCollection formcollection)
        {
            var culture = formcollection["cultureDropDown"];

            CultureInfo cultureSelected = Thread.CurrentThread.CurrentCulture;

            if (culture != null)
            {
                try
                {
                    cultureSelected = new CultureInfo(culture);
                }
                catch
                {                  
                    cultureSelected = Thread.CurrentThread.CurrentCulture;
                }
            }

            var container = ServiceLocator.Current.GetInstance<ICookieContainer>();
            container.Remove(SettingKeys.Culture);
            TemporalDatasUtils.Cookies.SetCookieValue(SettingKeys.Culture, cultureSelected.Name);


            LocalizationHelpers.SetCulture(cultureSelected);
            
            if (this.HttpContext.Request.UrlReferrer != null)
            {
                var referer = this.HttpContext.Request.UrlReferrer.LocalPath;
                return Redirect(referer);
            }

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Devuelve  la vista que tiene el formulario para cambiar el idioma con el combo de los idiomas disponibles.
        /// </summary>
        /// <returns>Resultado de la acción</returns>
        public ActionResult ShowDropDownList()
        {
            var model = new DropDownCultureModel();

            return View("CultureDropDown", model);
        }
    }
}
