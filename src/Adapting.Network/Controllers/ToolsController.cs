using System.Collections.Generic;
using Adapting.Core.Web.Extensions;

namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Linq;
    using Microsoft.Practices.ServiceLocation;
    using Network.Models;
    using System.Web.Mvc;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Models;
    using Services;
    using Common.Attributes;
    using System.Threading.Tasks;
    using System.Threading;
    using Adapting.Common.Exceptions;
    using System.Configuration;

    [Area("Network")]
    [ManagesEntity("Tools")]
    public class ToolsController : BaseController<ToolsViewModel>
    {
        private readonly ISearchService searchService;
        private readonly IAuthorizationService authorizationService;
        private readonly IContentService contentsService;

        public ToolsController(ISearchService searchService, IAuthorizationService authorizationService, IContentService contentsService)
        {
            this.searchService = searchService;
            this.authorizationService = authorizationService;
            this.contentsService = contentsService;
        }

        /// <summary>
        /// Reconstruye todos los índices de Lucene de los datos almacenados en la aplicación.
        /// </summary>
        /// <returns>La vista seleccionada.</returns>
        [RequiresPermission("View")]
        public ActionResult RebuildIndexes()
        {
            var now = DateTime.Now;
            
            var result = searchService.RebuildIndexes();

            ViewData["result"] = result;
            ViewData["totalTime"] = DateTime.Now.Subtract(now).TotalSeconds;

            return View("RebuildIndexes", new BaseViewModel());
        }

        /// <summary>
        /// Reconstruye todos los índices de Lucene de los datos almacenados en la aplicación.
        /// </summary>
        /// <returns>La vista seleccionada.</returns>
        [RequiresPermission("View")]
        public ActionResult RebuildIndexesEntity(string entidad)
        {
            searchService.RebuildIndexes(entidad, 1, 1);
            return Json(entidad);
        }

        /// <summary>
        /// Reconstruye todos los índices de Lucene de los datos almacenados en la aplicación.
        /// </summary>
        /// <returns>La vista seleccionada.</returns>
        [RequiresPermission("View")]
        public ActionResult RebuildIndexesEntityBatch(string entidad, int maxRows, int startIndex, int numberOfIndex)
        {
            searchService.RebuildIndexes(entidad, maxRows, startIndex, numberOfIndex);
            return Json(entidad, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Reconstruye todos los índices de Lucene de los datos almacenados en la aplicación.
        /// </summary>
        /// <returns>La vista seleccionada.</returns>
        [RequiresPermission("View")]
        public ActionResult RebuildDocuments(int maxRows, int startIndex, int numberOfIndex)
        {
            var result = searchService.RebuildDocuments(maxRows, startIndex, numberOfIndex);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Reconstruye todos los índices de Lucene de los datos almacenados en la aplicación.
        /// </summary>
        /// <returns>La vista seleccionada.</returns>
        [RequiresPermission("View")]
        public ActionResult RebuildDocumentsWithDate(int maxRows, int startIndex, int numberOfIndex, string from, string to)
        {
            DateTime dtFrom;
            DateTime toFrom;

            object result;

            if (DateTime.TryParse(from, out dtFrom))
            {
                if(DateTime.TryParse(to, out toFrom))
                {
                    result = searchService.RebuildDocuments(maxRows, startIndex, numberOfIndex, dtFrom, toFrom);
                }else
                {
                    result = searchService.RebuildDocuments(maxRows, startIndex, numberOfIndex);
                }
            }else
            {
                result = searchService.RebuildDocuments(maxRows, startIndex, numberOfIndex);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Reconstruye todos los índices de Lucene de los datos almacenados en la aplicación.
        /// </summary>
        /// <returns>La vista seleccionada.</returns>
        [RequiresPermission("View")]
        public ActionResult RebuildEntityWithDate(int maxRows, int startIndex, int numberOfIndex, string from, string to, string entity, bool dateFieldCreated)
        {
            DateTime dtFrom;
            DateTime toFrom;

            object result;

            if (entity.ToLower().Equals("casefolder")) entity = "CaseFolder";
            if (entity.ToLower().Equals("document")) entity = "Document";

            if (DateTime.TryParse(from, out dtFrom))
            {
                if (DateTime.TryParse(to, out toFrom))
                {
                    if (dateFieldCreated)
                    {
                        result = searchService.RebuildEntity(maxRows, startIndex, entity, numberOfIndex, dtFrom, toFrom, "DateCreated");
                    }
                    else
                    {
                        result = searchService.RebuildEntity(maxRows, startIndex, entity, numberOfIndex, dtFrom, toFrom, "DateModified");
                    }
                }
                else
                {
                    result = searchService.RebuildEntity(maxRows, startIndex, entity, numberOfIndex);
                }
            }
            else
            {
                result = searchService.RebuildEntity(maxRows, startIndex, entity, numberOfIndex);
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        /// <summary>
        /// Reconstruye todos los índices de Lucene de los datos almacenados en la aplicación.
        /// </summary>
        /// <returns>La vista seleccionada.</returns>
        [RequiresPermission("View")]
        public ActionResult RebuildEntity(int maxRows, int startIndex, int numberOfIndex, string entity)
        {
            if (entity.ToLower().Equals("casefolder")) entity = "CaseFolder";
            
            var result = searchService.RebuildEntity(maxRows, startIndex, entity, numberOfIndex);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        public ActionResult Progress(string entidad)
        {
            var result = new List<object>();

            var rebuildIndexProgress = searchService.RebuildIndexesProgress(entidad);

            result.Add(
               new
               {
                   currentNumBatch = rebuildIndexProgress.CurrentNumBatch,
                   totalNumBatch = rebuildIndexProgress.TotalNumBatch,
                   currentNumItem = rebuildIndexProgress.CurrentNumItem,
                   totalNumItems = rebuildIndexProgress.TotalNumItems,
                   percentage = rebuildIndexProgress.Percentage,
                   error = rebuildIndexProgress.Error,
                   messageError = rebuildIndexProgress.MessageError,
                   hasTotal = rebuildIndexProgress.HasTotal,
                   elapsedSecondsInBatch = rebuildIndexProgress.ElapsedSecondsInLastBatch,
                   elapsedTotalSeconds = rebuildIndexProgress.ElapsedTotalSeconds,
                   elapsedTimeInLastBatch = rebuildIndexProgress.ElapsedTimeInLastBatch,
                   elapsedTotalTime = rebuildIndexProgress.ElapsedTotalTime,
                   isOver = rebuildIndexProgress.IsOver
               }
           );

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult ConfirmRebuildIndexes()
        {
            if (!HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser))
            {
                return this.RedirectToAction("Authorization", "Errors", new { area = string.Empty });
            }

            var model = new ToolsViewModel
                            {
                                EntitiesTypes = searchService.GetEntitiesTypesLucene()
                            };
            return View("ConfirmRebuildIndexes", model);
        }

        [IsVisible]
        [RequiresPermission("")]
        public ActionResult Performance()
        {
            if (!(HttpContext.User.IsInRole(Role.Admin) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser)))
            {
                throw new UnauthorizedAccessException(this.Resource("Messages, UnauthorizedContent"));
            }

            var model = new ToolsViewModel
            {
                PageInfo = new PageInfo
                                 {                                     
                                     Title = this.Resource("Core, Maintenance"),
                                     Header = this.Resource("Core, Maintenance"),
                                     HeaderActive = true
                                 }
            };
            return View("Performance", model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult RebuildPermissions()
        {
            var rootContents = (from c in contentsService.FindAllContents() where c.Parent == null select c);

            foreach (var content in rootContents)
            {
                authorizationService.DeletePermissionCache(content);
                authorizationService.DeleteHierarchie(content, false);
                authorizationService.RebuildHierarchie(content);
                authorizationService.RebuildPermissionCache(content);

                contentsService.SaveContent(content);
            }

            return new ContentResult {Content = "OK", ContentType = "text/plain"};
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult RebuildContentHierarchy(string id, bool recursive)
        {
            return RebuildContentHierarchyAction(id, recursive);
        }

        private ActionResult RebuildContentHierarchyAction(string id, bool recursive)
        {
            StaticContent content;

            if (!id.IsGuid())
            {
                content = (from c in contentsService.FindAllContents() where c.Code == id select c).SingleOrDefault();
            }
            else
            {
                var guidId = new Guid(id);

                content = (from c in contentsService.FindAllContents() where c.Id == guidId select c).SingleOrDefault();
            }

            int count = 0;

            if (content != null)
            {

                count = RebuildHierarchy(content, recursive, count);

            }
            else
            {
                return new ContentResult { Content = "Error, no se ha encontrado ningún contenido con ese código", ContentType = "text/plain" };
            }

            if (recursive)
            {
                return new ContentResult { Content = string.Format("Jerarquía de contenidos reconstruida con éxito para el contenido {0} y sus {1} hijos", content.Name, count), ContentType = "text/plain" };

            }
            return new ContentResult { Content = string.Format("Jerarquía de contenidos reconstruida con éxito para el contenido {0}", content.Name), ContentType = "text/plain" };
        }

        private int RebuildHierarchy(StaticContent content, bool recursive, int count, List<Guid> parents = null)
        {
            var childCount = contentsService.FindAllContents().Count(x => x.Parent == content);

            var parentsCloned = new List<Guid>();

            if (childCount > 0)
            {
                if (parents == null)
                {
                    parents = new List<Guid>();
                    var parent = content.Parent;
                    while (parent != null)
                    {
                        parents.Add(parent.Id);
                        parent = parent.Parent;
                    }
                }

                parentsCloned = parents.Select(item => item).ToList();
                if (content.GetType().Name.ToLower() == "casefolder" || content.GetType().Name.ToLower() == "folder")
                    parentsCloned.Add(content.Id);

                authorizationService.DeleteAndCreateHierarchies(content, recursive, parentsCloned);
            }
            else
            {
                authorizationService.DeleteHierarchie(content, false, true);
                authorizationService.RebuildHierarchie(content);
                authorizationService.RebuildPermissionCache(content);
            }
            
            count++;

                var childs = contentsService.FindAllContents().Where(x => x.Parent == content);

                foreach (var child in childs)
                {
                    if (child.GetType().Name.ToLower() == "casefolder" || (recursive && child.GetType().Name.ToLower() == "folder"))
                    {
                        count = RebuildHierarchy(child, recursive, count, parentsCloned);
                    }
                }

            return count;
        }

        [IsVisible]
        [RequiresPermission("")]
        public ActionResult RebuildContentPermission(string id, bool json = false, bool continueJob = false)
        {
            if (!(HttpContext.User.IsInRole(Role.Admin) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser)))
            {
                throw new UnauthorizedAccessException(this.Resource("Messages, UnauthorizedContent"));
            }

            StaticContent content = null;

            var contentsRebuilded = 0;
            object resultLots = null;

            if (Guid.TryParse(id, out var guidId))
            {
                content = contentsService.GetContent(guidId);
            }
            else
            {
                content = contentsService.GetContentByCode(id);
            }

            if (content != null)
            {
                if (continueJob)
                {
                    resultLots = authorizationService.RebuildBatchPermissions(content);
                }
                else
                {
                    var isFolder = content.GetType().Name.ToLower() == "casefolder" || content.GetType().Name.ToLower() == "folder";
                    var contents = contentsService.FindContentsByCode(content.Code);
                    foreach (var contentVersion in contents)
                    {
                        if (isFolder) { authorizationService.DeletePermissionCacheOnlyContent(contentVersion); } else { authorizationService.DeletePermissionCache(contentVersion); }
                        authorizationService.DeleteHierarchie(contentVersion, false);
                        authorizationService.RebuildHierarchie(contentVersion);
                        if (isFolder) { authorizationService.RebuildPermissionCacheOnlyContent(contentVersion); } else { contentsRebuilded += authorizationService.RebuildPermissionCache(contentVersion, true); }

                        contentsService.SaveContent(contentVersion);
                        searchService.SimpleRebuildIndexs("RebuildPermissions", new object[] { contentVersion }, 1, 1);
                    }

                    if (isFolder)
                    {
                        authorizationService.GenerateXMLToRebuildBatchPermissions(content);
                        return Json(true, JsonRequestBehavior.AllowGet);
                    }
                }
            } else
            {
                return Json(new { text = "Error, no se ha encontrado ningún contenido con ese código.", completed = true }, JsonRequestBehavior.AllowGet);
            }

            if (resultLots != null)
            {
                return Json(resultLots, JsonRequestBehavior.AllowGet);
            }

            if (json)
            {
                return Json(new { text = "Se han recalculado " + contentsRebuilded + " contenidos.", completed = true }, JsonRequestBehavior.AllowGet);
            }
            return new ContentResult{Content = "Cache de permisos reconstruida con éxito", ContentType = "text/plain"};
        }

        [IsVisible]
        [RequiresPermission("")]
        public ActionResult validateXMLRebuildPermission(string id)
        {
            if (!(HttpContext.User.IsInRole(Role.Admin) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser)))
            {
                throw new UnauthorizedAccessException(this.Resource("Messages, UnauthorizedContent"));
            }

            List<StaticContent> contents;

            if (!id.IsGuid())
            {
                List<StaticContent> contentList = contentsService.FindAllContents().Where(x => x.Code == id).ToList();
                var folders = contentList.FindAll(x => x.GetType().Name.ToLower() != "document");
                contents = folders;
            }
            else
            {
                var guidId = new Guid(id);
                contents = (from c in contentsService.FindAllContents() where c.Id == guidId && c.GetType().Name.ToLower() != "document" select c).ToList();
            }

            if (!contents.Any()) return Json(false, JsonRequestBehavior.AllowGet);

            var uncPath = ConfigurationManager.AppSettings["UNCDataPath"];
            var path = string.Empty;
            const string directory = "Logs\\RebuildPermissions";
            if (!string.IsNullOrEmpty(uncPath))
            {
                path = System.IO.Path.Combine(uncPath, directory);
            }
            else
            {
                var dataPath = ConfigurationManager.AppSettings["dataPath"];

                if (!string.IsNullOrEmpty(dataPath))
                {
                    path = System.IO.Path.Combine(dataPath.Replace('/', '\\').Replace("~\\", HttpContext.Request.PhysicalApplicationPath), directory);
                }
            }

            foreach (var content in contents)
            {
                string ruta = System.IO.Path.Combine(path, content.Id.ToString());
                System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(ruta);
                if (System.IO.Directory.Exists(ruta))
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(false, JsonRequestBehavior.AllowGet);
        }
    }
}
