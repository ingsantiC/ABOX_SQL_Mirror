namespace Adapting.Network.Controllers
{
    using Adapting.Common.Attributes;
    using Adapting.Common.Interfaces;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.ActionFilters;
    using Adapting.Core.Web.Controllers;
    using Adapting.Core.Web.Events;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Network.Models;
    using Adapting.Network.Models.Membership;
    using Adapting.Network.Web.Models.Membership;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [Area("Network")]
    [ManagesEntity("Organization")]
    public class OrganizationsHistoryController : CommonController<Organization, Guid, OrganizationListViewModel, OrganizationsHistoryFormViewModel>
    {
        public IUserService UserService { get; set; }
        public IContentService ContentsService { get; set; }
        protected override IViewFilter<Organization> BindFilter()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetButtonActions()
        {
            throw new NotImplementedException();
        }

        protected override ListAction GetCancelAction(OrganizationsHistoryFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { Controller = "Organizations", area = "Network" });
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetFormActions(OrganizationsHistoryFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Organization_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id, Controller = "Organizations", area = "Network" }));
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id, Controller = "Organizations", area = "Network" }));

            }

            return actions;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(OrganizationsHistoryFormViewModel model)
        {
            var urlBasicData = this.Url.Action("Show", "Organizations", new { Id = model.Id });

            var basicDataAction = new RelatedAction(this.Resource("Core, BasicData"), urlBasicData, string.Empty);

            var relatedActions = new List<RelatedAction> { basicDataAction };

            var urlMetaData = string.Format("{0}/{1}#tabMetadata", this.Url.Action("Show", "Users"), model.Code);

            var metaDataAction = new RelatedAction(this.Resource("Core, Metadatas"), urlMetaData, string.Empty);

            relatedActions.Add(metaDataAction);

            return relatedActions;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(OrganizationsHistoryFormViewModel model)
        {
            var actions = new List<RelatedAction>
                              {
                                  new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print"),
                                  new RelatedAction(this.Resource("Core, NewEntity", this.Resource("Core, User")), Url.Action("New", "Users", new { area = "Network", hOrganizations = model.Id}), "newUser"),
                                  new RelatedAction(this.Resource("Core, NewEntity", this.Resource("Core, OrganizationGroup")), this.Url.Action("New","OrganizationGroups",new {Id=model.Item.Id}),"newOrganizationGroup"),
                                  new RelatedAction(this.Resource("Core, ChangeEntity", new object[] { this.Resource("Core, OrganizationType").ToLower() }),
                                      this.Url.Action("EditOrganizationType","Organizations",new {Id=model.Item.Id}),"doctype"),
                                  //new RelatedAction(this.Resource("Document, CreateFolderHierarchy"), this.Url.Action("CreateFoldersForOrganizatios", "Folders", new { area = "Document", organizationId = model.Id }),new {Class="CreateFolder"}, "folder_small")                                  
                              };

            // Punto de extensión para añadir nuevas acciones
            ContentsService.BeforeShowFormRelatedActionsEvent(model.Item, new FormActionsEventArgs { Actions = actions, Controller = this });

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        protected override PageInfo GetPageInfo(OrganizationsHistoryFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.Item.Id == Guid.Empty
                                       ?
                                           string.Format("{0} : {1}", this.Resource("Core, Organization"), this.Resource("Core, New"))
                                       :
                                           string.Format("{0},{1}", this.Resource("Core, Organization"), model.Item.Name),
                Header = this.Resource("Core, Network"),
                SubHeader = this.Resource("Core, Organization")
            };
        }
        protected override IList<RelatedAction> GetFormRightTabs(OrganizationsHistoryFormViewModel model)
        {
            var listActions = new List<RelatedAction>();

            listActions.Add(new RelatedAction(this.Resource("Document, History"), this.Url.Action("Show", "OrganizationsHistory", new { Id = model.Id, version = "" }), new { Id = "UserHistory", Class = "selected" }, string.Empty));

            return listActions;
        }

        protected override IList<RelatedAction> GetListLeftTabs(OrganizationListViewModel model)
        {
            var list = new List<RelatedAction>();
            return list;
        }

        protected override IList<RelatedAction> GetListRightTabs(OrganizationListViewModel model)
        {
            var list = new List<RelatedAction>();
            return list;
        }

        protected override void LoadFormModelData(OrganizationsHistoryFormViewModel model)
        {
            if (model.Id != Guid.Empty)
            {
                model.Events = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == model.Id).ToList();
            }
        }

        protected override Organization LoadItem(OrganizationsHistoryFormViewModel model)
        {
            Organization organization;

            if (!string.IsNullOrEmpty(model.Code))
            {
                organization = UserService.GetOrganization(model.Code);
                model.Id = organization.Id;
            }
            else
            {
                organization = UserService.GetOrganization(model.Id);
            }

            return organization;
        }

        protected override void OnDelete(OrganizationsHistoryFormViewModel model, Organization item)
        {
            throw new NotImplementedException();
        }

        protected override void OnEdit(OrganizationsHistoryFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnList(OrganizationListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnNew(OrganizationsHistoryFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnSave(OrganizationsHistoryFormViewModel model, Organization item)
        {
            throw new NotImplementedException();
        }

        protected override void OnShow(OrganizationsHistoryFormViewModel model)
        {
            if (model.Events != null && model.Events.Count() > 0)
            {
                model.Events = (IList<EventLog>)model.Events.OrderByDescending(x => x.Date).ToList();
            }
        }
    }
}
