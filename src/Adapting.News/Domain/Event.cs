namespace Adapting.News.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using Common;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Lucene;
    using Common.Validation;
    using Core.Contents;
    using NHibernate.Search.Attributes;
    using NHibernate.Search.Bridge.Builtin;

    [Indexed(Index = "Event")]
    [RegistryEntityAttribute(IsSearchable = true, IsExportable = true)]
    [DataContract(Name = "Event", Namespace = "Adapting.News.Domain")]
    public class Event : StaticContent, ISortable
    {
        private CultureString title;

        [ValidDate]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(DateBridge))]
        public virtual DateTime? StartDate { get; set; }

        [ValidDate]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(DateBridge))]
        public virtual DateTime? EndDate { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Location { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Contact { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Email { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Schedule { get; set; }

        [DomainSignature]
        [NotEmptyCultureString]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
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

        [DomainSignature]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
        public virtual CultureString Description { get; set; }

        
        /// <summary>
        /// Obtiene o establece el articulo relacionado con el evento
        /// </summary>
        public virtual Article Article
        {
            get
            {
                return Parent as Article;
            }
            set
            {
                Parent = value;
            }
        }

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual int Position { get; set; }

        public virtual bool IsFirst(IEnumerable<ISortable> elements)
        {
            return this.Position == elements.Min(x => x.Position);
        }

        public virtual bool IsLast(IEnumerable<ISortable> elements)
        {
            return this.Position == elements.Max(x => x.Position);
        }
        
        public override string Reference
        {
            get { throw new System.NotImplementedException(); }
        }
    }
}
