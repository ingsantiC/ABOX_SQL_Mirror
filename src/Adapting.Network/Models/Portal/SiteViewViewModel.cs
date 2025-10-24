namespace Adapting.Network.Web.Models.Portal
{
    using System.Collections.Generic;
    using System.Globalization;    
    using System.Web;

    using Adapting.Core.Web.Themes;

    using Core.Membership;
    using Core.Portal;
    using Core.Web.Models;
    using Network.Models.Portal;

    public class SiteViewViewModel : ViewModel<SiteView>
    {
        public IList<ThemeInfo> Themes { get; set; }
        

        public IList<string> Languages { get; set; }
        public new List<CultureInfo> Cultures { get; set; }

        public IEnumerable<Role> Roles { get; set; }

        public string RolesNames { get; set; }
        public string RolesIds { get; set; }

        public SiteViewFilter Filter { get; set; }

        public string SiteViewUrl { get; set; }

        public IList<SiteViewList> SiteViewLists { get; set; }

        public HttpPostedFileBase Logo { get; set; }

        public HttpPostedFileBase NotFoundImage { get; set; }
        /// <summary>
        /// Indica si por licencia se permite crear nuevos sitios web o no
        /// </summary>
        public bool IsNewSiteEnabled { get; set; }

        public string MetaTags { get; set; }

        public string MetatagsOrder { get; set; }

        /// <summary>
        /// Obtiene o establece el path a la plantilla de color del tema
        /// </summary>
        public string ColorTemplatePath { get; set; }

        public string StrongThemeColor { get; set; }
        public string SoftThemeColor { get; set; }
    }
}
