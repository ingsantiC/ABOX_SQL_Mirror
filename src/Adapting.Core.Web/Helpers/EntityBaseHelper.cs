using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using Adapting.Core.Metadata;

namespace Adapting.Core.Web.Helpers
{
    public static class EntityBaseHelper
    {
        public static MvcHtmlString DrawEntityTypesWithLink(this HtmlHelper helper, IList<EntityTypeBase> entityList, string type)
        {
            var links = new List<string>();
            
            foreach (var entity in entityList)
            {
                MvcHtmlString link = new MvcHtmlString("");
                switch (type.ToLower())
                {
                    case "folder":
                        link = helper.ActionLink(entity.Code, "Show", "FolderTypes", new { area = "Document", id = entity.Id }, null);
                        break;
                    case "container":
                        link = helper.ActionLink(entity.Code, "Show", "ContainerTypes", new { area = "Archivo", id = entity.Id }, null);
                        break;
                    case "document":
                        link = helper.ActionLink(entity.Code, "Show", "DocumentTypes", new { area = "Document", id = entity.Id }, null);
                        break;
                    case "casefolder":
                        link = helper.ActionLink(entity.Code, "Show", "CaseFolderTypes", new { area = "Document", id = entity.Id }, null);
                        break;
                    case "article":
                        link = helper.ActionLink(entity.Code, "Show", "ArticleTypes", new { area = "News", id = entity.Id }, null);
                        break;
                    case "organization":
                        link = helper.ActionLink(entity.Code, "Show", "OrganizationTypes", new { id = entity.Id }, null);
                        break;
                    case "webpage":
                        link = helper.ActionLink(entity.Code, "Show", "WebPageTypes", new { area = "News", id = entity.Id }, null);
                        break;
                    case "service":
                        link = helper.ActionLink(entity.Code, "Show", "ServiceTypes", new { area = "Archivo", id = entity.Id }, null);
                        break;
                    case "user":
                        link = helper.ActionLink(entity.Code, "Show", "UserTypes", new { id = entity.Id }, null);
                        break;
                }
                links.Add(string.Format("{0} [{1}]", entity.Name.SingleString, link));
            }
            return new MvcHtmlString(string.Join(", ",links));
        }
    }
}
