using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Services.PdfGenerators
{
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Network.Services.PdfGenerators;
    using iTextSharp.text;
    using iTextSharp.text.pdf;

   

    public class PdfServicesGenerator: PdfBaseGenerator
    {
        public StaticContent StaticContent { get; private set; }
        public IAuditService AuditService { get; private set; }
        public IContentService ContentService { get; private set; }
        public IServiceService ServiceService { get; private set; }
        public PdfServiceGenerator PdfServiceGenerator { get; private set; }

        public PdfServicesGenerator(StaticContent staticContent, Controller controller)
            : base(controller)
        {
            AuditService = ServiceLocator.Current.GetInstance<IAuditService>(); 
            StaticContent = staticContent;
            ContentService = ServiceLocator.Current.GetInstance<IContentService>();
            PdfServiceGenerator = ServiceLocator.Current.GetInstance<PdfServiceGenerator>();
            PdfByteArray = BuildPdf();
            
        }
       
        public override void DrawHeader(Document doc,PdfWriter writer)
        {
            PdfServiceGenerator.DrawHeader(doc, writer, StaticContent);
        }

        public override void DrawPdf(Document doc)
        {
            PdfServiceGenerator.DrawPdfGenetator(doc, StaticContent, false);
        }

    }
}

   