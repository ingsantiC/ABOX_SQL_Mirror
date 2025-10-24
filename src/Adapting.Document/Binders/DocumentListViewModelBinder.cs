using System.Collections.Generic;
using Adapting.Document.Domain;

namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Web.Binding;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Services;

    public class DocumentListViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IAuthorizationService AuthorizationService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (DocumentListViewModel));
        }

        #region Miembros de IModelBinder

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {

            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as DocumentListViewModel ?? new DocumentListViewModel();

            model.Items = helper.BindGuidList("ids_check", x => DocumentService.GetDocument(x));

            model.DestinationFolder = helper.BindEntityByGuid("destinationFolder", x => DocumentService.GetCaseFolder(x)) ??
                                      helper.BindEntityByGuid("destinationFolder", x => DocumentService.GetFolder(x));

            model.CurrentFolder = helper.BindEntityByGuid("currentFolder", x => DocumentService.GetCaseFolder(x)) ??
                                  helper.BindEntityByGuid("currentFolder", x => DocumentService.GetFolder(x));

            model.Holder = helper.BindBool("Holder");
            model.CaseFolderId = helper.BindGuid("caseFolderId");
            model.CaseFolderElementId = helper.BindInt("CaseFolderElementId");

            model.ReferenceHolders = helper.BindBool("hholdersReference");

            var documentSettings = ServiceLocator.Current.GetInstance<IDocumentSettings>();

            model.CanChangeDocumentTypeOnHolder = documentSettings.ChangeDocTypeOnHolder;

            var caseFolderElements = helper.BindText("hHoldersId");
            model.Holders = new List<CaseFolderHolder>();

            foreach (var e in caseFolderElements.Split(','))
            {
                if(string.IsNullOrEmpty(e)) continue;
                var elem = DocumentService.GetCaseFolderElement(int.Parse(e));

                var csHolder = new CaseFolderHolder
                {
                    Document = null,
                    CaseFolder = model.DestinationFolder as CaseFolder,
                    CaseFolderElement = elem,
                    IsReference = false,
                    IsLabeled = false
                };
                
                model.Holders.Add(csHolder);
            }

            model.DocumentToLink = helper.BindEntityByGuid("hHolderDocumentId", x => DocumentService.GetDocument(x));

            model.ChangeDocumentTypeFromHolder = helper.BindBool("changeDocumentTypeFromHolder");

            model.UsingDocFree = helper.BindBool("usingDocFree");

            model.NewDocTypeToDocFree = helper.BindEntityByGuid("newDocTypeToDocFree",
                                                                x =>
                                                                DocumentService.GetDocumentType(x));

            model.Render = helper.BindBool("render");

            var urlReport = controllerContext.HttpContext.Request.Url.ToString();


            if (urlReport.Contains("application/pdf") || urlReport.Contains("format=text/plain") || urlReport.Contains("format=text/xml") || urlReport.Contains("format=text/html"))
            {
                // en ningun caso
            }
            else
            {
                model.ListInfo = new ListInfo
                {
                    Page = helper.BindInt("documentpage") == 0 ? 1 : helper.BindInt("documentpage"),
                    PageSize = helper.BindInt("documentpagesize") == 0 ? GlobalSettings.Current.PageSize : helper.BindInt("documentpagesize"),
                };
            }
            var request = controllerContext.HttpContext.Request;

            string documentorderBy = request.QueryString["documentorderBy"];

            if (!string.IsNullOrEmpty(documentorderBy))
            {
                var order = documentorderBy.Split(',');

                model.ListInfo.SortColumn = order[0];
                model.ListInfo.SortAscending = bool.Parse(order[1]);
            }
            else
            {
                model.ListInfo.SortColumn = "DateModified";
                model.ListInfo.SortAscending = true;
            }

            string format = helper.BindText("format");

            model.ListInfo.Format = format;


            model.ExternalGuids = helper.BindRawGuidList("externalIds");

            model.EntityTypeTarget = helper.BindEntityByGuid("hDocumentTypeId", x => DocumentService.GetDocumentType(x));

            model.ResetEntityTypeTargetLevel = helper.BindInt("resetEntityTypeTargetLevel");

            model.RootEntityTypeLevel = helper.BindInt("rootEntityTypeLevel");

            model.ReportCsvFolder = helper.BindEntityByGuid("reportCsvFolder", x => DocumentService.GetCaseFolder(x)) ??
                                           helper.BindEntityByGuid("reportCsvFolder", x => DocumentService.GetFolder(x));

            model.ReportCsvFromDate = helper.BindNullableDateTime("reportCsvFromDate");

            model.ReportCsvToDate = helper.BindNullableDateTime("reportCsvToDate");

            model.ReportCsvExportFields = helper.BindBool("reportCsvExportFields");

            model.SearchDateReportCsv = helper.BindText("SearchDate");

            model.SelectDocumentType = helper.BindInt("uidDocumentType");

            var goUrl = helper.BindText("GoUrl");
            if(!string.IsNullOrWhiteSpace(goUrl))
                model.ActionToRedirect = System.Web.HttpUtility.UrlDecode(goUrl);

            return model;
        }

        #endregion
    }
}
