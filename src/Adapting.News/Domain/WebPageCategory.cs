namespace Adapting.News.Domain
{
    using Core.Contents;

    public class WebPageCategory : StaticContentCategory
    {
        public override string RootCode
        {
            get { return WebPageCategoryRoot; }
        }

        public static string WebPageCategoryRoot
        {
            get { return "rootWebPageCategory"; }
        }

        public override string Entity
        {
            get
            {
                return "WebPageCategory";
            }
            set
            {
                base.Entity = value;
            }
        }
    }
}
