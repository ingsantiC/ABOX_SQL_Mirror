using System;
using Adapting.Core.Membership;
using Adapting.Core.Web.Settings;

namespace Adapting.Document.Helpers
{
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Web.Extensions;
    using Domain;
    using Network.Web.Helpers;

    public static class CaseFolderExtensions
    {
        [Obsolete("Use other method that use copy and move permissions")]
        public static MvcHtmlString DrawHolderOrOptions(this HtmlHelper html, ExpectedDocumentGridItem item, CaseFolder caseFolder, bool canEdit, bool canNewDocument, string goUrl)
        {
            //Se implementa el permiso de mover pero no se realizará ahora... Los métodos quedan con el parámetro para no crear uno nuevo. Se coloca false en copiar para forzar que utilizen el otro método y se coloca true en mover porque el permiso no existe aún pero cuando se implemente se deberá colocar en false
            return DrawHolderOrOptions(html, item, caseFolder, canEdit, canNewDocument, false, true, goUrl);
        }

        public static MvcHtmlString DrawHolderOrOptions(this HtmlHelper html, ExpectedDocumentGridItem item, CaseFolder caseFolder, bool canEdit, bool canNewDocument, bool canCopyDocument, bool canMoveDocument)
        {
            //Se implementa el permiso de mover pero no se realizará ahora... Los métodos quedan con el parámetro para no crear uno nuevo. Se coloca true en mover porque el permiso no existe aún pero cuando se implemente se deberá colocar en false
            return DrawHolderOrOptions(html, item, caseFolder, canEdit, canNewDocument, canCopyDocument, true, string.Empty);
        }

        public static MvcHtmlString DrawHolderOrOptions(this HtmlHelper html, ExpectedDocumentGridItem item, CaseFolder caseFolder, bool canEdit, bool canNewDocument, bool canCopyDocument, bool canMoveDocument, string goUrl)
        {
            string result;
            if(item.isExpectedDocument)
            {

                if(item.Holder.IsFilled)
                {
                    result = string.Format("<span class=\"nombrehueco\">{0} ({1}):</span>{2}",
                                           item.Holder.CaseFolderElement.Name,
                                           item.Holder.CaseFolderElement.Code,
                                           caseFolder.IsClosed
                                               ? html.ActionLink(item.Holder.Document.Title.SingleString, "Show",
                                                                 "Documents", new {Id = item.Holder.Document.Code},
                                                                 new {}).ToString()
                                               : html.EditViewLink(item.Holder.Document.Title.SingleString, "Show",
                                                                   "Edit", "Documents",
                                                                   new { Id = item.Holder.Document.Code, GoUrl = goUrl }));
                }else
                {


                    result = string.Format("<span class=\"nombrehueco\">{0} ({1}): <strong>{2}</strong></span>{3}",
                                           item.Holder.CaseFolderElement.Name,
                                           item.Holder.CaseFolderElement.Code,
                                           caseFolder is CaseFolder && !((CaseFolderType)caseFolder.EntityType).IsStorageType ? html.Resource("Workflow, Pending") : "",
                                           caseFolder.IsClosed
                                               ? MvcHtmlString.Empty
                                               : item.Holder.CaseFolder.HasPendingPrerequisites(
                                                   item.Holder.CaseFolderElement)
                                                     ? MvcHtmlString.Create(string.Format("{0}: {1} ({2})",
                                                                                          html.Resource("Core, Prerequisite"),
                                                                                          item.Holder.CaseFolderElement.Prerequisite.Name,
                                                                                          item.Holder.CaseFolderElement.Prerequisite.Code))
                                                                                          : string.IsNullOrEmpty(goUrl) ? CreateHolderWithoutFilledPrerequisites(html, item, caseFolder, canEdit, canNewDocument, canCopyDocument, canMoveDocument) : CreateHolderWithoutFilledPrerequisites(html, item, caseFolder, canEdit, canNewDocument, canCopyDocument, canMoveDocument, goUrl));
                }
            }else
            {
                result = caseFolder.IsClosed
                             ? html.ActionLink(item.Document.Title.SingleString, "Show", "Documents",
                                               new {Id = item.Document.Id}, null).ToHtmlString()
                             : html.EditViewLink(item.Document.Title.SingleString, "Show", "Edit", "Documents",
                                                 new { Id = item.Document.Id, GoUrl = goUrl });
            }

            return MvcHtmlString.Create(result);
        }

