using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using Adapting.Common.Messaging;
using Adapting.Common.NH;
using Adapting.Core.Application;
using Adapting.Core.Metadata;
using Adapting.Core.TempData;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Document.Domain;
using Adapting.Document.Services;
using Adapting.Network.Services;
using Adapting.TRD.Utils;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using InitialValuesRegistrar;
using Microsoft.Practices.ServiceLocation;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Schema = DocumentFormat.OpenXml.CustomXmlSchemaReferences.Schema;

namespace Adapting.TRD.Controllers
{
    using System;
    using System.Configuration;
    using System.IO;
    using System.Net;
    using System.Net.Mime;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Xml;
    using Adapting.Document.Utils;
    using Common.Attributes;
    using Common.Util;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Models;
    using Newtonsoft.Json;

    [ManagesEntity("TRD")]
    [Area("TRD")]
    public class TRDController : BaseController<TRDModel>
    {
        private static ITrdVersionService _trdVersionService;

        private static ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ??
                    (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }

        private static IDocumentService _documentService;
        private static IDocumentService DocumentService
        {
            get
            {
                return _documentService ??
                       (_documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private ITrdService _trdService;
        private ITrdService TrdService
        {
            get
            {
                return _trdService ??
                    (_trdService = ServiceLocator.Current.GetInstance<ITrdService>());
            }
        }
        [IsVisible]
        [RequiresPermission("Edit")]
        public ActionResult Upload(TRDModel model)
        {
            var trdroute = ConfigurationManager.AppSettings["trdFile"];
            trdroute = string.IsNullOrEmpty(trdroute) ? "Config/trd.xml" : trdroute;
            var isurlexternal = Regex.IsMatch(trdroute, @"\\\\[^\\]+");
            var route = isurlexternal ? trdroute : System.IO.File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trdroute)) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trdroute) : "";
            try
            {
                if (model.XmlFile != null)
                {
                    HttpPostedFileBase file = model.XmlFile;

                    if (file.ContentLength > 0)
                    {
                        var fileName = isurlexternal ? trdroute : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trdroute);
                        route = fileName;
                        var document = new XmlDocument();
                        document.Load(file.InputStream);
                        document.Save(fileName);
                        var auditService = ServiceLocator.Current.GetInstance<IAuditService>();
                        // Guardamos log del cambio de la TRD
                        auditService.RegisterAction(HttpContext.User, EventAction.UploadFile, typeof(TrdMetadata), "TRD", "Actualización del archivo de la TRD");
                        TempData[MessageType.Success] = "Alta realizada con éxito.";

                        if (System.IO.File.Exists(fileName))
                        {
                            var xml = System.IO.File.ReadAllText(fileName);
                            model.ContentXMLToEdit = xml;
                        }
                    }
                }
                else if (model.ContentXMLToEdit != null)
                {
                    var xmlConfig = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(model.ContentXMLToEdit));
                    var buffer = new byte[xmlConfig.Length];
                    xmlConfig.Read(buffer, 0, buffer.Length);
                    if (!string.IsNullOrEmpty(route))
                    {
                        System.IO.File.Delete(route);
                    }
                    System.IO.File.WriteAllBytes(route, buffer);
                    TempData[MessageType.Success] = "XML editado con éxito.";

                }
                else
                {
                    if (!string.IsNullOrEmpty(route))
                    {
                        var xml = System.IO.File.ReadAllText(route);
                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(xml);
                        XmlNodeList error = doc.GetElementsByTagName("error");
                        if (error.Count != 0)
                        {
                            // aqui tomas el error para informarlo y sales del proceso
                            TempData[MessageType.Error] = "El \"trd.xml\" archivo pose un error.";
                        }
                        else
                        {
                            model.ContentXMLToEdit = xml;
                        }
                    }
                    else
                    {
                        TempData[MessageType.Error] = "El \"trd.xml\" archivo no se encontró.";
                    }
                }

                FileInfo fileInfo = new FileInfo(route);
                if (fileInfo.Exists)
                {
                    model.FileDateModified = fileInfo.LastWriteTime.ToString();
                }
            }
            catch (Exception e) { TempData[MessageType.Error] = "El \"trd.xml\" archivo no se encontró."; }

