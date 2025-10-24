namespace Adapting.Document.Models
{
    using Domain;

    public class MultipleMoveToHolderResult
    {
        public Adapting.Document.Domain.Document Document { get; set; }

        public CaseFolderHolder Holder { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

    }
}
