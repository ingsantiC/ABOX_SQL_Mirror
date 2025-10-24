namespace Adapting.News.Domain
{
    using Core.Contents;

    /// <summary>
    /// Representa una entidad para agrupar noticias
    /// </summary>
    public class Category : StaticContentCategory
    {
        public override string RootCode
        {
            get { return CategoryRoot; }
        }

        public static string CategoryRoot
        {
            get { return "rootCategory"; }
        }

        public override string Entity
        {
            get
            {
                return "Category";
            }
            set
            {
                base.Entity = value;
            }
        }
    }
}
