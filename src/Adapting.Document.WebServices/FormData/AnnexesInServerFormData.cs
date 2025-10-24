using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.WebServices.FormData
{
    public class AnnexesInServerFormData
    {
        public string token { get; set; }
        public string codigo { get; set; }
        public int fileCount { get; set; }
        public string folderSize { get; set; }
    }

    public class UploadPendingDocumentCodeFormData
    {
        public string token { get; set; }
        public string codigoDocument { get; set; }
    }
}
