using System.Collections.Generic;

namespace Adapting.Document.Models
{
    using System;
    using System.Linq;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Adapting.Document.Utils;
    using Core.Contents;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using Microsoft.Web.Mvc;
    using MvcContrib.Pagination;

    public class DocumentAnnexFormViewModel : FormViewModel<File, Guid>
    {
        public bool CanChangeDocumentTypeOnHolder { get; set; }

        public IList<File> Items { get; set; }

        public IPagination<File> PagedItems { get; set; }

        public List<AnnexesInServer> AnnexesInServerValues { get; set; }

        public ListInfo ListInfo { get; set; }
        
        public Document Document { get; set; }

        public string DocumentCode { get; set; }

        public string SupportedExtensions { get; set; }

        public int MaxFileSize { get; set; }

        public SelectList AvailableLanguages { get; set; }

        public HttpPostedFileBase PostedFile { get; set; }

        public int? NumberOfPages { get; set; }

        /// <summary>
        /// Modelo para el ascx de subida de un fichero
        /// </summary>
        public UploadFileFormViewModel UploadFileForm { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la transición que ha intentado ejecutar el documento
        /// </summary>
        public string Transition { get; set; }

        /// <summary>
        /// Indica si el usuario actual puede editar el documento
        /// </summary>
        public bool CanEditDocument { get; set; }

        public string UploadFileErrorMessage { get; set; }

        //indica si se usara el visor de google 
        public bool CreatedByForm { get; set; }

        /// <summary>
        /// Obtiene valor del nombre del autor del documento
        /// </summary>
        /// <value>
        /// 	Nombe del autor del documento
        /// </value>
        public string AuthorName { get; set; }

        /// <summary>
        /// Id del anexo siguiente al seleccionado (esto es usado para la navegacion en el visor)
        /// </summary>
        public Guid NextAnnex { get; set; }

        /// <summary>
        /// Id del anexo anterio al seleccionado (esto es usado para la navegacion en el visor)
        /// </summary>
        public Guid PreviousAnnex { get; set; }

        /// <summary>
        /// contiene el numero de anexos que se mostraran en el visor + el index actual "2/5"
        /// </summary>
        public string CountPager { get; set; }

        public string PlainTextViewAndEdit { get; set; }

        /// <summary>
        ///valor de la antigua ruta del file
        /// </summary>
        public string OldFilePath { get; set; }

        /// <summary>
        /// mimetype del antiguo tipo del file
        /// </summary>
        public string OldMimeType { get; set; }

        /// <summary>
        /// JSON con la información de las firmas digitales del documento
        /// </summary>
        public string JsonSignInfo { get; set; }
        /// <summary>
        /// Información sobre el nivel de conformidad del fichero.
        /// </summary>
        public string ConformanceInfo { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(File item)
        {
            item.Name = this.Item.Name;
            item.Description = this.Item.Description;            
            item.Language = this.Item.Language;
            item.Code = this.Item.Code;
            item.IsAnnexRemoved = this.Item.IsAnnexRemoved;

            // Solo actualizo el campo si tiene valor
            if (!string.IsNullOrEmpty(this.Item.Path))
            {
                item.Path = this.Item.Path;
                item.MimeType = this.Item.MimeType;
                item.Size = this.Item.Size;
            }
        }

        public MvcHtmlString GetNumOfPage(HtmlHelper html, IEnumerable<File> items, Document document)
        {
            StringBuilder result = new StringBuilder();
            var ItemsFiltered = items.Where(x => !x.IsAnnexRemoved);
            if (items.Any())
            {
                //Se modifica este metodo temporalmente
                var numTotlaA = ItemsFiltered.Sum(x => x.NumberOfPages);
                int total = numTotlaA ?? 1;

                if (document!= null && document.MainFile != null)
                {
                    int numTotlaM = document.MainFile.NumberOfPages ?? 1;
                    total += numTotlaM;

                    result.Append(string.Format("<span><b>{0}</b> = {1} ({2}) + {3} ({4})</span>", total, numTotlaM, "Principal", numTotlaA, html.Resource("Document, Annexes")));
                }
                else
                {
                    result.Append(string.Format("<span><b>{0}</b> = {0} ({1})</span>", numTotlaA, html.Resource("Document, Annexes")));
                }
            }

            return MvcHtmlString.Create(result.ToString());
        }

        public MvcHtmlString GetRecord(HtmlHelper html, UrlHelper url, File file, bool isRecord)
        {
            var sb = new StringBuilder();

            if (file != null)
            {
                sb.Append("<div style=\"display:flex;\">");
                if (Tools.CheckHash(file))
                {
                    sb.Append(html.Image(url.Content("~/Content/Images/hashyes.png"), string.Format("{0} ({1})", html.Resource("Document, VerifiedAnnex"), DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), new { Id = file.Id, Style="margin-right:.5em;" } ).ToHtmlString());
                }
                else
                {
                    sb.Append(html.Image(url.Content("~/Content/Images/hashno.png"), string.Format("{0} ({1})", html.Resource("Document, VerifiedAnnex"), DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")), new { Id = file.Id }).ToHtmlString());
                }

                sb.Append(html.Image(url.Content("~/Content/Images/restart.png"), html.Resource("Document, RecalculateHash"), new { Class = "checkHashAnnex", fileId = file.Id.ToString() }).ToHtmlString());
                sb.Append("</div>");
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Id }, {"itemId", this.Document.Id }  };
        }

        public override RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary { {"itemId", this.Document.Id } };
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            // validamos tamaño fichero (si hay)
            if (Item != null)
            {
                if (!string.IsNullOrEmpty(UploadFileErrorMessage) && UploadFileErrorMessage != Guid.Empty.ToString())
                {
                    controller.ModelState.AddModelError("mainFile", UploadFileErrorMessage);
                }

                if (this.UploadFileForm !=null)
                {
                    if (this.IsNew() && this.UploadFileForm.File==null)
                    {
                        controller.ModelState.AddModelError("mainFile", controller.S("MustSelectFile", "Messages"));
                    }

                    if (UploadFileForm.File != null)
                    {
                        // Validamos extensión del archivo
                        if (UploadFileForm.File.Size > 0 &&
                            !Common.Validation.ValidationHelpers.IsSupportedExtension(UploadFileForm.File.Path,
                                                                                      DocumentSettings.Current.
                                                                                          SupportedDocumentExtensions))
                        {
                            controller.ModelState.AddModelError("mainFile", controller.S("NotAllowFileType", "Messages"));
                        }
                    }

                    this.UploadFileForm.Validate(controller,"mainFile");
                }

            }
        }
    }
}
