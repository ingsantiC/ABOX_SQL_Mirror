namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Common.Util;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using Models;
    using MvcContrib.Pagination;
    using NHibernate;
    using Services;

    [ManagesEntity("Folder")]
    [Area("Document")]
    public class FolderHistoryController : CommonController<Folder, Guid, FolderHistoryListViewModel, FolderHistoryFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentsService { get; set; }
        public IAuditService AuditService { get; set; }
        public IUserService UserService { get; set; }

        protected override void OnList(FolderHistoryListViewModel model)
        {

        }

        protected override IViewFilter<Folder> BindFilter()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(FolderHistoryListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListRightTabs(FolderHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(FolderHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Folder LoadItem(FolderHistoryFormViewModel model)
        {
            return DocumentService.GetFolder(model.Id);
        }

        protected override void LoadFormModelData(FolderHistoryFormViewModel model)
        {
            model.Item = DocumentService.GetFolder(model.Id);
            var items = AuditService.FindAllEventLogEntriesQueryOver().Where(x => x.TargetId == model.Id);
            model.Events = OrderAndPaginationItems(items);
        }

        protected override void OnNew(FolderHistoryFormViewModel model)
        {

        }

        protected override void OnEdit(FolderHistoryFormViewModel model)
        {

        }

        protected override void OnSave(FolderHistoryFormViewModel model, Folder item)
        {

        }

        protected override void OnDelete(FolderHistoryFormViewModel model, Folder item)
        {

        }

        protected override void OnShow(FolderHistoryFormViewModel model)
        {
            if (model.Events != null && model.Events.Count() > 0)
            {
                model.Events = model.Events;
            }
        }

        protected override IList<ListAction> GetFormActions(FolderHistoryFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(FolderHistoryFormViewModel model)
        {
            return new ListAction(string.Empty, string.Empty);
        }

        protected override IList<RelatedAction> GetFormRightTabs(FolderHistoryFormViewModel model)
        {
             var actions = new List<RelatedAction>        
                                     {
                                         new RelatedAction(this.Resource("Document, History"), this.Url.Action("Show","FolderHistory",new {Id=model.Id}),new {Class="tabgrande selected"},string.Empty)                                        
                                     };
            if (AuthorizationService.CheckAccess(this.User, new[] { "Permission_View" }))
            {
                actions.Add(
                    new RelatedAction(this.Resource("Document, StaticPermissions"),
                                      this.Url.Action("Show", "FolderPermission", new {Id = model.Id, entity = "folder"}),
                                      new {Class = "tabgrande",Id= this.Resource("Document, StaticPermissions") }, string.Empty)
                    );
            }
            return actions;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(FolderHistoryFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Folders",new {Id=model.Item.Code,entity="folder"}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(((Folder)model.Item).EntityType))
            {
                relatedActions.Add(
                    new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("Show", "Folders", new { Id = model.Item.Code, selectedTab = "tabMetadata" }), string.Empty)
                                                     );
            }

            return relatedActions;

        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(FolderHistoryFormViewModel model)
        {
            return FoldersController.GetFoldersCommonOperations(this, model.Item);
        }

        protected override PageInfo GetPageInfo(FolderHistoryFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Document, Folder") + "," + model.Item.Name
            };
        }

        internal IPagination<EventLog> OrderAndPaginationItems(IQueryOver<EventLog, EventLog> items)
        {
            if (items != null)
            {
                items = items.OrderBy("Date", true);

                return items.AsPagination(0, 2000, 2000);
            }

            return new List<EventLog>().AsPagination(0);
        }
    }
}
