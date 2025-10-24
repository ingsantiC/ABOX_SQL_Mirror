using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Adapting.Core.Web.Models;
using Adapting.Network.Web.Models;
using NHibernate.Validator.Engine;

namespace Adapting.Network.Models
{
    public class ToolsViewModel : BaseViewModel, IViewModel
    {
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

        public void Validate(Controller controller)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Type> EntitiesTypes { get; set; }
    }
}
