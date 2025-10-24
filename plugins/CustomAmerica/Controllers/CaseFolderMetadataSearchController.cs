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
    using System.Net.Mime;
    using System.IO;
    using System.Reflection;
    using Adapting.Core.Web.Extensions;
    using OfficeOpenXml.Style;
    using OfficeOpenXml;
    using Adapting.Common.Culture;
    using NHibernate.Criterion;

    [ManagesEntity("CaseFolderMetadataSearch")]
    [Area("CaseFolderMetadataSearch")]
    public class CaseFolderMetadataSearchController : BaseController<CaseFolderMetadataSearchModel>
    {
        private IContentService _contentService;
        public IDocumentService DocumentService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }
        public IUserService UserServices { get; set; }
        [IsVisible]
        [RequiresPermission("View")]
        [AcceptVerbs("GET", "POST")]
        public ActionResult Search(CaseFolderMetadataSearchModel model)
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
            var EntityToSearch = model.MetaCodeCaseFolder;
            TrdVersion trdVersionToSearch = model.TrdVersion;
            var titleToSearch = model.MetaValue_0;
            var fieldsToSearch = new List<Tuple<Field, string>>() {
                Tuple.Create(model.Meta_1, model.MetaValue_1),
                Tuple.Create(model.Meta_2, model.MetaValue_2),
                Tuple.Create(model.Meta_3, model.MetaValue_3)
            };
            var createdDateFrom = model.MinimumCreationDate;
            var createdDateTo = model.MaximumCreationDate;

            #endregion

            #region Validaciones

            if (!createdDateFrom.HasValue && !createdDateTo.HasValue &&
                string.IsNullOrEmpty(model.MetaValue_1) && string.IsNullOrEmpty(model.MetaValue_2) &&
                string.IsNullOrEmpty(model.MetaValue_3) && string.IsNullOrEmpty(model.MetaValue_0) && string.IsNullOrEmpty(model.MetaCodeCaseFolder))
                return CreateErrorView(model, string.Empty);

            if (!createdDateFrom.HasValue || !createdDateTo.HasValue) return CreateErrorView(model, "Debe especificar el rango de fechas.");

            if (createdDateFrom.Value >= createdDateTo.Value) return CreateErrorView(model, "La fecha inicial debe ser menor que la fecha final.");

            if ((createdDateTo.Value - createdDateFrom.Value).TotalDays > maxDays) return CreateErrorView(model, $"Rango de fechas limitado a un máximo de {maxMonths} meses.");

            #endregion

            #region Busqueda

            var QueryOverCaseFolders = DocumentService.FindAllCaseFoldersQueryOver().WhereRestrictionOn(x => x.DateCreated).IsBetween(model.MinimumCreationDate.Value.ToUniversalTime()).And(model.MaximumCreationDate.Value.ToUniversalTime());

            if (!string.IsNullOrEmpty(EntityToSearch)) {
                var entityCaseFolder = DocumentService.GetCaseFolderType(EntityToSearch);
                if (entityCaseFolder == null) return CreateErrorView(model, string.Empty);
                QueryOverCaseFolders = QueryOverCaseFolders.Where(x => x.EntityType.Id == entityCaseFolder.Id);
            }

            if (trdVersionToSearch != null)
                QueryOverCaseFolders = QueryOverCaseFolders.Where(x => x.TrdVersionId == trdVersionToSearch.Id);

            if (!model.IsClosed)
                QueryOverCaseFolders = QueryOverCaseFolders.Where(x => !x.IsClosed);

            if (!string.IsNullOrEmpty(titleToSearch))
            {
                //var resultName = string.Concat(Regex.Replace(titleToSearch, @"(?i)[\p{L}-[ña-z]]+", m => m.Value.Normalize(NormalizationForm.FormD)).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
                QueryOverCaseFolders = QueryOverCaseFolders.WhereRestrictionOn(x => x.Name).IsLike("%" +titleToSearch+ "%");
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
                            QueryOverCaseFolders = QueryOverCaseFolders.WithSubquery.WhereProperty(x => x.Id).In(topicSubQueryBaseContact);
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
                            QueryOverCaseFolders = QueryOverCaseFolders.WithSubquery.WhereProperty(x => x.Id).In(topicSubQueryOrganization);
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
                            QueryOverCaseFolders = QueryOverCaseFolders.WithSubquery.WhereProperty(x => x.Id).In(topicSubQueryValue);
                        }
                        break;
                }
            }

            #endregion
            model.listCaseFolderCount =  QueryOverCaseFolders.TotalCount();
            model.PagedItems = OrderAndPaginationQueryOver(QueryOverCaseFolders, model.DocumentsListInfo);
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

        private ViewResult CreateErrorView(CaseFolderMetadataSearchModel model, string message)
        {
            if (!string.IsNullOrEmpty(message)) TempData[MessageType.Error] = message;
            model.PagedItems = OrderAndPaginationQueryOver(null, model.DocumentsListInfo);
            return View("Search", model);
        }

        private IPagination<CaseFolder> OrderAndPaginationQueryOver(IQueryOver<CaseFolder, CaseFolder> items, ListInfo listInfo)
        {
            if (items != null)
            {
                items = DocumentService.OrderCaseFoldersBy(items, listInfo.SortColumn, listInfo.SortAscending = true);
                return items.AsPagination(listInfo.Page, listInfo.PageSize);
            }

            return new List<CaseFolder>().AsPagination(listInfo.Page);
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

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult ReportFuid(CaseFolderMetadataSearchModel model)
        {
            var CaseFolderSearch = CustomAmericaCaseFolerSearch(model);
            var listCaseFolders = CaseFolderSearch.List();
            if (listCaseFolders != null && listCaseFolders.Count > 0)
            {
                string templateFile = Server.MapPath("~/Config/AGN/Reporte_FUID.xlsx");
                string outputFile = Server.MapPath("~/Config/AGN/Reporte_FUID_result.xlsx");

                var created = ReportFUIDCustomAmerica(templateFile, outputFile, listCaseFolders, this, model.Objeto);

                if (created)
                {
                    var cd = new ContentDisposition
                    {
                        FileName = "ReportFUID.xlsx",
                        Inline = false,
                    };
                    Response.AppendHeader("Content-Disposition", cd.ToString());
                    return File(outputFile, "xml");
                }

            }


            return View("Search", model);
        }

        public bool ReportFUIDCustomAmerica(string templatePath, string outputPath, IList<CaseFolder> listCaseFolders, Controller controller, string objeto)
        {
            string templateFile = templatePath;
            string outputFile = outputPath;

            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            if (System.IO.File.Exists(templateFile))
            {
                if (System.IO.File.Exists(outputFile))
                    System.IO.File.Delete(outputFile);

                System.IO.File.Copy(templateFile, outputFile, true);

                using (var pck = new ExcelPackage(new FileInfo(outputFile)))
                {
                    //Config
                    var ws = pck.Workbook.Worksheets.FirstOrDefault();

                    var refRowIndexParam = ws.Cells[100, 1].Value;
                    var refColumnIndexParam = ws.Cells[100, 2].Value;
                    var refColumnMaxIndexParam = ws.Cells[100, 3].Value;

                    var refRowIndex = 14;
                    var refColumnIndex = 1;
                    var refColumnMaxIndex = 14;

                    if (refRowIndexParam != null && !string.IsNullOrEmpty(refRowIndexParam.ToString()))
                    {
                        int.TryParse(refRowIndexParam.ToString(), out refRowIndex);
                        ws.Cells[100, 1].Value = "";
                    }
                    if (refColumnIndexParam != null && !string.IsNullOrEmpty(refColumnIndexParam.ToString()))
                    {
                        int.TryParse(refColumnIndexParam.ToString(), out refColumnIndex);
                        ws.Cells[100, 2].Value = "";
                    }
                    if (refColumnMaxIndexParam != null && !string.IsNullOrEmpty(refColumnMaxIndexParam.ToString()))
                    {
                        int.TryParse(refColumnMaxIndexParam.ToString(), out refColumnMaxIndex);
                        ws.Cells[100, 3].Value = "";
                    }

                    if (ws != null)
                    {
                        //Replacing all values Date
                        var valuesCellsDate = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.date."));
                        foreach (var cell in valuesCellsDate)
                        {
                            var resultValue = "";
                            string result = string.Empty;
                            if (cell.Value.ToString().Contains("adapting.date."))
                            {
                                switch (cell.Value.ToString().Replace("adapting.date.", ""))
                                {
                                    case "DayNow":
                                        result = DateTime.Now.Day.ToString();
                                        break;
                                    case "MonthNow":
                                        result = DateTime.Now.Month.ToString();
                                        break;
                                    case "YearNow":
                                        result = DateTime.Now.Year.ToString();
                                        break;
                                }
                            }
                            else
                            {
                                resultValue += string.Empty;
                            }
                            resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                            cell.Value = resultValue;

                        }

                        var valuesCells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.value."));
                        CaseFolder caseFolderTest = listCaseFolders.FirstOrDefault();
                        foreach (var cell in valuesCells)
                        {
                            if (cell.Value.ToString().Contains("||"))
                            {
                                var resultValue = "";
                                foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                {
                                    if (value.Contains("adapting.value."))
                                    {
                                        if (!string.IsNullOrEmpty(objeto) && value.Replace("adapting.value.", "") == "Objeto")
                                        {
                                            var result = objeto;
                                            resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                        }
                                        else
                                        {
                                            var result = GetValue(caseFolderTest, value.Replace("adapting.value.", ""));
                                            resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                        }
                                    }
                                    else
                                    {
                                        resultValue += value;
                                    }
                                }
                                cell.Value = resultValue;
                            }
                            else
                            {
                                var result = GetValue(caseFolderTest, cell.Value.ToString().Replace("adapting.value.", ""));
                                cell.Value = result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                            }
                        }


                        var listCftConfig = new Dictionary<int, string>();
                        for (var i = 0; i < refColumnMaxIndex; i++)
                        {
                            if (ws.Cells[refRowIndex, refColumnIndex + i].Value != null)
                            {

                                var value = ws.Cells[refRowIndex, refColumnIndex + i].Value.ToString();
                                if (value.Contains("adapting.list."))
                                {
                                    listCftConfig.Add(i, value.Replace("adapting.list.", ""));
                                }
                            }
                        }
                        ws.DeleteRow(refRowIndex);

                        //Replacing all values
                        var mandatory = false;
                        if (!mandatory)
                        {
                            //var linkedHolders = caseFolderFoliation.Contents;
                            var cfeRows = new List<int>();
                            var i = 0;
                            var isFake = false;
                            //listCaseFolders.Reverse();
                            int order = 0;
                            foreach (var linkedHolder in listCaseFolders)
                            {
                                i++;
                                #region Escribir linea en blanco

                                //ws.InsertRow(refRowIndex, 1, refRowIndex);

                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border
                                    .Bottom
                                    .Style = ExcelBorderStyle.Thin;
                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border
                                    .Right
                                    .Style = ExcelBorderStyle.Thin;

                                #endregion

                                ws.InsertRow(refRowIndex, 1, refRowIndex);

                                var isLast = i == listCaseFolders.Count;

                                foreach (var itemConfig in listCftConfig)
                                {
                                    string value = string.Empty;
                                    FieldValue fieldValueMetadata = null;
                                    string resultValue = string.Empty;

                                    switch (itemConfig.Value)
                                    {
                                        case "Order":
                                            var valueOrder = listCaseFolders.Count - order;
                                            value = valueOrder.ToString();
                                            order++;
                                            break;
                                        case "EntityType.Parent.Name.SingleString/EntityType.Name.SingleString":
                                            var nameParentsCaseFolder = itemConfig.Value.Split('/');
                                            var nameSerie = GetValue(linkedHolder, nameParentsCaseFolder[0]);
                                            var nameSubSerie = GetValue(linkedHolder, nameParentsCaseFolder[1]);
                                            value = nameSerie + "/" + nameSubSerie;
                                            break;
                                        case "Exp.ISADG.FechaIni":
                                            fieldValueMetadata = linkedHolder.GetFieldValue(itemConfig.Value);
                                            if (fieldValueMetadata != null)
                                            {
                                                resultValue = fieldValueMetadata.RawValue;
                                                value += resultValue.ToLower() == "false" ? "No" : resultValue.ToLower() == "true" ? "Si" : resultValue;
                                            }
                                            else
                                            {
                                                value = string.Empty;
                                            }
                                            break;
                                        case "Exp.ISADG.FechaFin":
                                            fieldValueMetadata = linkedHolder.GetFieldValue(itemConfig.Value);
                                            if (fieldValueMetadata != null)
                                            {
                                                resultValue = fieldValueMetadata.RawValue;
                                                value += resultValue.ToLower() == "false" ? "No" : resultValue.ToLower() == "true" ? "Si" : resultValue;
                                            }
                                            else
                                            {
                                                value = string.Empty;
                                            }
                                            break;
                                        case "Other":
                                            value = "Almacenamiento en disco";
                                            break;
                                        case "Support":
                                            value = "Medio tecnológico";
                                            break;
                                        case "Exp.UbicFisica.Folios":
                                            fieldValueMetadata = linkedHolder.GetFieldValue(itemConfig.Value);
                                            if (fieldValueMetadata != null)
                                            {
                                                bool convert = int.TryParse((!string.IsNullOrEmpty(fieldValueMetadata.RawValue) ? fieldValueMetadata.RawValue : "0"), out int number);
                                                if (convert)
                                                {
                                                    if (number <= 0)
                                                    {
                                                        fieldValueMetadata.RawValue = "1";
                                                    }
                                                }
                                                else
                                                {
                                                    fieldValueMetadata.RawValue = "1";
                                                }

                                                resultValue = fieldValueMetadata.RawValue;
                                                value += resultValue.ToLower() == "false" ? "No" : resultValue.ToLower() == "true" ? "Si" : resultValue;
                                            }
                                            else
                                            {
                                                value = string.Empty;
                                            }
                                            break;
                                        default:
                                            value = GetValue(linkedHolder, itemConfig.Value);
                                            break;
                                    }

                                    if (itemConfig.Value.Contains("CaseFolderElement"))
                                    {
                                        if (!cfeRows.Contains(itemConfig.Key)) cfeRows.Add(itemConfig.Key);
                                    }
                                    else
                                    {
                                        ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value = isFake ? "" : itemConfig.Value.Contains("WorkflowState") && !value.IsNullOrEmpty() ?
                                            controller != null ? controller.Resource("Workflow, " + value) : helper.Resource("Workflow, " + value) : value;
                                    }


                                }

                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnIndex + refColumnMaxIndex - 1].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            }
                        }
                        pck.Save();
                        return true;

                    }
                }
            }

            return false;
        }

        private HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }

        private static string GetValue(object obj, string value)
        {
            try
            {
                var parameters = value.Split('|');
                if (parameters.Length == 0)
                {
                    return "Debe colocar un parametro";
                }

                var propertyValue = GetPropertyValue(obj, parameters[0], out var valuefound);
                if (!valuefound) return "Propiedad " + parameters[0] + " no encontrado";

                if (parameters.Length == 1) return propertyValue == null ? "" : propertyValue.ToString();

                var resultMethod = propertyValue;
                for (var i = 1; i < parameters.Length; i++)
                {
                    bool error;
                    resultMethod = ResolveMethod(parameters[i].Split('.'), resultMethod, out error);
                    if (error) throw new Exception(resultMethod.ToString());
                }
                return resultMethod.ToString();
            }
            catch (Exception e)
            {
                return "ERROR: " + e.Message;
            }
        }

        public static object ResolveMethod(string[] methodVector, object propertyValue, out bool error)
        {
            var numOfParams = 0;
            if (methodVector.Length > 1)
            {
                numOfParams = methodVector.Skip(1).Count();
            }

            var method = propertyValue.GetType().GetMethods().FirstOrDefault(
                m => m.Name == methodVector[0] &&
                     m.GetParameters().Length == numOfParams &&
                     m.GetParameters()
                         .All(x => x.ParameterType == typeof(string) || x.ParameterType == typeof(int)));

            if (method == null)
            {
                error = true;
                return "Metodo " + methodVector[0] + " con " + numOfParams + " parametros, no encontrado";
            }
            if (methodVector.Length == 1)
            {
                error = false;
                return method.Invoke(propertyValue, null).ToString();
            }

            var methodParams = methodVector.Skip(1).Select(TryToParse).ToArray();
            try
            {
                var result = method.Invoke(propertyValue, methodParams);
                error = false;
                return result;
            }
            catch (Exception)
            {
                error = false;
                return "";
            }
        }

        public static object TryToParse(string value)
        {
            if (value == null) return "";
            int tint;
            if (int.TryParse(value, out tint)) return tint;
            return value;
        }

        public static object GetPropertyValue(object src, string propName, out bool valueFound)
        {
            if (src == null) throw new ArgumentException("Value cannot be null.", nameof(src));
            if (propName == null) throw new ArgumentException("Value cannot be null.", nameof(propName));

            if (propName.Contains("."))//complex type nested
            {
                var temp = propName.Split(new char[] { '.' }, 2);
                return GetPropertyValue(GetPropertyValue(src, temp[0], out valueFound), temp[1], out valueFound);
            }
            else
            {
                PropertyInfo prop;
                try
                {
                    prop = src.GetType().GetProperty(propName);
                }
                catch (Exception e)
                {
                    prop = e is System.Reflection.AmbiguousMatchException ? src.GetType().GetProperties().FirstOrDefault(x => x.Name == propName) : null;
                }
                valueFound = prop != null;
                return valueFound ? prop.GetValue(src, null) : null;
            }
        }
        public IQueryOver<CaseFolder, CaseFolder> CustomAmericaCaseFolerSearch(CaseFolderMetadataSearchModel model) {


            #region Variables
            var EntityToSearch = model.MetaCodeCaseFolder;
            var titleToSearch = model.MetaValue_0;
            var fieldsToSearch = new List<Tuple<Field, string>>() {
                Tuple.Create(model.Meta_1, model.MetaValue_1),
                Tuple.Create(model.Meta_2, model.MetaValue_2),
                Tuple.Create(model.Meta_3, model.MetaValue_3)
            };
            var createdDateFrom = model.MinimumCreationDate;
            var createdDateTo = model.MaximumCreationDate;

            #endregion

            #region Validaciones
            #endregion

            #region Busqueda

            var QueryOverCaseFolders = DocumentService.FindAllCaseFoldersQueryOver().WhereRestrictionOn(x => x.DateCreated).IsBetween(model.MinimumCreationDate.Value.ToUniversalTime()).And(model.MaximumCreationDate.Value.ToUniversalTime());

            if (!string.IsNullOrEmpty(EntityToSearch))
            {
                var entityCaseFolder = DocumentService.GetCaseFolderType(EntityToSearch);
                QueryOverCaseFolders = QueryOverCaseFolders.Where(x => x.EntityType.Id == entityCaseFolder.Id);
            }

            if (!model.IsClosed)
                QueryOverCaseFolders = QueryOverCaseFolders.Where(x => !x.IsClosed);

            if (!string.IsNullOrEmpty(titleToSearch))
            {
                //var resultName = string.Concat(Regex.Replace(titleToSearch, @"(?i)[\p{L}-[ña-z]]+", m => m.Value.Normalize(NormalizationForm.FormD)).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
                QueryOverCaseFolders = QueryOverCaseFolders.WhereRestrictionOn(x => x.Name).IsLike("%" + titleToSearch + "%");
            }

            //se realiza la busqueda por subconsultas 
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
                            QueryOverCaseFolders = QueryOverCaseFolders.WithSubquery.WhereProperty(x => x.Id).In(topicSubQueryBaseContact);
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
                            QueryOverCaseFolders = QueryOverCaseFolders.WithSubquery.WhereProperty(x => x.Id).In(topicSubQueryOrganization);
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
                            QueryOverCaseFolders = QueryOverCaseFolders.WithSubquery.WhereProperty(x => x.Id).In(topicSubQueryValue);
                        }
                        break;
                }
            }

            #endregion
            return QueryOverCaseFolders;

        }
    }
}