namespace Adapting.TRD.Models
{
    using System;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Models;
    using NHibernate.Validator.Engine;
    using Network.Web.Models;

    public class TRDModel : BaseViewModel, IViewModel
    {
        public HttpPostedFileBase XmlFile { get; set; }
        public string FileDateModified { get; set; }

        public string ContentXMLToEdit { get; set; }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            throw new NotImplementedException();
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
    }
}
