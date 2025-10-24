namespace Adapting.Core.Contents
{
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;

    /// <summary>
    /// Categorías de descargas, esta clase se usa para agrupar ficheros descargables. Los ficheros descargable pueden 
    /// ser imágenes o ficheros. Las categorías de descargas son jerárquicas y definen los permisos de los ficheros 
    /// que pertenecen a la categoría.
    /// </summary>
    public class FileCategory : StaticContentCategory, IComposite<FileCategory>
    {
        public override string RootCode
        {
            get { return FileCategoryRoot; }
        }

        public static string FileCategoryRoot
        {
            get { return "rootFileCategory"; }
        }

        public override string Entity
        {
            get
            {
                return "FileCategory";
            }
            set
            {
                base.Entity = value;
            }
        }

        private IList<FileCategory> children;
        /// <summary>
        /// Gets the parent.
        /// </summary>
        /// <value>The parent.</value>
        public new virtual FileCategory Parent
        {
            get { return base.Parent as FileCategory; }
            set { base.Parent = value; }
        }

        /// <summary>
        /// Gets the children.
        /// </summary>
        /// <value>The children.</value>
        public new virtual IList<FileCategory> Children
        {
            get { return children ?? (children = this.GetContents<FileCategory>().OrderBy(x => x.Name).ToList()); }
        }

        /// <summary>
        ///  Adds a item to the Children collection and establishes the parent-child
        /// relationship properly.
        /// </summary>
        /// <param name="item">The item</param>
        public virtual void AddChildren(FileCategory item)
        {
            base.AddChildren(item);
            item.Parent = this;
        }

        /// <summary>
        ///  Removes a item to the Children collection and establishes the parent-child
        /// relationship properly.
        /// </summary>
        /// <param name="item">The item</param>
        public virtual void RemoveChildren(FileCategory item)
        {
            base.RemoveChildren(item);
            this.Parent = null;
        }

        public override bool Equals(object obj)
        {
            var category = obj as FileCategory;

            if (category != null)
            {
                return this.Code == category.Code;
            }

            return false;
        }
    }
}