using System;
using Adapting.Common.Culture;
using Adapting.Core.Membership;

namespace Adapting.Core.Web.ActionResults
{
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Contents;
    using Core.Contents;
    using iTextSharp.text;
    using iTextSharp.text.pdf;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using NHibernate;
    using NHibernate.Burrow;

    public class PdfResult : BaseResult
    {
        private readonly string title;
        private readonly Dictionary<string, string> propertyNames;
        private readonly Dictionary<string, string> metadataPropertyNames;
        public virtual IContentService contentService
        {
            get { return ServiceLocator.Current.GetInstance<IContentService>(); }
        }

        /// <summary>
        /// Inicializa una instancia de PdfResult
        /// </summary>
        /// <param name="items"></param>
        /// <param name="title"></param>
        /// <param name="propertyNames">Diccionario cuya clave es el nombre de la propiedad y el valor su traducción (nombre a mostrar)</param>
        public PdfResult(IEnumerable items, string title, Dictionary<string, string> propertyNames)
        {
            this.Items = items;
            this.propertyNames = propertyNames;
            this.title = title;
        }

        public PdfResult(IEnumerable items, string title, Dictionary<string, string> propertyNames, Dictionary<string, string> metadataPropertyNames)
            : this(items, title, propertyNames)
        {            
            this.metadataPropertyNames = metadataPropertyNames;            
        }

        public override void ExecuteResult(ControllerContext context)
        {
            if (!Items.Cast<object>().Any())
            {
                return;
            }

            var pdf = this.BuildPdf();

            HttpResponseBase response = context.HttpContext.Response;

            response.ContentType = ListFormat.Pdf;
            
            response.BinaryWrite(pdf);
        }

        internal byte[] BuildPdf()
        {
            // step 1: creation of a document-object
            // creation of the document with a certain size and certain margins
            var A4 = new Rectangle(842, 595);

            var document = new Document(A4, 36, 36, 36, 36);

            // step 2:
            // we create a writer that listens to the document and directs a PDF-stream to a file
            var memoryStream = new MemoryStream();
            var writer = PdfWriter.GetInstance(document, memoryStream);

            // step 3: we open the document
            document.Open();

            PdfContentByte cb = writer.DirectContent;
            var header = new Phrase(this.title);
            ColumnText.ShowTextAligned(cb, Element.ALIGN_CENTER, header, (document.Right - document.Left) / 2 + document.LeftMargin,document.Top+10,0);
            
            // step 4: we add content to the document
            this.DrawPdf(document);            

            // step 5: we close the document
            document.Close();

            return memoryStream.ToArray();
        }        


        private void DrawPdf(Document document)
        {
            var cols = 0;

            if (this.propertyNames != null)
            {
               
                cols += this.propertyNames.Count;
            }

            if (this.metadataPropertyNames != null)
            {
                cols += this.metadataPropertyNames.Count;
            }

            var datatable = new PdfPTable(cols);
            datatable.HorizontalAlignment = Element.ALIGN_LEFT;

            // Set Column Header Text           
            datatable.DefaultCell.GrayFill = 0.6f;      
            foreach (var prop in this.propertyNames)
            {                                                  
                datatable.AddCell(prop.Value);
            }

            if (this.metadataPropertyNames != null)
            {
                foreach (var metadataProp in this.metadataPropertyNames)
                {                    
                    datatable.AddCell(metadataProp.Value);
                }
            }

            datatable.HeaderRows = 1;

            var count = 1;

            foreach(var item in this.Items)
            {
                datatable.DefaultCell.GrayFill = count % 2 != 0 ? 0.9f : 1f;

                var itemProperties = (from p in ExtractProperties()
                                      where this.propertyNames.ContainsKey(p.Name)
                                      select p).ToList();

                foreach(var propertyName in this.propertyNames)
                {
                    if (item is MessageLog && propertyName.Key.ToLower() == "subcode")
                    {
                        var messageLog = item as MessageLog;
                        if (messageLog != null)
                        {
                            var content = contentService.GetContent(messageLog.IdContent);
                            if (content != null)
                            {
                                datatable.AddCell(content.Code);
                            }
                            else
                                datatable.AddCell("NA");

                        }
                        else
                        {
                            datatable.AddCell(string.Empty);
                        }
                        
                    }
                    else
                    {
                        var prop = (from p in itemProperties
                                    where p.Name == propertyName.Key
                                    select p).ToList()[0];

                        if (prop.PropertyType.Name == "IList`1")
                        {
                            var objValues = (IList)prop.GetValue(item, null);

                            string listValues = "";

                            foreach (var element in objValues)
                            {
                                listValues += element + ",";
                            }
                            datatable.AddCell(listValues);
                        }
                        else
                        {
                            if (prop.GetValue(item, null) != null)
                            {
                                var value = string.Empty;
                                var objValue = prop.GetValue(item, null) ?? string.Empty;
                                var cultureStringValue = objValue as CultureString;
                                if (cultureStringValue != null)
                                {
                                    value = HttpUtility.HtmlDecode(cultureStringValue.SingleString);
                                }
                                else if (propertyName.Key == "TrdVersionId")
                                {

                                    value = ConvertTrdVersion(objValue.ToString());

                                }
                                else
                                {
                                    value = objValue != null ? objValue.ToString() : string.Empty;

                                    DateTime dt;
                                    if (DateTime.TryParse(value, out dt) && !value.Contains("."))
                                    {
                                        value = dt.ToLocalTime().ToString();
                                    }

                                }

                                datatable.AddCell(value);
                            }
                            else
                            {
                                datatable.AddCell(string.Empty);
                            }
                        }
                    }
                    
                }

                // Columnas de metadatos
                var metadataProp = (from p in ExtractProperties()
                                    where p.Name == "Metadata"
                                    select p).FirstOrDefault();

                if (metadataProp != null && this.metadataPropertyNames != null)
                {
                    var itemsMetadata =  (Dictionary<IProperty, IPropertyValue>) metadataProp.GetValue(item, null);
                    
                    foreach (var metadataPropertyName in this.metadataPropertyNames)
                    {
                        bool hasValue = false;
                        foreach (var itemMetadata in itemsMetadata)
                        {
                            if (itemMetadata.Key.Code == metadataPropertyName.Key)
                            {
                                datatable.AddCell(itemMetadata.Value.Value);                                
                                hasValue = true;
                                break;
                            }                            
                        }
 
                        if (!hasValue)
                        {
                            datatable.AddCell(string.Empty);                            
                        }
                    }                    
                }

                count++;
            }

            document.Add(datatable);
        }

        private string ConvertTrdVersion(string id)
        {

            if (string.IsNullOrEmpty(id)) return "";


            var versionLabelTrd = sendq($"SELECT top(1) VersionLabel FROM TrdVersions WHERE Id='{id}'").List<string>();
            if (versionLabelTrd.Any())
            {
                return $"{versionLabelTrd.FirstOrDefault()}";
            }

            return "";
        }


        private static IQuery sendq(string querystring)
        {
            var bf = CreateSession();
            var session = (bf.GetSession());
            IQuery query = session.CreateSQLQuery(querystring);
            return query;
        }
        private static BurrowFramework CreateSession()
        {
            var burrowFramework = new BurrowFramework();

            if (!burrowFramework.WorkSpaceIsReady)
            {
                burrowFramework.InitWorkSpace();
            }

            return burrowFramework;
        }

    }
}