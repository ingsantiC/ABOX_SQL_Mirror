using System.Collections.Generic;

namespace Adapting.Document.Models
{
    using System;
    using Core.Web.Models;
    using Document.Domain;
    public class CompressFormViewModel : FormViewModel<CaseFolder,Guid>
    {
        public string codeCaseFolder { get; set; }
        public string nameCF { get; set; }
        public List<Document> listDocumentAbox { get; set; }
        public List<CompressViewerEntity> listCompressViewerEntity { get; set; }
        public DateTime? DateContra = null;

        public override bool IsNew()
        {
            return this.Id == new Guid();
        }

        public override void UpdateItem(CaseFolder item)
        {
        }
    }
}
