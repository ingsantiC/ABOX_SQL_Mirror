using Adapting.Core.Web.Models;
using Adapting.CustomAmerica.Domain;
using Adapting.Network.Web.Models;
using MvcContrib.Pagination;
using NHibernate.Validator.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace Adapting.CustomAmerica.Models
{
    public class ConsecutiveNotFiledSearchModel : BaseViewModel, IViewModel
    {
        public ListInfo ListInfo { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string FormAction { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string[] Cultures { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IEnumerable<ConsecutiveResult> Items { get; set; }
        public DateTime? MinimumCreationDate { get; set; }
        public DateTime? MaximumCreationDate { get; set; }
        public string ImportId { get; set; }
        public bool IsValid { get; set; }
        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            throw new NotImplementedException();
        }
    }
}
