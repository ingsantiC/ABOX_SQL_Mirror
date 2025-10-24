using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Common.Interfaces;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Helpers;
using Adapting.Core.Web.Models;
using Adapting.Core.Web.Settings;
using Adapting.Document.Domain;
using Adapting.Document.Helpers;
using Adapting.Document.Services;
using Adapting.Document.Utils;
using Org.BouncyCastle.Asn1.X509;

namespace Adapting.Document.Models
{
    public class RequestFormViewModel : FormViewModel<RequestForm, Guid>
    {
        public override bool IsNew()
        {
            return (this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code)));
        }

        public string EntityTypeCode;
        public string DocumentCreatedId;
        public string DocumentIdToRelation;

        public Boolean GoAnonymus;

        public User User;

        public SelectList AllTemplates { get; set; }

        public RequestFormField FieldSelected { get; set; }

        public override void UpdateItem(RequestForm item)
        {
            item.Name = this.Item.Name;
            item.Code = this.Item.Code;
            item.DefaultUser = this.Item.DefaultUser;
            item.DocTypes = this.Item.DocTypes;
            item.Template = this.Item.Template;
        }

        public List<Guid> FileTempToAnnexes;

        public string UploadFileErrorMessage { get; set; }

        /// <summary>
        /// Modelo para el ascx de subida de un fichero
        /// </summary>
        public UploadFileFormViewModel UploadFileForm { get; set; }

        public string GetEntityTypeScript()
        {
            var result = "";
            if (Item != null && Item.Fields.Any())
            {
                var visibleFieldsByType = new Dictionary<Guid, string>();
                foreach (var field in Item.Fields)
                {
                    foreach (var entityType in Item.DocTypes)
                    {
                        if(!visibleFieldsByType.ContainsKey(entityType.Id))
                            visibleFieldsByType.Add(entityType.Id, "");

                        if (field.DocTypeFieldCode.Keys.Contains(entityType))
                        {
                             visibleFieldsByType[entityType.Id] = visibleFieldsByType[entityType.Id] + "," + field.Id;
                        }
                    }
                }
                result = "function ChangeType(typeId) {\n" +
                         "switch(typeId) {\n";
                foreach (var entityKey in visibleFieldsByType.Keys)
                {
                    result += "case \"" + entityKey + "\":\n"; 
                    var visibleFields = visibleFieldsByType[entityKey].Split(',');
                    foreach (var field in Item.Fields)
                    {
                        if (visibleFields.Any(x => x == field.Id.ToString()))
                        {
                            result += "ShowField(\"" + string.Format(RequestFormFieldExtensions.ProviderFieldConstant,field.Id) +
                                      "\",\"" + field.Id + "\");\n";
                        }
                        else
                        {
                            result += "HideField(\"" + string.Format(RequestFormFieldExtensions.ProviderFieldConstant,field.Id) +
                                      "\",\"" + field.Id + "\");\n";
                        }
                    }
                    result += "break;\n";
                }
                result += "}\n\n";
                result += "$(\"input[id^='" + string.Format(RequestFormFieldExtensions.ProviderFieldConstant, "") + "']:enabled\").change();\n";
                result += "}\n\n";

                result += "function ShowField(inputId, Id) {\n" +
                         "$(\"#\" + inputId).prop(\"disabled\", false);\n" +
                         "$(\"#\" + Id).show();\n" +
                         "$(\"[id^=divf\" + Id +\"]\").show();" +
                         "}\n\n";

                result += "function HideField(inputId, Id) {\n" +
                         "$(\"#\" + inputId).prop(\"disabled\", true);\n" +
                         "$(\"#\" + inputId).parent().removeClass(\"alert alert-danger\");" +
                         "$(\"#\" + Id).hide();\n" +
                         "$(\"[id^=divf\" + Id + \"]\").hide();" +
                         "}";
            }
            return result/*.Replace("\"", "\\\"").Replace("</script>", "<\\/script>").Replace("\n", "\\n")*/;
        }

        public override void Validate(Controller controller)
        {
            if (!string.IsNullOrEmpty(UploadFileErrorMessage) && UploadFileErrorMessage != Guid.Empty.ToString())
            {
                controller.ModelState.AddModelError("mainFile", UploadFileErrorMessage);
            }

            if (this.Item == null || this.Item.DefaultUser == null)
            {
                controller.ModelState.AddModelError("hUsers", "Debe seleccionar un usuario como autor del contenido.");
            }

        }

        public MvcHtmlString Body { get; set; }
    }
}
