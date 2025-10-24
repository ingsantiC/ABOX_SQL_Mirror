namespace Adapting.News.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Template;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using System;
    using Microsoft.Practices.ServiceLocation;
    using Network.Web.Models.Contents;
    using Services;

    public class ArticleTypeFormViewModel : FormViewModel<ArticleType, Guid>
    {
        public HttpPostedFileBase Image { get; set; }
        public string[] Cultures { get; set; }
        public SchemaViewModel SchemaViewModel { get; set; }
        public IList<Schema> Schemas { get; set; }
        public string SchemasIds { get; set; }
        public SelectList Workflows { get; set; }
        public string WorkflowMode { get; set; }


        public SelectList AllTemplates { get; set; }
        public Template DefaultTemplate { get; set; }
        public Template ShowTemplate { get; set; }
        

        public SelectList AllMailingSummaryTemplates { get; set; }
        public Template DefaultMailingSummaryTemplate { get; set; }
        public Template ShowMailingSummaryTemplate { get; set; }

        public SelectList AllListSummaryTemplates { get; set; }
        public Template DefaultListSummaryTemplate { get; set; }
        public Template ShowListSummaryTemplate { get; set; }

        /// <summary>
        /// Indica el modo de la plantilla para ese tipo: Heredar plantilla o plantilla propia
        /// </summary>
        public TemplateMode TemplateMode { get; set; }


        /// <summary>
        /// Indica el modo de la plantilla (resumen de mailing) para ese tipo: Heredar plantilla o plantilla propia
        /// </summary>
        public TemplateMode MailingSummaryTemplateMode { get; set; }

        /// <summary>
        /// Indica el modo de la plantilla (resumen de listado) para ese tipo: Heredar plantilla o plantilla propia
        /// </summary>
        public TemplateMode ListSummaryTemplateMode { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(ArticleType item)
        {
            item.Code = Item.Code;
            item.Description = Item.Description;
            item.Name = Item.Name;
            item.Workflow = Item.Workflow;
            item.IsProtected = Item.IsProtected;
            item.IsLocked = Item.IsLocked;
            item.NoInheritWorkflow = Item.NoInheritWorkflow;
            item.NoInheritTemplate = Item.NoInheritTemplate;
            item.Template = Item.Template;
            item.NoInheritMailingSummaryTemplate = Item.NoInheritMailingSummaryTemplate;
            item.MailingSummaryTemplate = Item.MailingSummaryTemplate;
            item.NoInheritListSummaryTemplate = Item.NoInheritListSummaryTemplate;
            item.ListSummaryTemplate = Item.ListSummaryTemplate;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var userService = ServiceLocator.Current.GetInstance<INewsService>();

            if (TemplateMode == TemplateMode.OwnTemplate && Item.Template == null)
            {
                controller.ModelState.AddModelError("Template", controller.S("SelectTemplate", "Mailing"));
            }

            if (ListSummaryTemplateMode == TemplateMode.OwnTemplate && Item.ListSummaryTemplate == null)
            {
                controller.ModelState.AddModelError("SummaryTemplate", controller.S("SelectTemplate", "Mailing"));
            }

            if (MailingSummaryTemplateMode == TemplateMode.OwnTemplate && Item.MailingSummaryTemplate == null)
            {
                controller.ModelState.AddModelError("MailingSummaryTemplate", controller.S("SelectTemplate", "Mailing"));
            }

            if (string.IsNullOrEmpty(Item.Code))
            {
                controller.ModelState.AddModelError("code", controller.S("NoCode", "Messages"));
            }

            if (userService.FindAllArticleType().Where(x => x.Code == Item.Code && x.Id != this.Id).ToList().Count > 0)
            {
                controller.ModelState.AddModelError("code", controller.S("CodeEntity", "Messages", controller.S("ArticleType", "News").ToLower()));
            }
        }
    }
}
