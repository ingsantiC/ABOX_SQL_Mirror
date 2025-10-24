namespace Adapting.Core.Contents
{
    using System.Collections.Generic;
    using System.Linq;
    using Common;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Util;
    using Common.Validation;

    /// <summary>
    /// Esta clase modeliza las categorias de un Contenido Statico. La propia Categoría es un StaticContent, y así
    /// se le pueden asignar permisos.
    /// </summary>
    public class StaticContentCategory : StaticContent, IProtected, IComposite<StaticContentCategory>
    {
        private CultureString title;

        public virtual string RootCode { get; set; }
        
        /// <summary>
        /// Indica de qué tipo será la categoría
        /// </summary>
        public virtual string Entity { get; set; }


        public override string Reference
        {
            get { return Name.Sanitize(); }
        }

        /// <summary>
        /// Nombre de la categoría. En multiidioma
        /// </summary>
        [DomainSignature]
        [NotEmptyCultureString]
        public virtual CultureString Title
        {
            get { return title; }
            set
            {
                this.title = value;

                //Cortamos el título si es mayor de 255, como medida de protección, y la insercción en StaticContent no falle.
                this.Name = this.title.ToString().Length > 255 ? this.title.ToString().Substring(0, 255) : this.title.ToString();
            }
        }

        /// <summary>
        /// Descripción de la categoría
        /// </summary>
        public virtual CultureString Description { get; set; }

        /// <summary>
        /// Indica si la Categoría es protegida (no se puede borrar)
        /// </summary>
        public virtual bool IsProtected { get; set; }


        //Implementamos la jerarquía, por si las categorías son jerárquicas

        private IList<StaticContentCategory> children;


        /// <summary>
        /// Gets the parent.
        /// </summary>
        /// <value>The parent.</value>
        public new virtual StaticContentCategory Parent
        {
            get { return base.Parent as StaticContentCategory; }
            set { base.Parent = value; }
        }

        /// <summary>
        /// Gets the children.
        /// </summary>
        /// <value>The children.</value>
        public new virtual IList<StaticContentCategory> Children
        {
            get { return children ?? (children = this.GetContents<StaticContentCategory>().OrderBy(x => x.Name).ToList()); }
        }

        /// <summary>
        ///  Adds a item to the Children collection and establishes the parent-child
        /// relationship properly.
        /// </summary>
        /// <param name="item">The item</param>
        public virtual void AddChildren(StaticContentCategory item)
        {
            base.AddChildren(item);
            item.Parent = this;
        }

        /// <summary>
        ///  Removes a item to the Children collection and establishes the parent-child
        /// relationship properly.
        /// </summary>
        /// <param name="item">The item</param>
        public virtual void RemoveChildren(StaticContentCategory item)
        {
            base.RemoveChildren(item);
            this.Parent = null;
        }

        public override bool Equals(object obj)
        {
            var category = obj as StaticContentCategory;

            if (category != null)
            {
                return this.Code == category.Code;
            }

            return false;
        }
    }
}
