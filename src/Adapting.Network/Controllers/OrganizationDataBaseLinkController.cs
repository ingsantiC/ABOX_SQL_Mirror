
using Adapting.Common.Exceptions;

namespace Adapting.Network.Controllers
{
    using System.Web.Script.Serialization;
	using Adapting.Core.Web.Util;
    using Core.Web.Models;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using iTextSharp.text;
    using iTextSharp.text.pdf;
    using Microsoft.Practices.ServiceLocation;

    [Area("Network")]
    //[ManagesEntity("Organizations")]
    public class OrganizationDataBaseLinkController : Controller
    {
        private static IUserService _userService;

        private static IUserService UserService
        {
            get { return _userService ?? (_userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }
        
        private static IEnumerable<Organization> GetFilteredOrganizations(string orgType, string orgParent)
        {
            IEnumerable<Organization> result = new List<Organization>();
            
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var organizations = userService.FindAllOrganizations().Where(x=> x.Enabled).ToList();

            Guid guid;
            if(Guid.TryParse(orgParent, out guid))
            {
                result = organizations.Where(x => x.Parent != null &&
                                            x.Parent.Id == guid &&
                                            x.OrganizationType.Code == orgType);
            }
            else
            {
                result = organizations.Where(x => x.Parent != null &&
                                            x.Parent.Code == orgParent &&
                                            x.OrganizationType.Code == orgType);
            }

            return result;
        }

        private static IQueryable<Organization> GetFilteredOrganizationsQueryable(string orgType, string orgParent, bool someone = false, bool isSearch = false)
        {
            IQueryable<Organization> result;

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            IQueryable<Organization> organizations = null;

            if (someone || isSearch)
            {
                organizations = userService.FindAllOrganizations();
            }
            else
            {
                organizations = userService.FindAllOrganizations().Where(x => x.Enabled);
            }

            Guid guid;
            if (Guid.TryParse(orgParent, out guid))
            {
                result = organizations.Where(x => x.Parent != null &&
                                            x.Parent.Id == guid &&
                                            x.OrganizationType.Code == orgType);
            }
            else
            {
                result = organizations.Where(x => x.Parent != null &&
                                            x.Parent.Code == orgParent &&
                                            x.OrganizationType.Code == orgType);
            }

            return result;
        }

        [RequiresPermission("")]
        public JsonResult GetOrganizations(string orgName, string orgType, string orgParent, bool someone = false)
        {
            IEnumerable<Organization> result = new List<Organization>();
            List<object> orgs = new List<object>();

            if (!string.IsNullOrEmpty(orgName))
            {

                var filteredOrganizations = GetFilteredOrganizationsQueryable(orgType, orgParent, someone);

                result = filteredOrganizations.Where(x => x.Name.ToLower().Contains(orgName.ToLower()) || 
                                                          x.Code.ToLower().Contains(orgName.ToLower()) /*||*/
                                                          /*GetNombreContacto(x).ToLower().Contains(orgName.ToLower())*/).OrderBy(( x => x.Name)).ToList();

                foreach (var org in result)
                {
                    orgs.Add(new { id = org.Id.ToString(), name = org.Name, code = org.Code });
                }
            }

            return Json(orgs);
        }

        [RequiresPermission("")]
        public JsonResult GetOrganizationsForSearch(string orgName, string orgType, string orgParent, bool someone = false)
        {
            IEnumerable<Organization> result = new List<Organization>();
            List<object> orgs = new List<object>();

            if (!string.IsNullOrEmpty(orgName))
            {

                var filteredOrganizations = GetFilteredOrganizationsQueryable(orgType, orgParent, someone, true);

                result = filteredOrganizations.Where(x => x.Name.ToLower().Contains(orgName.ToLower()) ||
                                                          x.Code.ToLower().Contains(orgName.ToLower()) /*||*/
                    /*GetNombreContacto(x).ToLower().Contains(orgName.ToLower())*/).OrderBy((x => x.Name)).ToList();

                foreach (var org in result)
                {
                    orgs.Add(new { id = org.Id.ToString(), name = org.Name, code = org.Code, enabled = org.Enabled });
                }
            }

            return Json(orgs);
        }

        private static string GetNombreContacto(Organization organization)
        {
            StaticContent staticContent = organization.Content;
            string nombreContacto = string.Empty;

            if (staticContent != null)
            {
                FieldValue fieldValue = staticContent.GetFieldValue("nombrecontacto");

                if(fieldValue != null)
                {
                   nombreContacto = fieldValue.Value;
                }
            }

            return nombreContacto;
        }

        [RequiresPermission("View")]
        public ActionResult GetOrgForm(string id, string orgType, string orgParent, string fieldName, string name)
        {
            var model = new OrganizationDataBaseLinkFormViewModel();
            model.FieldName = fieldName;
            model.IsCodeEditable = UserService.IsOrganizationCodeEditable();

            // Tipo de organización
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            OrganizationType organizationType = userService.GetOrganizationType(orgType);

            // Campos obligatorios
            List<Field> fields = new List<Field>();
            foreach (var schema in organizationType.Schemas)
            {
                foreach (var field in schema.Fields)
                {
                    if(field.Featured)
                    {
                        fields.Add(field);
                    }
                }
            }
            
            // Obtener organización
            if (!string.IsNullOrEmpty(id))
            {
                model.Item = userService.GetOrganization(Guid.Parse(id));
            }
            else
            {
                model.Item.Name = name;

                var parent = userService.GetOrganization(orgParent);
                var generateOrganizationCode = userService.GenerateOrganizationCode(parent, organizationType, false);
                model.Item.Code = generateOrganizationCode;
            }

            // FieldValues
            if (model.Item != null && !string.IsNullOrEmpty(model.Item.Code))
            {
                foreach (var field in fields)
                {
                    FieldValue fieldValue = model.Item.Content.GetFieldValue(field.Code);

                    if(fieldValue != null)
                    {
                        model.FieldValues.Add(fieldValue);
                    }
                    else
                    {
                        fieldValue = new FieldValue();
                        fieldValue.Field = field;
                        fieldValue.Value = string.Empty;

                        model.FieldValues.Add(fieldValue);
                    }
                }
            }
            else
            {
                foreach (var field in fields)
                {
                    FieldValue fieldValue = new FieldValue();
                    fieldValue.Field = field;
                    fieldValue.Value = string.Empty;

                    model.FieldValues.Add(fieldValue);
                }
            }

            if(model.FieldValues != null)
                model.FieldValues = model.FieldValues.OrderBy(x => x.Field.Position).ToList();

            model.organizationType = orgType;
            model.organizationParent = orgParent;

            return View("~/Areas/Network/Views/Organizations/OrganizationDataBaseLink.cshtml", model);
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult SaveOrganization(string fieldName, string orgId, string orgType, string orgParent, string array, string codeGenerate)
        {
            try
            {
                // Deserializar los datos del json array
                Dictionary<string, string> dic = GetMetadataValues(fieldName, array);

                // Verificar si existe la organización que se quiere guardar
                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                Organization organization = null;

                if (orgId != Guid.Empty.ToString())
                {
                    organization = userService.GetOrganization(Guid.Parse(orgId));
                }

                var isNew = organization == null;

                // Si la oraganización es nueva
                if (isNew)
                {
                    organization = new Organization();

                    IEnumerable<KeyValuePair<string, string>> keyValuePairs =
                        dic.Where(x => x.Key != "code" && x.Key != "name" && x.Key != "eneratedCode");

                    foreach (var keyValuePair in keyValuePairs)
                    {
                        NewFieldValue(organization, keyValuePair);
                    }
                }
                    // Si la oraganización ya existe en abox
                else
                {
                    IEnumerable<KeyValuePair<string, string>> keyValuePairs =
                        dic.Where(x => x.Key != "code" && x.Key != "name" && x.Key != "eneratedCode");

                    int sw;

                    foreach (var keyValuePair in keyValuePairs)
                    {
                        if (keyValuePair.Value == fieldName + "Hidden")
                        {
                            continue;
                        }

                        sw = 0;

                        for (int i = 0; i < organization.Content.FieldValues.Count; i++)
                        {
                            if (organization.Content.FieldValues[i].Field != null &&
                                organization.Content.FieldValues[i].Field.Code == keyValuePair.Key)
                            {
                                organization.Content.FieldValues[i].Value = keyValuePair.Value;
                                sw = 1;
                            }
                        }

                        if (sw == 0)
                        {
                            NewFieldValue(organization, keyValuePair);
                        }
                    }
                }

                // Establecer los datos basicos de la organización
                SetOrganizationBasicData(organization, dic, orgType, orgParent, isNew, codeGenerate);

                var org = userService.SaveOrganization(organization);

                if (org == null)
                {
                    return Json(false);
                }

                List<object> orgs = new List<object>();
                orgs.Add(new {id = organization.Id.ToString()});
                return Json(orgs);
            }
            catch(Exception)
            {
                return Json(false);
            }
        }

        private static Dictionary<string, string> GetMetadataValues(string fieldName, string array)
        {
            var dic = new Dictionary<string, string>();

            var js = new JavaScriptSerializer();
            var organizationData = (object[])js.DeserializeObject(array);

            if (organizationData != null)
            {
                for (int index = 0; index < organizationData.Length - 1; index++)
                {
                    var newFeature = (Dictionary<string, object>)organizationData[index];
                    string key = string.Empty;
                    string value = string.Empty;

                    for (int i = 0; i < newFeature.Count; i++)
                    {
                        var keyValuePair = newFeature.ElementAt(i);

                        if ((string) keyValuePair.Value == fieldName + "Hidden")
                        {
                            continue;
                        }

                        if (i == 0)
                        {
                            if(index == 0)
                            {
                                key = "code";
                            }

                            if(index == 1)
                            {
                                key = "name";
                            }

                            if(index > 1)
                            {
                                int start = fieldName.Length + 1;
                                int end = keyValuePair.Value.ToString().Length - start;

                                key = keyValuePair.Value.ToString().Substring(start, end);
                            }
                        }
                        else
                        {
                            value = keyValuePair.Value.ToString();
                        }
                    }

                    if(!string.IsNullOrEmpty(key))
                    {
                        dic.Add(key, value);
                    }
                    
                }
            }

            return dic;
        }

        private static void SetOrganizationBasicData(Organization organization, Dictionary<string, string> dic, string orgType, string orgParent, bool isNew, string codeGenerate)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var contentsService = ServiceLocator.Current.GetInstance<IContentService>();

            OrganizationType organizationType = userService.GetOrganizationType(orgType);

            Organization parent;

            Guid guid;
            if (Guid.TryParse(orgParent, out guid))
            {
                parent = userService.GetOrganization(guid);
            }
            else
            {
                parent = userService.GetOrganization(orgParent);
            }

            organization.Code = dic["code"].Trim();

            if (isNew)
            {
                if ((string.IsNullOrEmpty(codeGenerate) || organization.Code == codeGenerate) || contentsService.CountContentsByCode(organization.Code) > 0 || string.IsNullOrEmpty(organization.Code))
                {
                    var newCodeFound = false;
                    var count = 0;

                    while (!newCodeFound && count < 6)
                    {
                        organization.Code = userService.GenerateOrganizationCode(parent, organizationType, true);
                        newCodeFound = contentsService.CountContentsByCode(organization.Code) <= 0;
                        count++;
                    }

                    //Si el código existe en Abox genera un error
                    if (!newCodeFound)
                    {
                        throw new InvalidContentCodeGenerationException("Se ha producido un problema en el código propuesto, intente guardar nuevamente.");
                    }
                }
                else if (UserService.OrganizationCount(organization.Code) > 0)
                {
                    throw new InvalidContentCodeGenerationException("El codigo ingresado ya existe.");
                }
                else
                {
                    //Para ningún caso.
                }
            }
            
            
            organization.Name = dic["name"].Trim();
            organization.Content.Code = organization.Code + "_content";
            organization.Content.Name = organization.Name;

            organization.OrganizationType = organizationType;
            organization.Parent = parent;
            organization.Enabled = true;
        }

        private static void NewFieldValue(Organization organization, KeyValuePair<string, string> keyValuePair)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            var field = customFieldService.GetField(keyValuePair.Key);

            FieldValue fieldValue = new FieldValue();
            fieldValue.Field = field;
            fieldValue.Value = keyValuePair.Value;

            organization.Content.FieldValues.Add(fieldValue);
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ValidateOrganizationCode(string orgId, string orgCode, string codeGenerate)
        {
            var isNew = orgId == Guid.Empty.ToString();
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            Organization organization = userService.GetOrganization(orgCode);

            if (!isNew)
            {                
                if (organization != null && organization.Id.ToString() != orgId)
                {
                    return Json(false);
                }

                return Json(true);
            }
            else
            {
                if (orgCode == codeGenerate)
                {
                    return Json(true);
                }
                else if (organization != null)
                {
                    return Json(false);
                }
                else
                {
                    //Para ningún caso.
                }
            }

            return Json(true);
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult GenerateTag(string orgId, string documentCode, string contentId)
        {
            if(!string.IsNullOrEmpty(orgId))
            {
                Guid result;
                if(Guid.TryParse(orgId, out result))
                {
                    Organization organization = UserService.GetOrganization(result);

                    if(organization != null)
                    {
                        var pdf = BuildPdf(organization, documentCode);
                        return File(pdf, "application/pdf", string.Format("DocumentTag_{0}.pdf", DateTime.Now.ToLocalTime()));
                    }
                }
            }
            
            return Json(true);
        }

        private static byte[] BuildPdf(Organization organization, string documentCode)
        {
            // Ruber
            var config = FileUtils.LoadPrintConfig();

            // Leer margenes de archivo de propiedades
            string rawMargins;
            var marginsResult = new[] { 0f, 0f, 0f, 0f };
            if (config.TryGetValue("pageMargins", out rawMargins))
            {
                var margins = rawMargins.Split(';');
                var elementCount = margins.Length;
                for (var i = 0; i < 4; i++)
                {
                    if (i < elementCount)
                    {
                        float.TryParse(margins[i], out marginsResult[i]);
                    }
                    else
                    {
                        break;
                    }
                }
            }

            // Crear Documento PDF, margenes y tipo de hoja
            var document = new Document(new Rectangle(388 /* 4*72 */, 108 /* 1.5*72 */));
            document.SetMargins(marginsResult[0], marginsResult[1], marginsResult[2], marginsResult[3]);
            document.SetPageSize(PageSize.LETTER);

            var memoryStream = new MemoryStream();
            PdfWriter.GetInstance(document, memoryStream);
            document.Open();
            DrawPdf(document, organization, config, documentCode);
            document.Close();
            return memoryStream.ToArray();
        }

        private static void DrawPdf(Document document, Organization organization, Dictionary<string, string> config, string documentCode)
        {
            // Table principal
            var mainTable = new PdfPTable(3);
            mainTable.TotalWidth = 591f;
            mainTable.LockedWidth = true;
            float[] widths = new[] { 289f, 13f, 289f };
            mainTable.SetWidths(widths);

            // LabelBorder
            string labelBorderT;
            var labelBorder = 0;
            if (config.TryGetValue("labelBorder", out labelBorderT))
            {
                int.TryParse(labelBorderT, out labelBorder);
            }

            // CellHeight
            string cellHeightT;
            var cellHeight = 72f;
            if (config.TryGetValue("cellHeight", out cellHeightT))
            {

                float.TryParse(cellHeightT, out cellHeight);
            }

            // Celda
            var cell = CreateCell(labelBorder, config, organization, documentCode);

            mainTable.AddCell(cell);

            var centerCell = new PdfPCell { Border = 0 };
            mainTable.AddCell(centerCell);

            var emptyCell = new PdfPCell { Border = labelBorder, FixedHeight = cellHeight };
            mainTable.AddCell(emptyCell);

            document.Add(mainTable);
        }

        private static IEnumerable<string> GetOrganizationFieldsCodes(Dictionary<string, string> config)
        {
            var fieldCodesResult = new List<string>();
            string organizationFieldCodes;
            if (config.TryGetValue("organizationFieldCodes", out organizationFieldCodes))
            {
                var fieldCodes = organizationFieldCodes.Split(';');
                fieldCodesResult.AddRange(fieldCodes);
            }

            return fieldCodesResult;
        }

        private static IEnumerable<string> GetDocumentFieldsCodes(Dictionary<string, string> config)
        {
            var fieldCodesResult = new List<string>();
            string documentFieldCodes;
            if (config.TryGetValue("documentFieldCodes", out documentFieldCodes))
            {
                var fieldCodes = documentFieldCodes.Split(';');
                fieldCodesResult.AddRange(fieldCodes);
            }

            return fieldCodesResult;
        }

        public static PdfPCell CreateCell(int labelBorder, Dictionary<string, string> config, Organization organization, string documentCode)
        {
            // 1 Elemento - Tabla (2)
            var table = new PdfPTable(2) { TotalWidth = 284f, LockedWidth = true };
            var widths = new[] { 185f, 99f };
            table.SetWidths(widths);
            
            // RowTextHeight
            string rowTextHeightT;
            var rowTextHeight = 9f;
            if (config.TryGetValue("rowTextHeight", out rowTextHeightT))
            {
                float.TryParse(rowTextHeightT, out rowTextHeight);
            }

            // Parrafo Nombre de la organización
            var p1 = GetFormattedText(organization.Name);
            p1.SetLeading(3.0f, 0.0f);
            p1.Font.SetStyle(Font.BOLD);
            // Celda Nombre de la organización
            var cell1 = new PdfPCell { FixedHeight = rowTextHeight, Border = 0 };
            cell1.AddElement(p1);

            // Parrafo Fecha actual
            var p2 = GetFormattedText(DateTime.Now.ToString());
            p2.SetLeading(3.0f, 0.0f);
            p2.Alignment = Element.ALIGN_RIGHT;
            // Celda Fecha actual
            var cell2 = new PdfPCell{ Border = 0, FixedHeight = rowTextHeight, PaddingRight = 8};
            cell2.AddElement(p2);

            // Parrafo Nombre de contacto
            string nombreContacto = string.Empty;
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            if (contentService != null)
            {
                IEnumerable<string> fieldCodesResult = GetDocumentFieldsCodes(config);
                var document = contentService.GetContentByCode(documentCode);

                if(document != null && fieldCodesResult.Any())
                {
                    FieldValue contactNameFieldValue = document.GetFieldValue(fieldCodesResult.First());

                    if(contactNameFieldValue != null)
                    {
                        nombreContacto = contactNameFieldValue.Value;
                    }
                }
            }

            var p3 = GetFormattedText(nombreContacto);
            p3.SetLeading(3.0f, 0.0f);
            p3.Font.SetStyle(Font.BOLD);
            // Celda Nombre de contacto
            var cell3 = new PdfPCell{ Border = 0, FixedHeight = rowTextHeight};
            cell3.AddElement(p3);

            // Parrafo Código de la organización
            var p4 = GetFormattedText(organization.Code);
            p4.SetLeading(3.0f, 0.0f);
            p4.Alignment = Element.ALIGN_RIGHT;
            // Celda Código del documento
            var cell4 = new PdfPCell{Border = 0, FixedHeight = rowTextHeight, PaddingRight = 8};
            cell4.AddElement(p4);

            // Añadir celdas a tablas
            table.AddCell(cell1);
            table.AddCell(cell2);
            table.AddCell(cell3);
            table.AddCell(cell4);

            var cell = new PdfPCell { Border = labelBorder, PaddingLeft = 5, PaddingTop = 2 };
            cell.AddElement(table);

            IList<FieldValue> fieldValues = organization.Content.FieldValues;
            AddLastData(fieldValues, config, cell);

            return cell;
        }

        private static Paragraph GetFormattedText(string text, Font font = null)
        {
            //ajuste por libreria nueva
            var font6 = font ?? new Font(Font.FontFamily.HELVETICA, 6);
            Paragraph p = new Paragraph(text, font6);  

            if(string.IsNullOrEmpty(text))
            {
                p = new Paragraph(text, font6);       
            }
            else
            {
                if (text.Length > 75)
                {
                    //ajuste por libreria nueva
                    var font5 = new Font(Font.FontFamily.HELVETICA, 5);
                    p = new Paragraph(text.Shorten(85), font5);
                }
            }

            p.SetLeading(7.0f, 0.0f);
            return p;
        }

        private static void AddLastData(IEnumerable<FieldValue> fieldValues, Dictionary<string, string> config, PdfPCell cell)
        {
            if (fieldValues != null)
            {
                // Leer metadatos del archivo de propiedades
                IEnumerable<string> fieldCodesResult = GetOrganizationFieldsCodes(config);

                foreach (var fieldCode in fieldCodesResult)
                {
                    if (fieldCode != "NombreContacto")
                    {
                        IEnumerable<FieldValue> fvs = fieldValues.Where(x => x.Field.Code == fieldCode);

                        if (fvs.Count() > 0)
                        {
                            string value = fvs.First().Value;
                            var p = GetFormattedText(value);
                            p.IndentationLeft = 1;
                            cell.AddElement(p);
                        }
                    }
                }
            }
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ValidateRequiredFields(string fieldName, string orgId, string orgType, string orgParent, string array)
        {
            StringBuilder stringBuilder = new StringBuilder();

            List<Field> compulsoryFields = new List<Field>();
            OrganizationType organizationType = UserService.GetOrganizationType(orgType);

            foreach (var metadataValue in organizationType.Schemas)
            {
                foreach (var field in metadataValue.Fields)
                {
                    if (field.Compulsory)
                    {
                        compulsoryFields.Add(field);
                    }
                }
            }

            Dictionary<string, string> metadataValues = GetMetadataValues(fieldName, array);

            foreach (var metadataValue in metadataValues)
            {
                switch (metadataValue.Key.ToLower())
                {
                    case "code":

                        if(string.IsNullOrEmpty(metadataValue.Value.Trim()))
                        {
                            stringBuilder.AppendLine("El código no puede estar vácio");
                        }

                        break;

                    case "name":

                        if (string.IsNullOrEmpty(metadataValue.Value.Trim()))
                        {
                            stringBuilder.AppendLine("El nombre no puede estar vácio");
                        }

                        break;

                    default:

                        foreach (var compulsoryField in compulsoryFields)
                        {
                            if(compulsoryField.Code.ToLower() == metadataValue.Key.ToLower())
                            {
                                if(string.IsNullOrEmpty(metadataValue.Value))
                                {
                                    stringBuilder.AppendLine(string.Format("El {0} no puede estar vácio", compulsoryField.Name.ToString()));
                                }
                            }
                        }

                        break;
                }
            }

            return Json(stringBuilder.ToString());
        }
    }
}