namespace Adapting.Core.Membership
{
    using System;
    using System.Runtime.Serialization;
    using Common.Attributes;
    using Common.Util;
    using Contents;
    using NHibernate.Search.Attributes;
    using NHibernate.Search.Bridge.Builtin;
    using NHibernate.Validator.Constraints;

    [Indexed(Index = "Contact")]
    [RegistryEntityAttribute(IsSearchable = true, IsExportable = true)]
    [DataContract(Name = "Contact", Namespace = "Adapting.Core.Membership")]
    public class Contact : StaticContent
    {

        /// <summary>
        /// Código con el que se identifica el tipo de carpata raíz, del que heredan todos
        /// </summary>
        public static string RootCode = "rootContact";

       
        public override string Reference
        {
            get { return Name.Sanitize(); }
        }

        [NotNullNotEmpty]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Email { get; set; }

        [NotNullNotEmpty]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string FirstName { get; set; }

        [NotNullNotEmpty]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string LastName { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Organization { get; set; }
        
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Address { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Location { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Province { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Country { get; set; }

        public virtual DateTime? BirthdayDate { get; set; }

        public virtual bool LOPD { get; set; }

        public virtual OrigenType Origen { get; set; }


        public virtual void AddComment(Comment comment)
        {
            if (comment != null)
            {
                this.Comments.Add(comment);
                comment.Content = this;
            }
        }
    }

    public enum OrigenType
    {
        SelectOrigenContact,
        FormContact,
        Telephonic,
    }

}
