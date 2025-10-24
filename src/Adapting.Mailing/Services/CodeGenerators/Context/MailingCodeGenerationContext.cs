namespace Adapting.Mailing.Services.CodeGenerators.Context
{
    using Adapting.Common.Interfaces;

    public class MailingCodeGenerationContext : ICodeGenerationContext
    {
         public IMailingService MailingService { get; set; }

         public MailingCodeGenerationContext(IMailingService mailingService)
        {
            this.MailingService = mailingService;
        }
    }
}
