namespace Adapting.Web
{
    using System.Web.UI;

    public partial class _Default : Page
    {
        public void Page_Load(object sender, System.EventArgs e)
        {
            Response.Redirect(@"~/Home/Index", false);
        }
    }
}
