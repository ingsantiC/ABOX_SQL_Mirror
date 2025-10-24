namespace Adapting.Network.Models
{
    using Core.Web.Models;

    public class SendMailTestModel : BaseViewModel
    {
        public string MailServer { get; set; }

        public string MailUser { get; set; }

        public string MailPassword { get; set; }

        public string MailTo { get; set; }

        public string MailFrom { get; set; }

        public string IsEnableSsl { get; set; }

        public bool EnableSslHasValue { get; set; }

        public int Port { get; set; }
    }
}
