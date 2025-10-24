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
    using System.Net.Mime;
    using System.IO;
    using System.Reflection;
    using Adapting.Core.Web.Extensions;
    using OfficeOpenXml;
    using OfficeOpenXml.Style;
    using NHibernate.Criterion;
    using Adapting.Document.Serializers;
    using Adapting.Document.Utils;
    using System.Xml.Serialization;
    using Adapting.Core.Web.ActionResults;
    using Adapting.Common.Culture;
    using Adapting.Document.Models;
    using Syncfusion.ExcelToPdfConverter;
    using Syncfusion.Pdf;
    using Syncfusion.XlsIO;
    using System.Drawing;

    [ManagesEntity("CaseFolderMetadataSearch")]
    [Area("CaseFolderMetadataSearch")]
    public class CaseFolderMetadataSearchController : BaseController<CaseFolderMetadataSearchModel>
    {
        public IDocumentService DocumentService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }
        public IUserService UserService { get; set; }

        public IRepositoryService repositoryService;
        public IRepositoryService RepositoryService
        {
            get { return repositoryService ?? (repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>()); }
        }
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
            var EntityToSearch = !string.IsNullOrEmpty(model.MetaCodeCaseFolderSub) ? model.MetaCodeCaseFolderSub : !string.IsNullOrEmpty(model.MetaCodeCaseFolder) ? model.MetaCodeCaseFolder : string.Empty;
            TrdVersion trdVersionToSearch = model.TrdVersion;
            var titleToSearch = model.MetaValue_0;
            var fieldOffice = CustomFieldService.GetField("DatosRetDisp.OfProductora");
            var fieldOfficeProdToSearch = new List<Tuple<Field, string>>() {
                Tuple.Create(fieldOffice, model.ProductionOffice),
            };

            var fieldsToSearch = new List<Tuple<Field, string>>() {
                Tuple.Create(model.Meta_1, model.MetaValue_1),
                Tuple.Create(model.Meta_2, model.MetaValue_2),
                Tuple.Create(model.Meta_3, model.MetaValue_3)
            };
            var createdDateFrom = model.MinimumCreationDate;
            var createdDateTo = model.MaximumCreationDate;

            #endregion

            #region Validaciones
            if (fieldOffice == null) return CreateErrorView(model, "El metadato no existe.");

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

            if (trdVersionToSearch != null)
                QueryOverCaseFolders = QueryOverCaseFolders.Where(x => x.TrdVersionId == trdVersionToSearch.Id);


            foreach (var field in fieldOfficeProdToSearch)
            {
                if (field.Item1 == null || string.IsNullOrEmpty(field.Item2)) continue;
                var topicSubOffice = QueryOver.Of<FieldValue>()
                            .Where(x => x.Field.Id == field.Item1.Id && x.RawValue == field.Item2).Select(
                                Projections.SqlProjection("contentId", new[] { "contentId" },
                                    new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                            );
                QueryOverCaseFolders = QueryOverCaseFolders.WithSubquery.WhereProperty(x => x.Id).In(topicSubOffice);
            }

            if (!string.IsNullOrEmpty(model.MetaCodeCaseFolder) && string.IsNullOrEmpty(model.MetaCodeCaseFolderSub))
            {
                Guid.TryParse(EntityToSearch, out var guidEntity);
                var entityCaseFolder = DocumentService.GetCaseFolderType(guidEntity);
                if (entityCaseFolder == null) return CreateErrorView(model, string.Empty);

                var allCaseFolderTypes = DocumentService.FindAllCaseFolderTypes().Where(x => x.Code.StartsWith(entityCaseFolder.Code)).ToArray();
                QueryOverCaseFolders = QueryOverCaseFolders.Where(x => x.EntityType.IsIn(allCaseFolderTypes));
            }
            else
            {
                if (!string.IsNullOrEmpty(EntityToSearch))
                {
                    Guid.TryParse(EntityToSearch, out var guidEntity);
                    var entityCaseFolder = DocumentService.GetCaseFolderType(guidEntity);
                    if (entityCaseFolder == null) return CreateErrorView(model, string.Empty);

                    QueryOverCaseFolders = QueryOverCaseFolders.Where(x => x.EntityType.Id == entityCaseFolder.Id);
                }
            }



            if (!model.IsClosed)
                QueryOverCaseFolders = QueryOverCaseFolders.Where(x => !x.IsClosed);

            if (!string.IsNullOrEmpty(titleToSearch))
            {
                QueryOverCaseFolders = QueryOverCaseFolders.WhereRestrictionOn(x => x.Name).IsLike("%" + titleToSearch + "%");
            }

            //Realiza subconsulta para consultar los metadatos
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
            model.listCaseFolderCount = QueryOverCaseFolders.TotalCount();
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

        private IPagination<CaseFolder> OrderAndPaginationQueryOverFUID(IQueryOver<CaseFolder, CaseFolder> items, ListInfo listInfo)
        {
            if (items != null)
            {
                items = DocumentService.OrderCaseFoldersBy(items, listInfo.SortColumn = "DateCreated", listInfo.SortAscending = true);
                return items.AsPagination(1, 1000000);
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

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetEntityTypeFilter(string orgCode, string officeProd, string organizationTypeRolelink = "")
        {
            var entitys = new List<object>();

            if (!string.IsNullOrEmpty(orgCode))
            {
                Guid.TryParse(officeProd, out var idOffice);
                var office = UserService.GetOrganization(idOffice);
                //var allEntity = CustomFieldService.FindAllEntityTypesQueryOver().Where(x => x.GetType() == typeof(CaseFolderType) && (x.Code.Length > 5 && x.Code.Length <= 8 || x.Code == "80201.302") && (x.Name.SingleString.IsLike("%" + orgCode + "%") || x.Code.IsLike("%" + orgCode + "%"))).OrderBy(x => x.Code);
                var allEntity = CustomFieldService.FindAllEntityTypes().Where(x => x.GetType() == typeof(CaseFolderType) && (x.Code.Length > 5 && x.Code.Length <= 8 || x.Code == "80201.302") && x.Parent.Code == office.Code && (x.Name.SingleString.ToString().Contains(orgCode) || x.Code.ToLower().Contains(orgCode.ToLower()))).OrderBy(x => x.Code);
                entitys.AddRange(allEntity.Select(x => new { id = x.Id, name = x.Name.SingleString, code = x.Code }));

            }

            return Json(entitys);
        }

        [RequiresPermission("")]
        [AcceptVerbs("GET", "POST")]
        public ActionResult ReportFuid(string ids, string objeto, string office)
        {

            var listGuids = new List<Guid>();

            foreach (var item in ids.Split(','))
            {
                if (string.IsNullOrEmpty(item)) continue;

                listGuids.Add(Guid.Parse(item));
            }


            var caseFoldersQueryOver = DocumentService.FindAllCaseFoldersQueryOver().WhereRestrictionOn(x => x.Id).IsIn(listGuids.ToArray());
            var caseFolders = caseFoldersQueryOver.AsPagination(1, 1000000);


            if (caseFolders != null && caseFolders.TotalItems > 0)
            {
                string templateFile = Server.MapPath("~/Config/AGN/Reporte_FUID.xlsx");
                string outputFile = Server.MapPath("~/Config/AGN/Reporte_FUID_result.xlsx");

                var created = ReportFUIDCustomTransmilenio(templateFile, outputFile, caseFolders, this, objeto, office);

                var root = Server.MapPath("~/Config/AGN/");

                if (created)
                {

                    using (ExcelEngine excelEngine = new ExcelEngine())
                    {
                        IApplication application = excelEngine.Excel;
                        application.DefaultVersion = ExcelVersion.Excel2016;
                        IWorkbook workbook = application.Workbooks.Open(root + "Reporte_FUID_result.xlsx", ExcelOpenType.Automatic);
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            workbook.SaveAs(memoryStream);
                            memoryStream.Position = 0;
                            TempData["OutPut"] = memoryStream.ToArray();
                        }

                        return new JsonResult()
                        {
                            Data = new { FileGuid = "OutPut", FileName = "ReportFUID.xlsx"}
                        };
                    }



                    //var cd = new ContentDisposition
                    //{
                    //    FileName = "ReportFUID.xlsx",
                    //    Inline = false,
                    //};
                    //Response.AppendHeader("Content-Disposition", cd.ToString());
                    //return File(outputFile, "xml");
                }
            }
            return null;
        }


        [RequiresPermission("")]
        [AcceptVerbs("GET", "POST")]
        public ActionResult ReportFuidPDF(string ids, string objeto, string office)
        {
            var listGuids = new List<Guid>();

            foreach (var item in ids.Split(','))
            {
                if (string.IsNullOrEmpty(item)) continue;

                listGuids.Add(Guid.Parse(item));
            }


            var caseFoldersQueryOver = DocumentService.FindAllCaseFoldersQueryOver().WhereRestrictionOn(x => x.Id).IsIn(listGuids.ToArray());
            var caseFolders = caseFoldersQueryOver.AsPagination(1, 1000000);

            if (caseFolders != null && caseFolders.TotalItems > 0)
            {
                string templateFile = Server.MapPath("~/Config/AGN/Reporte_FUID.xlsx");
                string outputFile = Server.MapPath("~/Config/AGN/Reporte_FUID_result_pdf.xlsx");

                var created = ReportFUIDCustomTransmilenio(templateFile, outputFile, caseFolders, this, objeto, office);

                if (created)
                {

                    var root = Server.MapPath("~/Config/AGN/");


                    using (ExcelEngine excelEngine = new ExcelEngine())
                    {

                        IApplication application = excelEngine.Excel;
                        application.DefaultVersion = ExcelVersion.Xlsx;
                        IWorkbook workbook = application.Workbooks.Open(root + "Reporte_FUID_result_pdf.xlsx");

   

                        IWorksheet worksheet = workbook.Worksheets[0];

                        int count = 14;
                        for (int i = 0; i < caseFolders.Count(); i++)
                        {

                            worksheet["B" + count + ":C" + count + ":D" + count + ":E" + count + ":F" + count + ":G" + count + ":K" + count].WrapText = true;
                            worksheet["B" + count + ":C" + count + ":D" + count + ":E" + count + ":F" + count + ":G" + count + ":K" + count].AutofitRows();
                            worksheet["B" + count + ":C" + count + ":D" + count + ":E" + count + ":F" + count + ":G" + count + ":K" + count].RowHeight = 70;

                            count = count + i;
                        }

                        workbook.SaveAs(root + "Reporte_FUID_result_pdf.xlsx");

                        IWorkbook workbookTwo = excelEngine.Excel.Workbooks.Open(root + "Reporte_FUID_result_pdf.xlsx");

                        ExcelToPdfConverter converter = new ExcelToPdfConverter(workbookTwo);

                        PdfDocument document = converter.Convert();


                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            document.Save(memoryStream);
                            memoryStream.Position = 0;
                            TempData["OutPut"] = memoryStream.ToArray();
                        }
                        return new JsonResult()
                        {
                            Data = new { FileGuid = "OutPut", FileName = "ReportFUID.pdf" }
                        };
                    }


                    //using (ExcelEngine excelEngine = new ExcelEngine())
                    //{
                    //    IApplication application = excelEngine.Excel;
                    //    application.DefaultVersion = ExcelVersion.Excel2016;
                    //    IWorkbook workbook = application.Workbooks.Open(root + "Reporte_FUID_result.xlsx", ExcelOpenType.Automatic);



                    //    //Initialize ExcelToPdfConverterSettings
                    //    ExcelToPdfConverterSettings settings = new ExcelToPdfConverterSettings();

                    //    //workbook.SaveAs(root + "Reporte_FUID_result.xlsx");
                    //    //Load the Excel document into ExcelToPdfConverter
                    //    ExcelToPdfConverter converter = new ExcelToPdfConverter(workbook);

                    //    //Convert the Excel document to PDF with converter settings

                    //    PdfDocument document = converter.Convert();


                    //    //Save the PDF document
                    //    using (MemoryStream memoryStream = new MemoryStream())
                    //    {
                    //        document.Save(memoryStream);
                    //        memoryStream.Position = 0;
                    //        TempData["OutPut"] = memoryStream.ToArray();
                    //    }

                    //    return new JsonResult()
                    //    {
                    //        Data = new { FileGuid = "OutPut", FileName = "ReportFUID.pdf" }
                    //    };
                    //}



                    //var cd = new ContentDisposition
                    //{
                    //    FileName = "ReportFUID.pdf",
                    //    Inline = false,
                    //};
                    //Response.AppendHeader("Content-Disposition", cd.ToString());
                    //return File(root + "ExcelToPDF.pdf", "pdf");
                }
            }
            return null;
        }


        [RequiresPermission("")]
        [AcceptVerbs("GET", "POST")]
        public virtual ActionResult Download(string fileGuid, string fileName)
        {
            if (TempData[fileGuid] != null)
            {
                if (!string.IsNullOrEmpty(fileName))
                {
                    if (fileName.Contains("pdf"))
                    {
                        byte[] data = TempData[fileGuid] as byte[];
                        return File(data, "application/pdf", fileName);
                    }
                    else
                    {
                        byte[] data = TempData[fileGuid] as byte[];
                        return File(data, "application/vnd.ms-excel", fileName);
                    }
                  

                }
                return new EmptyResult();
            }
            else
            {
                // Problem - Log the error, generate a blank file,
                //           redirect to another controller action - whatever fits with your application
                return new EmptyResult();
            }
        }
        public bool ReportFUIDCustomTransmilenio(string templatePath, string outputPath, IPagination<CaseFolder> listCaseFolders, Controller controller, string objeto, string productionOffice)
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
                        #region adaption.date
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

                        #endregion
                        //Oficina productora , campos adapting.value

                        #region adaption.value
                        var valuesCells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.value."));
                        Guid.TryParse(productionOffice, out var guidOrganization);
                        Organization org = null;
                        if (guidOrganization != Guid.Empty)
                        {
                            org = UserServices.GetOrganization(guidOrganization);
                        }

                        foreach (var cell in valuesCells)
                        {
                            var resultValue = "";
                            string result = string.Empty;
                            if (cell.Value.ToString().Contains("adapting.value."))
                            {
                                switch (cell.Value.ToString().Replace("adapting.value.", ""))
                                {
                                    case "Objeto":
                                        result = objeto;
                                        break;
                                    case "ParentProductionOffice":
                                        if (org?.Parent != null)
                                        {
                                            result = org.Parent.Name + "(" + org.Parent.Code + ")"; ;
                                        }
                                        break;
                                    case "ProductionOffice":
                                        result = org.Name + "(" + org.Code + ")";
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

                        #endregion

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
                                var folder = DocumentService.GetCaseFolder(linkedHolder.Id);
                                //FOLIATION
                                Content contentsOld = null;
                                Content contentsNew = null;
                                var foliation = FoliationXmlCaseFolder(linkedHolder);

                                if (foliation.Contents.Count > 0)
                                {
                                    contentsOld = foliation.Contents.First();
                                    contentsNew = foliation.Contents.Last();
                                }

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

                                var isLast = i == listCaseFolders.TotalItems;

                                var entity = CustomFieldService.GetEntityType(linkedHolder.EntityType.Id);
                                var caracteres = entity?.Code.Length;
                                foreach (var itemConfig in listCftConfig)
                                {
                                    string value = string.Empty;
                                    FieldValue fieldValueMetadata = null;
                                    string resultValue = string.Empty;


                                    switch (itemConfig.Value)
                                    {
                                        case "Order":
                                            var valueOrder = listCaseFolders.TotalItems - order;
                                            value = valueOrder.ToString();
                                            order++;
                                            break;
                                        case "Serie/Subserie":
                                            var nameParentsCaseFolder = itemConfig.Value.Split('/');
                                            string nameSerie = string.Empty;
                                            string nameSubserie = string.Empty;

                                            if (entity != null)
                                            {
                                                //PINTAMOS SERIE
                                                try
                                                {
                                                    if (caracteres <= 8 || entity.Code == "80201.302" && entity.Code != "RootCaseFolderType")
                                                    {
                                                        nameSerie = entity?.Name.SingleString;
                                                    }
                                                    else
                                                    {
                                                        if (!entity.Parent.Code.Contains("."))
                                                        {
                                                            nameSerie = entity?.Name.SingleString;
                                                        }
                                                        else
                                                        {
                                                            nameSerie = entity?.Parent?.Name.SingleString;
                                                        }

                                                    }
                                                }
                                                catch (Exception)
                                                {

                                                    nameSerie = string.Empty;
                                                }
                                                //PINTAMOS SUBSERIE
                                                try
                                                {
                                                    if (caracteres >= 9 && entity.Code != "80201.3022" && entity.Code != "RootCaseFolderType")
                                                    {
                                                        nameSubserie = entity.Name.SingleString;
                                                    }
                                                }
                                                catch (Exception)
                                                {
                                                    nameSubserie = string.Empty;
                                                }

                                                value = nameSerie + "/" + nameSubserie;
                                            }
                                            break;
                                        case "CodeSubserie":
                                            //PINTAMOS SUBSERIE
                                            if (entity != null)
                                            {
                                                try
                                                {
                                                    if (caracteres >= 9 && entity.Code != "80201.3022" && entity.Code != "RootCaseFolderType")
                                                    {
                                                        value =  entity.Code;
                                                    }
                                                }
                                                catch (Exception)
                                                {
                                                    value = string.Empty;
                                                }
                                            }
                                            break;

                                        case "Serie":
                                            //PINTAMOS SERIE
                                            if (entity != null)
                                            {
                                                try
                                                {
                                                    if (caracteres <= 8 || entity.Code == "80201.302" && entity.Code != "RootCaseFolderType")
                                                    {
                                                        value =  entity.Code;
                                                    }
                                                    else
                                                    {
                                                        if (!entity.Parent.Code.Contains("."))
                                                        {
                                                            value =  entity.Code;
                                                        }
                                                        else
                                                        {
                                                            value = entity.Parent.Code ;
                                                        }

                                                    }
                                                }
                                                catch (Exception)
                                                {

                                                    value = string.Empty;
                                                }
                                            }
                                            break;
                                        case "FechaInicial":
                                            //PINTAMOS fECHA OFICIAL DEL DOCUMENTO MAS VIEJO EN EL EXPEDIENTE(CONTANDO SUBEXPEDIENTES)
                                            if (contentsOld != null)
                                            {
                                                resultValue = contentsOld.DateCreated.ToString();
                                                value += resultValue.ToLower() == "false" ? "No" : resultValue.ToLower() == "true" ? "Si" : resultValue;
                                            }
                                            break;
                                        case "FechaFinal":
                                            //PINTAMOS fECHA OFICIAL DEL DOCUMENTO MAS NUEVO EN EL EXPEDIENTE(CONTANDO SUBEXPEDIENTES)
                                            if (contentsNew != null)
                                            {
                                                resultValue = contentsNew.DateCreated.ToString();
                                                value += resultValue.ToLower() == "false" ? "No" : resultValue.ToLower() == "true" ? "Si" : resultValue;
                                            }
                                            break;
                                        case "Other":
                                            //VALOR POR DEFECTO
                                            value = "Almacenamiento en disco";
                                            break;
                                        case "Support":
                                            //VALOR POR DEFECTO
                                            value = "Medio tecnológico";
                                            break;
                                        case "Exp.UbicFisica.Folios":
                                            //NUMERO DE PAGINAS DE DOCUMENTOS,CONTANDO ANEXOS + SUBEXPEDIENTES
                                            if (foliation.Contents.Count >= 1)
                                            {
                                                Field field = CustomFieldService.GetField("Exp.UbicFisica.Folios");
                                                if (field != null)
                                                {
                                                    linkedHolder.SetFieldValue(field, foliation.Contents.Last().EndPage);
                                                    DocumentService.SaveCaseFolder(linkedHolder, false);
                                                    fieldValueMetadata = linkedHolder.GetFieldValue("Exp.UbicFisica.Folios");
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
                                                }
                                            }
                                            else
                                            {
                                                value = string.Empty;
                                            }
                                            break;
                                        case "Tomo":
                                            //NUMERO DE TOMOS -- -SUBEXPEDIENTES
                                            if (linkedHolder.Children.Count >= 1)
                                            {

                                                value = linkedHolder.Children.Count.ToString();
                                            }
                                            else
                                            {
                                                var valueTomo = linkedHolder.GetFieldValue("Exp.UbicFisica.Tomos");
                                                if (valueTomo != null)
                                                {
                                                    value = !string.IsNullOrEmpty(valueTomo.RawValue) ? valueTomo.RawValue.Split(';').First() : string.Empty;
                                                }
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
                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.WrapText = true;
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
        public XmlFoliationSerializer FoliationXmlCaseFolder(CaseFolder linkedHolder)
        {
            XmlFoliationSerializer foliation = null;
            var scList = new List<StaticContent>();

            scList.AddRange(linkedHolder.Documents);
            foreach (var subCaseFolder in linkedHolder.Children)
            {
                scList.AddRange(subCaseFolder.Documents);
                var holdersSubCaseFolder = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == subCaseFolder && x.IsReference);
                if (holdersSubCaseFolder != null)
                {
                    scList.AddRange(holdersSubCaseFolder.Select(x => x.Document));

                }
            }
            var holders = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == linkedHolder && x.IsReference);
            if (holders != null)
            {
                scList.AddRange(holders.Select(x => x.Document));

            }

            //LoadContentsModel
            var xmlFile = new XmlResult<StaticContent>(scList.OrderBy(x => x.OfficialDate), new List<string> { "AnnexesFileNames", "Author", "Class", "Comments", "DateModified", "Description", "ExpiryDateRiskInformation",
                "Files", "Folder", "GlobalDate", "HasCachedAcl", "HasRelations", "HibernateLazyInitializer", "IsActive", "IsActiveVersion", "IsArchived", "IsAssingPermission",
                "IsDocumentTypeVersionable", "IsDraft", "IsExecutePermission", "IsLabeled", "IsLocked", "IsRecord", "IsRegistered", "IsRemoved", "Keywords", "LabeledDate", "Language", "LocalDate",
                "LockedBy", "Metadata", "MetaDescription", "MetaKeyWords", "MetaTitle", "Mode", "MotiveRiskInformation", "NoInheritPermissions", "PathMainFile", "Reason", "RecordAuthor",
                "RecordFile", "Reference", "RiskLevelInformation", "Schemas", "Title", "VersionDetail", "VersionSerieId", "WorkflowId", "WorkflowName", "WorkflowState",
                "WorkflowStateDate", "Contents", "AclEntries", "ActionNames", "Children", "FieldValues", "RecordDateHashChecked", "Code", "Name", "EntityType", "EntityTypeName", "RecordDateCreated", "DateClassification",
            "Mark","Function", "Format", "FileSize", "Source", "CasefolderId","CasefolderCode","VersionLabel","Id", "PagesAuto", "NumFolios", "OfficialDate"}, false);


            bool custom = true;
            var xmlString = xmlFile.BuildFoliationXmlCustom(linkedHolder.Id, linkedHolder.Code, Tools.GetDateClassification, Tools.GetIsReference, Tools.GetFileAnnxeInServer, false, custom);

            if (!xmlString.IsNullOrEmpty())
            {

                XmlSerializer serializer = new XmlSerializer(typeof(XmlFoliationSerializer));
                StringReader read = new StringReader(xmlString);
                foliation = (XmlFoliationSerializer)serializer.Deserialize(read);
            }

            return foliation;
        }

        public static List<SelectListItem> OrganizationList()
        {
            List<SelectListItem> org = new List<SelectListItem>();
            var UserService = ServiceLocator.Current.GetInstance<IUserService>();
            var allOrg = UserService.FindAllEnableOrganizations().Where(x => x.OrganizationType.Code == "Org.Dependencia").OrderBy(x => x.Name);

            foreach (var item in allOrg)
            {
                org.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.Name });
            }

            return org;

        }
        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public  ActionResult EntityList(string officeProd)
        {

            var sb = new StringBuilder();
            var CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var UserService = ServiceLocator.Current.GetInstance<IUserService>();
            Guid.TryParse(officeProd, out var idOffice);
            var office = UserService.GetOrganization(idOffice);
            
            sb.Append("<tr id=\"filaEntity\">");
            sb.Append("<td class=\"tcolumna1\"  style=\"vertical-align: middle;\">" + this.Resource("Document, CaseFolderType") + "</td>");
            sb.Append("<td class=\"tcolumna2\">");
            sb.Append("<Select id=\"EntityList\"  class=\"form-control\" name=\"EntityList\">");
            sb.Append(string.Format("<option value=\"{0}\">{1}</option>", string.Empty, "Seleccionar"));
            if (office != null)
            {
                var allEntity = DocumentService.FindAllCaseFolderTypes().Where(x => x.Parent.Code == office.Code && (x.Code.Length > 5 && x.Code.Length <= 8 || x.Code == "80201.302")).OrderBy(x => x.Code);
                foreach (var item in allEntity)
                {
                    sb.Append(string.Format("<option value=\"{0}\">{1}</option>", item.Id, item.Code + " - " + item.Name.SingleString));
                }
            }
            sb.Append("</Select>");
            sb.Append("<input id=\"MetaCodeCaseFolder\"  name=\"MetaCodeCaseFolder\"  type=\"hidden\">");
            sb.Append("</td>");
            sb.Append("</tr>");

            return Json(sb.ToString());
        }



        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult EntityListSub(string casefolderType)
        {

            var sb = new StringBuilder();
            var CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            Guid.TryParse(casefolderType, out var idCaseFolderType);
            var serie = DocumentService.GetCaseFolderType(idCaseFolderType);
           
            sb.Append("<tr id=\"filaEntitySub\" >");
            sb.Append("<td class=\"tcolumna1\"  style=\"vertical-align: middle;\">" + this.Resource("Document, CaseFolderType").Replace("Serie", "Subserie") + "</td>");
            sb.Append("<td class=\"tcolumna2\">");
            sb.Append("<Select id=\"EntityListSub\"  class=\"form-control\" name=\"EntityListSub\">");
            sb.Append(string.Format("<option value=\"{0}\">{1}</option>", string.Empty, "Seleccionar"));
            if (serie != null)
            {
                var allEntity = DocumentService.FindAllCaseFolderTypes().Where(x => x.Parent.Code == serie.Code).OrderBy(x => x.Code);
                foreach (var item in allEntity)
                {
                    sb.Append(string.Format("<option value=\"{0}\">{1}</option>", item.Id, item.Code + " - " + item.Name.SingleString));
                }
            }
            sb.Append("</Select>");
            sb.Append("</td>");
            sb.Append("</tr>");

            return Json(sb.ToString());
        }
    }
}