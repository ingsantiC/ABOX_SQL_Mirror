namespace Adapting.News.Models
{
    using System;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Core.Template;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Network.Web.Models.Contents;
    using Domain;
    using Services;
    using Microsoft.Practices.ServiceLocation;

    public class WebPageTypeFormViewModel : FormViewModel<WebPageType, Guid>
    {
        public SelectList AllTemplates { get; set; }
        public Template DefaultTemplate { get; set; }
        public HttpPostedFileBase Image { get; set; }
        public SelectList AllTypes { get; internal set; }
        public SelectList Workflows { get; set; }
        public SchemaViewModel SchemaViewModel { get; set; }
        public string[] Cultures { get; set; }
        public bool IsCodeEditable { get; set; }
        public Template ShowTemplate { get; set; }

        /// <summary>
        /// Indica el modo del workflow para ese tipo: Sin workflow, Heredar workflow o workflow propio
        /// </summary>
        public string WorkflowMode { get; set; }

        /// <summary>
        /// Indica el modo de la plantilla para ese tipo: Heredar plantilla o plantilla propia
        /// </summary>
        public TemplateMode TemplateMode { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(WebPageType item)
        {
            item.Code = this.Item.Code;
            item.Description = this.Item.Description;
            item.Name = this.Item.Name;
            item.IsProtected = this.Item.IsProtected;
            item.IsLocked = Item.IsLocked;
            item.Workflow = this.Item.Workflow;
            item.NoInheritWorkflow = this.Item.NoInheritWorkflow;
            item.Template = Item.Template;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var webManagerService = ServiceLocator.Current.GetInstance<IWebManagerService>();

            if (TemplateMode==TemplateMode.OwnTemplate && Item.Template == null)
            {
                controller.ModelState.AddModelError("Template", controller.S("SelectTemplate", "Mailing"));
            }

            if (webManagerService.FindWebPageTypeByCodeExceptActual(Item.Code, this.Id).Count() > 0)
            {
                controller.ModelState.AddModelError("code", controller.S("CodeEntity", "Messages", controller.S("WebPageType", "News").ToLower()));
            }
        }
    }
}
