using System.Web;
using Adapting.Network.Providers;

namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Messaging;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Attributes;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain.Messaging;
    using Helpers.Messaging;
    using Models.Membership;
    using Core.Web.Controllers;
    using Models;
    using System.Web.Routing;
    using System.ComponentModel.Composition.Hosting;
    using MvcContrib.Pagination;
    using NHibernate;

    [ManagesEntity("BaseContact")]
    [Area("Network")]
    public class BaseContactController : CommonController<BaseContact, Guid, BaseContactListViewModel, BaseContactFormViewModel>
    {

        public BaseContactProvider BaseContactProvider { get; set; }

        protected override void OnNew(BaseContactFormViewModel model)
        {

            var result = this.ValueProvider.GetValue("contactType");

            if (result != null)
            {
                model.Item = (BaseContact)Activator.CreateInstance(BaseContactProvider.GetContactType(result.AttemptedValue));
            }

            var dictTypes = new Dictionary<string, string>();

            if (BaseContactProvider != null)
            {
                foreach (var type in BaseContactProvider.FindAllContactTypes())
                {
                    dictTypes.Add(type, this.Resource("Core, " + type));
                }
            }


            model.Types = new SelectList(dictTypes.OrderBy("Value"), "Key", "Value", model.Item == null ? "" : model.Item.Type ?? "");
                       
           
          
        }

        [RequiresPermission("Edit")]
        public ActionResult ChangeContactType(FormCollection form)
        {
            this.Form = form;

            return RedirectToAction("New", this.Form["contactType"], new { Area = this.Form["contactType"] });

        }

        [RequiresPermission("View")]
        public ActionResult GetContactForm(string id, string type, string fieldName, string typesSelected, bool allowEdit)
        {
            var model = new BaseContactFormViewModel(); 
            
            BaseContact baseContact = null;

            if (!string.IsNullOrEmpty(id))
            {                  
                Guid guid;

                if (Guid.TryParse(id, out guid))
                {
                    var contactType = BaseContactProvider.GetContactType(type);

                    var catalog = new AssemblyCatalog(contactType.Assembly);
                    var container = new CompositionContainer(catalog);

                    var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();                    

                    if (baseContactService != null)
                    {
                        baseContact = baseContactService.GetBaseContact(guid);
                    }                  
                }
            }           

            model.Item = baseContact;
            model.FieldName = fieldName;
            model.Type = type;
            model.AllowEdit = allowEdit;

            var dictTypes = new Dictionary<string, string>();

            if (!typesSelected.IsNullOrEmpty())
            {
                foreach (var contactType in typesSelected.Split(','))
                {
                    dictTypes.Add(contactType, this.Resource("Core, " + contactType));
                }
            }     
                    

            model.Types = new SelectList(dictTypes.OrderBy("Value"), "Key", "Value", model.Item == null ? "" : model.Item.Type ?? "");


            return View("BaseContactPopup", model);
        }

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetBaseContacts(string stringFilter, string contactType)
        {
        
            List<object> result = new List<object>();      

            if (!string.IsNullOrEmpty(stringFilter))
            {

                var baseContacts = GetBaseContactsEnumerable(contactType, stringFilter);

                foreach (var baseContact in baseContacts.OrderBy(x => x.Name))
                {
                    result.Add(new { id = baseContact.Id.ToString(), name = baseContact.Name + ((baseContact.Type.ToLower() == "estatecontact" || baseContact.Type.ToLower() == "usercontact") ? " " + baseContact.LastName : ""), code = baseContact.Code, type = this.Resource(string.Format("Core, {0}", baseContact.Type)), typeCode = baseContact.Type, email = baseContact.Email });
                }

            }

            return Json(result);
        }

        private IEnumerable<BaseContact> GetBaseContactsEnumerable(string typesDefinition, string filter)
        {

            IEnumerable<BaseContact> result = null;

            var contactTypes = typesDefinition.Split(',');

            foreach (var contactType in contactTypes)
            {
                var type = BaseContactProvider.GetContactType(contactType);

                var catalog = new AssemblyCatalog(type.Assembly);
                var container = new CompositionContainer(catalog);

                var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();

                if (baseContactService != null)
                {
                    if (result == null)
                    {
                        result = baseContactService.FindAllBaseContactsFiltered(filter).AsEnumerable();
                    }
                    else
                    {
                        result = Enumerable.Concat(result, baseContactService.FindAllBaseContactsFiltered(filter).AsEnumerable());
                    }
                }

            }

            return result;

        }

        protected override void OnEdit(BaseContactFormViewModel model)
        {

        }

        protected override void LoadFormModelData(BaseContactFormViewModel model)
        {

        }

        protected override void OnSave(BaseContactFormViewModel model, BaseContact item)
        {
            throw new NotImplementedException();
        }

        protected override void OnDelete(BaseContactFormViewModel model, BaseContact item)
        {
            throw new NotImplementedException();
        }

        protected override void OnList(BaseContactListViewModel model)
        {
            string typeContact = BaseContactProvider.FindAllContactTypes()?.FirstOrDefault();
            
            model.BaseUrl = string.IsNullOrEmpty(typeContact) ? null : Url.Action("List", typeContact, new { area = typeContact, SeletBaseContactType = typeContact });

            model.ListInfo.SetDefaults("Name", false);

            model.Filter = null;

            model.Items = new List<BaseContact>();

        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IViewFilter<BaseContact> BindFilter()
        {
            var filter = new BaseContactFilter
            {
                BaseContactType = BaseContactProvider.FindAllContactTypes()?.FirstOrDefault(),
                AllOrigenTypes = BaseContactProvider.FindAllContactTypes()
            };

            UpdateModel(filter);

            return filter;
        }

        protected override void OnShow(BaseContactFormViewModel model)
        {

        }
        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete(string valors,string contactType)
        {
            var baseContactService = GetService(contactType);
            if (baseContactService != null)
            {
                var arr = valors.Split(';');
                for(int i=0;i<=arr.Length -1;i++)
                {
                    Guid.TryParse(  arr[i], out Guid id );
                    var contact= baseContactService.GetBaseContact(id);
                    if (contact != null)
                    {
                        baseContactService.DeleteBaseContact(contact);
                    }
                    //baseContactService . contact 
                }
            }
            return Json("",JsonRequestBehavior.AllowGet);

        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(BaseContactListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(BaseContactListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override BaseContact LoadItem(BaseContactFormViewModel model)
        {
            return model.Item;
        }

        protected override IList<ListAction> GetFormActions(BaseContactFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override ListAction GetCancelAction(BaseContactFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetFormRightTabs(BaseContactFormViewModel model)
        {
            return new List<RelatedAction>
            {
                new RelatedAction(this.Resource("Core, Comments"), this.Url.Action("ShowComments","Contact",new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
            };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(BaseContactFormViewModel model)
        {
            return new List<RelatedAction>
            {
                new RelatedAction(this.Resource("Core, Comments"), this.Url.Action("ShowComments","Contact",new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
            };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(BaseContactFormViewModel model)
        {
            throw new NotImplementedException();
        }
        
        private List<BaseContact> FindAllBaseContacts()
        {
            var list = new List<BaseContact>();

            foreach(var typeString in BaseContactProvider.FindAllContactTypes())
            {
                var baseContactService = GetService(typeString);
                if (baseContactService != null)
                {
                    var query = baseContactService.FindAllBaseContacts();
                    list.AddRange(query.ToList());
                    
                }
            }

            return list;
        }
        IBaseContactService GetService(string type)
        {
            try
            {
                var Type = BaseContactProvider.GetContactType(type);
                var catalog = new AssemblyCatalog(Type.Assembly);
                var container = new CompositionContainer(catalog);
                var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();
                return baseContactService;
            }
            catch(Exception)
            {
                return null;
            }
             
        }
        private IQueryable<BaseContact> FindAllBaseContacts(string filter)
        {
            filter = !string.IsNullOrEmpty(filter) ? filter : BaseContactProvider.FindAllContactTypes().FirstOrDefault();

            var baseContactService = GetService(filter);

            if (baseContactService != null)
            {
                return baseContactService.FindAllBaseContacts();
            }

            return null;
        }

        protected override ActionResult GetListResult(BaseContactListViewModel model)
        {
            if(string.IsNullOrEmpty(model.BaseUrl))
            {
                TempData[MessageType.Error] = "Esta instalacion no tiene instalo los contactos DatabaseContact";

                return Redirect("/");
            }
            else
            {
               return Redirect(model.BaseUrl);
            }
        }
    }
}