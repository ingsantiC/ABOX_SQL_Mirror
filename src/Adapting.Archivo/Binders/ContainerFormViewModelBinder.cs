using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Common.Util;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Helpers;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Binders
{
    public class ContainerFormViewModelBinder : IFilteredModelBinder
    {
        public IArchivoService ArchivoService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }
        public IUserService UserService { get; set; }


        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ContainerFormViewModel ?? new ContainerFormViewModel();

            model.Item = new Container();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            model.Item.Code = helper.BindText("code");
            model.GeneratedCode = helper.BindText("generatedCode");
            model.Item.Title = helper.BindCultureString("title");

            model.Item.Description = helper.BindText("description");

            var org = helper.BindText("hOrganizations").TrimEnd(',');
            model.Item.Organizations = string.IsNullOrEmpty(org) ? null : UserService.GetOrganization(new Guid(org));

            model.NewMode = helper.BindBool("newMode");
            model.CopyMode = helper.BindBool("copyMode");
            model.MoveMode = helper.BindBool("moveMode");
            model.Capacity = helper.BindInt("capacity");
            model.PrefixCode = helper.BindText("prefixCode");
            model.Prefix = helper.BindText("prefix");
            model.ArchiveMode = helper.BindBool("archiveMode");
            model.LoadFullMode = helper.BindBool("loadFullMode");
            model.Almacen = helper.BindText("almacen");
            model.IsMetadato = helper.BindBool("containerLink");
            model.LabelName = helper.BindText("labelName");
            model.Separador = helper.BindText("separador");
            model.Digito = helper.BindInt("numdigito");
            model.CapacityElem = helper.BindText("capacityElem");
            model.OcupationElem = helper.BindText("ocupationElem");
            model.AvailableElem = helper.BindText("availableElem");
            model.CapacityML = helper.BindText("capacityML");
            model.OcupationML = helper.BindText("ocupationML");
            model.AvailableML = helper.BindText("availableML");
            model.RegistrationDate = helper.BindText("RegistrationDate");
            model.SelectBox = helper.BindText("MasterListTypeofBox");
            model.Item.Parent = helper.BindEntityByGuid("hContainerId", x => ArchivoService.GetContainer(x)) ??
                                helper.BindEntityByString("hContainerId", x => ArchivoService.GetContainer(x));
            if (model.IsNew() && model.Item.Parent == null)
            {
                model.Item.Parent = ArchivoService.GetContainer(Container.RootCode);

            }
            if (model.Item.Parent != null)
            {
                model.EntityType = (ContainerType)model.Item.Parent.EntityType;
                if (model.EntityType.AllowsDocuments)
                {
                    if (model.Item.Organizations == null)
                    {
                        model.Item.Organizations = model.Item.Parent.Organizations;
                    }
                }
                var codigoPadre = model.Item.Parent.Code.Replace(" ", "");
                model.Item.SignaturaTopografica =  model.Item.Parent.SignaturaTopografica;

                model.Item.SignaturaTopografica = ArchivoService.GetSignaturaTopografica(model.Item);
            }else
            {
                model.Item.SignaturaTopografica = "";
            }
            model.Item.SelectBox = model.SelectBox;
            model.Item.RegistrationDate = model.RegistrationDate;
            model.Item.ParentContainer = model.Item.Parent;
            model.Item.CapacityElem = !string.IsNullOrEmpty(model.CapacityElem) ?int.Parse(model.CapacityElem) : 0;
            model.Item.OcupationElem = !string.IsNullOrEmpty(model.OcupationElem) ? int.Parse(model.OcupationElem) : 0;
            model.Item.AvailableElem = !string.IsNullOrEmpty(model.AvailableElem) ? int.Parse(model.AvailableElem) : 0;
            model.Item.CapacityML = !string.IsNullOrEmpty(model.CapacityML) ? int.Parse(model.CapacityML) : 0;
            model.Item.OcupationML = !string.IsNullOrEmpty(model.OcupationML) ? int.Parse(model.OcupationML) : 0;
            model.Item.AvailableML = !string.IsNullOrEmpty(model.AvailableML) ? int.Parse(model.AvailableML) : 0;
            if (model.Capacity == 0 && model.EntityType != null)
            {
              
                model.Capacity = (model.EntityType).CapacityContainer;

            }
            model.Item.EntityType = helper.BindEntityByGuid("containerType", x => ArchivoService.GetContainerType(x));
            if (model.Item.EntityType != null)
            {

                CustomFieldHelper.BindCustomFields(model.Item, (CommonController)controllerContext.Controller, model.Files, CustomFieldService);

            }

            if (!string.IsNullOrEmpty(controllerContext.HttpContext.Request["selectedId"]))
            {
                model.SelectedContainer = ArchivoService.GetContainer(controllerContext.HttpContext.Request["selectedId"]);
            }



            model.Item.IsProtected = helper.BindBool("isProtected");

            model.SaveAndContinue = helper.BindBool("hSaveAndContinue");

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;

        }

       
        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContainerFormViewModel));
        }
    }
}
