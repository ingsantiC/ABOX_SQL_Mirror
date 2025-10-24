namespace Adapting.CustomAmerica.Models
{
using System;
using System.Web.Mvc;
using Core.Web.Models;
using NHibernate.Validator.Engine;
using Network.Web.Models;
using System.Collections.Generic;
using MvcContrib.Pagination;
using Adapting.Document.Domain.Compress;

    public class DocumentInactiveSearchModel : BaseViewModel, IViewModel
    {


        public string NumbersPagination { get; set; }
        public DateTime? MinimumCreationDate { get; set; }
        public DateTime? MaximumCreationDate { get; set; }
        public DocumentTypeCompressed DocumentType { get; set; }
        public string DocumentTypeValue { get; set; }
        
        public IPagination<DocumentCompressed> PagedItems { get; set; }
        public ListInfo DocumentsListInfo { get; set; }

        public List<DocumentCompressed> Documents { get; set; }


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
