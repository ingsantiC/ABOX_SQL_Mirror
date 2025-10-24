namespace Adapting.Network.Web.Models.Dialogs
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Threading;
    using System.Web;
    using Common.Culture;
    using Core.Membership;

    public class LocalizationPopupViewModel
    {
        public string LabelName{ get; set; }
        public IList<CultureInfo> Cultures { get; set; }
        public CultureString Value { get; set; }
        
        /// <summary>
        /// Idioma por defecto de la aplicación
        /// </summary>
        public CultureInfo DefaultLanguage { get; set; }

        /// <summary>
        /// Cultura del usuario actual
        /// </summary>
        public CultureInfo UserCulture
        {
            get
            {
                return new CultureInfo(UserLanguage);
            }
        }

        /// <summary>
        /// Obtiene el idioma del usuario actual, si esta correctamente autenticado
        /// </summary>
        public string UserLanguage
        {
            get
            {
                if (HttpContext.Current == null)
                {
                    return Thread.CurrentThread.CurrentCulture.Name;
                }

                if (!HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    return Thread.CurrentThread.CurrentCulture.Name;
                }

                var user = HttpContext.Current.User.Identity as UserIdentity;

                if (user == null)
                {
                    return Thread.CurrentThread.CurrentCulture.Name;
                }

                return user.DefaultLanguage;
            }
        }
        
        /// <summary>
        /// Indica si queresmos que aparezca la opción para rellenar otros idiomas o simplemente que aparezca el cuadre de texto con el idioma por defecto
        /// </summary>
        public bool HideOtherCultures { get; set; }
    }
}
