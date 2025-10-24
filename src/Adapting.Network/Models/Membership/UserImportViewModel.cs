namespace Adapting.Network.Models.Membership
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Web;
    using Core.Membership;
    using Core.Web.Extensions;
    using Core.Web.Models;

    public class UserImportViewModel : ViewModel<User, Guid>
    {
        /// <summary>
        /// Indica si se sobreescriben los usuarios existentes o no se permite si ya existe
        /// </summary>
        public bool Overwrite { get; set; }

        /// <summary>
        /// Fichero xml con los usuarios a importar
        /// </summary>
        public HttpPostedFileBase Xml { get; set; }

        /// <summary>
        /// Obtiene los mensajes de error de la importación
        /// </summary>
        public IList<string> ResultMessages { get; set; }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            if (Xml == null || Xml.ContentLength == 0)
            {
                controller.ModelState.AddModelError("xmlFile", controller.S("NoFileFound"));
            }
            else
            {
                if (Path.GetExtension(Xml.FileName) != ".xml")
                {
                    controller.ModelState.AddModelError("xmlFile", controller.S("InvalidXml"));
                }
            }


        }
    }
}
