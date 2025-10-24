using System.Collections.Generic;
using Adapting.Document.Domain.Compress;

namespace Adapting.Document.Models
{
    using System;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using System.Xml;
    using Adapting.Common.Culture;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Extensions;
    using Adapting.Document.Serializers;
    using Core.Web.Models;
    using Document.Domain;
    using Common.Util;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using System.Web;
    using Microsoft.Web.Mvc;
    using System.Web.Mvc.Html;
    using System.IO;
    using Adapting.Document.Services;
    using Adapting.Document.Helpers;

    public class CompressDocumentViewModel
    {
        public DocumentCompressed Item { get; set; }
        public bool ExistsRiskLevelCheckCompressed { get; set; }
        public FolderCompressed ItemFolder { get; set; }
        public bool ShowReactive { get; set; }
        public string MainFileName { get; set; }
        public string RootDataPath { get; set; }
        public string RootAnnexesDataPath { get; set; }
        public bool ExistFolder { get; set; }
        public string FieldFormat { get; set; }
        public bool ExistFolderType { get; set; }
        public bool ExistDocumentType { get; set; }
        public bool ExistMainFile { get; set; }
        public DocumentType DocumentTypeActive { get; set; }
        public Folder FolderActive { get; set; }
        public EntityTypeBase FolderTypeActive { get; set; }
        public IList<RelatedAction> RigthTabsActions { get; set; }
        public IQueryable<AnnexedCompressed> Annexeds { get; set; }
        public IQueryable<CompressRelationsViewModel> Relations { get; set; }
        public Guid ContainerId { get; set; }
        public Guid ServiceId { get; set; }
        public string StateService { get; set; }
        public Guid ServiceStateId { get; set; }
        public string SelectedTab { get; set; }
        public string ColorRisk { get; set; }
        public string levelRisk { get; set; }
        private IDocumentService _DocumentService;

        private IDocumentService DocumentService
        {
            get { return _DocumentService ?? (_DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>()); }
        }

        private ICustomFieldService customFieldService;

