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
    using System.Text;
    using System.Text.RegularExpressions;
    using Adapting.Core.Contents;
    using Microsoft.Practices.ServiceLocation;
    using System.Globalization;
    using Adapting.Network.Providers;
    using System.ComponentModel.Composition.Hosting;
    using Adapting.Document.Domain;
    using Adapting.Common.Culture;
    using NHibernate.Criterion;
    using NHibernate.Transform;
    using Adapting.Common.Data;
    using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
    using Syncfusion.Pdf;
    using Syncfusion.Pdf.Parsing;

    [ManagesEntity("DocumentMetadataSearch")]
    [Area("DocumentMetadataSearch")]
    public class DocumentMetadataSearchController : BaseController<DocumentMetadataSearchModel>
    {
        public IDocumentService DocumentService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }
        public IUserService UserServices { get; set; }


        [IsVisible]
        [RequiresPermission("View")]
        [AcceptVerbs("GET", "POST")]
        public ActionResult Search(DocumentMetadataSearchModel model)
        {

            #region Parámetros

            model.DocumentsListInfo.PageSize = !string.IsNullOrEmpty(model.NumbersPagination) ? int.Parse(model.NumbersPagination) : GlobalSettings.Current.PageSize;
            model.DocumentsListInfo.SortColumn = "DateCreated";

            var maxDays = 93;
            var maxMonths = 3;

            #endregion

            #region Variables

            DocumentType documentTypeToSearch = model.DocumentType;
            TrdVersion trdVersionToSearch = model.TrdVersion;
            string titleToSearch = model.MetaValue_0;
            List<Tuple<Field, string>> fieldsToSearch = new List<Tuple<Field, string>>() {
                Tuple.Create(model.Meta_1, model.MetaValue_1),
                Tuple.Create(model.Meta_2, model.MetaValue_2),
                Tuple.Create(model.Meta_3, model.MetaValue_3),
                Tuple.Create(model.Meta_4, model.MetaValue_4)
            };
            DateTime? createdDateFrom = model.MinimumCreationDate;
            DateTime? createdDateTo = model.MaximumCreationDate;

            #endregion

            #region Validaciones

            if (!createdDateFrom.HasValue && !createdDateTo.HasValue &&
                string.IsNullOrEmpty(model.MetaValue_1) && string.IsNullOrEmpty(model.MetaValue_2) &&
                string.IsNullOrEmpty(model.MetaValue_3) && string.IsNullOrEmpty(model.MetaValue_4) && string.IsNullOrEmpty(model.MetaValue_0))
                return CreateErrorView(model, string.Empty);

            if (!createdDateFrom.HasValue || !createdDateTo.HasValue) return CreateErrorView(model, "Debe especificar el rango de fechas.");

            if (createdDateFrom.Value >= createdDateTo.Value) return CreateErrorView(model, "La fecha inicial debe ser menor que la fecha final.");

            if ((createdDateTo.Value - createdDateFrom.Value).TotalDays > maxDays) return CreateErrorView(model, $"Rango de fechas limitado a un máximo de {maxMonths} meses.");

            #endregion

            #region Busqueda



            DateTime minimumDateUtc = model.MinimumCreationDate.Value.ToUniversalTime();
            DateTime maximumDateUtc = model.MaximumCreationDate.Value.ToUniversalTime();

            IQueryOver<Document, Document> QueryOverDocuments = DocumentService.FindAllDocumentsQueryOver().Where(x => x.DateCreated >= minimumDateUtc && x.DateCreated <= maximumDateUtc);

            if (documentTypeToSearch != null)
                QueryOverDocuments = QueryOverDocuments.Where(x => x.EntityType.Id == documentTypeToSearch.Id);

            if (trdVersionToSearch != null)
                QueryOverDocuments = QueryOverDocuments.Where(x => x.TrdVersionId == trdVersionToSearch.Id);

            if (!string.IsNullOrEmpty(titleToSearch))
            {
                QueryOverDocuments = QueryOverDocuments.WhereRestrictionOn(x => x.Name).IsLike("%" + titleToSearch + "%");
            }

            var contentIdAlias = Projections.SqlProjection("contentId as ContentId", new[] { "ContentId" }, new NHibernate.Type.IType[] { NHibernateUtil.Guid });
            //Realiza la busqueda por subconsultas
            foreach (Tuple<Field, string> field in fieldsToSearch)
            {
                if (field.Item1 == null || string.IsNullOrEmpty(field.Item2)) continue;

                switch (field.Item1.Type.ToLower())
                {
                    case "contactdatabaselink":
                        var baseContact = GetBaseContactFromField(field.Item1.MinValue, field.Item2);
                        if (baseContact != null)
                        {

                            var topicSubQueryBaseContact = QueryOver.Of<FieldValue>()
                                .Where(x => x.Field.Id == field.Item1.Id)
                                .AndRestrictionOn(x => x.RawValue).IsIn(new[] { baseContact.Id.ToString(), baseContact.Code })
                                .Select(contentIdAlias);

                            QueryOverDocuments = QueryOverDocuments
                                .WithSubquery
                                .WhereProperty(x => x.Id)
                                .In(topicSubQueryBaseContact);
                        }
                        break;
                    case "customorganizationdatabaselink":
                        var organization = GetOrganizationFromField(field.Item2);
                        if (organization != null)
                        {
                            var topicSubQueryBaseContact = QueryOver.Of<FieldValue>()
                                .Where(x => x.Field.Id == field.Item1.Id)
                                .AndRestrictionOn(x => x.RawValue).IsIn(new[] { organization.Id.ToString(), organization.Code })
                                .Select(contentIdAlias);

                            QueryOverDocuments = QueryOverDocuments
                                .WithSubquery
                                .WhereProperty(x => x.Id)
                                .In(topicSubQueryBaseContact);
                        }
                        break;
                    default:
                        if (!string.IsNullOrEmpty(field.Item2))
                        {
                            var topicSubQueryBaseContact = QueryOver.Of<FieldValue>()
                                .Where(x => x.Field.Id == field.Item1.Id)
                                .AndRestrictionOn(x => x.RawValue).IsIn(new[] { field.Item2 })
                                .Select(contentIdAlias);

                            QueryOverDocuments = QueryOverDocuments
                                .WithSubquery
                                .WhereProperty(x => x.Id)
                                .In(topicSubQueryBaseContact);
                        }
                        break;
                }

            }

            #endregion

            model.PagedItems = OrderAndPaginationQueryOver(QueryOverDocuments, model.DocumentsListInfo, model.version);

            if (true)
            {
                var pdfPaths = new List<string>();

                foreach (var item in model.PagedItems)
                {
                    if (item.MainFile == null) continue;

                    pdfPaths.Add(@"D:\Proyectos\ABOXDATA\Data\Document\"+item.MainFile.Path);
                }

                string outputFilePath = @"D:\Proyectos\ABOXDATA\Data\Logs\unido.pdf";
                CombinePdfs(pdfPaths, outputFilePath);
            }
          



            return View("Search", model);
        }

        public void CombinePdfs(List<string> pdfPaths, string outputFilePath)
        {
            // Convertir la lista de rutas de archivos en un array
            string[] pathsArray = pdfPaths.ToArray();

            // Usar el método Merge para combinar todos los archivos PDF
            PdfDocument mergedDocument = PdfDocument.Merge(pathsArray);

            // Guardar el documento PDF combinado en la ruta especificada
            mergedDocument.Save(outputFilePath);

            // Cerrar el documento después de guardarlo y liberar los recursos
            mergedDocument.Close(true);
        }

        private BaseContact GetBaseContactFromField(string minValue, string value)
        {
            if (string.IsNullOrEmpty(minValue) || string.IsNullOrEmpty(value)) return null;

            var baseContactTypeNames = minValue.Split(',');
            var provider = ServiceLocator.Current.GetInstance<BaseContactProvider>();

            //Esto retorna el primer baseContact que encuentre, si se desea que retorne varios se debe modificar por un listado
            foreach (var baseContactTypeName in baseContactTypeNames)
            {
                var baseContactType = provider.GetContactType(baseContactTypeName);

                if (baseContactType != null)
                {
                    var catalog = new AssemblyCatalog(baseContactType.Assembly);
                    var container = new CompositionContainer(catalog);
                    var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();

                    if (baseContactService != null)
                    {
                        BaseContact baseContact;

                        if (Guid.TryParse(value, out var resultGuid))
                        {
                            baseContact = baseContactService.GetBaseContact(resultGuid);
                        }
                        else
                        {
                            baseContact = baseContactService.GetBaseContact(value);
                        }

                        if (baseContact != null) return baseContact;
                    }
                }
            }
            return null;
        }

        private Organization GetOrganizationFromField(string value)
        {
            Organization organization;

            if (Guid.TryParse(value, out var resultGuid))
            {
                organization = UserServices.GetOrganization(resultGuid);
            }
            else
            {
                organization = UserServices.GetOrganization(value);
            }

            if (organization == null)
            {
                organization = UserServices.FindAllQueryOrganizations().Where(x => x.Name == value).SingleOrDefault();
            }

            return organization;
        }

        private ViewResult CreateErrorView(DocumentMetadataSearchModel model, string message)
        {
            if (!string.IsNullOrEmpty(message)) TempData[MessageType.Error] = message;
            model.PagedItems = OrderAndPaginationQueryOver(null, model.DocumentsListInfo);
            return View("Search", model);
        }

        private IPagination<Document> OrderAndPaginationQueryOver(IQueryOver<Document, Document> items, ListInfo listInfo, bool isActive= false)
        {
            if (items != null)
            {
                if (isActive)
                {
                    items = items.Where(x => x.IsActiveVersion);
                }
                var clone = items.Clone();
                int count = clone.Select(Projections.Count(Projections.Id())).FutureValue<int>().Value; // Utiliza la proyección COUNT en lugar de cargar los datos
                int firstResult = (listInfo.Page - 1) * listInfo.PageSize;
                var vals = items.Skip(firstResult)
                    .Take(listInfo.PageSize).Future<Document>();
               return new CustomPagination<Document>(vals, listInfo.Page, listInfo.PageSize, count);
            }

            return new List<Document>().AsPagination(listInfo.Page);
        }

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetOrganizationsFilter(string orgCode, string organizationTypeRolelink = "")
        {
            var orgs = new List<object>();

            if (!string.IsNullOrEmpty(orgCode))
            {
               
                var orgType = new Guid();
                Guid.TryParse(organizationTypeRolelink, out orgType);

                if (orgType != null && orgType != Guid.Empty)
                {
                    orgs.AddRange(UserServices.FindAllEnableOrganizations().Where(x => x.OrganizationType.Id == orgType && (x.Name.ToLower().Contains(orgCode.ToLower()) ||
                         x.Code.ToLower().Contains(orgCode.ToLower()))).OrderBy((x => x.Name)).
                         Select(x => new { id = x.Id + "", name = x.Name, code = x.Code }));
                }
                else
                {
                    orgs.AddRange(UserServices.FindAllEnableOrganizations().Where(x => x.Name.ToLower().Contains(orgCode.ToLower()) ||
                         x.Code.ToLower().Contains(orgCode.ToLower())).OrderBy((x => x.Name)).
                         Select(x => new { id = x.Id + "", name = x.Name, code = x.Code }));
                }
            }

            return Json(orgs);
        }
    }
}