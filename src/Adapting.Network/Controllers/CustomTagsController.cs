namespace Adapting.Network.Controllers
{
    using System.Linq;
    using System.Text.RegularExpressions;
    using Core.Web.ActionResults;
    using Core.Web.Util;
    using Common.Interfaces;
    using Core.Membership;
    using Common.Culture;
    using Core.Contents;
    using Core.Metadata;
    using Common.Attributes;
    using Common.Util;
    using Models;
    using System.Collections.Generic;
    using System.IO;
    using iTextSharp.text;
    using Microsoft.Practices.ServiceLocation;
    using System;
    using System.Web.Mvc;
    using Core.Web.ActionFilters;
    using iTextSharp.text.pdf;
    using Core.Web.Controllers;
    using Adapting.Network.Services;

    [Area("Document")]
    [ManagesEntity("Tag")]
    public class CustomTagsController : BaseController<TagModel>
    {
        [RequiresPermission("")]
        public ActionResult MultipleLabeled(TagModel model)
        {
            var parameters = Request.Params;
            string firstPositionT;
            firstPositionT = !string.IsNullOrEmpty(parameters.Get("firstPosition")) ? parameters.Get("firstPosition") : model.FirstPosition;
            int firstPosition;
            if (!int.TryParse(firstPositionT, out firstPosition))
            {
                firstPosition = 1;
            }

            if (firstPosition <= 0)
            {
                firstPosition = 1;
            }
            string elementsAmountT;
            elementsAmountT = !string.IsNullOrEmpty(parameters.Get("elementsAmount")) ? parameters.Get("elementsAmount") : model.ElementsAmount;
            int elementsAmount;
            if (!int.TryParse(elementsAmountT, out elementsAmount) || elementsAmount<1)
            {
                elementsAmount = 1;
            }
            string selectedIdsToPrint;
            selectedIdsToPrint = !string.IsNullOrEmpty(parameters.Get("selectedIdsToPrint")) ? parameters.Get("selectedIdsToPrint") : model.SelectedIdsStrings;
            
            var ids = (!string.IsNullOrEmpty(selectedIdsToPrint)) ? selectedIdsToPrint.Split(','):new string[]{};
            var printer = "pdf";
            if (!string.IsNullOrEmpty(parameters.Get("Printers")))printer = parameters.Get("Printers");

            var tempFile = Path.GetTempFileName();
            switch (printer.ToLower())
            {
                case "pdf":
                    
                    CreateBarcodePdf(tempFile, model.Entity, ids, firstPosition, elementsAmount);

                    return File(tempFile, MimeHelper.MimeType("sample.pdf"), "barcode_" + DateTime.Now + ".pdf");

                case "zebra":

                    var file = CreateZebraBarcodePdf(model.Entity, ids, elementsAmount);
                    return new ZplFileResult(file, "barcode_" + DateTime.Now + ".zebra");
            }
            
            return File(tempFile, MimeHelper.MimeType("sample.pdf"), "barcode_" + DateTime.Now + ".pdf");
        }

        [RequiresPermission("")]
        public ActionResult CreateLabel(TagModel model)
        {
            return CreateLabelGeneric(model, false);
        }

        [RequiresPermission("")]
        public ActionResult CreateLabelForMetadata(TagModel model)
        {
            return CreateLabelGeneric(model, true);
        }

        private ActionResult CreateLabelGeneric(TagModel model, bool forMetadata)
        {
            var parameters = Request.Params;

            Organization organization = null;
            if (forMetadata)
            {
                if (string.IsNullOrEmpty(model.Id)) model.Id = parameters.Get("Id");
                if (string.IsNullOrEmpty(model.OrganizationId)) model.OrganizationId = parameters.Get("orgId");

                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                organization = userService.GetOrganization("organizationRoot");

                if (Guid.TryParse(model.OrganizationId, out var idOrg))
                {
                    organization = userService.GetOrganization(idOrg);
                }
            }

            var firstPositionT = parameters.Get("firstPosition");
            if (!int.TryParse(firstPositionT, out var firstPosition))
            {
                firstPosition = 1;
            }

            if (firstPosition <= 0)
            {
                firstPosition = 1;
            }

            var elementsAmountT = parameters.Get("elementsAmount");
            if (!int.TryParse(elementsAmountT, out var elementsAmount))
            {
                elementsAmount = 1;
            }

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var content = contentService.GetContentByCode(model.Id);

            var printer = parameters.Get("Printers");

            var pdfName = forMetadata ? "orgMetadata_" : "barcode_";

            switch (printer.ToLower())
            {
                case "pdf":

                    var tempFile = Path.GetTempFileName();
                    var contentToLabel = content as ILabeled;
                    if (forMetadata)
                    {
                        CreateMetadataPdf(tempFile, model.Id, model.Entity, content, firstPosition, elementsAmount, organization);
                    }
                    else
                    {
                        CreateBarcodePdf(tempFile, model.Id, model.Entity, content, firstPosition, elementsAmount);
                        TagContent(contentToLabel);
                    }

                    return File(tempFile, MimeHelper.MimeType("sample.pdf"), pdfName + DateTime.Now + ".pdf");
                case "zebra":

                    var file = forMetadata ? 
                                CreateZebraMetadataPdf(model.Id, organization, content, firstPosition, elementsAmount) : 
                                CreateZebraBarcodePdf(model.Id, model.Entity, content, firstPosition, elementsAmount);
                    return new ZplFileResult(file, pdfName + DateTime.Now + ".zebra");
            }

            return Json(false);
        }

        private string FormatZebraText(string text)
        {
            if(string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            text = text.ToLower().Replace("á", "a");
            text = text.ToLower().Replace("é", "e");
            text = text.ToLower().Replace("í", "i");
            text = text.ToLower().Replace("ó", "o");
            text = text.ToLower().Replace("ú", "u");

            text = text.ToUpper();

            return text;
        }

        /// <summary>
        /// Creacion de etiquetas multiples desde una impresora zebra
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="ids"></param>
        /// <param name="elementsAmount"></param>
        /// <returns></returns>
        public string CreateZebraBarcodePdf( Type entityType, string[] ids, int elementsAmount)
        {
            var file = string.Empty;
            var entityTypeName = string.Empty;
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var config = FileUtils.LoadPrintConfig();
            var CreateOrg = string.Empty;
            string caption;
            config.TryGetValue("caption", out caption);

            foreach (var id in ids)
            {
                Guid guiResult;
                if(Guid.TryParse(id, out guiResult))
                {
                    var staticContent = contentService.GetContent(guiResult);
                    if (staticContent != null)
                    {
                        var type = staticContent as ITypedNode;

                        if (type != null)
                        {
                            var entityType2 = type.EntityType;
                            if (entityType2 != null && entityType2.Name != null)
                            {
                                entityTypeName = entityType2.Name.SingleString;
                            }
                        }

                        var res = string.Empty;

                        if (entityType != null)
                        {
                            var userService = ServiceLocator.Current.GetInstance<IUserService>();
                            var field = entityType.Name.ToLower() + "DepartmentField";
                            string documentDepartment;
                            config.TryGetValue(field, out documentDepartment);
                            if (!string.IsNullOrEmpty(documentDepartment))
                            {
                                var fieldValue = staticContent.GetFieldValue(documentDepartment);

                                if (fieldValue != null)
                                {
                                    var stringResult = fieldValue.RawValue.Replace(",", "");
                                    Guid guidResult;
                                    if (Guid.TryParse(stringResult, out guidResult))
                                    {
                                        var organization = userService.GetOrganization(guidResult);
                                        res = organization != null ? organization.Name : "";
                                    }
                                    else
                                    {
                                        res = fieldValue.RawValue;
                                    }
                                }
                                else
                                {
                                    res = "";
                                }
                            }

                        }

                        var documentName = staticContent.Name;

                        if (documentName.Length > 55)
                        {

                            documentName = string.Format("{0}...", documentName.Substring(0, 54));
                        }
                        if (entityTypeName.Length > 30)
                        {
                            entityTypeName = string.Format("{0}..", entityTypeName.Substring(0, 30));
                        }

                        var documentCode = staticContent.Code;
                        //**********************
                        try
                        {
                            var codeReplace = config["codeReplace"];
                            if (!string.IsNullOrEmpty(codeReplace))
                            {

                                var listregex = codeReplace.Split(';');
                                foreach (var reg in listregex)
                                {
                                    var regex = new Regex(reg.Split(',').First());
                                    var replace = regex.Replace(documentCode, reg.Split(',').Last());
                                    documentCode = replace;
                                }
                            }
                        }
                        catch (Exception)
                        {

                            documentCode = staticContent.Code;
                        }
                        const int initialCodeWidth = 800;
                        var codelength = staticContent.Code.Length;

                        var codeWidth = 0;

                        if (codelength > 0)
                        {
                            if (codelength <= 20)
                            {
                                codeWidth = initialCodeWidth - (13 * codelength);// antes habia un 11
                            }

                        }
                        try
                        {
                            string documentCreateOrg;
                            config.TryGetValue("documentCreateOrg", out documentCreateOrg);
                            if (!string.IsNullOrEmpty(documentCreateOrg))
                            {
                                var outDocumentCreateOrg = staticContent.GetFieldValue(documentCreateOrg);
                                if (outDocumentCreateOrg != null)
                                {
                                    if (outDocumentCreateOrg.Field.Type == FieldType.List)
                                    {
                                        ICustomFieldService customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                                        var ListMetada = customFieldService.GetListElement(int.Parse(outDocumentCreateOrg.Value));
                                        if (!string.IsNullOrEmpty(ListMetada.Value.SingleString))
                                        {
                                            CreateOrg = ListMetada.Value.SingleString;
                                        }
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrEmpty(outDocumentCreateOrg.Value))
                                        {
                                            CreateOrg =  outDocumentCreateOrg.Value;
                                        }
                                    }                                   
                                }
                            }
                        }
                        catch (Exception)
                        {
                            CreateOrg = string.Empty;
                        }


                        file += "^XA";
                        file += Environment.NewLine + "^MMT";
                        file += Environment.NewLine + "^LH0,0";
                        file += Environment.NewLine + "^BY2,3,69";
                        file += Environment.NewLine + "^FT150,188";
                        file += Environment.NewLine + "^BCN,,N,N";
                        file += Environment.NewLine + "^FD>:" + staticContent.Code + "^FS"; // Código de barras
                        file += Environment.NewLine + "^FT16,30^A0N,20,19^FH\\^FD" + FormatZebraText(caption) + "^FS"; // Caption
                        file += Environment.NewLine + "^FT16,55^A0N,20,19"; // Dependencia
                        file += Environment.NewLine + "^FD" + FormatZebraText(res) + "^FS"; // Dependencia
                        file += Environment.NewLine + "^FT620,32^A0N,20,19"; // Fecha y hora
                        file += Environment.NewLine + "^FD" + GetDate(staticContent, "document") + "^FS"; // Fecha y hora
                        file += Environment.NewLine + "^FT" + codeWidth.ToString() + ",58^A0N,20,19"; // Código del documento
                        file += Environment.NewLine + "^FD" + FormatZebraText(documentCode)+" "+ CreateOrg + "^FS"; // Código del documento
                        file += Environment.NewLine + "^FT16,81^A0N,20,19";  // Nombre del documento
                        file += Environment.NewLine + "^FD" + FormatZebraText(documentName) + "^FS";  // Nombre del documento
                        file += Environment.NewLine + "^FT16,107^A0N,20,19"; // Tipo de entidad
                        file += Environment.NewLine + "^FD" + FormatZebraText(entityTypeName) + "^FS"; // Tipo de entidad
                        file += Environment.NewLine + "^PQ" + elementsAmount + ",0,1,Y";
                        file += Environment.NewLine + "^XZ";
                        file += Environment.NewLine;
                        file += Environment.NewLine;

                        var contentToLabel = staticContent as ILabeled;
                        TagContent(contentToLabel);
                    }
                }
                

            }
            return file;
        }
        public static string GetDate(StaticContent staticContent, string entityType)
        {
            var config = FileUtils.LoadPrintConfig();
            string metadato = "";
            var date = staticContent.DateCreated.ToLocalTime().ToString();
            if (entityType.ToLower() == "casefolder")
            {
                config.TryGetValue("printMetadataDateCasefolder", out metadato);


            }
            if (entityType.ToLower() == "document")
            {
              var mode = staticContent.GetType().GetProperty("Mode").GetValue(staticContent, null).ToString();
                switch (mode)
                {
                    case "Out":
                        config.TryGetValue("printMetadataDateOutput", out metadato);
                        break;
                    case "In":
                        config.TryGetValue("printMetadataDateInput", out metadato);
                        break;
                    case "Normal":
                        config.TryGetValue("printMetadataDateNormal", out metadato);
                        break;
                    default:
                        metadato = "";
                        break;
                }

            }

            if (!metadato.IsNullOrEmpty())
            {                
                var valueMetatado = staticContent.GetFieldValue(metadato);
                if (valueMetatado != null)
                {
                    if (valueMetatado.Field.Type == FieldType.Date || valueMetatado.Field.Type == FieldType.AdvancedDate)
                    {
                        if (!string.IsNullOrEmpty(valueMetatado.Value))
                        {
                            date = valueMetatado.Value;
                        }                        
                    }
                }
            }
            
            return date;
        }
        public string CreateZebraBarcodePdf(string code, Type entityType, StaticContent staticContent, int firstPosition, int elementsAmount)
        { 
            var config = FileUtils.LoadPrintConfig();
            var entityTypeName = string.Empty;
            var AmountAnnexesAndPages = string.Empty;
            var type = staticContent as ITypedNode;
            var entityType2 = type.EntityType;
            var CreateOrg = string.Empty;

            if (type != null)
            {
                if (entityType2 != null && entityType2.Name != null)
                {
                    entityTypeName = entityType2.Name.SingleString;
                    if (entityType2.Entity.ToLower() == "casefolder")
                    {
                        entityTypeName = entityTypeName + " (" + type.EntityType.Code + ")";
                    }
                    if (entityType2.Entity.ToLower() == "document")
                    {
                         string fieldAmountAnnexes;
                         string fieldAmountPages;
                         FieldValue fvAmountAnnexes = null;
                         FieldValue fvAmountPages = null;
                         config.TryGetValue("documentAmountAnnexes", out fieldAmountAnnexes);
                         config.TryGetValue("documentAmountPages", out fieldAmountPages);
                         if (!string.IsNullOrEmpty(fieldAmountAnnexes))
                         {
                            fvAmountAnnexes = staticContent.GetFieldValue(fieldAmountAnnexes);
                         }
                         if (!string.IsNullOrEmpty(fieldAmountPages))
                         {
                            fvAmountPages = staticContent.GetFieldValue(fieldAmountPages);
                         }
                         if (fvAmountPages != null && fvAmountAnnexes != null)
                         {
                             if (!fvAmountPages.RawValue.IsNullOrEmpty() && !fvAmountAnnexes.RawValue.IsNullOrEmpty())
                                AmountAnnexesAndPages = "PAG: " + fvAmountPages.RawValue + " - ANEX: " + fvAmountAnnexes.RawValue;
                         }
                         else
                         {
                             if (fvAmountPages != null)
                             {
                                 if (!fvAmountPages.RawValue.IsNullOrEmpty())
                                     AmountAnnexesAndPages = "PAG: " + fvAmountPages.RawValue;
                             }
                             if (fvAmountAnnexes != null)
                             {
                                 if (!fvAmountAnnexes.RawValue.IsNullOrEmpty())
                                     AmountAnnexesAndPages = "ANEX: " + fvAmountAnnexes.RawValue;
                             }
                         }
                     }
                }
            }

            string caption;
            config.TryGetValue("caption", out caption);

            var res = string.Empty;

            if (entityType2 != null)
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                var field = entityType2.Entity.ToLower() + "DepartmentField";
                string documentDepartment;
                config.TryGetValue(field, out documentDepartment);
                if (!string.IsNullOrEmpty(documentDepartment))
                {
                    var fieldValue = staticContent.GetFieldValue(documentDepartment);

                    if (fieldValue != null)
                    {
                        var stringResult = fieldValue.RawValue.Replace(",", "");
                        Guid guidResult;
                        if (Guid.TryParse(stringResult, out guidResult))
                        {
                            var organization = userService.GetOrganization(guidResult);
                            res = organization != null ? organization.Name : "";
                        }
                        else
                        {
                            res = fieldValue.RawValue;
                        }
                    }
                    else
                    {
                        res = "";
                    }
                }

            }

            var documentName = staticContent.Name;

            if (documentName.Length > 55)
            {
                documentName = string.Format("{0}..", documentName.Substring(0, 54));
            }
            if (entityTypeName.Length > 30)
            {
                entityTypeName = string.Format("{0}..", entityTypeName.Substring(0, 30));
            }
            var documentCode = staticContent.Code;
            //**********************
            try
            {
                var codeReplace = config["codeReplace"];
                if (!string.IsNullOrEmpty(codeReplace))
                {

                    var listregex = codeReplace.Split(';');
                    foreach (var reg in listregex)
                    {
                        var regex = new Regex(reg.Split(',').First());
                        var replace = regex.Replace(documentCode, reg.Split(',').Last());
                        documentCode = replace;
                    }
                }
            }
            catch (Exception)
            {

                documentCode = staticContent.Code;
            }
            const int initialCodeWidth = 800;
            int codelength = staticContent.Code.Length;
            
            int codeWidth = 0;

            if(codelength > 0)
            {
                if(codelength <= 20)
                {
                    codeWidth = initialCodeWidth - (13 * codelength);// antes habia un 11
                }

            }
            try
            {
                string documentCreateOrg;
                config.TryGetValue("documentCreateOrg", out documentCreateOrg);
                if (!string.IsNullOrEmpty(documentCreateOrg))
                {
                    var outDocumentCreateOrg = staticContent.GetFieldValue(documentCreateOrg);
                    if (outDocumentCreateOrg != null)
                    {
                        if (outDocumentCreateOrg.Field.Type == FieldType.List)
                        {
                            ICustomFieldService customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                            var ListMetada = customFieldService.GetListElement(int.Parse(outDocumentCreateOrg.Value));
                            if (!string.IsNullOrEmpty(ListMetada.Value.SingleString))
                            {
                                CreateOrg = ListMetada.Value.SingleString;
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(outDocumentCreateOrg.Value))
                            {
                                CreateOrg = outDocumentCreateOrg.Value;

                            }
                        }
                       
                    }
                }
            }
            catch (Exception)
            {
                CreateOrg = string.Empty;
            }

            var file = "^XA";
            file += Environment.NewLine + "^MMT";
            file += Environment.NewLine + "^LH0,0";
            file += Environment.NewLine + "^BY2,3,69";
            file += Environment.NewLine + "^FT150,188";
            file += Environment.NewLine + "^BCN,,N,N";
            file += Environment.NewLine + "^FD>:" + staticContent.Code + "^FS"; // Código de barras
            file += Environment.NewLine + "^FT16,30^A0N,20,19^FH\\^FD" + FormatZebraText(caption) + "^FS"; // Caption
            file += Environment.NewLine + "^FT16,55^A0N,20,19"; // Dependencia
            file += Environment.NewLine + "^FD" + FormatZebraText(res) + "^FS"; // Dependencia
            file += Environment.NewLine + "^FT620,32^A0N,20,19"; // Fecha y hora
            file += Environment.NewLine + "^FD" + GetDate(staticContent,entityType2.Entity) + "^FS"; // Fecha y hora
            file += Environment.NewLine + "^FT" + codeWidth.ToString() + ",58^A0N,20,19"; // Código del documento
            file += Environment.NewLine + "^FD" + FormatZebraText(documentCode)+" "+ CreateOrg + "^FS"; // Código del documento
            file += Environment.NewLine + "^FT16,81^A0N,20,19";  // Nombre del documento
            file += Environment.NewLine + "^FD" + FormatZebraText(documentName) + "^FS";  // Nombre del documento
            file += Environment.NewLine + "^FT16,107^A0N,20,19"; // Tipo de entidad
            file += Environment.NewLine + "^FD" + FormatZebraText(entityTypeName) + "^FS"; // Tipo de entidad
            file += Environment.NewLine + "^FT595,107^A0N,20,19"; // Numero de paginas - Numero de anexos
            file += Environment.NewLine + "^FD" + FormatZebraText(AmountAnnexesAndPages) + "^FS"; // Numero de paginas - Numero de anexos
            file += Environment.NewLine + "^PQ" + elementsAmount + ",0,1,Y";
            file += Environment.NewLine + "^XZ";

            var contentToLabel = staticContent as ILabeled;
            TagContent(contentToLabel);

            return file;
        }

        /// <summary>
        /// Genera un PDF con el código especificado.
        /// 
        /// El tamaño es una etiqueta de 4"x1.5" y el código de CODE128.
        /// </summary>
        /// <param name="file">Fichero en el que guardar el PDF.</param>
        /// <param name="code">Código a guardar en el PDF.</param>
        public void CreateBarcodePdf(string file, string code, Type entityType,StaticContent staticContent, int firstPosition,int elementsAmount)
        {
           var config = FileUtils.LoadPrintConfig();
            if (string.IsNullOrEmpty(file))
            {
                throw new ArgumentNullException(nameof(file));
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentNullException(nameof(code));
            }

            if (System.IO.File.Exists(file))
            {
                System.IO.File.Delete(file);
            }

            PdfWriter writer;
            var doc = OpenPDFDoc(file, out writer, config);

            AddBarcodeToDocumentPdf(doc, code, entityType, writer, config, staticContent, firstPosition, elementsAmount);

            doc.Close();
        }

        public void CreateBarcodePdf(string file, Type entityType,string[] selectedIds, int firstPosition, int repetitions)
        {
            var config = FileUtils.LoadPrintConfig();
            if (string.IsNullOrEmpty(file))
            {
                throw new ArgumentNullException(nameof(file));
            }

            if (System.IO.File.Exists(file))
            {
                System.IO.File.Delete(file);
            }

            PdfWriter writer;
            var doc = OpenPDFDoc(file, out writer, config);

            AddBarcodeToDocumentPdf(doc, entityType, writer, config, DuplicateArrayData(selectedIds,repetitions), firstPosition);

            doc.Close();
        }

        private static string[] DuplicateArrayData(IEnumerable<string> array, int repetitions)
        {
            var result=new List<string>();
            foreach (var element in array)
            {
                for (var i = 0; i < repetitions;i++ )
                {
                    result.Add(element);
                }                   
            }
            return result.ToArray();
        }

        private static void AddBarcodeToDocumentPdf(Document doc, Type entityType, PdfWriter writer, Dictionary<string, string> config, string[] selectedIds, int firstPosition)
        {
            StaticContent lastContent = null;
            //columns definition//
            var table = new PdfPTable(3);
            table.TotalWidth = 591f;
            table.LockedWidth = true;
            float[] widths = new [] { 289f,13f, 289f };
            table.SetWidths(widths);
            var contentsToLabel = new List<ILabeled>();
            ////

            var elementsAmount = selectedIds.Length;

            string labelBorderT;
            var labelBorder = 0;
            if (config.TryGetValue("labelBorder", out labelBorderT))
            {
                int.TryParse(labelBorderT, out labelBorder);
            }

            string cellHeightT;
            var cellHeight = 72f;
            if (config.TryGetValue("cellHeight", out cellHeightT))
            {

                float.TryParse(cellHeightT, out cellHeight);
            }

            //emptyCell
            var emptyCell = new PdfPCell();
            emptyCell.Border = labelBorder;
            emptyCell.FixedHeight = cellHeight;
            //centercell
            var centerCell = new PdfPCell { Border = 0 };

            var passedElements = 0;
            var printedElements = 0;
            var isAnyItemToBePrinted = true;
            var isPrintedStarted = false;
            var elementToBePrinted = -1;
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            PdfPCell lastContentCell = emptyCell;
            while (isAnyItemToBePrinted)
            {
                if((passedElements+2)>=firstPosition)
                {
                    elementToBePrinted++;

                    PdfPCell cell = emptyCell;
                    Guid guiResult;
                    if(Guid.TryParse(selectedIds[elementToBePrinted], out guiResult))
                    {
                        StaticContent content;
                        if (lastContent != null && lastContent.Id == guiResult)
                        {
                            cell = lastContentCell;
                        }
                        else
                        {
                            lastContent= content = contentService.GetContent(guiResult);
                            if (content != null)
                            {
                                var labeledContent = content as ILabeled;
                                if (labeledContent != null && !labeledContent.IsLabeled)
                                {
                                    contentsToLabel.Add(labeledContent);
                                }
                                cell = lastContentCell = CreateCell(content, config, entityType, content.Code, writer);
                            }


                        }
        
                    }

                    if(!isPrintedStarted)
                    {
                        if((passedElements+2)==firstPosition)
                        {
                            table.AddCell(emptyCell);
                            table.AddCell(centerCell);
                            table.AddCell(cell);
                            passedElements += 2;
                            printedElements = 1;
                            if (printedElements==elementsAmount)
                            {
                                isAnyItemToBePrinted = false;
                            }
                            continue;
                        }
                        isPrintedStarted = true;
                    }
                    if (printedElements==(elementsAmount-1))
                    {
                        table.AddCell(cell);
                        table.AddCell(centerCell);
                        table.AddCell(emptyCell);
                        printedElements += 1;

                    }else
                    {
                        table.AddCell(cell);
                        table.AddCell(centerCell);

                        elementToBePrinted++;
                        PdfPCell cell2 = emptyCell;
                        Guid guiResultCell2;
                        if (Guid.TryParse(selectedIds[elementToBePrinted], out guiResultCell2))
                        {
                            StaticContent content;
                            if (lastContent != null && lastContent.Id == guiResultCell2)
                            {
                                cell2 = lastContentCell;
                            }else
                            {
                                lastContent = content = contentService.GetContent(guiResultCell2);
                                if (content != null)
                                {
                                    var labeledContent = content as ILabeled;
                                    if (labeledContent != null && !labeledContent.IsLabeled)
                                    {
                                        contentsToLabel.Add(labeledContent);
                                    }
                                    cell2 = lastContentCell = CreateCell(content, config, entityType, content.Code, writer);
                                }

                            }
                            
                        }
                      
                        table.AddCell(cell2);
                        printedElements += 2;
                    }
                    if (printedElements==elementsAmount)
                    {
                        isAnyItemToBePrinted = false;
                    }                  
                }else
                {
                    table.AddCell(emptyCell);
                    table.AddCell(centerCell);
                    table.AddCell(emptyCell);
                }
                passedElements += 2;
            }
           
            doc.Add(table);
            
            foreach (var contentToLabel in contentsToLabel)
            {
                TagContent(contentToLabel);
            }
        }

        private static void TagContent(ILabeled contentToLabel)
        {
            var content = contentToLabel as StaticContent;
            
            if (content != null)
            {

                contentToLabel.IsLabeled = true;
                contentToLabel.LabeledDate = DateTime.Now;

                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                contentService.SaveContent(content);

            }
        }

        private static void AddBarcodeToDocumentPdf(Document doc, string code, Type entityType, PdfWriter writer, Dictionary<string, string> config, StaticContent staticContent, int firstPosition, int elementsAmount)
        {
            //columns definition//
            var table = new PdfPTable(3);
            table.TotalWidth = 591f;
            table.LockedWidth = true;
            float[] widths = new[] { 289f, 13f, 289f };
            table.SetWidths(widths);
            ////

            var cell = CreateCell(staticContent, config, entityType, code, writer);

            string labelBorderT;
            var labelBorder = 0;
            if (config.TryGetValue("labelBorder", out labelBorderT))
            {
                int.TryParse(labelBorderT, out labelBorder);
            }

            string cellHeightT;
            var cellHeight = 72f;
            if (config.TryGetValue("cellHeight", out cellHeightT))
            {

                float.TryParse(cellHeightT, out cellHeight);
            }

            //emptyCell
            var emptyCell = new PdfPCell {Border = labelBorder, FixedHeight = cellHeight};
            //centercell
            var centerCell = new PdfPCell { Border = 0 };

            var passedElements = 0;
            var printedElements = 0;
            var isAnyItemToBePrinted = true;
            var isPrintedStarted = false;
            while (isAnyItemToBePrinted)
            {
                if ((passedElements + 2) >= firstPosition)
                {
                    if (!isPrintedStarted)
                    {
                        if ((passedElements + 2) == firstPosition)
                        {
                            table.AddCell(emptyCell);
                            table.AddCell(centerCell);
                            table.AddCell(cell);
                            passedElements += 2;
                            printedElements = 1;
                            if (printedElements == elementsAmount)
                            {
                                isAnyItemToBePrinted = false;
                            }
                            continue;
                        }
                        isPrintedStarted = true;
                    }
                    if (printedElements == (elementsAmount - 1))
                    {
                        table.AddCell(cell);
                        table.AddCell(centerCell);
                        table.AddCell(emptyCell);
                        printedElements += 1;

                    }
                    else
                    {
                        table.AddCell(cell);
                        table.AddCell(centerCell);
                        table.AddCell(cell);
                        printedElements += 2;
                    }
                    if (printedElements == elementsAmount)
                    {
                        isAnyItemToBePrinted = false;
                    }
                }
                else
                {
                    table.AddCell(emptyCell);
                    table.AddCell(centerCell);
                    table.AddCell(emptyCell);
                }
                passedElements += 2;
            }

            doc.Add(table);
        }

        private static PdfPCell CreateCell(StaticContent staticContent, Dictionary<string, string> config, Type entityType, string code, PdfWriter writer)
        {
            var cb = writer.DirectContent;
            var firstRow = CreateFirstRow(config, staticContent, entityType);
            var codeRow = CreateCodeRow(config,staticContent);
            var titleRow = CreateContentTitleRow(staticContent);
            var entityTypeRow = CreateContentEntityTypeRow(config, staticContent);

            string labelBorderT;
            var labelBorder = 0;
            if (config.TryGetValue("labelBorder", out labelBorderT))
            {
                int.TryParse(labelBorderT, out labelBorder);
            }

            string cellHeightT;
            var cellHeight = 72f;
            if (config.TryGetValue("cellHeight", out cellHeightT))
            {

                float.TryParse(cellHeightT, out cellHeight);
            }

            string barHeightT;
            var barHeight = 40f;
            if (config.TryGetValue("barHeight", out barHeightT))
            {

                float.TryParse(barHeightT, out barHeight);
            }

            //labelCell
            var cell = new PdfPCell { Border = labelBorder, PaddingLeft = 5,PaddingTop = 2};
            cell.AddElement(firstRow);
            if (codeRow != null)
            {
                codeRow.IndentationLeft = 1;
                cell.AddElement(codeRow);
            }
            if (titleRow != null)
            {
                titleRow.IndentationLeft = 1;
                cell.AddElement(titleRow);
            }
            cell.AddElement(entityTypeRow);


            var code128 = new Barcode128 { Code = code, BarHeight = barHeight, X = 2 };

            code128.ChecksumText = true;
            code128.CodeType = Barcode128.CODE128_RAW;
            code128.Code = Barcode128.GetRawText(code, true);

            var image = code128.CreateImageWithBarcode(cb, null, null);
            image.ScaleAbsoluteWidth(200);
            image.ScaleToFit(240, 26);
            image.Alignment = Element.ALIGN_CENTER;
            //ajuste por libreria nueva
            var font = new Font(Font.FontFamily.HELVETICA, 3);
            cell.AddElement(new Paragraph(" ", font));
            cell.AddElement(image);
            cell.FixedHeight = cellHeight;
            return cell;
        }

        

        private static PdfPTable CreateFirstRow(Dictionary<string, string> config, StaticContent staticContent, Type entityType)
        {
            var table = new PdfPTable(2) {TotalWidth = 284f, LockedWidth = true};
            var widths = new[] { 185f, 99f };
            table.SetWidths(widths);
            
            string caption;
            string rowTextHeightT;
            
            var rowTextHeight = 9f;
            if (config.TryGetValue("rowTextHeight", out rowTextHeightT))
            {
                float.TryParse(rowTextHeightT, out rowTextHeight);
            }
            
            config.TryGetValue("caption", out caption);

            var p1 = GetFormattedText(caption);
            p1.SetLeading(3.0f, 0.0f);
            p1.Font.SetStyle(Font.BOLD);
            //ajuste por libreria nueva
            var font8 = new Font(Font.FontFamily.HELVETICA, 8);
            var type = staticContent as ITypedNode;
            var entityType2 = type.EntityType;
           
            // Fecha
            var p2 = GetFormattedText(String.Format("{0:G}",GetDate(staticContent,entityType2.Entity)), font8);
            p2.SetLeading(3.0f, 0.0f);
            p2.Alignment = Element.ALIGN_RIGHT;
            

            // Tipo
            var p3 = CreateContentDepartmentRow(config,staticContent);
            p3.SetLeading(3.0f, 0.0f);
            
            //espacio a la derecha
            var p4 = GetFormattedText("", font8);
      

            var cell = new PdfPCell {FixedHeight = rowTextHeight, Border = 0};
            cell.AddElement(p1);

            var cell2 = new PdfPCell();
            cell2.AddElement(p2);
            cell2.Border = 0;
            cell2.FixedHeight = rowTextHeight;

            cell2.HorizontalAlignment = Element.ALIGN_RIGHT;

            var cell3 = new PdfPCell();
            cell3.FixedHeight = rowTextHeight;
            cell3.Border = 0;
            cell3.AddElement(p3);

            var cell4 = new PdfPCell();
            cell4.AddElement(p4);
            cell4.Border = 0;
            cell4.FixedHeight = rowTextHeight;

            cell4.HorizontalAlignment = Element.ALIGN_RIGHT;
            
            table.AddCell(cell);
            table.AddCell(cell2);
            table.AddCell(cell3);
            table.AddCell(cell4);
          
            return table;
        }

        private static Paragraph CreateContentDepartmentRow(IDictionary<string, string> config,StaticContent content)
        {
            Paragraph res = null;
            var type = content as ITypedNode;
            if (type != null)
            {
                string entityType = type.EntityType.Entity;
                if (entityType != null)
                {
                    var field = entityType.ToLower() + "DepartmentField";
                    string documentDepartment;
                    config.TryGetValue(field, out documentDepartment);
                    if (string.IsNullOrEmpty(documentDepartment))
                    {

                        return GetFormattedText(string.Empty);
                    }
                    var fieldValue = content.GetFieldValue(documentDepartment);
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();
                    if (fieldValue != null)
                    {
                        var stringResult = fieldValue.RawValue.Replace(",", "");
                        Guid guidResult;
                        if (Guid.TryParse(stringResult, out guidResult))
                        {
                            var organization = userService.GetOrganization(guidResult);

                            res = GetFormattedText(organization != null ? organization.Name : string.Empty);
                        }
                        else
                        {
                            res = GetFormattedText(fieldValue.RawValue);
                        }
                    }
                    else
                    {

                        res = GetFormattedText(string.Empty);
                    }
                }
            }

            return res;
        }

        private static Paragraph CreateContentTitleRow(StaticContent content)
        {
            Paragraph res = null;
            var typeTmp = content.GetType();
            var item = typeTmp.GetProperty("Title");
            if (item != null && item.CanRead)
            {
                var title = item.GetValue(content, null) as CultureString;
                if(title!=null)
                {
                    //ajuste por libreria nueva
                    var font7 = new Font(Font.FontFamily.HELVETICA, 7);
                    res = GetFormattedText(title.SingleString, font7);
                }
            }        
            return res;
        }
        private static Paragraph CreateCodeRow(Dictionary<string, string> config,StaticContent content)
        {

            // Código
            var font8 = new Font(Font.FontFamily.HELVETICA, 8);
            var code = content.Code;
             try
             {
                 var codeReplace = config["codeReplace"];
                 if (!string.IsNullOrEmpty(codeReplace))
                 {

                         var listregex = codeReplace.Split(';');
                         foreach (var reg in listregex)
                         {
                             var regex = new Regex(reg.Split(',').First());
                             var replace = regex.Replace(code, reg.Split(',').Last());
                             code = replace;
                         }
                 }
             }
             catch (Exception)
             {

                 code = content.Code;
             }
            try
            {
                string documentCreateOrg;
                config.TryGetValue("documentCreateOrg", out documentCreateOrg);
                if (!string.IsNullOrEmpty(documentCreateOrg))
                {  
                    var outDocumentCreateOrg = content.GetFieldValue(documentCreateOrg);
                    if(outDocumentCreateOrg != null)
                    {
                        
                        if (outDocumentCreateOrg.Field.Type == FieldType.List)
                        {
                               ICustomFieldService customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>(); 
                             var   ListMetada =  customFieldService.GetListElement(int.Parse(outDocumentCreateOrg.Value));
                            if (!string.IsNullOrEmpty(ListMetada.Value.SingleString))
                            {
                                code = code + "    " + ListMetada.Value.SingleString;
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(outDocumentCreateOrg.Value))
                            {
                                code = code + "    " + outDocumentCreateOrg.Value;
                            }
                        }
                       
                    }
                }
            }
            catch (Exception)
            {
                code = content.Code;
            }           
            var p4 = GetFormattedText(code, font8);

            return p4;
        }

        private static PdfPTable CreateContentEntityTypeRow(Dictionary<string, string> config, StaticContent content)
        {
            var table = new PdfPTable(2) { TotalWidth = 284f, LockedWidth = true };
            var widths = new[] { 185f, 99f };
            table.SetWidths(widths); 
            const float rowTextHeight = 7f;
            Paragraph p1 = null;
            Paragraph p2 = GetFormattedText(string.Empty);
            var font6 = new Font(Font.FontFamily.HELVETICA, 6, Font.ITALIC);
            var type = content as ITypedNode;
            if(type!=null)
            {
                if (type.EntityType != null && type.EntityType.Name != null)
                {
                    var entity = type.EntityType.Entity;
                    //celda 1 de EntityTypeRow
                    if (entity.ToLower() == "casefolder")
                        p1 = GetFormattedText(type.EntityType.Name.SingleString + " (" + type.EntityType.Code + ")",
                                              font6);
                    else p1 = GetFormattedText(type.EntityType.Name.SingleString, font6);
                    p1.SetLeading(3.0f, 0.0f);

                    //celda 2 de EntityTypeRow solo si es un documento
                    if (entity.ToLower() == "document")
                    {
                        string fieldAmountAnnexes;
                        string fieldAmountPages;
                        FieldValue fvAmountAnnexes = null;
                        FieldValue fvAmountPages = null;
                        config.TryGetValue("documentAmountAnnexes", out fieldAmountAnnexes);
                        config.TryGetValue("documentAmountPages", out fieldAmountPages);
                        if (!string.IsNullOrEmpty(fieldAmountAnnexes))
                        {
                            fvAmountAnnexes = content.GetFieldValue(fieldAmountAnnexes);
                        }
                        if (!string.IsNullOrEmpty(fieldAmountPages))
                        {
                            fvAmountPages = content.GetFieldValue(fieldAmountPages);
                        }
                        String stringResult = null;
                        if (fvAmountPages != null && fvAmountAnnexes != null)
                        {
                            if (!fvAmountPages.RawValue.IsNullOrEmpty() && !fvAmountAnnexes.RawValue.IsNullOrEmpty())
                                stringResult = "N° pag: " + fvAmountPages.RawValue + " - N° anex: " + fvAmountAnnexes.RawValue;
                        }
                        else
                        {
                            if (fvAmountPages != null)
                            {
                                if (!fvAmountPages.RawValue.IsNullOrEmpty())
                                    stringResult = "N° pag: " + fvAmountPages.RawValue;
                            }
                            if (fvAmountAnnexes != null)
                            {
                                if (!fvAmountAnnexes.RawValue.IsNullOrEmpty())
                                    stringResult = "N° anex: " + fvAmountAnnexes.RawValue;
                            }
                        }

                        if (stringResult != null && !stringResult.IsNullOrEmpty())
                        {
                            p2 = GetFormattedText(stringResult);
                            p2.SetLeading(3.0f, 0.0f);
                            p2.Alignment = Element.ALIGN_RIGHT;
                        }
                    }
                }
            }
            var cell = new PdfPCell { FixedHeight = rowTextHeight, Border = 0 };
            cell.AddElement(p1);
            var cell2 = new PdfPCell();
            cell2.AddElement(p2);
            cell2.Border = 0;
            cell2.FixedHeight = rowTextHeight;

            cell2.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.AddCell(cell);
            table.AddCell(cell2);
            return table;
        }

        private static Paragraph GetFormattedText(string text,Font font=null)
        {
            text = text.ToUpper();
            //ajuste por libreria nueva
            var font6 = font ?? new Font(Font.FontFamily.HELVETICA, 6);
            var p = new Paragraph(text, font6);
            p.SetLeading(7.0f, 0.0f);
            
            if (text.Length > 60)
            {

                text = string.Format("{0}..", text.Substring(0, 60)); //tenía 48
                p = new Paragraph(text.Shorten(85), font6);
                p.SetLeading(7.0f, 0.0f);
            }
            return p;
        }

        private static Document OpenPDFDoc(string file, out PdfWriter writer,Dictionary<string,string> config)
        {
            string rawMargins;
            var marginsResult = new [] {0f,0f,0f,0f};
            if(config.TryGetValue("pageMargins",out rawMargins))
            {
                var margins = rawMargins.Split(';');
                var elementCount = margins.Length;
                for (var i = 0; i < 4; i++)
                {
                    if(i<elementCount)
                    {
                        float.TryParse(margins[i],out marginsResult[i]);
                    }
                    else
                    {
                        break;
                    }
                }

            }

            var stream = new FileStream(file, FileMode.Create);

            var doc = new iTextSharp.text.Document(new Rectangle(388 /* 4*72 */, 108 /* 1.5*72 */));

            doc.SetMargins(marginsResult[0], marginsResult[1], marginsResult[2], marginsResult[3]);
            doc.SetPageSize(PageSize.LETTER);
            writer = PdfWriter.GetInstance(doc, stream);

            doc.Open();

            return doc;
        }

        public void CreateMetadataPdf(string file, string code, Type entityType, StaticContent staticContent, int firstPosition, int elementsAmount, Organization organization)
        {
            var config = FileUtils.LoadPrintConfig();
            if (string.IsNullOrEmpty(file))
            {
                throw new ArgumentNullException(nameof(file));
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentNullException(nameof(code));
            }

            if (System.IO.File.Exists(file))
            {
                System.IO.File.Delete(file);
            }

            PdfWriter writer;
            var doc = OpenPDFDoc(file, out writer, config);

            AddMetadataToDocumentPdf(doc, code, entityType, writer, config, staticContent, firstPosition, elementsAmount, organization);

            doc.Close();
        }

        private static void AddMetadataToDocumentPdf(Document doc, string code, Type entityType, PdfWriter writer, Dictionary<string, string> config, StaticContent staticContent, int firstPosition, int elementsAmount, Organization organization)
        {
            //columns definition//
            var table = new PdfPTable(3);
            table.TotalWidth = 591f;
            table.LockedWidth = true;
            float[] widths = new[] { 289f, 13f, 289f };
            table.SetWidths(widths);
            ////

            var cell = OrganizationDataBaseLinkController.CreateCell(0, config, organization, staticContent?.Code);

            string labelBorderT;
            var labelBorder = 0;
            if (config.TryGetValue("labelBorder", out labelBorderT))
            {
                int.TryParse(labelBorderT, out labelBorder);
            }

            string cellHeightT;
            var cellHeight = 72f;
            if (config.TryGetValue("cellHeight", out cellHeightT))
            {

                float.TryParse(cellHeightT, out cellHeight);
            }
            cell.FixedHeight = cellHeight;
            //emptyCell
            var emptyCell = new PdfPCell { Border = labelBorder, FixedHeight = cellHeight };
            //centercell
            var centerCell = new PdfPCell { Border = 0 };

            var passedElements = 0;
            var printedElements = 0;
            var isAnyItemToBePrinted = true;
            var isPrintedStarted = false;
            while (isAnyItemToBePrinted)
            {
                if ((passedElements + 2) >= firstPosition)
                {
                    if (!isPrintedStarted)
                    {
                        if ((passedElements + 2) == firstPosition)
                        {
                            table.AddCell(emptyCell);
                            table.AddCell(centerCell);
                            table.AddCell(cell);
                            passedElements += 2;
                            printedElements = 1;
                            if (printedElements == elementsAmount)
                            {
                                isAnyItemToBePrinted = false;
                            }
                            continue;
                        }
                        isPrintedStarted = true;
                    }
                    if (printedElements == (elementsAmount - 1))
                    {
                        table.AddCell(cell);
                        table.AddCell(centerCell);
                        table.AddCell(emptyCell);
                        printedElements += 1;

                    }
                    else
                    {
                        table.AddCell(cell);
                        table.AddCell(centerCell);
                        table.AddCell(cell);
                        printedElements += 2;
                    }
                    if (printedElements == elementsAmount)
                    {
                        isAnyItemToBePrinted = false;
                    }
                }
                else
                {
                    table.AddCell(emptyCell);
                    table.AddCell(centerCell);
                    table.AddCell(emptyCell);
                }
                passedElements += 2;
            }

            doc.Add(table);
        }

        public string CreateZebraMetadataPdf(string code, Organization organization, StaticContent staticContent, int firstPosition, int elementsAmount)
        {
            var entityTypeName = string.Empty;
            var type = staticContent as ITypedNode;

            var config = FileUtils.LoadPrintConfig();
            string caption;
            config.TryGetValue("caption", out caption);


            var documentCode = staticContent?.Code;

            const int initialCodeWidth = 800;
            int codelength = staticContent?.Code.Length ?? 0;

            int codeWidth = 0;

            if (codelength > 0)
            {
                if (codelength <= 20)
                {
                    codeWidth = initialCodeWidth - (13 * codelength);// antes habia un 11
                }

            }

            // Parrafo Nombre de contacto
            string nombreContacto = "Contacto no definido";
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var fieldCodesResult = new List<string>();
            string organizationFieldCodes;
            if (config.TryGetValue("organizationFieldCodes", out organizationFieldCodes))
            {
                var fieldCodes = organizationFieldCodes.Split(';');
                fieldCodesResult.AddRange(fieldCodes);
            }
            var document = contentService.GetContentByCode(documentCode);

            if (document != null && fieldCodesResult.Any())
            {
                FieldValue contactNameFieldValue = document.GetFieldValue(fieldCodesResult.First());

                if (contactNameFieldValue != null)
                {
                    nombreContacto = contactNameFieldValue.Value;
                }
            }



            var file = "^XA";
            file += Environment.NewLine + "^MMT";
            file += Environment.NewLine + "^LH0,0";
            file += Environment.NewLine + "^BY2,3,69";
            file += Environment.NewLine + "^FT150,188";

            file += Environment.NewLine + "^FT16,30^A0N,26,22^FH\\^FD" + FormatZebraText(organization.Name) + "^FS"; // Nombre de la organización
            file += Environment.NewLine + "^FT16,55^A0N,23,22"; // Dependencia
            file += Environment.NewLine + "^FT620,32^A0N,23,22"; // Fecha y hora
            file += Environment.NewLine + "^FD" + organization.DateCreated.ToLocalTime() + "^FS"; // Fecha y hora
            file += Environment.NewLine + "^FT" + codeWidth.ToString() + ",58^A0N,23,22"; // Código de la organización
            file += Environment.NewLine + "^FD" + FormatZebraText(organization.Code) + "^FS"; // Código del documento
            file += Environment.NewLine + "^FT16,81^A0N,23,22";  // Nombre del contacto
            file += Environment.NewLine + "^FD" + FormatZebraText(nombreContacto) + "^FS";  // Nombre del contacto
            //Metadatos

            var indice = 107;
            foreach (var fieldCode in fieldCodesResult)
            {
                if (fieldCode != "NombreContacto")
                {
                    IEnumerable<FieldValue> fvs = organization.Content.FieldValues.Where(x => x.Field.Code == fieldCode);

                    if (fvs.Count() > 0)
                    {
                        string value = fvs.First().Value;
                        file += Environment.NewLine + "^FT16," + indice + "^A0N,23,22";  // Nombre de la organización
                        file += Environment.NewLine + "^FD" + FormatZebraText(value) + "^FS";  // Valor del metadato
                        indice = indice + 26;
                    }
                }
            }


            file += Environment.NewLine + "^PQ" + elementsAmount + ",0,1,Y";
            file += Environment.NewLine + "^XZ";



            return file;
        }
    }


}
