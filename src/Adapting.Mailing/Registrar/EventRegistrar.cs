namespace Adapting.Mailing.Registrar
{
    using System.Linq;
    using System.Web;
    using Adapting.Common.Configuration;
    using Adapting.Common.Events;
    using Adapting.Mailing.Services;
    using Adapting.Mailing.Domain;
    using Common.Attributes;
    using Core.Membership;
    using Core.Template;
    using Microsoft.Practices.ServiceLocation;
    using Network.Services;
    using Network.Web.Helpers;

    [Registrar]
    public class EventRegistrar : IRegistrar
    {
        public void Register()
        {
            MailingService.DeletingMailingValidation += MailingService_DeletingMailingValidation;

            TemplateService.DeletingTemplateValidation += TemplateService_DeletingTemplateValidation;
            
            UserService.BeforeDeletingUser += UserService_BeforeDeletingUser;

            UserService.BeforeDeletingUserType += UserService_BeforeDeletingUserType;
            UserService.BeforeDeletingRole += UserService_BeforeDeletingRole;
            UserService.BeforeDeletingOrganization += UserService_BeforeDeletingOrganization;
            UserService.BeforeDeletingContact += UserService_BeforeDeletingContact;
        }


        private void TemplateService_DeletingTemplateValidation (object sender, DeleteEventArgs e)
        {
            var template = sender as Template;

            if (template!=null)
            {
                // Borramos entradas del mailing
                var mailingService = ServiceLocator.Current.GetInstance<IMailingService>();

                var mailings = mailingService.FindAllMailings().Where(x=>x.Template==template).Select(x=>x.Name);

                if (mailings.Any())
                {
                    e.Message =
                        $"{HttpContext.GetGlobalResourceObject("Messages", "NotDeleteTemplate")}, {HttpContext.GetGlobalResourceObject("Messages", "AssociatedFollowingMailings")}";

                    string name = template.Name;
                    mailings.ToArray().ParseArrayStringToString();
                    e.Cancel = true;
                }
            }
        }


        private void UserService_BeforeDeletingContact(object sender, DeleteEventArgs e)
        {
            var contact = sender as Contact;

            if (contact != null)
            {
                // Borramos entradas del mailing
                var mailingService = ServiceLocator.Current.GetInstance<IMailingService>();

                var mailLists = mailingService.FindAllMailLists().Where(x => x.Contacts.Contains(contact));

                foreach (var mailList in mailLists)
                {
                    mailList.Contacts.Remove(contact);

                    mailingService.SaveMailList(mailList);
                }
            }
        }

        private void UserService_BeforeDeletingOrganization(object sender, DeleteEventArgs e)
        {
            var organization = sender as Organization;

            if (organization != null)
            {
                // Borramos entradas del mailing
                var mailingService = ServiceLocator.Current.GetInstance<IMailingService>();

                var mailLists = mailingService.FindAllMailLists().Where(x => x.Organizations.Contains(organization));

                foreach (var mailList in mailLists)
                {
                    mailList.Organizations.Remove(organization);

                    mailingService.SaveMailList(mailList);
                }
            }
        }

        private void UserService_BeforeDeletingRole(object sender, DeleteEventArgs e)
        {
            var role = sender as Role;

            if (role != null)
            {
                // Borramos entradas del mailing
                var mailingService = ServiceLocator.Current.GetInstance<IMailingService>();

                var mailLists = mailingService.FindAllMailLists().Where(x => x.Roles.Contains(role));

                foreach (var mailList in mailLists)
                {
                    mailList.Roles.Remove(role);

                    mailingService.SaveMailList(mailList);
                }
            }
        }

        private void UserService_BeforeDeletingUserType(object sender, DeleteEventArgs e)
        {
            var userType = sender as UserType;

            if (userType != null)
            {
                // Borramos entradas del mailing
                var mailingService = ServiceLocator.Current.GetInstance<IMailingService>();

                var mailLists = mailingService.FindAllMailLists().Where(x => x.UserTypes.Contains(userType));

                foreach (var mailList in mailLists)
                {
                    mailList.UserTypes.Remove(userType);

                    mailingService.SaveMailList(mailList);
                }
            }
        }

        internal void UserService_BeforeDeletingUser(object sender, DeleteEventArgs e)
        {
            var user = sender as User;

            if (user != null)
            {
                // Borramos entradas del mailing
                var mailingService = ServiceLocator.Current.GetInstance<IMailingService>();

                var mailLists = mailingService.FindAllMailLists().Where(x => x.Users.Contains(user));

                foreach (var mailList in mailLists)
                {
                    mailList.Users.Remove(user);

                    mailingService.SaveMailList(mailList);
                }
            }
        }


        internal void MailingService_DeletingMailingValidation(object sender, DeleteEventArgs e)
        {
            var mailing = sender as Mailing;


            if (mailing != null)
            {
                if (mailing.IsSended)
                {
                    e.Message = string.Format("{1} {0}, {2}", mailing.Name, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteMailing"), HttpContext.GetGlobalResourceObject("Messages", "SendMessage"));
                    e.Cancel = true;

                    return;
                }
            }
        }
    }
}