        private static MvcHtmlString CreateHolderWithoutFilledPrerequisites(HtmlHelper html, ExpectedDocumentGridItem item, CaseFolder caseFolder, bool canEdit, bool canNew, bool canCopyDocument, bool canMoveDocument)
        {
            return CreateHolderWithoutFilledPrerequisites(html, item, caseFolder, canEdit, canNew, canCopyDocument, canMoveDocument, string.Empty);
        }

        private static MvcHtmlString CreateHolderWithoutFilledPrerequisites(HtmlHelper html, ExpectedDocumentGridItem item, CaseFolder caseFolder, bool canEdit, bool canNew, bool canCopyDocument, bool canMoveDocument, string goUrl)
        {

            if (item.HideRoles != null)
            {
                foreach (Role role in item.HideRoles)
                {
                    if ((html.ViewContext.HttpContext.User != null && html.ViewContext.HttpContext.User.IsInRole(role.Code)) || role.Code == Role.All)
                    {
                        canEdit = false;
                        canNew = false;
                        break;
                    }
                }
            }

            var holderWithoutPrerequisites = string.Empty;
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            
            var drawBreak = false;
            if (canEdit && canMoveDocument && !item.Holder.CaseFolderElement.DocumentType.IsLocked)
            {
                holderWithoutPrerequisites += questionToChangeDocumentType(html.Resource("Core, AlertChangeDocumentType"), "Mover desde...",
                                                                           urlhelper.Action("MoveToLinkHolder", "Documents", new
                                                                           { //Holder = item.Holder.Id,
                                                                               Holder = true,
                                                                               caseFolderId = item.Holder.CaseFolder.Id,
                                                                               caseFolderElementId = item.Holder.CaseFolderElement.Id,
                                                                               GoUrl = goUrl
                                                                           }));
                drawBreak = true;
            }

            if (canNew && canCopyDocument && !item.Holder.CaseFolderElement.DocumentType.IsLocked)
            {
                holderWithoutPrerequisites += questionToChangeDocumentType(html.Resource("Core, AlertChangeDocumentType"), "Copiar desde...",
                                                                           urlhelper.Action("CopyToLinkHolder", "Documents", new
                                                                           { //Holder = item.Holder.Id,
                                                                               Holder = true,
                                                                               caseFolderId = item.Holder.CaseFolder.Id,
                                                                               caseFolderElementId = item.Holder.CaseFolderElement.Id,
                                                                               GoUrl = goUrl
                                                                           }));
                drawBreak = true;
            }

            holderWithoutPrerequisites += (drawBreak) ? "<br />" : string.Empty;

            drawBreak = false;
            if (canNew && !item.Holder.CaseFolderElement.DocumentType.IsLocked && !item.Holder.CaseFolderElement.DocumentType.OnlyForms)
            {
                holderWithoutPrerequisites += string.Format("({0})&nbsp;",
                                                            html.ActionLink("Nuevo Documento", "QuickNew", "Documents",
                                                                                 new
                                                                                 {
                                                                                     hDocumentTypeId = item.Holder.CaseFolderElement.DocumentType.Id,
                                                                                     hfolderId = caseFolder.Id,
                                                                                     //Holder = item.Holder.Id,
                                                                                     Holder = true,
                                                                                     caseFolderId = item.Holder.CaseFolder.Id,
                                                                                     caseFolderElementId = item.Holder.CaseFolderElement.Id,
                                                                                     GoUrl = goUrl
                                                                                 }, new { title = "Crear o Arrastrar el documento"}));
                drawBreak = true;
            }

            if (canNew && item.Holder.CaseFolderElement.DocumentType.FormTemplates.Count > 0 && !item.Holder.CaseFolderElement.DocumentType.IsLocked)
            {
                holderWithoutPrerequisites += string.Format("(<a href=\"{0}\">Crear desde plantilla...</a>)",
                                                           urlhelper.Action("FormDocument", "Documents",
                                                                            new
                                                                            {
                                                                                area = "Document",
                                                                                hDocumentTypeId = item.Holder.CaseFolderElement.DocumentType.Id,
                                                                                //Holder = item.Holder.Id,
                                                                                Holder = true,
                                                                                caseFolderId = item.Holder.CaseFolder.Id,
                                                                                caseFolderElementId = item.Holder.CaseFolderElement.Id,
                                                                                hfolderId = caseFolder.Id,
                                                                                GoUrl = goUrl
                                                                            }));
            }
            else
            {
                drawBreak = false;
            }

            holderWithoutPrerequisites += (drawBreak) ? "<br />" : string.Empty;

            if (canEdit && caseFolder is CaseFolder && !((CaseFolderType)caseFolder.EntityType).IsStorageType)
            {
                holderWithoutPrerequisites +=
                    questionToChangeDocumentTypeOnReference(html.Resource("Core, AlertReferenceToCaseFolder"), "Referenciar...",
                        urlhelper.Action("ReferenceToLinkHolder",
                            "Documents",
                            new
                            {
                                Holder = true,
                                caseFolderId = item.Holder.CaseFolder.Id,
                                caseFolderElementId = item.Holder.CaseFolderElement.Id,
                                GoUrl = goUrl
                            }));

                drawBreak = true;
            }

            return MvcHtmlString.Create(holderWithoutPrerequisites);
        }

