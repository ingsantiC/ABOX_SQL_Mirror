using Adapting.Core.Membership;

namespace Adapting.Document.Models
{
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Web.Models;
    using Services;
    using Core.Web.Extensions;
    using Domain;
    using Microsoft.Practices.ServiceLocation;

    public class CaseFolderElementFormViewModel : FormViewModel<CaseFolderElement, int>
    {
        private IDocumentService documentService;

        public SelectList CaseFolderElements { get; internal set; }

        public SelectList AllDocumentTypes { get; internal set; }

        public bool IsCodeEditable { get; set; }

        // Rol Todos, para asignarlo por defecto a ViewEditRoles en el alta de un nuevo campo
        public Role AllRole { get; set; }

        public override bool IsNew()
        {
            return this.Id == 0;
        }        

        public override void UpdateItem(CaseFolderElement item)
        {
            item.Name = this.Item.Name;
            item.Code = this.Item.Code;
            item.Description = this.Item.Description;
            item.Mandatory = this.Item.Mandatory;
            item.Position = this.Item.Position;
            item.CaseFolderType = this.Item.CaseFolderType;
            item.DocumentType = this.Item.DocumentType;
            item.Cardinality = this.Item.Cardinality;
            item.Prerequisite = this.Item.Prerequisite;
            item.HideRoles = this.Item.HideRoles;
        }

        public override RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary { {"CaseFolderTypeId",Item.CaseFolderType.Id} };
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (Item != null) 
            {
                if (string.IsNullOrEmpty(Item.Code))
                {
                    controller.ModelState.AddModelError("Code", controller.S("NoCode", "Messages"));
                }

                if (Item.Cardinality < 0)
                {
                    controller.ModelState.AddModelError("cardinality", controller.S("IntGreaterThanZero", "Messages"));
                }

                if (IsNew())
                {
                    if (documentService.GetCaseFolderElement(Item.Code) != null)
                    {
                        controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                    }
                }
                else
                {
                    var content = documentService.FindCaseFolderElementsByCodeExceptActual(Item.Code, Id);

                    if (content.Count > 0)
                    {
                        controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                    }
                }

                if (Item.Prerequisite == Item)
                {
                    controller.ModelState.AddModelError("code", controller.S("No se puede establecer como prerequisito a él mismo"));
                }
            }
        }
    }
}
