namespace Adapting.Document.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using MvcContrib.UI.Grid;
    using Adapting.Document.Domain;

    public class ExpectedDocumentGridRenderer : HtmlTableGridRenderer<ExpectedDocumentGridItem>
    {
        public ExpectedDocumentGridRenderer()
        {
        }

        public ExpectedDocumentGridRenderer(ViewEngineCollection engines)
            : base(engines)
        {
        }

        protected override void RenderRowStart(GridRowViewData<ExpectedDocumentGridItem> rowData)
        {
            IDictionary<string, object> attributes = base.GridModel.Sections.Row.Attributes(rowData);

            if (rowData.Item.isExpectedDocument)
            {
                if (rowData.Item.Document != null)
                {
                    if (!attributes.ContainsKey("dzone"))
                    {
                        attributes["dzone"] = "dropzoneJsDocuments";
                    }
                    if (!attributes.ContainsKey("holderId"))
                    {
                        attributes["holderId"] = rowData.Item.Holder.CaseFolderElement.Id;
                    }
                    if (!attributes.ContainsKey("documentId"))
                    {
                        attributes["documentId"] = rowData.Item.Document.Id;
                    }
                    if (!attributes.ContainsKey("draggable") && !rowData.Item.Document.IsLocked)
                    {
                        attributes["draggable"] = "documentOnHolder";
                    }
                }
                else
                {
                    if (!attributes.ContainsKey("dzone"))
                    {
                        attributes["dzone"] = "dropzoneJs";
                    }
                    if (!attributes.ContainsKey("holderId"))
                    {
                        attributes["holderId"] = rowData.Item.Holder.CaseFolderElement.Id;
                    }
                    if (!attributes.ContainsKey("droppable"))
                    {
                        attributes["droppable"] = "documentWitoutHolder";
                    }
                }
                if (!attributes.ContainsKey("holderDoctypeId"))
                {
                    attributes["holderDoctypeId"] = rowData.Item.Holder.CaseFolderElement.DocumentType.Id;
                }

                attributes["class"] = !rowData.Item.Holder.IsFilled ? "gridrow vacia" : "gridrow";
                if(!rowData.Item.Holder.IsFilled && rowData.Item.Holder.CaseFolderElement.Mandatory)
                {
                    attributes["style"] = "background-color:#F6CECE";
                }
            }
            else
            {
                if (!attributes.ContainsKey("dzone"))
                {
                    attributes["dzone"] = "dropzoneJsDocuments";
                }
                if (!attributes.ContainsKey("documentId"))
                {
                    attributes["documentId"] = rowData.Item.Document.Id;
                }
                if (!attributes.ContainsKey("draggable"))
                {
                    attributes["draggable"] = "documentWitoutHolder";
                }
                if (!attributes.ContainsKey("class"))
                {
                    attributes["class"] = "gridrow";
                }
                if (!attributes.ContainsKey("rel"))
                {
                    attributes["rel"] = rowData.IsAlternate ? "aditionaldoc_alternate" : "aditionaldoc";
                }
 
            }

            string str = BuildHtmlAttributes(attributes);
            if (str.Length > 0)
            {
                str = " " + str;
            }
            base.RenderText(string.Format("<tr{0}>", str));

        }

        private static string BuildHtmlAttributes(IDictionary<string, object> attributes)
        {
            if ((attributes == null) || (attributes.Count == 0))
            {
                return string.Empty;
            }
            return string.Join(" ", attributes.Select(delegate(KeyValuePair<string, object> pair)
            {
                return string.Format("{0}=\"{1}\"", pair.Key, pair.Value);
            }).ToArray<string>());
        }
    }

    public class DocumentGridRenderer : HtmlTableGridRenderer<Document>
    {
        public DocumentGridRenderer()
        {
        }

        public DocumentGridRenderer(ViewEngineCollection engines)
            : base(engines)
        {
        }

        protected override void RenderRowStart(GridRowViewData<Document> rowData)
        {
            IDictionary<string, object> attributes = base.GridModel.Sections.Row.Attributes(rowData);

            if (!attributes.ContainsKey("dzone"))
                {
                    attributes["dzone"] = "dropzoneJsDocuments";
                }
                if (!attributes.ContainsKey("documentId"))
                {
                    attributes["documentId"] = rowData.Item.Id;
                }
                if (!attributes.ContainsKey("draggable"))
                {
                    attributes["draggable"] = "documentWitoutHolder";
                }
                if (!attributes.ContainsKey("class"))
                {
                    attributes["class"] = "gridrow";
                }
                if (!attributes.ContainsKey("rel"))
                {
                    attributes["rel"] = rowData.IsAlternate ? "aditionaldoc_alternate" : "aditionaldoc";
                }

            string str = BuildHtmlAttributes(attributes);
            if (str.Length > 0)
            {
                str = " " + str;
            }
            base.RenderText(string.Format("<tr{0}>", str));

        }

        private static string BuildHtmlAttributes(IDictionary<string, object> attributes)
        {
            if ((attributes == null) || (attributes.Count == 0))
            {
                return string.Empty;
            }
            return string.Join(" ", attributes.Select(delegate (KeyValuePair<string, object> pair)
            {
                return string.Format("{0}=\"{1}\"", pair.Key, pair.Value);
            }).ToArray<string>());
        }
    }
}
