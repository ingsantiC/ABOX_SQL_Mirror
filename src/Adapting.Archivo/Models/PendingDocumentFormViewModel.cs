using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Core.Membership;
using Adapting.Core.Web.Models;
using Adapting.Core.Workflow;

namespace Adapting.Archivo.Models
{
    using Adapting.Document.Domain;
    public class PendingDocumentFormViewModel : FormViewModel<Document, Guid>
    {
        /// <summary>
        /// Propiedad para determinar la cantidad de documentos que queremos ver por 
        /// pantalla - 10-20-50-100
        /// </summary>
        public ListInfo DocumentPageInfo { get; set; }
        public UploadFileFormViewModel UploadFileForm { set; get; }
        public UploadFileFormViewModel ExtracToDropbox { set; get; }
        public int Cantidad { get; set; }
        public Organization Organization { get; set; }
        public string[] Cultures { get; set; }
        public SelectList AvailableLanguages { set; get; }
        public IDictionary<string, StateInfo> WorksflowsStates { get; set; }
        public Container Container { get; set; }
        public bool ContainerClose { get; set; }
        public IDictionary<int, string> Digitos { get; set; }
        public int Digito { get; set; }
        public string Separador { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(Document item)
        {

        }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            base.Validate(controller);
        }
    }
}
