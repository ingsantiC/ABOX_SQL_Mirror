namespace Adapting.Mailing.Helpers
{
    using System.Collections.Generic;
    using System.Text;
    using System.Web.Mvc;

    /// <summary>
    /// Funciones complementarias para el envío de mailings
    /// </summary>
    public static class MailingExtensions
    {
        public static string NotRegisteredUsersToString(this HtmlHelper helper, IList<string> notRegisteredUsersList)
        {
            var sb = new StringBuilder();

            if (notRegisteredUsersList!=null)
            {
                var count = 0;

                foreach (var notRegiteredUser in notRegisteredUsersList)
                {
                    sb.Append(notRegiteredUser);

                    if (count < notRegiteredUser.Length)
                    {
                        sb.Append("\n");
                    }

                    count++;
                }
            }

            return sb.ToString();
        }
    }
}
