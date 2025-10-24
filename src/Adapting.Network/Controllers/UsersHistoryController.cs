namespace Adapting.Network.Controllers
{
    using Adapting.Common.Attributes;
    using Adapting.Common.Interfaces;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.ActionFilters;
    using Adapting.Core.Web.Controllers;
    using Adapting.Core.Web.Models;
    using Adapting.Network.Models;
    using Adapting.Network.Web.Models.Membership;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using NHibernate;
    using NHibernate.Transform;
    using NHibernate.Criterion;
    using System.Web.Security;
    using Adapting.Common.NH;
    using Adapting.Core.Application;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Events;
    using Adapting.Core.Contents;
    using MvcContrib;

    [ManagesEntity("User")]
    [Area("Network")]
    public class UsersHistoryController : CommonController<User, Guid, UserListViewModel, UsersHistoryFormViewModel>
    {
        public IUserService UserService { get; set; }

        public IContentService ContentsService { get; set; }
        protected override IViewFilter<User> BindFilter()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetButtonActions()
        {
            throw new NotImplementedException();
        }

        protected override ListAction GetCancelAction(UsersHistoryFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new {Controller = "Users", area = "Network" });
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetFormActions(UsersHistoryFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "User_Edit" }))
                {
                    if (!UserService.IsUneditatbleUser(model.Item))
                    {
                        actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id,  Controller = "Users", area = "Network" }));
                        actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id, Controller = "Users", area = "Network" }));
                    }
                }
            }

            return actions;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(UsersHistoryFormViewModel model)
        {
            var urlBasicData =  this.Url.Action("Show", "Users", new { Id = model.Code });

            var basicDataAction = new RelatedAction(this.Resource("Core, BasicData"), urlBasicData, string.Empty);

            var relatedActions = new List<RelatedAction> { basicDataAction };

            var urlMetaData = string.Format("{0}/{1}#tabMetadata", this.Url.Action("Show", "Users"), model.Code);

            var metaDataAction = new RelatedAction(this.Resource("Core, Metadatas"), urlMetaData, string.Empty);

            relatedActions.Add(metaDataAction);

            return relatedActions;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(UsersHistoryFormViewModel model)
        {
            var actionGroups = new List<RelatedActionsGroup>();

            var actions = new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, Print"),"javascript:print();","print"),
                           new RelatedAction(this.Resource("Core, UserStats"),this.Url.Action("List","StaticContentLogs",new {Id=model.Item.Id}),"Certificate_rojo"),
                           new RelatedAction(this.Resource("Core, NewEntity",this.Resource("Core, Role")),this.Url.Action("New","Roles"),"newRole"),
                           new RelatedAction(this.Resource("Core, NewEntity",this.Resource("Core, UserGroup")),this.Url.Action("New","UserGroups"),"newUserGroup"),
                           new RelatedAction(this.Resource("Core, NewFEntity",this.Resource("Core, Organization")),this.Url.Action("New","Organizations"),"newOrganization"),
                           new RelatedAction(this.Resource("Core, ChangeUserType"),this.Url.Action("EditUserType","Users",new {Id=model.Item.Id}),"changeUserType"),
                       };

            // Punto de extensión para añadir nuevas acciones
            ContentsService.BeforeShowFormRelatedActionsEvent(model.Item, new FormActionsEventArgs() { Actions = actions, Controller = this });

            actionGroups.Add(new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") });

            return actionGroups;
        }

        protected override IList<RelatedAction> GetFormRightTabs(UsersHistoryFormViewModel model)
        {
            var listActions = new List<RelatedAction>();

            listActions.Add(new RelatedAction(this.Resource("Document, History"), this.Url.Action("Show", "UsersHistory", new { Id = model.Id, version = ""}), new { Id = "UserHistory", Class = "selected" }, string.Empty));

            return listActions;
        }

        protected override IList<RelatedAction> GetListLeftTabs(UserListViewModel model)
        {
            var list = new List<RelatedAction>();
            return list;
        }

        protected override IList<RelatedAction> GetListRightTabs(UserListViewModel model)
        {
            var list = new List<RelatedAction>();
            return list;
        }

        protected override void LoadFormModelData(UsersHistoryFormViewModel model)
        {   
            if (model.Id != Guid.Empty)
            {
                model.Events = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == model.Id).ToList();
            }
        }

        protected override PageInfo GetPageInfo(UsersHistoryFormViewModel model)
        {
            return new PageInfo
            {

                Title = model.IsNew()
                                   ? string.Format("{0} : {1}", this.Resource("Core, User"), this.Resource("Core, New"))
                                   : this.Resource("Core, User") + "," + model.Item.FirstName + " " +
                                     model.Item.LastName,
                Header = this.Resource("Core, Network"),
                SubHeader = this.Resource("Core, User"),
            };
        }

        protected override User LoadItem(UsersHistoryFormViewModel model)
        {
            User user;

            if (!string.IsNullOrEmpty(model.Code))
            {
                user = UserService.GetUser(model.Code);
                model.Id = user.Id;
                model.Code = user.UserName;
            }
            else
            {
                user = UserService.GetUser(model.Id);
                model.Code = user.UserName;
            }

            return user;
        }

        protected override void OnDelete(UsersHistoryFormViewModel model, User item)
        {
            throw new NotImplementedException();
        }

        protected override void OnEdit(UsersHistoryFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnList(UserListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnNew(UsersHistoryFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnSave(UsersHistoryFormViewModel model, User item)
        {
            throw new NotImplementedException();
        }

        protected override void OnShow(UsersHistoryFormViewModel model)
        {
            if (model.Events != null && model.Events.Count() > 0)
            {
                model.Events = (IList<EventLog>)model.Events.OrderByDescending(x => x.Date).ToList();
            }
        }
    }
}
