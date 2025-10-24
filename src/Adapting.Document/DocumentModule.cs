namespace Adapting.Document
{
    using Core.Application;
    using Common.Attributes;

    [Module("Document")]
    public class DocumentModule : Module
    {
        public static string ModuleName = "Document";

        public static string DocumentRepository = "Document";
        public static string CertRepository = "Cert";

        public override void Init()
        {
        }
    }
}