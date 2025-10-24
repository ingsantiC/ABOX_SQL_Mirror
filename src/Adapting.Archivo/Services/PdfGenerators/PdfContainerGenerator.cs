namespace Adapting.Archivo.Services.PdfGenerators
{
   
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Network.Services.PdfGenerators;
    using Microsoft.Practices.ServiceLocation;
    using iTextSharp.text;
    using iTextSharp.text.pdf;
    public class PdfContainerGenerator: PdfBaseGenerator
    {
        public StaticContent StaticContent { get; private set; }
        public IAuditService AuditService { get; private set; }
        public IContentService ContentService { get; private set; }
        public IArchivoService ArchivoService { get; private set; }
        public IServiceService ServiceService { get; private set; }
        public PdfServiceGenerator PdfServiceGenerator { get; private set; }

        public PdfContainerGenerator(StaticContent staticContent, Controller controller)
            : base(controller)
        {
            AuditService = ServiceLocator.Current.GetInstance<IAuditService>(); 
            StaticContent = staticContent;
            ContentService = ServiceLocator.Current.GetInstance<IContentService>();
            ServiceService = ServiceLocator.Current.GetInstance<IServiceService>();
            PdfServiceGenerator = ServiceLocator.Current.GetInstance<PdfServiceGenerator>();
            PdfByteArray = BuildPdf();
        }
       
        public override void DrawHeader(Document doc,PdfWriter writer)
        {
            PdfServiceGenerator.DrawHeader(doc, writer, StaticContent);
        }

        public override void DrawPdf(Document doc)
        {
            PdfServiceGenerator.DrawPdfGenetator(doc, StaticContent, true);
        }

    }
}