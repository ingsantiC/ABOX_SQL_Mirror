using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;

namespace Adapting.Document.Models
{
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Web.Settings;
    using Adapting.Document.Domain;
    using Adapting.Document.Serializers;
    using Adapting.Document.Services;
    using Adapting.Document.Utils;
    using Adapting.Network.Helpers;

    public class TrdVersionViewModel : FormViewModel<TrdVersion, Guid>
    {
        private IDocumentService _documentService;
        private IDocumentService DocumentService
        {
            get
            {
                return _documentService ??
                       (_documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private IUserService _userService;

        private IUserService UserService
        {
            get
            {
                return _userService ??
                       (_userService = ServiceLocator.Current.GetInstance<IUserService>());
            }
        }

        public IEnumerable<TrdVersion> TrdVersions { get; set; }
        public ListInfo ListInfo { get; set; }
        public string FormAction { get; set; }
        public string[] Cultures { get; set; }
        public List<ChangeSerializer> ListChanges { get; set; }
        public List<EntityTypeBase> EntityTypes { get; set; }
        public List<EntityTypeBase> RootTypes { get; set; }
        public List<Structure> LoadStructure { get; set; }

        public Guid Id { get; set; }
        public string VersionType { get; set; }
        public string VersionLabel { get; set; }
        public bool MajorVersion { get; set; }
        public HttpPostedFileBase ImageChanges { get; set; }
        public HttpPostedFileBase ImageInitialValue { get; set; }
        public HttpPostedFileBase OrganizationalChange { get; set; }
        public string ChangesCsv { get; set; }
        public string OrganizationalChangeCsv { get; set; }

        public DateTime? StartDatePeriod { get; set; }
        public DateTime? EndDatePeriod { get; set; }
        public DateTime? ApprovalDate { get; set; }

        public override bool IsNew()
        {
            return Id == Guid.Empty;
        }

        public override void Validate(Controller controller)
        {
            if (string.IsNullOrEmpty(this.Item.Name))
            {
                controller.ModelState.AddModelError("name", controller.S("NotEmpty", "Core"));
            }

            if (string.IsNullOrEmpty(this.Item.Description))
            {
                controller.ModelState.AddModelError("description", controller.S("NotEmpty", "Core"));
            }

            if (!this.Item.IsHistoricalPeriod && IsNew() && this.ImageChanges == null && this.ImageInitialValue == null && this.OrganizationalChange == null)
            {
                controller.ModelState.AddModelError("ImageChanges", string.Format("{0} ({1},{2},{3})", controller.S("CompulsoryFile", "Core"), controller.S("trd", "TRD"), controller.S("Actions", "Core"), controller.S("Structure", "Core")));
            }

            if (this.ImageChanges != null && this.ImageChanges.ContentLength > 0 && !Common.Validation.ValidationHelpers.IsSupportedExtension(this.ImageChanges.FileName, new string[1] { "csv" }))
            {
                controller.ModelState.AddModelError("ImageChanges", controller.S("UnSupportedExtension", "Core", ListExtensions.ToString(GlobalSettings.Current.NotSupportedMimeTypes)));
            }

            if (this.ImageInitialValue != null && this.ImageInitialValue.ContentLength > 0 && !Common.Validation.ValidationHelpers.IsSupportedExtension(this.ImageInitialValue.FileName, new string[1] { "xml" }))
            {
                controller.ModelState.AddModelError("ImageInitialValue", controller.S("UnSupportedExtension", "Core", ListExtensions.ToString(GlobalSettings.Current.NotSupportedMimeTypes)));
            }

            if (this.OrganizationalChange != null && this.OrganizationalChange.ContentLength > 0 && !Common.Validation.ValidationHelpers.IsSupportedExtension(this.OrganizationalChange.FileName, new string[1] { "csv" }))
            {
                controller.ModelState.AddModelError("OrganizationalChange", controller.S("UnSupportedExtension", "Core", ListExtensions.ToString(GlobalSettings.Current.NotSupportedMimeTypes)));
            }

            if (this.ImageChanges != null && this.ImageChanges.ContentLength > 0)
            {
                var objChanges = ToolsTrdVersion.DeserializeCsv(this.ImageChanges);

                if (objChanges.Count >= 1)
                {
                    ChangesCsv = ToolsTrdVersion.SerializeToString(objChanges);

                    ValidateCustomer(controller, objChanges, "ImageChanges");
                }
                else
                {
                    controller.ModelState.AddModelError("ImageChanges", controller.S("ActionFileError", "Core"));
                }

                ListChanges = objChanges;
            }

            if (this.OrganizationalChange != null && this.OrganizationalChange.ContentLength > 0)
            {
                var objChanges = ToolsTrdVersion.DeserializeCsv(this.OrganizationalChange);

                if (objChanges.Count >= 1)
                {
                    OrganizationalChangeCsv = ToolsTrdVersion.SerializeToString(objChanges);

                    ValidateCustomer(controller, objChanges, "OrganizationalChange", true);
                }
                else
                {
                    controller.ModelState.AddModelError("OrganizationalChange", controller.S("ActionFileError", "Core"));
                }

                ListChanges = objChanges;
            }

            if (this.VersionType == "manual")
            {
                if (string.IsNullOrEmpty(VersionLabel))
                {
                    controller.ModelState.AddModelError("version", controller.S("EmptyVersion", "TrdVersion"));
                }
                else
                {
                    var trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>();
                    var result = trdVersionService.ValidateVersion(VersionLabel);

                    if (!result.IsSuccess)
                    {
                        controller.ModelState.AddModelError("version", controller.S(string.Format("{0}", result.Message), "TrdVersion"));
                    }
                }
            }
        }

        public void ValidateCustomer(Controller controller, List<ChangeSerializer> changes, string key = "", bool isOrgChange = false)
        {
            foreach (var change in changes)
            {
                var fortmatEntity = string.IsNullOrEmpty(change.Entity) ? string.Empty : $"({change.Entity})";

                if (!isOrgChange)
                {
                    if (string.IsNullOrEmpty(change.Entity))
                    {
                        controller.ModelState.AddModelError(key, string.Format(" Entity: {0}", controller.S("NotEmpty", "Core")));
                    }
                }
                else
                {
                    change.Entity = "Organization";
                }

                if (string.IsNullOrEmpty(change.Action))
                {
                    controller.ModelState.AddModelError(key, string.Format("{1} Action: {0}", controller.S("NotEmpty", "Core"), fortmatEntity));
                }

                if (change.Action.ToLower() == "create")
                {
                    if (string.IsNullOrEmpty(change.Name))
                    {
                        controller.ModelState.AddModelError(key, string.Format("{1} Name: {0}", controller.S("NotEmpty", "Core"), fortmatEntity));
                    }

                    if ((change.Entity.ToLower() == "documentmodel" || isOrgChange) && string.IsNullOrEmpty(change.Type))
                    {
                        controller.ModelState.AddModelError(key, string.Format("{1} Type: {0}", controller.S("NotEmpty", "Core"), fortmatEntity));
                    }
                    else if (change.Entity.ToLower() == "documentmodel" || isOrgChange)
                    {
                        var findType = false;

                        if (isOrgChange)
                        {
                            findType = UserService.GetOrganizationType(change.Type) != null;
                        }
                        else
                        {
                            findType = DocumentService.GetFolderType(change.Type) != null;
                        }

                        if (!findType)
                        {
                            controller.ModelState.AddModelError(key, string.Format("{1} Type: {2} {0}", controller.S("NoResultsFound", "Core"), fortmatEntity, change.Type));
                        }
                    }

                    if (string.IsNullOrEmpty(change.Parent))
                    {
                        controller.ModelState.AddModelError(key, string.Format("{1} Parent: {0}", controller.S("NotEmpty", "Core"), fortmatEntity));
                    }
                    else
                    {
                        ValidateParent(controller, key, change, changes, true);
                    }

                    ValidateNewCode(controller, key, change);

                    if (!string.IsNullOrEmpty(change.FolderDefault))
                    {
                        if (!ValidateCode(change.FolderDefault, "folder"))
                        {
                            controller.ModelState.AddModelError(key, string.Format("{1} FolderDefault: {2} {0}", controller.S("NoResultsFound", "Core"), fortmatEntity, change.FolderDefault));
                        }
                    }
                }

                if (change.Action.ToLower() == "update" || change.Action.ToLower() == "delete")
                {
                    if (string.IsNullOrEmpty(change.Code))
                    {
                        controller.ModelState.AddModelError(key, string.Format("{1} Code: {0}", controller.S("NotEmpty", "Core"), fortmatEntity));
                    }
                    else
                    {
                        ValidateIfCodeOldExists(controller, key, change.Code, change.Entity);
                    }
                }

                if (change.Action.ToLower() == "update")
                {
                    if (!string.IsNullOrEmpty(change.NewCode))
                    {
                        ValidateNewCode(controller, key, change);
                    }

                    ValidateParent(controller, key, change, changes);
                }
            }
        }

        private void ValidateNewCode(Controller controller, string key, ChangeSerializer change)
        {
            var fortmatEntity = string.IsNullOrEmpty(change.Entity) ? string.Empty : $"({change.Entity})";

            if (string.IsNullOrEmpty(change.NewCode))
            {
                controller.ModelState.AddModelError(key, string.Format("{1} NewCode: {0}", controller.S("NotEmpty", "Core"), fortmatEntity));
            }
            else
            {
                if (change.Entity.ToLower() == "documentmodel")
                {
                    var entities = new string[] { "folder", "documenttype", "casefoldertype" };

                    foreach (var entity in entities)
                    {
                        fortmatEntity = $"({entity})";

                        if (ValidateCode(change.NewCode, entity))
                        {
                            controller.ModelState.AddModelError(key, string.Format("DocumentModel:{1} NewCode: {0}", controller.S("CodeEntity", "Messages", new[] { change.NewCode }), fortmatEntity));
                        }
                    }
                }
                else
                {
                    if (ValidateCode(change.NewCode, change.Entity))
                    {
                        controller.ModelState.AddModelError(key, string.Format("{1} NewCode: {0}", controller.S("CodeEntity", "Messages", new[] { change.NewCode }), fortmatEntity));
                    }
                }
            }
        }

        private bool checkIfThereIsActionToCreateParent(List<ChangeSerializer> changes, ChangeSerializer current, bool isNew = false)
        {
            int currentPosition;

            if (isNew)
            {
                currentPosition = changes.FindIndex(change => change.Action == current.Action
                    && change.NewCode == current.NewCode
                    && change.Parent == current.Parent);
            }
            else
            {
                currentPosition = changes.FindIndex(change => change.Action == current.Action
                    && change.Code == current.Code
                    && change.NewCode == current.NewCode
                    && change.Parent == current.Parent);
            }

            int positionParent = changes.FindIndex(change => change.Action.ToLower() == "create"
                    && change.NewCode.ToLower() == current.Parent.ToLower());

            if (positionParent < 0)
            {
                return false;
            }

            return positionParent < currentPosition;
        }

        private void ValidateIfCodeOldExists(Controller controller, string key, string code, string entity)
        {
            var fortmatEntity = string.IsNullOrEmpty(entity) ? string.Empty : $"({entity})";

            if (entity.ToLower() == "documentmodel")
            {
                var entities = new string[] { "folder", "documenttype", "casefoldertype" };

                foreach (var item in entities)
                {
                    fortmatEntity = $"({item})";

                    if (!ValidateCode(code, item))
                    {
                        controller.ModelState.AddModelError(key, string.Format("DocumentModel: {1} Code: {2} {0}", controller.S("NoResultsFound", "Core"), fortmatEntity, code));
                    }
                }
            }
            else
            {
                if (!ValidateCode(code, entity))
                {
                    controller.ModelState.AddModelError(key, string.Format("{1} Code: {2} {0}", controller.S("NoResultsFound", "Core"), fortmatEntity, code));
                }
            }
        }

        private void ValidateParent(Controller controller, string key, ChangeSerializer change, List<ChangeSerializer> changes, bool isCreate = false)
        {
            var validation = isCreate ? isCreate : !string.IsNullOrEmpty(change.Parent);
            var fortmatEntity = string.IsNullOrEmpty(change.Entity) ? string.Empty : $"({change.Entity})";

            if (validation)
            {
                if (change.Entity.ToLower() == "documentmodel")
                {
                    var entities = new string[] { "folder", "documenttype", "casefoldertype" };

                    foreach (var item in entities)
                    {
                        fortmatEntity = $"({item})";

                        if (!ValidateCode(change.Parent, item))
                        {
                            if (!checkIfThereIsActionToCreateParent(changes, change, isCreate))
                            {
                                controller.ModelState.AddModelError(key, string.Format("DocumentModel:{1} Parent: {2} {0}", controller.S("NoResultsFound", "Core"), fortmatEntity, change.Parent));
                            }
                        }
                    }
                }
                else
                {
                    if (!ValidateCode(change.Parent, change.Entity))
                    {
                        if (!checkIfThereIsActionToCreateParent(changes, change, isCreate))
                        {
                            controller.ModelState.AddModelError(key, string.Format("{1} Parent: {2} {0}", controller.S("NoResultsFound", "Core"), fortmatEntity, change.Parent));
                        }
                    }
                }
            }
        }

        private bool ValidateCode(string code, string entity)
        {
            bool result = false;

            switch(entity.ToLower())
            {
                case "documenttype":
                    result = DocumentService.ExistDocumentType(code);
                    break;
                case "casefoldertype":
                    result = DocumentService.ExistCaseFolderType(code);
                    break;
                case "folder":
                    result = DocumentService.ExistFolder(code);
                    break;
                case "organization":
                    result = UserService.ExistOrganization(code);
                    break;
            }

            return result;
        }

        public override void UpdateItem(TrdVersion item)
        {
            item.Name = this.Item.Name;
            item.Description = this.Item.Description;
            item.Creator = this.Item.Creator;
            item.Validator = this.Item.Validator;
            item.IsHistoricalPeriod = this.Item.IsHistoricalPeriod;
            item.StartDatePeriod = this.Item.StartDatePeriod;
            item.EndDatePeriod = this.Item.EndDatePeriod;
            item.ApprovedBy = this.Item.ApprovedBy;
            item.ApprovalDate = this.Item.ApprovalDate;
        }
    }
}
