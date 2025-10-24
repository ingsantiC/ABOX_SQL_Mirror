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
    public class LevelRiskPermissionViewModel : BaseViewModel, IViewModel
    {
        private static ICustomFieldService customFieldService;
        private static ICustomFieldService CustomFieldService { get { return customFieldService ?? (customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }
        public Guid Id { get; set; }
        public bool CanPermission_New { get; set; }
        public bool CanPermission_View { get; set; }
        public bool CanPermission_Delete { get; set; }
        public bool CanPermission_Edit { get; set; }
        public bool CanPermission_All { get; set; }
        public string RiskLevelInformation { get; set; }
        public string MotiveRiskInformation { get; set; }
        public string ExpiryDateRiskInformation { get; set; }
        public string IsAssignPermission { get; set; }
        public string IsExecutePermission { get; set; }
        public string expirydaterisk_reserved { get; set; }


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
        public IList<MasterListElement> GeMasterListRiskLevelinformation(string code)
        {

            MasterList listMaster = CustomFieldService.GetMasterList(code);
            if (listMaster == null) return new List<MasterListElement>();

            return listMaster.ListElements;
           
        }


        public IList<SelectListItem> GetRiskLevelInformation(string DefaultLevelRisk)
        {
            List<SelectListItem> level = new List<SelectListItem>();

            IList<MasterListElement> listLevelRisk = GeMasterListRiskLevelinformation("RiskLevelInformation");

            if (!listLevelRisk.Any())
            {
                level.Add(new SelectListItem { Value = "Error", Text = "No Items"});
                return level;
            }

            level.Add(new SelectListItem { Value = "0", Text = DefaultLevelRisk });

            foreach (MasterListElement list in listLevelRisk)
            {
                level.Add(new SelectListItem { Value = list.Code, Text = list.Value?.SingleString });
            }

            return level;

           
        }
    }
}
