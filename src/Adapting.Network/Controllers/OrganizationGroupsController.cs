namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;

    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Models.Membership;

    [Area("Core")]
    [ManagesEntity("OrganizationGroup")]
    public class OrganizationGroupsController : CommonController<OrganizationGroup, Guid, OrganizationGroupListViewModel, OrganizationGroupFormViewModel>
    {
        public IUserService UserService { get; set; }

        protected override void OnList(OrganizationGroupListViewModel model)
        {
            model.ListInfo.SetDefaults("DateModified", true);

            model.Items = UserService.FindAllOrganizationGroups();

        }

        protected override IViewFilter<OrganizationGroup> BindFilter()
        {
            var filter = new OrganizationGroupsFilter();

            UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(OrganizationGroupListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(OrganizationGroupListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override OrganizationGroup LoadItem(OrganizationGroupFormViewModel model)
        {
            OrganizationGroup organizationGroup;

            if (!string.IsNullOrEmpty(model.Code))
            {
                organizationGroup = UserService.GetOrganizationGroup(model.Code);
                model.Id = organizationGroup.Id;
            }
            else
            {
                organizationGroup = UserService.GetOrganizationGroup(model.Id);
            }

            return organizationGroup;
        }

        protected override void LoadFormModelData(OrganizationGroupFormViewModel model)
        {
            
        }

        protected override void OnNew(OrganizationGroupFormViewModel model)
        {
            
        }

        protected override void OnEdit(OrganizationGroupFormViewModel model)
        {
            
        }

        protected override void OnSave(OrganizationGroupFormViewModel model, OrganizationGroup item)
        {
            UserService.SaveOrganizationGroup(item);
        }

        protected override void OnDelete(OrganizationGroupFormViewModel model, OrganizationGroup item)
        {
            try
            {
                UserService.DeleteOrganizationGroup(item);

                TempData[MessageType.Success] = this.Resource("Core, DeleteSuccess");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(OrganizationGroupFormViewModel model)
        {
           
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code,string oldCode)
        {
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(false);
                }
            }

            return Json(UserService.GetOrganizationGroup(code) == null);
        }

        protected override IList<ListAction> GetFormActions(OrganizationGroupFormViewModel model)
        {
            var actions = new List<ListAction>();


            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "OrganizationGroup_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new {Id = model.Item.Id}));
            }

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "OrganizationGroup_Delete" }))
            {
            actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }


            return actions;
        }

        protected override ListAction GetCancelAction(OrganizationGroupFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { });
        }

        protected override IList<RelatedAction> GetFormRightTabs(OrganizationGroupFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(OrganizationGroupFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(OrganizationGroupFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override bool OnMultipleDelete(OrganizationGroupListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    UserService.DeleteOrganizationGroup(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }
    }
}
