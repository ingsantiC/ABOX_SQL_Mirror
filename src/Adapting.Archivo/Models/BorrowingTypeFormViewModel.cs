using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Document.Services;
using Adapting.Network.Web.Models.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Models
{
    public class BorrowingTypeFormViewModel : FormViewModel<BorrowingType, Guid>
    {
        public SelectList AllTypes { get; internal set; }

        public SelectList Workflows { get; set; }

        public SchemaViewModel SchemaViewModel { get; set; }

        public string[] Cultures { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(BorrowingType item)
        {
            item.Code = this.Item.Code;
            item.Description = this.Item.Description;
            item.Name = this.Item.Name;
            item.IsProtected = this.Item.IsProtected;

            item.Workflow = this.Item.Workflow;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService.FindFolderTypeByCodeExceptActual(Item.Code, this.Id).Count > 0)
            {
                controller.ModelState.AddModelError("code", controller.S("CodeEntity", "Messages", controller.S("BorrowingType", "Document").ToLower()));
            }
        }
    }
}
