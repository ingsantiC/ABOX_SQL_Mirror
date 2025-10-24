using System;
using System.Linq;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Helpers;
using Adapting.Core.Web.Models;
using Adapting.Document.Services;

namespace Adapting.Archivo.Binders
{
    public class PendingDocumentFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IArchivoService ArchivoService { get; set; }
        public IContentService ContentService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as PendingDocumentFormViewModel ?? new PendingDocumentFormViewModel();

            
            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");
            model.Item = new Document.Domain.Document
                             {
                                 EntityType =
                                     helper.BindEntityByGuid("hDocumentTypeId", x => DocumentService.GetDocumentType(x)),
                                 Folder = helper.BindEntityByGuid("hFolderId", x => DocumentService.GetFolder(x))
                             };

            model.Cantidad = helper.BindInt("cantidad");
            model.Item.Name = helper.BindText("prefijo");
            model.Digito = helper.BindInt("numdigito");
            model.Separador = helper.BindText("separador");
            var file = (File) helper.BindEntityByGuid("fileTempId", x => ContentService.GetContent(x));
            model.Item.MainFile = file;
            model.UploadFileForm = file != null
                                       ? new UploadFileFormViewModel
                                             {
                                                 File = file,
                                                 FileName = file.Name,
                                                 FileTempId = file.Id
                                             }
                                       : new UploadFileFormViewModel();

            model.ExtracToDropbox = file !=null
                                    ? new UploadFileFormViewModel()
                                          {
                                              File = file,
                                              FileName = file.Name,
                                              FileTempId = file.Id

                                          } : new UploadFileFormViewModel();
                                    

            model.Item.Description = helper.BindCultureString("description");
            model.Item.Keywords=helper.BindGuidList("keywords", x => DocumentService.GetKeyword(x));
            model.Item.Language = helper.BindText("language");
           


            if (model.Item.EntityType != null)
            {
                model.WorksflowsStates = ArchivoService.GetStatesWorkFLow(model.Item.EntityType);
                var stateName = helper.BindText("workflowState");
                model.Item.WorkflowState = model.WorksflowsStates.Count>0 && stateName != "" ? model.WorksflowsStates.Where(x => x.Key == stateName).FirstOrDefault().Value.StateName : "";
                CustomFieldHelper.BindCustomFields(model.Item, (CommonController)controllerContext.Controller, model.Files, CustomFieldService);
            }
            model.SelectedTab = helper.BindText("selectedTab");

            model.Container = helper.BindEntityByString("hContainerId", x => ArchivoService.GetContainer(x));
            model.ContainerClose = helper.BindBool("closeBoxCheck");
           
            return model;

        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(PendingDocumentFormViewModel));
        }
    }
}
