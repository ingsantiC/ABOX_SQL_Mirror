namespace Adapting.Document.Models
{
    using System.Web.Mvc;
    using Core.Web.Models;
    using Network.Web.Models;
    using NHibernate.Validator.Engine;

    public class DictionaryViewModel : BaseViewModel, IViewModel
    {
       public ListInfo ListInfo
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }

       public string FormAction
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }

        public string[] Cultures
        {
            get { throw new System.NotImplementedException(); }
            set { throw new System.NotImplementedException(); }
        }

       
        /// <summary>
        /// Validates the held entity.
        /// </summary>
        /// <returns>The results of the validation.</returns>
        public InvalidValue[] Validate()
        {
            throw new System.NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            throw new System.NotImplementedException();
        }
    }
}
