using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Models;
using Adapting.Core.Workflow;
using Adapting.Document.Domain;

namespace Adapting.Archivo.Models
{
    public class CaseFolderArchiveFormViewModel : FormViewModel<CaseFolder, Guid>
    {
        public ListInfo DocumentPageInfo { get; set; }
        public int Cantidad { get; set; }
        public Organization Organization { get; set; }
        public string[] Cultures { get; set; }
        public SelectList AvailableLanguages { set; get; }
        public IDictionary<string, StateInfo> WorksflowsStates { get; set; }
        public Container Container { get; set; }
        public bool ContainerClose { get; set; }
        public IList<EntityTypeBase> AllCaseFolderTypes { get; set; }
        public Folder RootFolder { get; set; }
        public string FolderHierarchy { get; set; }
        public string PrefixCode { get; set; }
        public string Separador { get; set; }
        public IDictionary<int, string> Digitos { get; set; }
        public int Digito { get; set; }
        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(CaseFolder item)
        {

        }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            base.Validate(controller);

        }
    }
}
