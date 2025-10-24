namespace Adapting.Network.Models
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Models;
    using NHibernate.Validator.Engine;
    using Web.Models;

    public class CommentFormViewModel : FormViewModel<Comment, Guid>, IViewModel
    {
        public User User { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(Comment item)
        {
            item.Content = Item.Content;
            item.Date = Item.Date;
            item.Language = Item.Language;
            item.Text = Item.Text;
            item.UserName = Item.UserName;
        }

        public ListInfo ListInfo
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public string FormAction
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public string[] Cultures
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public override void Validate(Controller controller)
        {
            
        }
    }
}
