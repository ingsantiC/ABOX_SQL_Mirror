namespace Adapting.Document.Binders
{
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Common.Util;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Document.Services;
    using Adapting.Network.Services;
    using Core.Web.Binding;
    using Models;
    using NHibernate;

    public class DocumentHistoryFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IAuditService AuditService { get; set; }
        public IContentService ContentService { get; set; }
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as DocumentHistoryFormViewModel ?? new DocumentHistoryFormViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.DocumentCode = helper.BindText("id");
            }

            model.DocumentVersion = helper.BindText("version");

            model.ShowStats = helper.BindBool("showStats");

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            Document.Domain.Document Document = null;
            if (model.Id != Guid.Empty)
            {
                Document = DocumentService.GetDocument(model.Id);
            }
            else
            {
                Document = DocumentService.FindAllDocuments().Where(x => x.Code == model.DocumentCode && x.VersionLabel == model.DocumentVersion).FirstOrDefault();
            }
            const int i = 0;
            if (Document != null)
            {
                IQueryOver<MessageLog, MessageLog> queryMessageLog = AuditService.FindAllMessageLogEntriesQO().Where(x => x.IdContent == Document.Id);
                model.TotalMessage = queryMessageLog.TotalCount();

                IQueryOver<StaticContentLog, StaticContentLog> queryStaticContentLog = ContentService.FindAllContentLogsQO().Where(x => x.StaticContent.Id == Document.Id);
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
            return modelType.IsAssignableFrom(typeof(DocumentHistoryFormViewModel));
        }
    }
}
