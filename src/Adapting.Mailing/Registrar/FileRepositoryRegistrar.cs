namespace Adapting.Mailing.Registrar
{
    using Common.Configuration;
    using Common.Providers;
    using Common.Attributes;

    [Registrar]
    public class FileRepositoryRegistrar : IRegistrar
    {
        public void Register()
        {
            FileRepositoryRegistry.AddRepository(MailingModule.MailingTemplateRepository, MailingModule.MailingTemplateRepository);
            FileRepositoryRegistry.AddRepository(MailingModule.MailingRepository, MailingModule.MailingRepository);
        }
    }
}
