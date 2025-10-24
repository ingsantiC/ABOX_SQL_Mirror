using System;

namespace Adapting.Document.Models
{
    public class SignPdfViewModel
    {
        public string IdField { get; set; }
        public Guid IdDocument { get; set; }
        public string MainFileBase64 { get; set; }
        public string MainFileName { get; set; }
        public string SignatureImageBase64 { get; set; }
        public string SignatureType { get; set; }
        public bool IsLockDocument { get; set; } = true;
    }
}