        private static string questionToChangeDocumentType(string message, string name, string action)
        {
            if (DocumentSettings.Current.ChangeDocTypeOnHolder)
                return string.Format("(<a href=\"#\" onclick=\"javaScript:if(confirm('{0}')){{SelectDocument('{1}')}}\">{2}</a>)",message,action,name);
            return string.Format("(<a href=\"#\" onclick=\"javaScript:SelectDocument('{0}')\">{1}</a>)", action, name);
        }

        private static string questionToChangeDocumentTypeOnReference(string message, string name, string action)
        {
            if (!DocumentSettings.Current.ChangeDocTypeOnHolder)
                return string.Format("(<a href=\"#\" onclick=\"javaScript:if(confirm('{0}')){{SelectDocument('{1}')}}\">{2}</a>)", message, action, name);
            return string.Format("(<a href=\"#\" onclick=\"javaScript:SelectDocument('{0}')\">{1}</a>)", action, name);
        }

        [Obsolete("Use other method that use copy and move permissions")]
        public static MvcHtmlString GetMoveFromAndCopyFromLink(this HtmlHelper helper, CaseFolder caseFolder, bool canNew, bool canEdit)
        {
            //Se implementa el permiso de mover pero no se realizará ahora... Los métodos quedan con el parrámetro para no crear uno nuevo. Se coloca false en copiar para forzar que utilizen el otro método y se coloca true en mover porque el permiso no existe aún pero cuando se implemente se deberá colocar en false
            return GetMoveFromAndCopyFromLink(helper, caseFolder, canNew, canEdit, false, true);
        }

        public static MvcHtmlString GetMoveFromAndCopyFromLink(this HtmlHelper helper, CaseFolder caseFolder, bool canNew, bool canEdit, bool canCopyDocument, bool canMoveDocument)
        {
            var buttons = string.Empty;

            var uri = HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            string protocol = url.Split('/')[0];
            string host = url.Split('/')[2];
            string path = url.Split('/')[3];

            string siteViewMode = GlobalSettings.Current.SiteViewMode;

            if(canEdit && canMoveDocument)
            {
                string showPath = siteViewMode.ToLower() == "domain" ? "/Document/Documents/MoveDocumentToCaseFolder/" : string.Format("/{0}/Document/Documents/MoveDocumentToCaseFolder/", path);
                string MoveDocumentToCaseFolderUrl = string.Format("{0}//{1}{2}", protocol, host, showPath);

                buttons += string.Format("<button name=\"moveFreeDocumentFrom\" type=\"button\" onclick=\"{0}\">Mover documento desde</button>",
                           string.Format("javaScript:SelectDocument('" + MoveDocumentToCaseFolderUrl + "')"));
            }

            if(canEdit && canNew && canCopyDocument && canMoveDocument)
            {
                buttons += "&nbsp;";
            }

            if (canNew && canCopyDocument)
            {
                string showPath = siteViewMode.ToLower() == "domain" ? "/Document/Documents/CopyDocumentToCaseFolder/" : string.Format("/{0}/Document/Documents/CopyDocumentToCaseFolder/", path);
                string CopyDocumentToCaseFolderUrl = string.Format("{0}//{1}{2}", protocol, host, showPath);

                buttons += string.Format("<button name=\"copyFreeDocumentFrom\" type=\"button\" onclick=\"{0}\">Copiar documento desde</button>",
                           string.Format("JavaScript:SelectDocument('" + CopyDocumentToCaseFolderUrl + "')"));
            }

            return MvcHtmlString.Create(buttons);
        }
    }
}