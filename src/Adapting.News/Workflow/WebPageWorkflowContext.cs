namespace Adapting.News.Workflow
{
    using System.Security.Principal;
    using Adapting.News.Domain;
    using Core.Workflow;

    public class WebPageWorkflowContext : WorkflowContextBase
    {
         public WebPageWorkflowContext(WebPage webPage, IPrincipal user) : this(null, null, webPage, user)
        {
        }

         public WebPageWorkflowContext(string state, string transition, WebPage webPage, IPrincipal user)
            : base(state, transition, user)
        {
            this.WebPage = webPage;
        }

         public WebPage WebPage { get; set; }
    }
}