            return View("Upload", model);
        }

        [IsVisible]
        [RequiresPermission("Edit")]
        public ActionResult Download(TRDModel model)
        {
            try
            {
                var trdroute = ConfigurationManager.AppSettings["trdFile"];
                trdroute = string.IsNullOrEmpty(trdroute) ? "Config/trd.xml" : trdroute;
                var route = Regex.IsMatch(trdroute, @"\\\\[^\\]+") ? trdroute : System.IO.File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trdroute)) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trdroute) : "";
                if (!string.IsNullOrEmpty(route))
                {
                    var cd = new ContentDisposition
                    {
                        FileName = "trd.xml",
                        Inline = false,
                    };
                    Response.AppendHeader("Content-Disposition", cd.ToString());
                    return File(route, "xml");
                }
            }
            catch (Exception e)
            {

            }
            TempData[MessageType.Error] = "El \"trd.xml\" archivo no se encontró.";
            return View("Upload", model);
        }

        [IsVisible]
        [RequiresPermission("Edit")]

        public string outXML()
        {
            try
            {
                var trdroute = ConfigurationManager.AppSettings["trdFile"];
                trdroute = string.IsNullOrEmpty(trdroute) ? "Config/trd.xml" : trdroute;
                var route = Regex.IsMatch(trdroute, @"\\\\[^\\]+") ? trdroute : System.IO.File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trdroute)) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trdroute) : "";
                if (!string.IsNullOrEmpty(route))
                {
                    var xml = System.IO.File.ReadAllText(route);
                    return xml;
                }
                else
                {
                    TempData[MessageType.Error] = "El \"trd.xml\" archivo no se encontró.";
                }
            }
            catch (Exception e)
            {
                TempData[MessageType.Error] = "El \"trd.xml\" archivo no se encontró.";
            }
            return "";
        }

        [IsVisible]
        [RequiresPermission("Delete")]
        public ActionResult Delete(TRDModel model)
        {
            try
            {
                var trdroute = ConfigurationManager.AppSettings["trdFile"];
                trdroute = string.IsNullOrEmpty(trdroute) ? "Config/trd.xml" : trdroute;
                var route = Regex.IsMatch(trdroute, @"\\\\[^\\]+") ? trdroute : System.IO.File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trdroute)) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trdroute) : "";
                if (!string.IsNullOrEmpty(route))
                {
                    System.IO.File.Delete(route);
                }
                else
                {
                    TempData[MessageType.Error] = "El \"trd.xml\" archivo no se encontró.";
                }
            }
            catch (Exception e) { TempData[MessageType.Error] = "El \"trd.xml\" archivo no se encontró."; }

            return View("Upload", model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult AgnReport(TRDModel model)
        {
            var documentTypesAgnConfigPath = Server.MapPath("~/Config/AGN/agn_types_config.txt");
            var versionList = TrdVersionService.TrdVersions.Where(x => x.ActivationDate != null)
                .OrderByDescending(x => x.ActivationDate)
                .Select(x => new { x.Id, VersionLabel = string.Format("{0} ({1})", x.VersionLabel, x.ActivationDate) }).ToList();

            if (System.IO.File.Exists(documentTypesAgnConfigPath))
            {
                var documentservice = ServiceLocator.Current.GetInstance<IDocumentService>();
                var lines = System.IO.File.ReadLines(documentTypesAgnConfigPath);
                var documentTypeList = lines.Select(line => documentservice.GetDocumentType(line.Trim())).Where(docType => docType != null).ToList();
                ViewBag.uidDocumentType = new SelectList(documentTypeList, "Id", "Name.SingleString");
            }

            if (versionList.Count >= 1)
            {
                ViewBag.uiVersion = new SelectList(versionList, "Id", "VersionLabel");
            }
            ViewBag.Titlepage = "Reporte AGN";
            ViewBag.isCcd = false;
            ViewBag.isTvd = false;
            model.PageInfo = new PageInfo() { Title = /*this.Resource("Document, ChangeDocumentTypeMultiple")*/"Reporte AGN" };
            return View("AgnReport", model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult CcdReport(TRDModel model)
        {
            var documentTypesAgnConfigPath = Server.MapPath("~/Config/AGN/agn_types_config.txt");
            var versionList = TrdVersionService.TrdVersions.Where(x => x.ActivationDate != null)
                .OrderByDescending(x => x.ActivationDate)
                .Select(x => new { x.Id, VersionLabel = string.Format("{0} ({1})", x.VersionLabel, x.ActivationDate) }).ToList();

            if (System.IO.File.Exists(documentTypesAgnConfigPath))
            {
                var documentservice = ServiceLocator.Current.GetInstance<IDocumentService>();
                var lines = System.IO.File.ReadLines(documentTypesAgnConfigPath);
                var documentTypeList = lines.Select(line => documentservice.GetDocumentType(line.Trim())).Where(docType => docType != null).ToList();
                ViewBag.uidDocumentType = new SelectList(documentTypeList, "Id", "Name.SingleString");
            }

            if (versionList.Count >= 1)
            {
                ViewBag.uiVersion = new SelectList(versionList, "Id", "VersionLabel");
            }

            ViewBag.Titlepage = "Reporte CCD";
            ViewBag.isCcd = true;
            ViewBag.isTvd = false;
            model.PageInfo = new PageInfo() { Title = /*this.Resource("Document, ChangeDocumentTypeMultiple")*/"Reporte CCD" };
            return View("AgnReport", model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult TvdReport(TRDModel model, string version)
        {
            var versionList = TrdVersionService.TrdVersions.Where(x => x.IsTVD && !x.IsActive && !x.IsValid)
                .OrderByDescending(x => x.ActivationDate)
                .Select(x => new { x.Id, VersionLabel = string.Format("{0} {1}", x.VersionLabel, x.ActivationDate) }).ToList();

           
            if (string.IsNullOrEmpty(version))
            {
                foreach (var value in versionList)
                {
                    version = value.VersionLabel;
                    break;
                }
            }
            var documentTypesAgnConfigPath = "";
            string valorVersion = string.Empty;

            for (int i = 0; i < version.Length; i++) { if (Char.IsDigit(version[i])) valorVersion += version[i]; }

            if (version.Contains(valorVersion))
            {
                documentTypesAgnConfigPath = Server.MapPath("~/Config/AGN/tvd" + valorVersion + "_types_config.txt");
            }

            if (System.IO.File.Exists(documentTypesAgnConfigPath))
                {
                    var documentservice = ServiceLocator.Current.GetInstance<IDocumentService>();
                    var lines = System.IO.File.ReadLines(documentTypesAgnConfigPath);
                    var documentTypeList = lines.Select(line => documentservice.GetDocumentType(line.Trim())).Where(docType => docType != null).ToList();
                    ViewBag.uidDocumentType = new SelectList(documentTypeList, "Id", "Name.SingleString");

                }

            if (versionList.Count >= 1)
            {
                ViewBag.uiVersion = new SelectList(versionList, "Id", "VersionLabel");
            }

            ViewBag.Titlepage = "Reporte TVD";
            ViewBag.isTvd = true;
            ViewBag.isCcd = false;
            model.PageInfo = new PageInfo() { Title = /*this.Resource("Document, ChangeDocumentTypeMultiple")*/"Reporte TVD" };
            return View("AgnReport", model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult TvdReportCombo(string version)
        {
            var sb = new StringBuilder();
            var versionList = TrdVersionService.TrdVersions.Where(x => x.IsTVD && !x.IsActive && !x.IsValid)
                .OrderByDescending(x => x.ActivationDate)
                .Select(x => new { x.Id, VersionLabel = string.Format("{0} {1}", x.VersionLabel, x.ActivationDate) }).ToList();


            if (string.IsNullOrEmpty(version))
            {
                foreach (var value in versionList)
                {
                    version = value.VersionLabel;
                    break;
                }
            }
            var documentTypesAgnConfigPath = "";
            string valorVersion = string.Empty;

            for (int i = 0; i < version.Length; i++) { if (Char.IsDigit(version[i])) valorVersion += version[i]; }

            if (version.Contains(valorVersion))
            {
                documentTypesAgnConfigPath = Server.MapPath("~/Config/AGN/tvd" + valorVersion + "_types_config.txt");
            }
            List<DocumentType> documentTypeList = null;
            if (System.IO.File.Exists(documentTypesAgnConfigPath))
            {
                var documentservice = ServiceLocator.Current.GetInstance<IDocumentService>();
                var lines = System.IO.File.ReadLines(documentTypesAgnConfigPath);
                documentTypeList = lines.Select(line => documentservice.GetDocumentType(line.Trim())).Where(docType => docType != null).ToList();
                ViewBag.uidDocumentType = new SelectList(documentTypeList, "Id", "Name.SingleString");

            }
           
            sb.Append("<Select id=\"uidDocumentType\"  class=\"form-control\" name=\"uidDocumentType\">");
            foreach (var item in documentTypeList)
            {
                sb.Append(string.Format("<option value=\"{0}\">{1}</option>", item.Id, item.Name.SingleString));
            }
            sb.Append("</Select>");
      

            return Json(sb.ToString());
        }



        [IsVisible]
        [RequiresPermission("Edit")]

        public ActionResult DownloadAgnReport(string uidDocumentType, string uiVersion, bool isCcd = false, bool isTvd = false)
        {
            StringBuilder resultValue = new StringBuilder();
            DocumentType processType = GetDocumentType(uidDocumentType);
            TreeEntityType treeEntity = null;

            TrdVersion version = null;
            if (Guid.TryParse(uiVersion, out Guid guidVersion))
            {
                version = TrdVersionService.GetTrdVersion(guidVersion);
            }

            if (processType != null)
            {
                var tree = RecreateTree(processType, version);
                if (tree != null)
                {
                    treeEntity = tree;
                }
            }

            string templateFile = "";
            string outputFile = "";

            if (isCcd)
            {
                templateFile = Server.MapPath("~/Config/AGN/trd_ccd.xlsx");
                outputFile = Server.MapPath("~/Config/AGN/trd_ccd_result.xlsx");
            }
            else
            {
                if (isTvd)
                {
                    templateFile = Server.MapPath("~/Config/AGN/trd_tvd.xlsx");
                    outputFile = Server.MapPath("~/Config/AGN/trd_tvd_result.xlsx");
                }
                else
                {
                    templateFile = Server.MapPath("~/Config/AGN/trd_agn.xlsx");
                    outputFile = Server.MapPath("~/Config/AGN/trd_agn_result.xlsx");
                }
            }

            if (version?.IsActive == false  && version?.ActivationDate == null)
            {
                if (treeEntity != null && treeEntity.Children.Any())
                {
                    if (System.IO.File.Exists(templateFile))
                    {
                        if (System.IO.File.Exists(outputFile))
                            System.IO.File.Delete(outputFile);

                        System.IO.File.Copy(templateFile, outputFile, true);

                        using (var pck = new ExcelPackage(new FileInfo(outputFile)))
                        {
                            //Config
                            var ws = pck.Workbook.Worksheets.FirstOrDefault();

                            if (ws != null)
                            {
                                var refRowIndexParam = ws.Cells[100, 1].Value;
                                var refColumnIndexParam = ws.Cells[100, 2].Value;
                                var refColumnMaxIndexParam = ws.Cells[100, 3].Value;

                                var refRowIndex = 12;
                                var refColumnIndex = 1;
                                var refColumnMaxIndex = 13;

                                if (isTvd)
                                {
                                    refRowIndex = 12;
                                    refColumnIndex = 1;
                                    refColumnMaxIndex = 10;
                                }
                                if (isCcd)
                                {
                                    refRowIndex = 11;
                                    refColumnIndex = 1;
                                    refColumnMaxIndex = 5;
                                }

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

                                //Replacing all values
                                var valuesCells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.value."));
                                foreach (var cell in valuesCells)
                                {
                                    if (cell.Value.ToString().Contains("||"))
                                    {
                                        resultValue.Clear();

                                        foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                        {
                                            if (value.Contains("adapting.value."))
                                            {
                                                resultValue.Append(GetValue(treeEntity.Parent, value.Replace("adapting.value.", ""), false));
                                            }
                                            else
                                            {
                                                resultValue.Append(value);
                                            }
                                        }
                                        cell.Value = resultValue.ToString();
                                    }
                                    else
                                    {
                                        cell.Value = GetValue(treeEntity.Parent, cell.Value.ToString().Replace("adapting.value.", ""), false);
                                    }
                                }

                                //Replacing all functions
                                var functionCells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.function."));
                                foreach (var cell in functionCells)
                                {
                                    if (cell.Value.ToString().Contains("||"))
                                    {
                                        resultValue.Clear();
                                        foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                        {
                                            if (value.Contains("adapting.function."))
                                            {
                                                resultValue.Append(GetResultFunctionTRD(treeEntity.Parent, version, value));
                                            }
                                            else
                                            {
                                                resultValue.Append(value);
                                            }
                                        }
                                        cell.Value = resultValue.ToString();
                                        resultValue.Clear();
                                    }
                                    else
                                    {
                                        cell.Value += GetResultFunctionTRD(treeEntity.Parent, version, cell.Value.ToString());
                                    }
                                }

                                //Reading config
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

                                var listDtConfig = new Dictionary<int, string>();
                                if (!isCcd)
                                {
                                    for (var i = 0; i < refColumnMaxIndex; i++)
                                    {
                                        if (ws.Cells[refRowIndex, refColumnIndex + i].Value != null)
                                        {
                                            var value = ws.Cells[refRowIndex, refColumnIndex + i].Value.ToString();
                                            if (value.Contains("adapting.list."))
                                            {
                                                listDtConfig.Add(i, value.Replace("adapting.list.", ""));
                                            }
                                        }
                                    }
                                    ws.DeleteRow(refRowIndex);

                                }

                                //Esto se quita, pero se deja comentado por si en un futuro se necesita
                                //Solo los tipos que terminen en numeros para obviar los .A, .B, .C, etc...
                                //Regex reg = new Regex("[0-9]$");

                                var seriesType = treeEntity.Children.Where(x => x.Children.Any() /*&& reg.IsMatch(x.Code)*/).ToList();

                                foreach (var serieType in seriesType.OrderByDescending(x => x.Parent.Code))
                                {
                                    #region Escribir linea en blanco

                                    ws.InsertRow(refRowIndex, 1, refRowIndex);

                                    ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border
                                        .Bottom
                                        .Style = ExcelBorderStyle.Thin;
                                    ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Right
                                        .Style = ExcelBorderStyle.Thin;

                                    #endregion

                                    var haveSubseries = serieType.Children.Any();

                                    var subserieOrDocTypes = serieType.Children.ToList();
                                  

                                    foreach (
                                        var subSerieOrDocType in
                                            subserieOrDocTypes.OrderByDescending(x => x.Parent.Code))
                                    {
                                        if (haveSubseries)
                                        {
                                            foreach (
                                                var doctype in
                                                    subSerieOrDocType.Children.OrderByDescending(x => x.Parent.Code))
                                            {
                                                #region Escribir Tipo documental con SubSerie en excel

                                                ws.InsertRow(refRowIndex, 1, refRowIndex);
                                                foreach (var itemConfig in listDtConfig)
                                                {
                                                    ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value =
                                                        GetValue(doctype.Parent, itemConfig.Value, true, version);
                                                }

                                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style
                                                    .Border.Right
                                                    .Style = ExcelBorderStyle.Thin;

                                                #endregion
                                            }

                                            #region Escribir SubSerie en excel

                                            ws.InsertRow(refRowIndex, 1, refRowIndex);
                                            foreach (var itemConfig in listCftConfig)
                                            {
                                                if (itemConfig.Value.ToLower().Contains("description"))
                                                {
                                                    ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key, refRowIndex + subSerieOrDocType.Children.Count, refColumnIndex + itemConfig.Key].Merge = true;
                                                    ws.Cells[
                                                        refRowIndex, refColumnIndex + itemConfig.Key,
                                                        refRowIndex + subSerieOrDocType.Children.Count,
                                                        refColumnIndex + itemConfig.Key].Style.WrapText = true;
                                                }
                                                ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value =
                                                        GetValue(subSerieOrDocType.Parent,
                                                            itemConfig.Value, false, version);
                                                ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Style.Font.Bold =
                                                    true;
                                            }
                                            ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style
                                                .Border.Right
                                                .Style = ExcelBorderStyle.Thin;

                                            #endregion
                                        }
                                        else
                                        {
                                            #region Escribir Tipo documental sin SubSerie en excel

                                            ws.InsertRow(refRowIndex, 1, refRowIndex);
                                            foreach (var itemConfig in listDtConfig)
                                            {
                                                ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value =
                                                    GetValue(subSerieOrDocType.Parent, itemConfig.Value, true, version);
                                            }
                                            ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style
                                                .Border.Right
                                                .Style = ExcelBorderStyle.Thin;

                                            #endregion
                                        }


                                    }

                                    #region Escribir Serie en excel

                                    ws.InsertRow(refRowIndex, 1, refRowIndex);
                                    foreach (var itemConfig in listCftConfig)
                                    {

                                        if (itemConfig.Value.ToLower().Contains("description") && !haveSubseries)
                                        {
                                            ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key, refRowIndex + subserieOrDocTypes.Count, refColumnIndex + itemConfig.Key].Merge = true;
                                            ws.Cells[
                                                refRowIndex, refColumnIndex + itemConfig.Key,
                                                refRowIndex + subserieOrDocTypes.Count,
                                                refColumnIndex + itemConfig.Key].Style.WrapText = true;
                                        }

                                        ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value = GetValue(serieType.Parent,
                                            itemConfig.Value, false, version);
                                        ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Style.Font.Bold = true;
                                    }
                                    ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Right
                                        .Style = ExcelBorderStyle.Thin;

                                    #endregion

                                }
                                pck.Save();
                            }
                        }

                        var filename = !isCcd && !isTvd ? "ReporteAGN_" + treeEntity.Parent.Code + ".xlsx" : isTvd ? "ReporteTVD_" + treeEntity.Parent.Code + ".xlsx" : "ReporteCCD_" + treeEntity.Parent.Code + ".xlsx";
                        var cd = new ContentDisposition
                        {
                            FileName = filename,
                            Inline = false,
                        };
                        Response.AppendHeader("Content-Disposition", cd.ToString());
                        return File(outputFile, "xml");
                    }
                }
            }
            else
            {
                if (processType != null && processType.Children.Any())
                {
                    if (System.IO.File.Exists(templateFile))
                    {
                        if (System.IO.File.Exists(outputFile))
                            System.IO.File.Delete(outputFile);

                        System.IO.File.Copy(templateFile, outputFile, true);

                        using (var pck = new ExcelPackage(new FileInfo(outputFile)))
                        {
                            //Config
                            var ws = pck.Workbook.Worksheets.FirstOrDefault();

                            if (ws != null)
                            {
                                var refRowIndexParam = ws.Cells[100, 1].Value;
                                var refColumnIndexParam = ws.Cells[100, 2].Value;
                                var refColumnMaxIndexParam = ws.Cells[100, 3].Value;

                                var refRowIndex = 12;
                                var refColumnIndex = 1;
                                var refColumnMaxIndex = 13;

                                if (isTvd)
                                {
                                    refRowIndex = 12;
                                    refColumnIndex = 1;
                                    refColumnMaxIndex = 10;
                                   
                                }
                                if (isCcd)
                                {
                                    refRowIndex = 11;
                                    refColumnIndex = 1;
                                    refColumnMaxIndex = 5;
                                }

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

                                //Replacing all values
                                var valuesCells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.value."));
                                foreach (var cell in valuesCells)
                                {
                                    if (cell.Value.ToString().Contains("||"))
                                    {
                                        resultValue.Clear();

                                        foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                        {
                                            if (value.Contains("adapting.value."))
                                            {
                                                resultValue.Append(GetValue(processType, value.Replace("adapting.value.", ""), false));
                                            }
                                            else
                                            {
                                                resultValue.Append(value);
                                            }
                                        }
                                        cell.Value = resultValue.ToString();
                                    }
                                    else
                                    {
                                        cell.Value = GetValue(processType, cell.Value.ToString().Replace("adapting.value.", ""), false);
                                    }
                                }

                                //Replacing all functions
                                var functionCells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.function."));
                                foreach (var cell in functionCells)
                                {
                                    if (cell.Value.ToString().Contains("||"))
                                    {
                                        resultValue.Clear();
                                        foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                        {
                                            if (value.Contains("adapting.function."))
                                            {
                                                resultValue.Append(GetResultFunction(processType, version, value));
                                            }
                                            else
                                            {
                                                resultValue.Append(value);
                                            }
                                        }
                                        cell.Value = resultValue.ToString();
                                        resultValue.Clear();
                                    }
                                    else
                                    {
                                        cell.Value += GetResultFunction(processType, version, cell.Value.ToString());
                                    }
                                }

                                //Reading config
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

                                var listDtConfig = new Dictionary<int, string>();
                                if (!isCcd)
                                {
                                    for (var i = 0; i < refColumnMaxIndex; i++)
                                    {
                                        if (ws.Cells[refRowIndex, refColumnIndex + i].Value != null)
                                        {
                                            var value = ws.Cells[refRowIndex, refColumnIndex + i].Value.ToString();
                                            if (value.Contains("adapting.list."))
                                            {
                                                listDtConfig.Add(i, value.Replace("adapting.list.", ""));
                                            }
                                        }
                                    }
                                    ws.DeleteRow(refRowIndex);

                                }

                                //Esto se quita, pero se deja comentado por si en un futuro se necesita
                                //Solo los tipos que terminen en numeros para obviar los .A, .B, .C, etc...
                                //Regex reg = new Regex("[0-9]$");

                                var seriesType = processType.Children.Where(x => x.Children.Any() /*&& reg.IsMatch(x.Code)*/).ToList();

                                foreach (var serieType in seriesType.OrderByDescending(x => x.Parent.Code))
                                {
                                    #region Escribir linea en blanco

                                    ws.InsertRow(refRowIndex, 1, refRowIndex);

                                    ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border
                                        .Bottom
                                        .Style = ExcelBorderStyle.Thin;
                                    ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Right
                                        .Style = ExcelBorderStyle.Thin;

                                    #endregion

                                    var haveSubseries = serieType.Children.Any(x => x.Children.Any());

                                    var subserieOrDocTypes = haveSubseries
                                        ? serieType.Children.Where(x => x.Children.Any()).ToList()
                                        : serieType.Children.Where(x => !x.Children.Any()).ToList();

                                    foreach (
                                        var subSerieOrDocType in
                                            subserieOrDocTypes.OrderByDescending(x => x.Parent.Code))
                                    {
                                        if (haveSubseries)
                                        {
                                            foreach (
                                                var doctype in
                                                    subSerieOrDocType.Children.OrderByDescending(x => x.Parent.Code))
                                            {
                                                #region Escribir Tipo documental con SubSerie en excel

                                                ws.InsertRow(refRowIndex, 1, refRowIndex);
                                                foreach (var itemConfig in listDtConfig)
                                                {
                                                    ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value =
                                                        GetValue(doctype, itemConfig.Value, true, version);
                                                }

                                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style
                                                    .Border.Right
                                                    .Style = ExcelBorderStyle.Thin;

                                                #endregion
                                            }

                                            #region Escribir SubSerie en excel

                                            ws.InsertRow(refRowIndex, 1, refRowIndex);
                                            foreach (var itemConfig in listCftConfig)
                                            {
                                                if (itemConfig.Value.ToLower().Contains("description"))
                                                {
                                                    ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key, refRowIndex + subSerieOrDocType.Children.Count, refColumnIndex + itemConfig.Key].Merge = true;
                                                    ws.Cells[
                                                        refRowIndex, refColumnIndex + itemConfig.Key,
                                                        refRowIndex + subSerieOrDocType.Children.Count,
                                                        refColumnIndex + itemConfig.Key].Style.WrapText = true;
                                                }
                                                ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value =
                                                        GetValue(subSerieOrDocType,
                                                            itemConfig.Value, false, version);
                                                ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Style.Font.Bold =
                                                    true;
                                            }
                                            ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style
                                                .Border.Right
                                                .Style = ExcelBorderStyle.Thin;

                                            #endregion
                                        }
                                        else
                                        {
                                            #region Escribir Tipo documental sin SubSerie en excel

                                            ws.InsertRow(refRowIndex, 1, refRowIndex);
                                            foreach (var itemConfig in listDtConfig)
                                            {
                                                ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value =
                                                    GetValue(subSerieOrDocType, itemConfig.Value, true, version);
                                            }
                                            ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style
                                                .Border.Right
                                                .Style = ExcelBorderStyle.Thin;

                                            #endregion
                                        }


                                    }

                                    #region Escribir Serie en excel

                                    ws.InsertRow(refRowIndex, 1, refRowIndex);
                                    foreach (var itemConfig in listCftConfig)
                                    {

                                        if (itemConfig.Value.ToLower().Contains("description") && !haveSubseries)
                                        {
                                            ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key, refRowIndex + subserieOrDocTypes.Count, refColumnIndex + itemConfig.Key].Merge = true;
                                            ws.Cells[
                                                refRowIndex, refColumnIndex + itemConfig.Key,
                                                refRowIndex + subserieOrDocTypes.Count,
                                                refColumnIndex + itemConfig.Key].Style.WrapText = true;
                                        }

                                        ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value = GetValue(serieType,
                                            itemConfig.Value, false, version);
                                        ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Style.Font.Bold = true;
                                    }
                                    ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Right
                                        .Style = ExcelBorderStyle.Thin;

                                    #endregion

                                }
                                pck.Save();
                            }
                        }

                        var filename = !isCcd && !isTvd? "ReporteAGN_" + processType.Code + ".xlsx" : isTvd ? "ReporteTVD_" + processType.Code + ".xlsx" : "ReporteCCD_" + processType.Code + ".xlsx";
                        var cd = new ContentDisposition
                        {
                            FileName = filename,
                            Inline = false,
                        };
                        Response.AppendHeader("Content-Disposition", cd.ToString());
                        return File(outputFile, "xml");
                    }
                }
            }

            if (isTvd)
            {
                //TempData[MessageType.Error] = "No se encontro la oficina " + processType.Name.SingleString + " en la version: " + version.VersionLabel;
                return RedirectToAction("TvdReport");
            }
            if (isCcd)
            {
                //TempData[MessageType.Error] = "No se encontro la oficina " + processType.Name.SingleString;
                return RedirectToAction("CcdReport");
            }

            return RedirectToAction("AgnReport");
        }
      
        private string GetResultFunctionTRD(Trd processType, TrdVersion version, string value)
        {
            string resultValue;

            switch (value.Replace("adapting.function.", ""))
            {
                case "gettrddateupdated":
                    resultValue = version.DateModified.ToString();
                    break;
                case "gettrdversion":
                   // resultValue = ToolsTrdVersion.GetVersionLabel(processType.TrdVersionId);
                   resultValue = string.Format("{0} (v. {1})", version.Name, ToolsTrdVersion.GetVersionLabel(processType.TrdVersionId));
                    break;
                case "gettrdversiondateupdated":
                    if (version.IsActive)
                    {
                        resultValue = version.ActivationDate.ToString();
                    }
                    else
                    {
                        resultValue = version.DateModified.ToString();
                    }
                    break;
                default:
                    resultValue = "Función no encontrada.";
                    break;
            }

            return resultValue;
        }
        private string GetResultFunction(EntityTypeBase processType, TrdVersion version, string value)
        {
            string resultValue;

            switch (value.Replace("adapting.function.", ""))
            {
                case "gettrddateupdated":
                    FileInfo fileInfo = new FileInfo(Server.MapPath("~/Config/trd.xml"));
                    if (fileInfo.Exists)
                    {
                        resultValue = fileInfo.LastWriteTime.ToString();
                    }
                    else
                    {
                        resultValue = "No hay archivo trd aún.";
                    }
                    break;
                case "gettrdversion":
                    resultValue = ToolsTrdVersion.GetVersionLabel(processType.VersionId);
                    break;
                case "gettrdversiondateupdated":
                    if (version != null && version.IsActive)
                    {
                        FileInfo fileInfo1 = new FileInfo(Server.MapPath("~/Config/trd.xml"));
                        if (fileInfo1.Exists)
                        {
                            resultValue = fileInfo1.LastWriteTime.ToString();
                        }
                        else
                        {
                            resultValue = "No hay archivo trd aún.";
                        }
                    }
                    else if (version != null && version.ActivationDate != null)
                    {
                        resultValue = version.ActivationDate.ToString();
                    }
                    else
                    {
                        resultValue = "No hay archivo trd aún.";
                    }
                    break;
                default:
                    resultValue = "Función no encontrada.";
                    break;
            }

            return resultValue;
        }

        private DocumentType GetDocumentType(string id)
        {
            DocumentType documentType = null;
            if (Guid.TryParse(id, out Guid guidId))
            {
                documentType = DocumentService.GetDocumentType(guidId);
            }
            else
            {
                documentType = DocumentService.GetDocumentType(id);
            }

            return documentType;
        }

        private Trd GetOldVersion(EntityTypeBase currentType, TrdVersion version)
        {
            Trd oldVersion = null;
            if (currentType != null && version != null)
            {
                oldVersion = TrdService.FindAllTrdByTrdVersion(version.Id).FirstOrDefault(x => x.Code == currentType.Code || x.EntityRefId == currentType.Id);
            }

            return oldVersion;
        }

        private TreeEntityType RecreateTree(EntityTypeBase currentType, TrdVersion version)
        {
            TreeEntityType treeType = null;

            var oldVersionType = GetOldVersion(currentType, version);

            if (oldVersionType != null)
            {
                treeType = new TreeEntityType();
                treeType.Parent = oldVersionType;
                treeType.Children = new List<TreeEntityType>();

                RecreateChildrenTree(treeType, currentType, version, new List<Trd>(), oldVersionType);
            }

            return treeType;
        }

        private void RecreateChildrenTree(TreeEntityType treeEntity, EntityTypeBase currentType, TrdVersion version, List<Trd> currentTrdTypes, Trd parent)
        {
            if (currentType != null)
            {
                foreach (var child in currentType.Children)
                {
                    var oldVersionType = GetOldVersion(child, version);
                    if (oldVersionType != null)
                    {
                        TreeEntityType type = new TreeEntityType();
                        type.Parent = oldVersionType;
                        type.Children = new List<TreeEntityType>();

                        if (child.Children.Any())
                        {
                            RecreateChildrenTree(type, child, version, currentTrdTypes, oldVersionType);
                        }

                        bool existsOldRef = currentTrdTypes.FirstOrDefault(x => x.Parent == type.Parent) != null;

                        if (!existsOldRef && type.Parent.Parent != null && treeEntity.Parent.Id == type.Parent.Parent.Id)
                        {
                            treeEntity.Children.Add(type);
                            currentTrdTypes.Add(oldVersionType);
                        }
                    }
                }
            }

            foreach (var child in parent.Children.Where(x => !currentTrdTypes.Contains(x)))
            {
            
                TreeEntityType type = new TreeEntityType();
                type.Parent = child;
                type.Children = new List<TreeEntityType>();

                bool existsOldRef = currentTrdTypes.FirstOrDefault(x => x.Parent == type.Parent) != null;

                if (!existsOldRef && type.Parent.Parent != null && treeEntity.Parent.Id == type.Parent.Parent.Id)
                {
                    treeEntity.Children.Add(type);
                    currentTrdTypes.Add(child);
                }

                if (child.Children.Any())
                {
                    RecreateChildrenTree(type, null, version, currentTrdTypes, child);
                }

            }
        }

        private EntityTypeBase GetChildrenByOldVersion(EntityTypeBase type, TrdVersion version)
        {
            EntityTypeBase result = null;
            var lastType = DocumentService.FindAllDocumentTypes().FirstOrDefault(x => x.VersionId == type.Id);
            if (lastType != null)
            {
                if (!lastType.Children.Any())
                {
                    result = GetChildrenByOldVersion(lastType, version);
                }
                else
                {
                    result = lastType;
                }
            }

            return result;
        }

        #region Con expedientes y huecos
        [IsVisible]
        [RequiresPermission("Edit")]
        public ActionResult DownloadAgnReportWithCaseFolder()
        {
            string templateFile = Server.MapPath("~/Config/trd_agn_test.xlsx");
            string outputFile = Server.MapPath("~/Config/trd_agn_result.xlsx");

            if (System.IO.File.Exists(templateFile))
            {
                if (System.IO.File.Exists(outputFile))
                    System.IO.File.Delete(outputFile);

                System.IO.File.Copy(templateFile, outputFile, true);

                using (var pck = new ExcelPackage(new FileInfo(outputFile)))
                {
                    //Config
                    var ws = pck.Workbook.Worksheets.FirstOrDefault();
                    var refRowIndex = 12;
                    var refColumnIndex = 1;
                    var refColumnMaxIndex = 13;


                    //Replacing all values
                    var documentservice = ServiceLocator.Current.GetInstance<IDocumentService>();
                    var processType = documentservice.GetDocumentType("80201");
                    var cells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.value."));
                    foreach (var cell in cells)
                    {
                        if (cell.Value.ToString().Contains("||"))
                        {
                            var resultValue = "";
                            foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                            {
                                if (value.Contains("adapting.value."))
                                {
                                    resultValue += GetValue(processType, value.Replace("adapting.value.", ""), false, null);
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
                            cell.Value = GetValue(processType, cell.Value.ToString().Replace("adapting.value.", ""), false, null);
                        }
                    }

                    //Replacing all functions
                    var functionCells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.function."));
                    foreach (var cell in functionCells)
                    {
                        if (cell.Value.ToString().Contains("||"))
                        {
                            var resultValue = "";
                            foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                            {
                                if (value.Contains("adapting.function."))
                                {
                                    switch (value.Replace("adapting.function.", ""))
                                    {
                                        case "gettrddateupdated":
                                            var fileInfo = new FileInfo(Server.MapPath("~/Config/trd.xml"));
                                            if (fileInfo.Exists)
                                            {
                                                resultValue += fileInfo.LastWriteTime.ToString();
                                            }
                                            else
                                            {
                                                resultValue += "No hay archivo trd aún.";
                                            }
                                            break;
                                        default:
                                            resultValue += "Función no encontrada.";
                                            break;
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
                            switch (cell.Value.ToString().Replace("adapting.function.", ""))
                            {
                                case "gettrddateupdated":
                                    FileInfo fileInfo = new FileInfo(Server.MapPath("~/Config/trd.xml"));
                                    if (fileInfo.Exists)
                                    {
                                        cell.Value += fileInfo.LastWriteTime.ToString();
                                    }
                                    else
                                    {
                                        cell.Value += "No hay archivo trd aún.";
                                    }
                                    break;
                                default:
                                    cell.Value += "Función no encontrada.";
                                    break;
                            }
                        }
                    }

                    //ws.Cells["A7"].Value = "plip";
                    //ws.Cells["A8"].Value = "rumbera";

                    /*
                var c = ws.Cells.FirstOrDefault(x => x.Value.ToString().Contains("adapting.list."));
                if(c != null)
                {
                    var e = c.Columns;
                    var r = c.Rows;
                }*/

                    //Reading config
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

                    var listDtConfig = new Dictionary<int, string>();
                    for (var i = 0; i < refColumnMaxIndex; i++)
                    {
                        if (ws.Cells[refRowIndex, refColumnIndex + i].Value != null)
                        {
                            var value = ws.Cells[refRowIndex, refColumnIndex + i].Value.ToString();
                            if (value.Contains("adapting.list."))
                            {
                                listDtConfig.Add(i, value.Replace("adapting.list.", ""));
                            }
                        }
                    }
                    ws.DeleteRow(refRowIndex);

                    var cfTypes = documentservice.FindAllCaseFolderTypes();

                    foreach (var cftype in cfTypes)
                    {
                        //var test = cftype.Name.SingleString.Substring(2);
                        //var test2 = GetValue(cftype, "Name.SingleString|Substring.2");
                        ws.InsertRow(refRowIndex, 1, refRowIndex);

                        ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Bottom
                            .Style = ExcelBorderStyle.Thin;
                        ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Right
                            .Style = ExcelBorderStyle.Thin;

                        /*ws.Cells["O4"].Style.Border = ws.Cells["D11"].Style.Border;

                    ws.Cells["O1"].Style.Border.Bottom.Style = ExcelBorderStyle.Dashed;

                    ws.Cells[56, 1, 56, 13].Style.Border.Bottom.Style = ExcelBorderStyle.DashDot;*/

                        foreach (var cfe in cftype.CaseFolderElements.Where(x => x.DocumentType != null))
                        {
                            ws.InsertRow(refRowIndex, 1, refRowIndex);

                            foreach (var itemConfig in listDtConfig)
                            {
                                ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value =
                                    GetValue(cfe.DocumentType, itemConfig.Value, true, null);
                                /*ws.Cells[refRowIndex, refColumnIndex + 0].Value = "";
                            ws.Cells[refRowIndex, refColumnIndex + 1].Value = "";
                            ws.Cells[refRowIndex, refColumnIndex + 2].Value = "";
                            ws.Cells[refRowIndex, refColumnIndex + 3].Value = "- " +
                                                                              cfe.DocumentType.Name.SingleString;
                            ws.Cells[refRowIndex, refColumnIndex + 4].Value = "";
                            ws.Cells[refRowIndex, refColumnIndex + 5].Value = "";
                            ws.Cells[refRowIndex, refColumnIndex + 6].Value = "X";
                            ws.Cells[refRowIndex, refColumnIndex + 7].Value = "";
                            ws.Cells[refRowIndex, refColumnIndex + 8].Value = "";
                            ws.Cells[refRowIndex, refColumnIndex + 9].Value = "";
                            ws.Cells[refRowIndex, refColumnIndex + 10].Value = "";
                            ws.Cells[refRowIndex, refColumnIndex + 11].Value = "";
                            ws.Cells[refRowIndex, refColumnIndex + 12].Value = "";*/
                            }

                            ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Right
                                .Style = ExcelBorderStyle.Thin;
                        }


                        ws.InsertRow(refRowIndex, 1, refRowIndex);

                        foreach (var itemConfig in listCftConfig)
                        {
                            ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value = GetValue(cftype,
                                itemConfig.Value, false, null);
                        }
                        /*
                    ws.Cells[refRowIndex, refColumnIndex + 0].Value = 00128;
                    ws.Cells[refRowIndex, refColumnIndex + 1].Value = 50;
                    ws.Cells[refRowIndex, refColumnIndex + 2].Value = 00;
                    ws.Cells[refRowIndex, refColumnIndex + 3].Value = cftype.Name.SingleString;
                    ws.Cells[refRowIndex, refColumnIndex + 3].Style.Font.Bold = true;
                    ws.Cells[refRowIndex, refColumnIndex + 4].Value = 1;
                    ws.Cells[refRowIndex, refColumnIndex + 5].Value = 19;
                    ws.Cells[refRowIndex, refColumnIndex + 6].Value = "";
                    ws.Cells[refRowIndex, refColumnIndex + 7].Value = "";
                    ws.Cells[refRowIndex, refColumnIndex + 8].Value = "X";
                    ws.Cells[refRowIndex, refColumnIndex + 9].Value = "";
                    ws.Cells[refRowIndex, refColumnIndex + 10].Value = "";
                    ws.Cells[refRowIndex, refColumnIndex + 11].Value = "X";
                    ws.Cells[refRowIndex, refColumnIndex + 12].Value = cftype.Description;*/

                        ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Right
                            .Style = ExcelBorderStyle.Thin;

                    }
                    pck.Save();
                }

                /*ORIGINAL*/
                /*using (var pck = new ExcelPackage(new FileInfo(path)))
                {

                    var ws = pck.Workbook.Worksheets.FirstOrDefault();
                    var refRowIndex = 9;
                    var refColumnIndex = 1; 

                    for (int index = Items.Length - 1; index >= 0; index--)
                    {
                        ws.InsertRow(refRowIndex, 1, refRowIndex);

                        ws.Cells[refRowIndex, refColumnIndex + 0].Value = index + 1;
                        //TODO: write here other rows...

                    }

                    pck.Save();
                } */
                var cd = new ContentDisposition
                {
                    FileName = "trd_agn_result.xlsx",
                    Inline = false,
                };
                Response.AppendHeader("Content-Disposition", cd.ToString());
                return File(outputFile, "xml");
            }

            TempData[MessageType.Error] = "El \"trd_agn_test.xlsx\" archivo no se encontró.";
            return RedirectToAction("Upload");
        }
        #endregion

        private static string GetValue(object obj, string value, bool asDocumentType, TrdVersion version = null)
        {
            try
            {
                if (obj is Trd)
                {
                    var parameters = value.Split('|');
                    if (parameters.Length == 0)
                    {
                        return "Debe colocar un parametro";
                    }

                    if (parameters[0] == "trdmetadata")
                    {
                        if (parameters.Length == 1) return "Falta el metadato para buscar en la TRD";
                        var etype = (Trd)obj;
                        return GetValueFromTrd(etype, parameters[1],  version);
                    }

                    bool valuefound;
                    var propertyValue = GetPropertyValue(obj, parameters[0], out valuefound);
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
                else {
                    var parameters = value.Split('|');
                    if (parameters.Length == 0)
                    {
                        return "Debe colocar un parametro";
                    }

                    if (parameters[0] == "trdmetadata")
                    {
                        if (parameters.Length == 1) return "Falta el metadato para buscar en la TRD";
                        var etype = (EntityTypeBase)obj;
                        return GetValueFromTrd(etype, parameters[1], asDocumentType, version);
                    }

                    bool valuefound;
                    var propertyValue = GetPropertyValue(obj, parameters[0], out valuefound);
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
            //var method = obj.GetType().GetMethod(methodVector[0]);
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
            if (src == null) throw new ArgumentException("Value cannot be null.", "src");
            if (propName == null) throw new ArgumentException("Value cannot be null.", "propName");

            if (propName.Contains("."))//complex type nested
            {
                var temp = propName.Split(new char[] { '.' }, 2);
                return GetPropertyValue(GetPropertyValue(src, temp[0], out valueFound), temp[1], out valueFound);
            }
            else
            {
                var prop = src.GetType().GetProperty(propName);
                valueFound = prop != null;
                return valueFound ? prop.GetValue(src, null) : null;
            }
        }

        public static object GetPropertyValue(Trd src, string propName, out bool valueFound)
        {
            if (src == null) throw new ArgumentException("Value cannot be null.", "src");
            if (propName == null) throw new ArgumentException("Value cannot be null.", "propName");

            if (propName.Contains("."))//complex type nested
            {
                var temp = propName.Split(new char[] { '.' }, 2);
                return GetPropertyValue(GetPropertyValue(src, temp[0], out valueFound), temp[1], out valueFound);
            }
            else
            {
                var prop = src.GetType().GetProperty(propName);
                valueFound = prop != null;
                return valueFound ? prop.GetValue(src, null) : null;
            }
        }

        private static string GetValueFromTrd(EntityTypeBase entityType, string metadata, bool asDocumentType, TrdVersion version)
        {
            string dataXml = version != null && !version.IsActive ? /*version.InitialValueFile*/string.Empty : string.Empty;
            //(entityType is DocumentType) ? _documentMetadata : _caseFolderMetadata
            return GetValueFromTrdDocument(asDocumentType ? TrdUtil.LoadTrdMetadata("document", dataXml) : TrdUtil.LoadTrdMetadata("casefolder", dataXml), entityType, metadata, asDocumentType);
        }

        private static string GetValueFromTrd(Trd trd, string metadata, TrdVersion version)
        {

            switch (metadata)
            {
                case "DatosRetDisp.PlazoRetAC":
                    return FormatValue(trd.AC?.ToString(), string.Empty);
                case "DatosRetDisp.CT":
                    return FormatValue(trd.CT?.ToString(), string.Empty);
                case "DatosRetDisp.Elim":
                    return FormatValue(trd.E?.ToString(), string.Empty);
                case "DatosRetDisp.Selec":
                    return FormatValue(trd.S?.ToString(), string.Empty);
                case "DatosRetDisp.MT":
                    return FormatValue(trd.MD?.ToString(), string.Empty);
                default:
                    return "";
                  
            }
        }

        private static string GetValueFromTrdDocument(List<TrdMetadata> trdMetadatas, EntityTypeBase entityType, string metadata, bool asDocumentType)
        {
            if (trdMetadatas.Count != 0)
            {
                var trdMetadata = trdMetadatas.FirstOrDefault(x => x.Code == metadata);

                if (trdMetadata != null)
                {
                    string code = entityType.Code;
                    var splitCode = entityType.Code.Split('_');

                    if (splitCode.Length > 1 && DateTime.TryParse(splitCode[1], out DateTime dateTime))
                    {
                        code = splitCode[0];
                    }

                    var value = trdMetadata.Types.FirstOrDefault(x => new Regex(@"^" + x.Key + "$").IsMatch(code));
                    if (!string.IsNullOrEmpty(value.Key))
                        return FormatValue(value.Value, trdMetadata.Type);
                    if (!string.IsNullOrEmpty(trdMetadata.LastDefaultValue))
                        return asDocumentType ? FormatValue(trdMetadata.LastDefaultValue, trdMetadata.Type) : "";
                }
            }
            return metadata;
        }

        private static string FormatValue(string value, string format)
        {
            if (format.ToLower() == "Boolean")
            {
                return (value.ToLower() == "true" || value.ToLower() == "1") ? "X" : "-";
            }
            if (string.IsNullOrEmpty(value))
            {
                return "";
            }
            if (value.ToLower() == "true")
            {
                return "X";
            }
            if (value.ToLower() == "false")
            {
                return "";
            }
            return value;
        }
    }
}