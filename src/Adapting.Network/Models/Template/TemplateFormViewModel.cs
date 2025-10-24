using Microsoft.Practices.ServiceLocation;

namespace Adapting.Network.Models.Template
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Template;
    using System.Linq;
    using Core.Web.Settings;

    public class TemplateFormViewModel : FormViewModel<Template, Guid>
    {
        public IList<HttpPostedFileBase> PostedFiles { get; set; }
        public string TemplateContent { get; set; }
        public string ActiveLanguage { get; set; }
        public IEnumerable AllTemplatesTypes { get; set; }
        public IEnumerable AllTemplateEntities { get; set; }
        public bool FileExists { get; set; }
        public bool ShowIsDefault { get; set; }
        public string[] Cultures { get; set; }
        public string OldCode { get; set; }

        public override bool IsNew()
        {
            return Id == Guid.Empty;
        }

        public override void UpdateItem(Template item)
        {
            item.Name = Item.Name;
            item.TemplateType = Item.TemplateType;
            item.Entity = Item.Entity;
            item.IsDefault = Item.IsDefault;

            item.Code = Item.Code;            
        }

        public override void Validate(Controller controller)
        {
            if (Item.TemplateType == TemplateType.SelectTemplateType)
            {
                controller.ModelState.AddModelError("type", controller.S("ChooseTemplateType", "Messages"));
            }

            if (Item.Entity == TemplateEntity.SelectTemplateEntity)
            {
                controller.ModelState.AddModelError("entity", controller.S("ChooseTemplateEntity", "Messages"));
            }

            if (IsNew() && (Item.TemplateFiles.Where(x=>x.Language==GlobalSettings.Current.AvailableCultures[0]).FirstOrDefault())==null)
            {
                controller.ModelState.AddModelError(string.Format("templateFile_{0}",GlobalSettings.Current.AvailableCultures[0]), controller.S("NotNullTemplateDefaultMessage", "Core"));
            }

            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();
            if (OldCode != Item.Code)
            {
                var template = templateService.GetTemplate(Item.Code);
                if (template != null)
                {
                    controller.ModelState.AddModelError("code", controller.S("RejectCode", "Core"));
                }
            }
            
            foreach (var templateFile in Item.TemplateFiles)
            {
                if (templateFile != null)
                {
                    switch (Item.Entity)
                    {
                        case TemplateEntity.Form:
                            // Validamos la extensión del fichero
                            if (Path.GetExtension(templateFile.Path) != ".xlsx" && Path.GetExtension(templateFile.Path) != ".docx" && Path.GetExtension(templateFile.Path) != ".html")
                            {
                               controller.ModelState.AddModelError(string.Format("templateFile_{0}",templateFile.Language), controller.S("TemplateExtensions", "Document"));
                            }
                            break;
                        default:
                            // Validamos la extensión del fichero
                            if (Path.GetExtension(templateFile.Path) != ".html")
                            {
                                controller.ModelState.AddModelError(string.Format("templateFile_{0}", templateFile.Language), controller.S("TemplateHTMLExtensions", "Document"));
                            }
                            break;
                    }
                }
            }

            base.Validate(controller);
        }
    }
}