        private ICustomFieldService CustomFieldService
        {
            get
            {
                return this.customFieldService ??
                       (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }

        private ICompressService _CompressService;

        private ICompressService CompressService
        {
            get { return _CompressService ?? (_CompressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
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

        public XmlCompressDocumentSerializer.SerializableDocument DocumentSerializer { get; set; }

        private const string SINSQUEMA = "Sin Esquema";

        public MvcHtmlString GetValueTrd(FolderCompressed folder, HtmlHelper html)
        {
            StringBuilder sb = new StringBuilder();

            if (folder != null)
            {
                Trd trd = folder.TrdId != Guid.Empty ? folder.Trd : null;

                if (trd == null && folder.FolderTypeCompressed != null)
                {
                    trd = TrdService.GetTrdByEntityCompressRefId(folder.FolderTypeCompressed.Id);
                }

                int? ag = folder.AG;
                int? ac = folder.AC;
                bool? ct = folder.CT;
                bool? e = folder.E;
                bool? s = folder.S;
                bool? md = folder.MD;

                if (trd != null)
                {
                    ag = ag == null ? trd.AG : ag;
                    ac = ac == null ? trd.AC : ac;
                    ct = ct == null ? trd.CT : ct;
                    e = e == null ? trd.E : e;
                    s = s == null ? trd.S : s;
                    md = md == null ? trd.MD : md;
                }

                sb.Append("<div class=\"valuesTrd\">");

                sb.AppendLine(string.Format("<div class=\"valuesTrdItem\"><label title=\"{1}\" code=\"{2}\" val=\"{0}\">{2}:</label> <span class=\"valueViewTrd\">{0}</span></div>", ag == null ? "NULL" : ag.ToString(), html.Resource("Core, AG"), "AG"));

                sb.Append(string.Format("<div class=\"valuesTrdItem\"><label title=\"{1}\" code=\"{2}\" val=\"{0}\">{2}:</label> <span class=\"valueViewTrd\">{0}</span> </div>", ac == null ? "NULL" : ac.ToString(), html.Resource("Core, AC"), "AC"));

                sb.Append(string.Format("<div class=\"valuesTrdItem\"><label title=\"{1}\" code=\"{2}\" val=\"{0}\">{2}:</label> <span class=\"valueViewTrd\">{0}</span></div>", ct == null ? "NULL" : ct.ToString(), html.Resource("Core, CT"), "CT"));
  
                sb.Append(string.Format("<div class=\"valuesTrdItem\"><label title=\"{1}\" code=\"{2}\" val=\"{0}\">{2}:</label> <span class=\"valueViewTrd\">{0}</span></div>", e == null ? "NULL" : e.ToString(), html.Resource("Core, E"), "E"));

                sb.Append(string.Format("<div class=\"valuesTrdItem\"><label title=\"{1}\" code=\"{2}\" val=\"{0}\">{2}:</label> <span class=\"valueViewTrd\">{0}</span></div>", s == null ? "NULL" : s.ToString(), html.Resource("Core, S"), "S"));
                
                sb.Append(string.Format("<div class=\"valuesTrdItem\"><label title=\"{1}\" code=\"{2}\" val=\"{0}\">{2}:</label> <span class=\"valueViewTrd\">{0}</span></div>", md == null ? "NULL" : md.ToString(), html.Resource("Core, MD"), "MD"));
                
                sb.Append(string.Format("<div class=\"valueTrdItemAction\"><a href=\"#\" id=\"editValueTrd\" idContent=\"{0}\">{1}</a></div>", folder.Id, html.Resource("Core, Edit")));
                sb.Append("</div>");
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        public MvcHtmlString GetValueTrd(DocumentCompressed document, HtmlHelper html)
        {
            StringBuilder sb = new StringBuilder();

            if (document != null)
            {
                Trd trd = document.TrdId != Guid.Empty ? document.Trd : null;

                if (trd == null && document.DocumentTypeCompressed != null)
                {
                    trd = TrdService.GetTrdByEntityCompressRefId(document.DocumentTypeCompressed.Id);
                }

                bool? f = document.F;
                bool? el = document.EL;
                bool? o = document.O;

                if (trd != null)
                {
                    f = f == null ? trd.F : f;
                    el = el == null ? trd.EL : el;
                    o = o == null ? false : o;
                }

                sb.Append("<div class=\"valuesTrd\">");
                
                sb.AppendLine(string.Format("<div class=\"valuesTrdItem\"><label title=\"{1}\" code=\"{2}\" val=\"{0}\">{2}:</label> <span class=\"valueViewTrd\">{0}</span></div>", f == null ? "False" : f.ToString(), html.Resource("Core, F"), "F"));

                sb.AppendLine(string.Format("<div class=\"valuesTrdItem\"><label title=\"{1}\" code=\"{2}\" val=\"{0}\">{2}:</label> <span class=\"valueViewTrd\">{0}</span></div>", el == null ? "False" : el.ToString(), html.Resource("Core, EL"), "EL"));

                sb.AppendLine(string.Format("<div class=\"valuesTrdItem\"><label title=\"{1}\" code=\"{2}\" val=\"{0}\">{2}:</label> <span class=\"valueViewTrd\">{0}</span></div>", o == null ? "False" : o.ToString(), html.Resource("Core, O"), "O"));

                sb.Append(string.Format("<div class=\"valueTrdItemAction\"><a href=\"#\" id=\"editValueTrd\" idContent=\"{0}\">{1}</a></div>", document.Id, html.Resource("Core, Edit")));
                sb.Append("</div>");
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        public MvcHtmlString TabsIncative(HtmlHelper helper, UrlHelper url, Guid id, string divIdBasicData, string divIdMetadata, string selectedTab = "", bool isRightTab = false, bool isFolder = false)
        {
            var sb = new StringBuilder();

            sb.Append(string .Format( "<div class=\"tabs\" style =\" background-color:{0}\">",ColorRisk ));
            sb.Append("<ul>");

            var actionName = isFolder ? "ShowFolderCompress" : "ShowCompress";

            if (!string.IsNullOrEmpty(divIdBasicData))
            {
                if (isRightTab) 
                {
                    sb.Append(string.Format("<li id=\"li{0}\"><a href=\"{3}\" id=\"atab{0}\" class=\"{2}\">{1}</a></li>", divIdBasicData, helper.Resource("Core, BasicData"), selectedTab == divIdBasicData ? "selected" : "", url.Action(actionName, "Compress", new { Id = id, SelectedTab = divIdBasicData })));
                }
                else
                {
                    sb.Append(string.Format("<li id=\"li{0}\"><a href=\"#tab{0}\" id=\"atab{0}\" class=\"{2}\" onclick=\"ShowTab('tab{0}');return false;\">{1}</a></li>", divIdBasicData, helper.Resource("Core, BasicData"), selectedTab == divIdBasicData ? "selected" : ""));
                }
            }

            if (!string.IsNullOrEmpty(divIdMetadata))
            {
                if (isRightTab)
                {
                    sb.Append(string.Format("<li id=\"li{0}\"><a href=\"{3}\" id=\"atab{0}\" class=\"{2}\">{1}</a></li>", divIdMetadata, helper.Resource("Core, Metadatas"), selectedTab == divIdMetadata ? "selected" : "", url.Action(actionName, "Compress", new { Id = id, SelectedTab = divIdMetadata })));
                }
                else
                {
                    sb.Append(string.Format("<li id=\"li{0}\"><a href=\"#tab{0}\" id=\"atab{0}\" class=\"{2}\" onclick=\"ShowTab('tab{0}');return false;\">{1}</a></li>", divIdMetadata, helper.Resource("Core, Metadatas"), selectedTab == divIdMetadata ? "selected" : ""));
                }
            }

            sb.Append("</ul>");
            sb.Append("</div>");

            return new MvcHtmlString(sb.ToString());
        }

        public MvcHtmlString FileImageActionLink(HtmlHelper html, UrlHelper url, AnnexedCompressed annex)
        {
            if (!annex.Extension.IsNullOrEmpty())
            {
                var path = string.IsNullOrEmpty(System.IO.Path.GetExtension(annex.Path)) ? string.Format("{0}.{1}", annex.Path.TrimEnd('.'), annex.Extension.TrimStart('.')) : annex.Path;

                if (annex.Extension.Contains("tiff"))
                {
                    return html.ImageActionLink(url.Content("~/Content/Images/tif.png"), string.Empty, "GetViewCompress", "Compress", string.Empty, new {Code=annex .CodeDoc, path = path, fileRootPath = this.RootAnnexesDataPath, descent = "abox-compressed" }, new { Id = "showannexview" });
                }
                else
                {
                    return html.ImageActionLink(MimeHelper.MimeTypeImageSource(string.Empty, true, annex.Extension), string.Empty, "GetViewCompress", "Compress", string.Empty, new { Code=annex .CodeDoc , path = path, fileRootPath = this.RootAnnexesDataPath, descent = "abox-compressed" }, new { Id = "showannexview" });
                }
            }

            return new MvcHtmlString(string.Empty);
        }

        private string DrawMenuSchemas(HtmlHelper helper, IEnumerable<DocumentFieldValueCompressed> schemas, List<XmlCompressDocumentSerializer.SerializableSchema> schemasXml = null)
        {
            var sb = new StringBuilder();

            sb.Append("<a name=\"inicioanclas\"></a>");

            sb.Append("<ul id=\"Menuanclas\">");
            if (schemasXml == null)
            {
                sb.Append(GetSchemasMenu(helper, schemas));
            }
            else
            {
                sb.Append(GetSchemasMenu(helper, null, schemasXml));
            }

            sb.Append("</ul>");

            return sb.ToString();
        }

        private string GetSchemasMenu(HtmlHelper helper, IEnumerable<DocumentFieldValueCompressed> schemas, List<XmlCompressDocumentSerializer.SerializableSchema> schemasXml = null)
        {
            var sb = new StringBuilder();
            var listMenu = new List<string>();

            if (schemasXml == null)
            {
                foreach (var schema in schemas)
                {
                    var schemaName = GetSchemaName(schema.FieldCompressed.AboxSchemaId);

                    if (listMenu.IndexOf(schemaName) == -1)
                    {
                        listMenu.Add(schemaName);
                    }
                }

                foreach (var schema in listMenu.Where(x => !string.Equals(x, SINSQUEMA)).OrderBy(x => x))
                {
                    FormatHtmlHeaderSchemaLink(sb, schema);
                }

                if (listMenu != null && listMenu.Count >= 1)
                {
                    var sinEsquema = listMenu.FirstOrDefault(x => string.Equals(x, SINSQUEMA));

                    if (!string.IsNullOrEmpty(sinEsquema))
                    {
                        FormatHtmlHeaderSchemaLink(sb, sinEsquema);
                    }
                }
            }
            else
            {
                foreach(var schema in schemasXml.OrderBy(x => x.Name))
                {
                    FormatHtmlHeaderSchemaLink(sb, schema.Name);

                }
            }

            return sb.ToString();
        }

        public MvcHtmlString CustomFields(HtmlHelper helper, CompressDocumentViewModel model, string divId)
        {
            var sb = new StringBuilder();

            if (model.Item != null)
            {
                var fieldsValue = model.Item.DocumentFieldValuesCompressed;

                sb.AppendFormat("<div id=\"{0}\" class=\"tab-content hidden_tabcontent\" style=\"flex: 1; min-height: 650px;\">", divId);
                sb.AppendFormat("<div style=\"width: 52%;\">");

                if (model.DocumentSerializer == null)
                {
                    if (fieldsValue.Count >= 1)
                    {
                        sb.Append(DrawMenuSchemas(helper, fieldsValue));
                        sb.Append(DrawHederSchemaAndMetadata(helper, fieldsValue));
                    }
                }
                else
                {
                    var schemas = model.DocumentSerializer.Schemas;
                    sb.Append(DrawMenuSchemas(helper, null, schemas));
                    sb.Append(DrawHederSchemaAndMetadata(helper, null, schemas));
                }

                sb.AppendFormat("</div>");
                sb.Append("</div><!-- Fin de tabMetadata-->");
            }

            if (model.ItemFolder != null)
            {
                var fieldsValue = model.ItemFolder.FolderFieldValuesCompressed;

                sb.AppendFormat("<div id=\"{0}\" class=\"tab-content hidden_tabcontent\" style=\"flex: 1; min-height: 650px;\">", divId);
                sb.AppendFormat("<div style=\"width: 52%;\">");
 
                if (fieldsValue.Count >= 1)
                {
                    sb.Append(DrawMenuSchemas(helper, fieldsValue));
                    sb.Append(DrawHederSchemaAndMetadata(helper, fieldsValue));

                }
               
                sb.AppendFormat("</div>");
                sb.Append("</div><!-- Fin de tabMetadata-->");
            }


            return new MvcHtmlString(sb.ToString());
        }

        public string DrawHederSchemaAndMetadata(HtmlHelper helper, IList<DocumentFieldValueCompressed> fieldsValue, List<XmlCompressDocumentSerializer.SerializableSchema> schemasXml = null)
        {
            var sb = new StringBuilder();
            var listHeader = new Dictionary<string,List<DocumentFieldValueCompressed>>();

            if (schemasXml == null)
            {
                foreach (var fieldValue in fieldsValue)
                {
                    var schemaName = GetSchemaName(fieldValue.FieldCompressed.AboxSchemaId);

                    if (!listHeader.ContainsKey(schemaName))
                    {
                        var listField = new List<DocumentFieldValueCompressed>();
                        listField.Add(fieldValue);

                        listHeader.Add(schemaName, listField);
                    }
                    else
                    {
                        var currentHeader = listHeader[schemaName];
                        currentHeader.Add(fieldValue);
                    }
                }

                foreach (var schema in listHeader.Where(x => !string.Equals(x.Key, SINSQUEMA)).OrderBy(key => key.Key))
                {
                    FormatHtmlHeaderSchemaAndMetadata(sb, schema, helper);
                }

                if (listHeader.Count() >= 1)
                {
                    var sinSquema = listHeader.FirstOrDefault(x => string.Equals(x.Key, SINSQUEMA));

                    if (sinSquema.Key != null)
                    {
                        if (sinSquema.Key.Length >= 1)
                        {
                            FormatHtmlHeaderSchemaAndMetadata(sb, sinSquema, helper);
                        }
                    }
                }
            }
            else
            {
                foreach(var schema in schemasXml)
                {
                    FormatHtmlHeaderSchemaAndMetadata(sb, new KeyValuePair<string, List<DocumentFieldValueCompressed>>(), helper, schema);
                }
            }

            return sb.ToString();
        }

        private void FormatHtmlHeaderSchemaAndMetadata(StringBuilder sb, KeyValuePair<string, List<DocumentFieldValueCompressed>> schema, HtmlHelper helper,
            XmlCompressDocumentSerializer.SerializableSchema schemaXml = null)
        {
            var keySchema = schemaXml != null ? schemaXml.Name : schema.Key;

            sb.Append($"<a name=\"{keySchema}\"></a>");
            sb.Append("<table class=\"grid\">");

            sb.Append($"<caption>{keySchema}<a href=\"javascript: DisplaySchema('{keySchema}'); \" id=\"cap-{keySchema}\" class=\"desplegado\"></a></caption>");
            sb.Append($"<tbody class=\"tb-{keySchema}\">");

            if (schemaXml == null)
            {
                foreach (var metadata in schema.Value.OrderBy(x => x.FieldCompressed.Name))
                {
                    var field = CustomFieldService.GetField(metadata.FieldCompressed.Code);
                    var val = metadata.RawValue;

                    var tooltip = $"<div style=\"display: inline-block\" fieldCode=\"{metadata.FieldCompressed.Code}\" docCode=\"{metadata.DocumentCompressed.Code}\" moredetails=\"Document/Compress/GetMinDocumentTypeCompressedInfo\">";

                    if (field != null)
                    {
                        try
                        {
                            var valor = GetValueField(field,helper,val);
                            
                            sb.Append($"<tr><td class=\"tcolumna1\" style=\"width: 220px; \"><span url=\"Document/Compress/GetMinFieldCompressedInfo\" fieldCode=\"{metadata.FieldCompressed.Code}\" docCode=\"{metadata.DocumentCompressed.Code}\" class=\"tooltipstered\">{metadata.FieldCompressed.Name}:</span></td><td class=\"tcolumna2\">{valor}</td></tr>");
                        }
                        catch (Exception)
                        {
                            sb.Append($"<tr><td class=\"tcolumna1\" style=\"width: 220px; \"><span url=\"Document/Compress/GetMinFieldCompressedInfo\" fieldCode=\"{metadata.FieldCompressed.Code}\" docCode=\"{metadata.DocumentCompressed.Code}\" class=\"tooltipstered\">{metadata.FieldCompressed.Name}:</span></td><td class=\"tcolumna2\">{metadata.Value}</td></tr>");
                        }
                    }
                    else
                    {
                        sb.Append($"<tr><td class=\"tcolumna1\" style=\"width: 220px; \"><span url=\"Document/Compress/GetMinFieldCompressedInfo\" fieldCode=\"{metadata.FieldCompressed.Code}\" docCode=\"{metadata.DocumentCompressed.Code}\" class=\"tooltipstered\">{metadata.FieldCompressed.Name}:</span></td><td class=\"tcolumna2\">{metadata.Value}</td></tr>");
                    }
                }
            }
            else
            {
                foreach(var metadata in schemaXml.Fields.OrderBy(x => x.Name))
                {
                    var field = CustomFieldService.GetField(metadata.Code);
                    var val = metadata.Value;

                    if (field != null)
                    {
                        try
                        {
                            var valor = GetValueField(field, helper, val);
                           
                            sb.Append($"<tr><td class=\"tcolumna1\" style=\"width: 220px; \"><span url=\"Document/Compress/GetMinFieldXmlCompressedInfo\" fieldCode=\"{metadata.Code}\" typeField=\"{metadata.Type}\" val=\"{val}\" stringValue=\"{metadata.StringValue}\" class=\"tooltipstered inactive-xml\">{metadata.Name}:</span></td><td class=\"tcolumna2\">{valor}</td></tr>");
                        }
                        catch (Exception)
                        {
                            sb.Append($"<tr><td class=\"tcolumna1\" style=\"width: 220px; \"><span url=\"Document/Compress/GetMinFieldXmlCompressedInfo\" fieldCode=\"{metadata.Code}\" typeField=\"{metadata.Type}\" val=\"{val}\" stringValue=\"{metadata.StringValue}\" class=\"tooltipstered inactive-xml\">{metadata.Name}:</span></td><td class=\"tcolumna2\">{metadata.StringValue}</td></tr>");
                        }
                    }
                    else
                    {
                        sb.Append($"<tr><td class=\"tcolumna1\" style=\"width: 220px; \"><span url=\"Document/Compress/GetMinFieldXmlCompressedInfo\" fieldCode=\"{metadata.Code}\" typeField=\"{metadata.Type}\" val=\"{val}\" stringValue=\"{metadata.StringValue}\" class=\"tooltipstered inactive-xml\">{metadata.Name}:</span></td><td class=\"tcolumna2\">{metadata.StringValue}</td></tr>");
                    }
                }
            }

            sb.Append("</tbody>");

            sb.Append("</table>");

        }

        private void FormatHtmlHeaderSchemaLink(StringBuilder sb, string schema)
        {
            sb.AppendFormat("<li id='shortMenu-{0}'>", schema);

            sb.AppendFormat(
            "<a class=\"desplegado\" onclick=\"javascript:DisplaySchemaAjax('{0}');\" href=\"#{0}\">&nbsp;{0}</a>", schema);

            sb.Append("</li>");
        }

        private string GetSchemaName(int aboxId)
        {
            var result = SINSQUEMA;

            var schemaF = CustomFieldService.GetSchema(aboxId);
            if (schemaF != null)
            {
                CultureString cultureString = schemaF.Name;
                result = cultureString.SingleString;
            }

            return result;
        }

        private string GetXmlSchemaNameValue(string xml)
        {
            var result = string.Empty;

            var doc = new XmlDocument();
            doc.XmlResolver = null;
            doc.LoadXml(xml);
            var dataNodeList = doc.SelectNodes("string/value");

            for (var i = 0; i < dataNodeList.Count; i++)
            {
                var dataNode = dataNodeList.Item(i);

                if (dataNode != null)
                {
                    if (dataNode.Attributes.Count >= 1 && string.Equals(dataNode.Attributes["lang"].Value, "es-Es", StringComparison.OrdinalIgnoreCase))
                    {
                        result = dataNode.InnerText;
                    }
                }
            }

            return result;
        }

        private string GetValueField(Field field, HtmlHelper helper, string val)
        {
            val = val.Trim();

            var id = field.StoreValue(val);
            return field.ViewValue(helper, id, null).ToString();
        }

        public string GetDocumentAnnexos(HtmlHelper helper, DocumentCompressed document)
        {
            var sb = new StringBuilder();

            if (!string.IsNullOrEmpty(document.AnnexesFilePath) || !string.IsNullOrEmpty(document.AnnexesZipFilePath))
            {
                sb.Append("<div id=\"documentRelationsInactive\">");
                sb.Append("<div class=\"documentInactive\">");
                sb.Append("<fieldset id=\"filAnnexes\" style=\"width: 37%; margin-left: 1rem; /*min-height: 4rem;*/\">");
                sb.Append($"<legend>{helper.Resource("Document, Annexes")}</legend>");
                if (!string.IsNullOrEmpty(document.DocumentFilePath))
                {
                    //Add main annex
                    var mimeTypeMain = MimeHelper.MimeType(document.DocumentFilePath);
                    sb.Append("<br><span class=\"highlight\">" + helper.Image("~/Content/Images/rightarrow.png", new { @class = "pointer-left", style = "margin-right: 2px; margin-bottom: -2px" }));
                    sb.Append(helper.ActionLink(helper.Resource("Document, MainAnnex"), "GetFileCompressed", "Compress", new { filePath = document.DocumentFilePath, mimeType = mimeTypeMain, repository = this.RootDataPath }, new { target = "_blank" }).ToString());
                    sb.Append(helper.ImageActionLink("~/Content/Images/workflow-action.png", "", "GetViewCompress", "Compress", "", new { path = document.DocumentFilePath, fileRootPath = this.RootDataPath, descent = "abox-compressed" }, new { id = "showannexview", style = "margin-left: 5px" }));
                    sb.Append("</span>");
                }
                if (!string.IsNullOrEmpty(document.AnnexesFilePath))
                {
                    foreach (var annexos in document.AnnexesFilePath.Split('|'))
                    {
                        var mimeType = MimeHelper.MimeType(annexos);
                        var filename = Path.GetFileName(annexos);

                        sb.Append("<br><span>" + helper.Image("~/Content/Images/rightarrow.png", new { @class = "pointer-left", style = "display: none; margin-right: 2px; margin-bottom: -2px" }));
                        sb.Append(helper.ActionLink(filename, "GetFileCompressed", "Compress", new { filePath = annexos, mimeType = mimeType, repository = this.RootAnnexesDataPath }, new { target = "_blank" }).ToString());
                        sb.Append(helper.ImageActionLink("~/Content/Images/workflow-action.png", "", "GetViewCompress", "Compress", "", new { path = annexos, fileRootPath = this.RootAnnexesDataPath, descent = "abox-compressed" }, new { id = "showannexview", style = "margin-left: 5px" }));
                        sb.Append("</span>");
                    }
                }
                if (!string.IsNullOrEmpty(document?.AnnexesZipFilePath))
                {
                    var mimeType = MimeHelper.MimeType(document?.AnnexesZipFilePath);
                    var filename = Path.GetFileName(document?.AnnexesZipFilePath);

                    var image = MimeHelper.MimeTypeImageSource(mimeType, false);

                    sb.Append("<br>");
                    sb.Append(helper.ActionLink(filename, "GetFileCompressed", "Compress", new { filePath = document?.AnnexesZipFilePath, mimeType = mimeType, repository = this.RootDataPath }, new { target = "_blank" }).ToString());
                }

                sb.Append("</div>");
                sb.Append("</div>");
                sb.Append("</fieldset>");
            }

            return sb.ToString();
        }

        public string GetDocumentRelations(HtmlHelper helper, DocumentCompressed document)
        {
            var sb = new StringBuilder();

            if (!string.IsNullOrEmpty(document?.DocumentRelations))
            {
                sb.Append("<div id=\"documentRelationsInactive\">");
                sb.Append("<div class=\"documentInactive\">");
                sb.Append("<fieldset id=\"fil1\" style=\"width: 37%; margin-left: 1rem; /*min-height: 12rem;*/\">");
                sb.Append($"<legend>{helper.Resource("Document, Relations")}</legend>");
                sb.Append("<br>");
                sb.Append("<div class=\"container-relations\">");

                var relaciones = document.DocumentRelations.Split('|');
                var documentNotExists = string.Empty;

                foreach (var relation in relaciones)
                {
                    var doc = CompressService.GetDocumentCompressed(relation);

                    if (doc != null)
                    {
                        var code = helper.ActionLink(doc.Code, "ShowCompress", "Compress", new { Id = doc.Id }, new { target = "_blank" });

                        var image = string.Empty;

                        if (!string.IsNullOrEmpty(doc.DocumentFilePath))
                        {
                            var mimeType = MimeHelper.MimeType(doc.DocumentFilePath);
                            image = helper.Image(MimeHelper.MimeTypeImageSource(mimeType, false), new { @class = "img-icon"}).ToString();
                        }

                        
                        sb.Append("<div class=\"doc-relation\">");
                        // Image
                        sb.Append("<div class=\"icon-mimeType\">");
                        if (!string.IsNullOrEmpty(image))
                            sb.Append(image);
                        sb.Append("</div>");

                        // Name and Code of document
                        sb.Append("<div class=\"relation-nameAndCode\">");
                        sb.Append("<div class=\"title-code\">");
                        sb.Append(doc.Name);
                        sb.Append("<br>");
                        sb.Append(code);
                        sb.Append("</div>");
                        // Image and Name folder, code of document
                        sb.Append("<div class=\"relation-folder\">");
                        sb.Append("<div class=\"icon-folder\">");
                        sb.Append(GetImageFolder(doc));
                        sb.Append("</div>");
                        sb.Append("<div class=\"name-code\">");
                        sb.Append(GetFolder(helper, doc, true));
                        sb.Append("</div>");
                        sb.Append("</div>");

                        sb.Append("</div>");

                        sb.Append("</div>");
                    }
                    else
                    {
                        documentNotExists += $"<li>{relation}</li>";
                    }

                    if (string.Equals(relaciones.Last(),relation) && !string.IsNullOrEmpty(documentNotExists))
                    {
                        sb.Append("<div class=\"doc-relation\">");
                        // Image
                        sb.Append("<div class=\"icon-mimeType\">");
                        sb.Append("</div>");

                        // Name and Code of document
                        sb.Append("<div class=\"relation-nameAndCode\">");
                        sb.Append("<div class=\"title-code\">");
                        sb.Append("<br>");
                        sb.Append(helper.Resource("Core, NotFoundContent") + ":");
                        sb.Append("<ul>");
                        sb.Append(documentNotExists);
                        sb.Append("</ul>");
                        sb.Append("</div>");
                        // Image and Name folder, code of document
                        sb.Append("<div class=\"relation-folder\">");
                        sb.Append("<div class=\"icon-folder\">");
                        sb.Append("</div>");
                        sb.Append("<div class=\"name-code\">");
                        sb.Append("</div>");
                        sb.Append("</div>");

                        sb.Append("</div>");

                        sb.Append("</div>");
                    }
                }

                sb.Append("</div>");

                sb.Append("</div>");
                sb.Append("</div>");
                sb.Append("</fieldset>");
            }

            return sb.ToString();
        }

        public string GetVersions(HtmlHelper helper, DocumentCompressed document)
        {
            var sb = new StringBuilder();

            if (!string.IsNullOrEmpty(document?.VersionsZipFilePath))
            {
                sb.Append("<div id=\"documentRelationsInactive\">");
                sb.Append("<div class=\"documentInactive\">");
                sb.Append("<fieldset id=\"fil1\" style=\"width: 37%; margin-left: 1rem; /*min-height: 3rem;*/ \">");
                sb.Append($"<legend>{helper.Resource("Document, Versions")}</legend>");

                sb.Append("<br>");

                var mimeType = MimeHelper.MimeType(document?.VersionsZipFilePath);
                var filename = Path.GetFileName(document?.VersionsZipFilePath);

                sb.Append(helper.ActionLink(filename, "GetFileCompressed", "Compress", new { filePath = document?.VersionsZipFilePath, mimeType = mimeType, repository = this.RootDataPath }, new { target = "_blank" }).ToString());

                sb.Append("</div>");
                sb.Append("</div>");
                sb.Append("</fieldset>");
            }

            return sb.ToString();
        }

        public string GetFolder(HtmlHelper helper, DocumentCompressed document, bool showCode = false)
        {
            var sb = new StringBuilder();

            var nameFolder = showCode ? string.Format("{0} ({1})", document.FolderCompressed.Name, document.FolderCompressed.Code) : document.FolderCompressed.Name;

            if (document.FolderCompressed.AboxId != Guid.Empty)
            {
                if (this.FolderActive != null)
                {
                    if (string.Equals(this.FolderActive.EntityDiscriminator, "casefolder", StringComparison.OrdinalIgnoreCase))
                    {
                        sb.Append(helper.ActionLink(nameFolder, "Contents", "CaseFolders", new { Id = document.FolderCompressed.AboxId, area = "Document" }, new { target = "_blank" }));
                    }

                    if (string.Equals(this.FolderActive.EntityDiscriminator, "folder", StringComparison.OrdinalIgnoreCase))
                    {
                        sb.Append(helper.ActionLink(nameFolder, "Explore", "Browser", new { Id = document.FolderCompressed.AboxId, area = "Document" }, new { target = "_blank" }));
                    }
                }
                else
                {
                    if (string.Equals(document.FolderCompressed.FolderTypeCompressed.Entity, "casefolder", StringComparison.OrdinalIgnoreCase))
                    {
                        sb.Append(helper.ActionLink(nameFolder, "Contents", "CaseFolders", new { Id = document.FolderCompressed.AboxId, area = "Document" }, new { target = "_blank" }));
                    }
                    else
                    {
                        sb.Append(helper.ActionLink(nameFolder, "Explore", "Browser", new { Id = document.FolderCompressed.AboxId, area = "Document" }, new { target = "_blank" }));
                    }
                }
            }
            else
            {
                sb.Append(nameFolder);
            }

            return sb.ToString();
        }

        private string GetImageFolder(DocumentCompressed document)
        {
            var sb = new StringBuilder();


            if (this.FolderActive != null)
            {
                if (string.Equals(this.FolderActive.EntityDiscriminator, "casefolder", StringComparison.OrdinalIgnoreCase))
                {
                    sb.Append("<img class=\"compressIcon\" src=\"/Content/Images/Casefolder.png\" style=\"width: 1rem;\">");
                }

                if (string.Equals(this.FolderActive.EntityDiscriminator, "folder", StringComparison.OrdinalIgnoreCase))
                {
                    sb.Append("<img class=\"compressIcon\" src=\"/Content/Images/folder.png\" style=\"width: 1rem;\">");
                }
            }
            else
            {
                if (string.Equals(document.FolderCompressed.FolderTypeCompressed.Entity, "casefolder", StringComparison.OrdinalIgnoreCase))
                {
                    sb.Append("<img class=\"compressIcon\" src=\"/Content/Images/Casefolder.png\" style=\"width: 1rem;\">");
                }
                else
                {
                    sb.Append("<img class=\"compressIcon\" src=\"/Content/Images/folder.png\" style=\"width: 1rem;\">");
                }
            }

            return sb.ToString();
        }

        public string GetVisor(UrlHelper urlHelper, DocumentCompressed document)
        {
            var sb = new StringBuilder();

            if (document != null)
            {
                
                sb.Append(urlHelper.Action("GetViewCompress", "Compress", new {document.Code  ,path = document.DocumentFilePath, fileRootPath = this.RootDataPath, descent = "abox-compressed" }));
            }

            return sb.ToString();
        }

        private string DrawMenuSchemas(HtmlHelper helper, IEnumerable<FolderFieldValueCompressed> schemas)
        {
            var sb = new StringBuilder();

            sb.Append("<a name=\"inicioanclas\"></a>");

            sb.Append("<ul id=\"Menuanclas\">");

            sb.Append(GetSchemasMenu(helper, schemas));

            sb.Append("</ul>");

            return sb.ToString();
        }

        private string GetSchemasMenu(HtmlHelper helper, IEnumerable<FolderFieldValueCompressed> schemas)
        {
            var sb = new StringBuilder();
            var listMenu = new List<string>();

            foreach (var schema in schemas)
            {
                var schemaName = GetSchemaName(schema.FieldCompressed.AboxSchemaId);

                if (listMenu.IndexOf(schemaName) == -1)
                {
                    listMenu.Add(schemaName);
                }
            }

            foreach (var schema in listMenu.Where(x => !string.Equals(x, SINSQUEMA)).OrderBy(x => x))
            {
                FormatHtmlHeaderSchemaLink(sb, schema);
            }

            if (listMenu != null && listMenu.Count >= 1)
            {
                var sinEsquema = listMenu.FirstOrDefault(x => string.Equals(x, SINSQUEMA));

                if (!string.IsNullOrEmpty(sinEsquema))
                {
                    FormatHtmlHeaderSchemaLink(sb, sinEsquema);
                }
            }

            return sb.ToString();
        }

        public string DrawHederSchemaAndMetadata(HtmlHelper helper, IList<FolderFieldValueCompressed> fieldsValue)
        {
            var sb = new StringBuilder();
            var listHeader = new Dictionary<string, List<FolderFieldValueCompressed>>();

            foreach (var fieldValue in fieldsValue)
            {
                var schemaName = GetSchemaName(fieldValue.FieldCompressed.AboxSchemaId);

                if (!listHeader.ContainsKey(schemaName))
                {
                    var listField = new List<FolderFieldValueCompressed>();
                    listField.Add(fieldValue);

                    listHeader.Add(schemaName, listField);
                }
                else
                {
                    var currentHeader = listHeader[schemaName];
                    currentHeader.Add(fieldValue);
                }
            }

            foreach (var schema in listHeader.Where(x => !string.Equals(x.Key, SINSQUEMA)).OrderBy(key => key.Key))
            {
                FormatHtmlHeaderSchemaAndMetadata(sb, schema, helper);
            }

            if (listHeader.Count() >= 1)
            {
                var sinSquema = listHeader.FirstOrDefault(x => string.Equals(x.Key, SINSQUEMA));

                if (sinSquema.Key != null)
                {
                    if (sinSquema.Key.Length >= 1)
                    {
                        FormatHtmlHeaderSchemaAndMetadata(sb, sinSquema, helper);
                    }
                }
            }

            return sb.ToString();
        }

        private void FormatHtmlHeaderSchemaAndMetadata(StringBuilder sb, KeyValuePair<string, List<FolderFieldValueCompressed>> schema, HtmlHelper helper)
        {
            var keySchema = schema.Key;

            sb.Append($"<a name=\"{keySchema}\"></a>");
            sb.Append("<table class=\"grid\">");

            sb.Append($"<caption>{keySchema}<a href=\"javascript: DisplaySchema('{keySchema}'); \" id=\"cap-{keySchema}\" class=\"desplegado\"></a></caption>");
            sb.Append($"<tbody class=\"tb-{keySchema}\">");

            foreach (var metadata in schema.Value.OrderBy(x => x.FieldCompressed.Name))
            {
                var field = CustomFieldService.GetField(metadata.FieldCompressed.Code);
                var val = metadata.RawValue;

                var tooltip = $"<div style=\"display: inline-block\" fieldCode=\"{metadata.FieldCompressed.Code}\" docCode=\"{metadata.FolderCompressed.Code}\" moredetails=\"Document/Compress/GetMinDocumentTypeCompressedInfo\">";

                if (field != null)
                {
                    try
                    {
                        var valor = GetValueField(field, helper, val);

                        sb.Append($"<tr><td class=\"tcolumna1\" style=\"width: 220px; \"><span url=\"Document/Compress/GetMinFieldCompressedInfo\" fieldCode=\"{metadata.FieldCompressed.Code}\" docCode=\"{metadata.FolderCompressed.Code}\" class=\"tooltipstered\">{metadata.FieldCompressed.Name}:</span></td><td class=\"tcolumna2\">{valor}</td></tr>");
                    }
                    catch (Exception)
                    {
                        sb.Append($"<tr><td class=\"tcolumna1\" style=\"width: 220px; \"><span url=\"Document/Compress/GetMinFieldCompressedInfo\" fieldCode=\"{metadata.FieldCompressed.Code}\" docCode=\"{metadata.FolderCompressed.Code}\" class=\"tooltipstered\">{metadata.FieldCompressed.Name}:</span></td><td class=\"tcolumna2\">{metadata.Value}</td></tr>");
                    }
                }
                else
                {
                    sb.Append($"<tr><td class=\"tcolumna1\" style=\"width: 220px; \"><span url=\"Document/Compress/GetMinFieldCompressedInfo\" fieldCode=\"{metadata.FieldCompressed.Code}\" docCode=\"{metadata.FolderCompressed.Code}\" class=\"tooltipstered\">{metadata.FieldCompressed.Name}:</span></td><td class=\"tcolumna2\">{metadata.Value}</td></tr>");
                }
            }

            sb.Append("</tbody>");

            sb.Append("</table>");
        }

        public MvcHtmlString CreateHmltPopup(HtmlHelper helper, UrlHelper url, Guid containerId)
        {
            const string mainFieldName = "IdcontainersToAssign";
            var currentUser = HttpContext.Current.User;
            var image = helper.Image("~/Content/Images/caja_cerrada.png",new { Style= "margin-right: .2em;" });

            var sb = new StringBuilder();

            sb.Append("<div id=\"mainContainer" + mainFieldName + "\">");
           
            var urlData = url.Action("SearchContainer", "Containers", new { area="Archivo"});

            var linkContainer = string.Format("{0}", containerId == Guid.Empty ?
                    helper.Resource("Core, None") :
                    helper.ActionLink(helper.Resource("Core, GotoEntity", new object[] { helper.Resource("Core, Container") }), "ListCaseFolders", "Containers", new { Area = "Archivo", Id=containerId }, new { Id="urlContainer", target="blank"}).ToHtmlString());

            var label = string.Format("({0})", helper.Resource("Core, Edit"));

            string title = $"<a href=\"javaScript:openDialogPopup_Container('{urlData}');\">"+ label + "</a>";
            title = string.Format("{0} {1}", linkContainer, title);

            sb.Append("<div id=\"mainContainer" + mainFieldName + "\">");
            sb.Append(title);

            sb.Append($"</div>");
            sb.Append($"</div>");

            return MvcHtmlString.Create(image.ToHtmlString() + " " + sb.ToString());
        }
    }
}