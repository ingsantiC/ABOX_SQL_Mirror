namespace Adapting.CustomAmerica.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Document.Services;
    using Common.Attributes;
    using Common.Util;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Models;
    using NHibernate;
    using System.Linq;
    using Adapting.Core.Web.Settings;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Models;
    using MvcContrib.Pagination;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Network.Providers;
    using System.ComponentModel.Composition.Hosting;
    using Adapting.Document.Domain;
    using NHibernate.Criterion;
    using Adapting.Document.Domain.Compress;
    using System.IO;
    using Adapting.Core.Web.Extensions;

    [ManagesEntity("DocumentInactiveSearch")]
    [Area("DocumentInactiveSearch")]
    public class DocumentInactiveSearchController : BaseController<DocumentInactiveSearchModel>
    {

        private ICompressService _CompressService;

        private ICompressService CompressService
        {
            get { return _CompressService ?? (_CompressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }

        private IDocumentService _DocumentService;

        private IDocumentService DocumentService
        {
            get { return _DocumentService ?? (_DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>()); }
        }

        [IsVisible]
        [RequiresPermission("View")]
        [AcceptVerbs("GET", "POST")]
        public ActionResult Search(DocumentInactiveSearchModel model)
        {
            var controllerContext = new ControllerContext();
            TextWriter writer = new StringWriter();
            var helper = new HtmlHelper(new ViewContext(controllerContext, new WebFormView(controllerContext, "View"), new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            #region Parámetros

            model.DocumentsListInfo.PageSize = !string.IsNullOrEmpty(model.NumbersPagination) ? int.Parse(model.NumbersPagination) : GlobalSettings.Current.PageSize;
            model.DocumentsListInfo.SortColumn = "DateCreated";

            var maxDays = 31;
            var maxMonths = 1;

            #endregion

            #region Variables

            DocumentTypeCompressed documentTypeCompressedToSearch = model.DocumentType;
            DateTime? createdDateFrom = model.MinimumCreationDate;
            DateTime? createdDateTo = model.MaximumCreationDate;

            #endregion

            #region Validaciones

            if (!createdDateFrom.HasValue && !createdDateTo.HasValue)
                return CreateErrorView(model, string.Empty);

            if (!createdDateFrom.HasValue || !createdDateTo.HasValue) return CreateErrorView(model, "Debe especificar el rango de fechas.");

            if (createdDateFrom.Value >= createdDateTo.Value) return CreateErrorView(model, "La fecha inicial debe ser menor que la fecha final.");

            if ((createdDateTo.Value - createdDateFrom.Value).TotalDays > maxDays) return CreateErrorView(model, $"Rango de fechas limitado a un máximo de {maxMonths} mes.");

            if (string.IsNullOrEmpty(model.DocumentTypeValue)) return CreateErrorView(model, helper.Resource("Debe especificar un tipo documental"));

            if (documentTypeCompressedToSearch == null ) return CreateErrorView(model, helper.Resource("CustomAmerica, ErrorDocumentTypeCompressed"));

            #endregion

            #region Busqueda



            DateTime minimumDateUtc = model.MinimumCreationDate.Value.ToUniversalTime();
            DateTime maximumDateUtc = model.MaximumCreationDate.Value.ToUniversalTime();

            IQueryOver<DocumentCompressed, DocumentCompressed> QueryOverDocuments = CompressService.FindAllDocumentsCompressedOver().Where(x => x.DateCreated >= minimumDateUtc && x.DateCreated <= maximumDateUtc);

            if (documentTypeCompressedToSearch != null)
                QueryOverDocuments = QueryOverDocuments.Where(x => x.DocumentTypeCompressed.Id == documentTypeCompressedToSearch.Id);

            

            #endregion

            model.PagedItems = OrderAndPaginationQueryOver(QueryOverDocuments, model.DocumentsListInfo);
            return View("Search", model);
        }



        private ViewResult CreateErrorView(DocumentInactiveSearchModel model, string message)
        {
            if (!string.IsNullOrEmpty(message)) TempData[MessageType.Error] = message;
            model.PagedItems = OrderAndPaginationQueryOver(null, model.DocumentsListInfo);
            return View("Search", model);
        }

        private IPagination<DocumentCompressed> OrderAndPaginationQueryOver(IQueryOver<DocumentCompressed, DocumentCompressed> items, ListInfo listInfo)
        {
            if (items != null)
            {
                var clone = items.Clone();
                int count = clone.Select(Projections.Count(Projections.Id())).FutureValue<int>().Value; // Utiliza la proyección COUNT en lugar de cargar los datos
                int firstResult = (listInfo.Page - 1) * listInfo.PageSize;
                var vals = items.Skip(firstResult).Take(listInfo.PageSize).Future<DocumentCompressed>();
               return new CustomPagination<DocumentCompressed>(vals, listInfo.Page, listInfo.PageSize, count);
            }

            return new List<DocumentCompressed>().AsPagination(listInfo.Page);
        }

   
    }
}