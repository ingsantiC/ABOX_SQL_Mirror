namespace Adapting.CustomTransmilenio.Controllers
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
    using NHibernate.Criterion;

    [ManagesEntity("DocumentMetadataSearch")]
    [Area("CustomTransmilenio")]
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
 
            //Se puede pasar el tipo documental por url.
            //Busqueda por asunto. Contiene Titulo del documento. ignora tílde.
            //Fechas entre y maximo 7 días.
            //Contact: busca por código
            //Organización: Busca por nombre y código
            //Busca por un metadato especificado en la url por id

            #region Parámetros

model.DocumentsListInfo.PageSize = !string.IsNullOrEmpty(model.NumbersPagination) ? int.Parse(model.NumbersPagination) : GlobalSettings.Current.PageSize;
            model.DocumentsListInfo.SortColumn = "DateCreated";

            var maxDays = 93;
            var maxMonths = 3;

            #endregion

            #region Variables

            var documentTypeToSearch = model.DocumentType;
            TrdVersion trdVersionToSearch = model.TrdVersion;
            var titleToSearch = model.MetaValue_0;
            var fieldsToSearch = new List<Tuple<Field, string>>() {
                Tuple.Create(model.Meta_1, model.MetaValue_1),
                Tuple.Create(model.Meta_2, model.MetaValue_2),
                Tuple.Create(model.Meta_3, model.MetaValue_3),
                Tuple.Create(model.Meta_4, model.MetaValue_4)
            };
            var createdDateFrom = model.MinimumCreationDate;
            var createdDateTo = model.MaximumCreationDate;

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

            var QueryOverDocuments = DocumentService.FindAllDocumentsQueryOver().WhereRestrictionOn(x => x.DateCreated).IsBetween(model.MinimumCreationDate.Value.ToUniversalTime()).And(model.MaximumCreationDate.Value.ToUniversalTime());

            if (documentTypeToSearch != null)
                QueryOverDocuments = QueryOverDocuments.Where(x => x.EntityType.Id == documentTypeToSearch.Id);

            if (trdVersionToSearch != null)
                QueryOverDocuments = QueryOverDocuments.Where(x => x.TrdVersionId == trdVersionToSearch.Id);

            if (model.version)
                QueryOverDocuments = QueryOverDocuments.Where(x => x.IsActiveVersion);

            if (!string.IsNullOrEmpty(titleToSearch))
            {
                //var resultName = string.Concat(Regex.Replace(titleToSearch, @"(?i)[\p{L}-[ña-z]]+", m => m.Value.Normalize(NormalizationForm.FormD)).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
                QueryOverDocuments = QueryOverDocuments.WhereRestrictionOn(x => x.Name).IsLike("%" + titleToSearch + "%");
            }

            //Realiza la busqueda por subconsultas
            foreach (var field in fieldsToSearch)
            {
                if (field.Item1 == null || string.IsNullOrEmpty(field.Item2)) continue;

                switch (field.Item1.Type.ToLower())
                {
                    case "contactdatabaselink":
                        var baseContact = GetBaseContactFromField(field.Item1.MinValue, field.Item2);
                        if (baseContact != null)
                        {
                            var topicSubQueryBaseContact = QueryOver.Of<FieldValue>()
                            .Where(x => x.Field.Id == field.Item1.Id && (x.RawValue == baseContact.Id.ToString() || x.RawValue == baseContact.Code)).Select(
                                Projections.SqlProjection("contentId", new[] { "contentId" },
                                    new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                            );
                            QueryOverDocuments = QueryOverDocuments.WithSubquery.WhereProperty(x => x.Id).In(topicSubQueryBaseContact);
                        }
                        break;
                    case "customorganizationdatabaselink":
                        var organization = GetOrganizationFromField(field.Item2);
                        if (organization != null)
                        {
                            var topicSubQueryOrganization = QueryOver.Of<FieldValue>()
                            .Where(x => x.Field.Id == field.Item1.Id && (x.RawValue == organization.Id.ToString() || x.RawValue == organization.Code)).Select(
                                Projections.SqlProjection("contentId", new[] { "contentId" },
                                    new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                            );
                            QueryOverDocuments = QueryOverDocuments.WithSubquery.WhereProperty(x => x.Id).In(topicSubQueryOrganization);
                        }
                        break;
                    default:
                        if (!string.IsNullOrEmpty(field.Item2))
                        {
                            var topicSubQueryValue = QueryOver.Of<FieldValue>()
                            .Where(x => x.Field.Id == field.Item1.Id && x.RawValue == field.Item2).Select(
                                Projections.SqlProjection("contentId", new[] { "contentId" },
                                    new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                            );
                            QueryOverDocuments = QueryOverDocuments.WithSubquery.WhereProperty(x => x.Id).In(topicSubQueryValue);
                        }
                        break;
                }
            }

            #endregion

            model.PagedItems = OrderAndPaginationQueryOver(QueryOverDocuments, model.DocumentsListInfo);
            return View("Search", model);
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

        private IPagination<Document> OrderAndPaginationQueryOver(IQueryOver<Document, Document> items, ListInfo listInfo)
        {
            if (items != null)
            {
                items = DocumentService.OrderDocumentsBy(items, listInfo.SortColumn, listInfo.SortAscending = true);
                return items.AsPagination(listInfo.Page, listInfo.PageSize);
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


