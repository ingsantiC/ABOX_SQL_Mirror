using Adapting.Core.Metadata;
using Adapting.Core.Web.Models;
using Adapting.Network.Web.Models;
using Microsoft.Practices.ServiceLocation;
using NHibernate.Validator.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace Adapting.Network.Models
{
    
    public class GenerateModel : BaseViewModel, IViewModel
    {
        public ICustomFieldService customfieldservice { get; set; }

        private ICustomFieldService customFieldService { get { return this.customfieldservice ?? (this.customfieldservice = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }

        public string Dependencia { get; set; }

        public string Codigos { get; set; }
        public string SelectClass { get; set; }
        public string ImportId { get; set; }
        public int Max { get; set; }
        public int Min { get; set; }
        public List<SelectListItem> Class { get; set; }
        public Guid IdNotVisible { get; set; }
        public bool IsNotDowloads { get; set; }
        public ListInfo ListInfo { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string FormAction { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string[] Cultures { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            throw new NotImplementedException();
        }
        public string GetEntityFromFieldName(string CodeEntity)
        {
            string result = string.Empty;

            if (!string.IsNullOrEmpty(CodeEntity))
            {
                var EntityType = customFieldService.FindAllEntityTypes().Where(x => x.Code == CodeEntity && x.Entity.ToLower() == "document" && !x.IsLocked && !x.IsProtected).FirstOrDefault();
                if (EntityType != null)
                {
                    result = EntityType.Name.SingleString;
                }
                else
                {
                    result = CodeEntity;
                }

            }

            return result;
        }
    }
}
