namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Providers;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Domain;
    using Models;
    using Services;

    [Area("Document")]
    [ManagesEntity("PermissionReport")]
    public class PermissionReportController : BaseController<PermissionReportModel>
    {
        public IUserService UserService { get; set; }
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentsService { get; set; }
        public IAuthorizationService AuthorizationService { get; set; }

        [RequiresPermission("Report")]
        public ActionResult SelectEntity(PermissionReportModel model)
        {

            return View("SelectEntity", model);
        }

        [IsVisible]
        [RequiresPermission("Report")]
        public ActionResult Report(PermissionReportModel model)
        {

            model.Validate(this);

            if (this.ModelState.IsValid)
            {
                var rootFolders = this.DocumentService.FindAllRootFolders();

                model.RootFolders = new List<INode>();

                foreach (var folder in rootFolders)
                {
                    model.RootFolders.Add(folder);
                }

                return View("Report", model);
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");


            return RedirectToAction("SelectEntity",
                                    new
                                        {
                                            selectedEntityName = model.SelectedEntityName,
                                            selectedEntityId =
                                        model.SelectedEntity != null ? model.SelectedEntity.Id.ToString() : string.Empty
                                        });

        }

        [RequiresPermission("Report")]
        public JsonResult GetChildContentsPermissionsReport(string root, string entityName, string entityId)
        {
            var result = new List<object>();

            var id = new Guid(root);

            if (id != Guid.Empty)
            {
                if (!string.IsNullOrEmpty(entityName))
                {
                    var entity = EntityRegistry.GetType(entityName);


                    if (entity != null)
                    {
                        Guid idEntity;
                        var permissionType = ContentPermissionLevel.None;

                        var folder = DocumentService.GetFolder(id);

                        var subFolders = ContentsService.GetChildren(folder, typeof(Folder));

                        foreach (var childContent in subFolders)
                        {
                            if (Guid.TryParse(entityId, out idEntity))
                            {

                                if (entity.IsAssignableFrom(typeof(User)))
                                {
                                    permissionType = AuthorizationService.GetPermissionLevel(UserService.GetUser(idEntity), childContent);
                                }

                                if (entity.IsAssignableFrom(typeof(Organization)))
                                {
                                    permissionType = AuthorizationService.GetPermissionLevel(UserService.GetOrganization(idEntity), childContent);
                                }

                                if (entity.IsAssignableFrom(typeof(Role)))
                                {
                                    permissionType = AuthorizationService.GetPermissionLevel(UserService.GetRole(idEntity), childContent);

                                }

                                var childFolder = childContent.GetType() == typeof(CaseFolder)
                                                      ? childContent as CaseFolder
                                                      : childContent as Folder;

                                var numChildren = ContentsService.CountChildren(childFolder, typeof(Folder));

                                result.Add(new
                                               {
                                                   text = childFolder.Name,
                                                   expanded = false,
                                                   hasChildren = numChildren > 0,
                                                   id = childFolder.Id,
                                                   classes = Enum.GetName(typeof(ContentPermissionLevel), permissionType)
                                               }
                                    );
                            }

                        }
                    }
                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);

        }
    }
}
