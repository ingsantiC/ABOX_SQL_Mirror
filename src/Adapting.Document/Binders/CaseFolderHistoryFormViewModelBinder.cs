namespace Adapting.Document.Binders
{
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Common.Util;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Core.Web.Binding;
    using Models;
    using NHibernate;
    using Services;

    public class CaseFolderHistoryFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IAuditService AuditService { get; set; }
        public IContentService ContentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as CaseFolderHistoryFormViewModel ?? new CaseFolderHistoryFormViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.CaseFolderCode = helper.BindText("id");
                model.Item = DocumentService.GetCaseFolder(model.CaseFolderCode);
            }
            else
            {
                model.Item = DocumentService.GetCaseFolder(model.Id);
            }


            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            Document.Domain.CaseFolder CaseFolder = null;
            if (model.Id != Guid.Empty)
            {
                CaseFolder = DocumentService.GetCaseFolder(model.Id);
            }
            else
            {
                CaseFolder = DocumentService.GetCaseFolder(model.CaseFolderCode);
            }
            const int i = 0;
            if (CaseFolder != null)
            {
                
                IQueryOver<MessageLog, MessageLog> queryMessageLog = AuditService.FindAllMessageLogEntriesQO().Where(x => x.IdContent == CaseFolder.Id);
                model.TotalMessage = queryMessageLog.TotalCount();

                IQueryOver<StaticContentLog, StaticContentLog> queryStaticContentLog = ContentService.FindAllContentLogsQO().Where(x => x.StaticContent.Id == CaseFolder.Id);
                model.VisitsNumber = queryStaticContentLog.TotalCount();
            }
            else
            {
                model.TotalMessage = i;
                model.VisitsNumber = i;
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderHistoryFormViewModel));
        }

    }
}
