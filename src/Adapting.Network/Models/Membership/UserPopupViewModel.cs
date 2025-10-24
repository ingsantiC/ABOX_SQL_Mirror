using System.Linq;

namespace Adapting.Network.Models.Membership
{
    using Adapting.Core.Metadata;
    using Core.Membership;
    using Dialogs;
    using Microsoft.Practices.ServiceLocation;
    using System.Collections;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public class UserPopupViewModel : DialogViewModel<User>
    {
        public ICustomFieldService _customFieldService { get; set; }

        public ICustomFieldService CustomFieldService
        {
            get { return _customFieldService ?? ServiceLocator.Current.GetInstance<ICustomFieldService>(); }
        }
        public string SelectedIds { get; set; }
        public bool SingleResult { get; set; }
        public string LabelName { get; set; }
        public string MetadataTitle { get; set; }
        public string OrganizationTypeRolelink { get; set; }
        public string GetFieldName(string fieldCode) {
            if (string.IsNullOrEmpty(fieldCode)) { return ""; }
            var field = CustomFieldService.GetField(fieldCode);
            if (field != null) {return field.Name.SingleString; }
            return "";
        }
        public string GetFieldValue(User  user, string fieldCode,HtmlHelper htmlHelper )
        {
            var fieldValue = CustomFieldService.GetFieldValueContent(user.Content, fieldCode);
            if (fieldValue != null)
            {
                var result = fieldValue.Field.ViewValue(htmlHelper, fieldValue.RawValue, null).ToString();
                result = result.Replace("href=", "");
                return result;
            }               

            return string.Empty;
        }

    }
}
    