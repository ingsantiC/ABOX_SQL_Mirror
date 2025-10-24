namespace Adapting.Network.Web.Models
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Core.Web.Models;
    using Common.Interfaces;
    using NHibernate.Validator.Engine;

    public class HomeViewModel : BaseViewModel, IViewModel
    {
        public IList<IModule> Modules { get; set; }
        public IDictionary<string, string> KnownEntities { get; set; }

        public ListInfo ListInfo { get; set;}
        

        public string FormAction { get; set; }

        public string[] Cultures { get; set; }

        /// <summary>
        /// Validates the held entity.
        /// </summary>
        /// <returns>The results of the validation.</returns>
        public InvalidValue[] Validate()
        {
            return null;
        }

        public void Validate(Controller controller)
        {
            
        }
    }
}