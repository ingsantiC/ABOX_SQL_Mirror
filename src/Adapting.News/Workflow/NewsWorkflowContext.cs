namespace Adapting.News.Workflow
{
    using System.Security.Principal;
    using Core.Workflow;
    using Domain;

    public class NewsWorkflowContext : WorkflowContextBase
    {
        public NewsWorkflowContext(Article article, IPrincipal user) : this(null, null, article, user)
        {
        }

        public NewsWorkflowContext(string state, string transition, Article article, IPrincipal user)
            : base(state, transition, user)
        {
            this.Article = article;
        }

        public Article Article { get; set; }
    }
}
