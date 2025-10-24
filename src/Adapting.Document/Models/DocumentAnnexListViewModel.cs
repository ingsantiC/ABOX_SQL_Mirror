using System;
using System.Web.Mvc;
using Microsoft.Web.Mvc;
using System.Collections.Generic;

namespace Adapting.Document.Models
{
    using Adapting.Core.Web.Extensions;
    using Adapting.Document.Utils;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using System.Text;

    public class DocumentAnnexListViewModel : ListViewModel<File>
    {
        public Document Document { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la transición que ha intentado ejecutar el documento
        /// </summary>
        public string Transition { get; set; }

        /// <summary>
        /// Indica si el usuario actual puede editar el documento
        /// </summary>
        public bool CanEditDocument { get; set; }

        public List<AnnexesInServer> AnnexesInServerValues { get; set; }

        public MvcHtmlString GetRecord(HtmlHelper html, UrlHelper url, File file, bool isRecord)
        {
            var sb = new StringBuilder();

            if (file != null)
            {
                sb.Append("<div style=\"display:flex;\">");
                if (Tools.CheckHash(file))
                {
                    sb.Append(html.Image(url.Content("~/Content/Images/hashyes.png"), string.Format("{0} ({1})", html.Resource("Document, VerifiedAnnex"), DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), new { Id = file.Id, Style = "margin-right:.5em;" }).ToHtmlString());
                }
                else
                {
                    sb.Append(html.Image(url.Content("~/Content/Images/hashno.png"), string.Format("{0} ({1})", html.Resource("Document, VerifiedAnnex"), DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), new { Id = file.Id }).ToHtmlString());
                }

                sb.Append(html.Image(url.Content("~/Content/Images/restart.png"), html.Resource("Document, RecalculateHash"), new { Class = "checkHashAnnex", fileId = file.Id.ToString() }).ToHtmlString());
                sb.Append("</div>");
            }

            return MvcHtmlString.Create(sb.ToString());
        }


        public string GetSourceAnnex(Guid idParent)
        {

            if (idParent == Guid.Empty)
                return string.Empty;

            var _contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var content = _contentService.GetContent(idParent);

            if (content == null)
                return string.Empty;

            return content.Code;
        }
    }
}
