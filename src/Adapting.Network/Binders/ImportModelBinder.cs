using System.IO;
using Adapting.Core.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Network.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Common.Providers;
    using Core.Web.Binding;
    using Models;

    public class ImportModelBinder : IFilteredModelBinder
    {
        private IUserService _userService;
        private IUserService UserService { get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); } }
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as ImportModel ?? new ImportModel();

            model.Id = helper.BindText("Id");

            model.IsTest = helper.BindBool("isTest");

            model.IsFirst = helper.BindBool("isFirst"); 

            var entityName = helper.BindText("entity");
            if (!string.IsNullOrEmpty(entityName))
            {
                model.Entity = EntityRegistry.GetType(KnowTypes.ImportableTypes, entityName);
            }

            model.Overwrite = helper.BindBool("overwrite");

            model.UpdateClosed = helper.BindBool("updateClosed");

            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["xmlFile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Xml = file.InputStream;
                    model.xmlFileName = file.FileName;                
                    model.xmlSize = FormatFileSize(file.ContentLength);
                
                }
                else
                {
                    var xmlPath = helper.BindText("xmlPath");
                    if(!string.IsNullOrEmpty(xmlPath))
                    {
                        var dataRepository = ConfigurationManager.AppSettings["ImportXMl"];
                        var user_ = UserService.GetUser(HttpContext.Current.User.Identity.Name).UserName;
                        if (dataRepository != null)
                        {
                            if (dataRepository.Contains("[user]"))
                            {
                                var filesPath = dataRepository.Replace("[user]", user_);
                                var realPath = Path.Combine(filesPath, xmlPath + ".xml");
                                if (System.IO.File.Exists(realPath))
                                {
                                    model.Xml = System.IO.File.OpenRead(realPath);
                                    model.xmlFileName = Path.GetFileName(realPath);
                                    model.xmlSize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
                                }
                            }
                            else
                            {
                                var realPath = Path.Combine(dataRepository, xmlPath + ".xml");
                                if (System.IO.File.Exists(realPath))
                                {
                                    model.Xml = System.IO.File.OpenRead(realPath);
                                    model.xmlFileName = Path.GetFileName(realPath);
                                    model.xmlSize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
                                }

                            }
                        }
                        else
                        {
                            var dataRepositoryOld = ServiceLocator.Current.GetInstance<IRepositoryService>().GetRepository(FileRepository.DataRepository);
                            var filesPath = Path.Combine(dataRepositoryOld.RootPath, "Import");
                            var realPath = Path.Combine(filesPath, xmlPath + ".xml");
                            if (System.IO.File.Exists(realPath))
                            {
                                model.Xml = System.IO.File.OpenRead(realPath);
                                model.xmlFileName = Path.GetFileName(realPath);
                                model.xmlSize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
                            }
                        }
                    }
                }
            }
            catch (KeyNotFoundException)
            {
                //Código para capturar excepción de tipo KeyNotFoundException
            }

            model.initImport = helper.BindInt("init");
            model.batchSizeImport = helper.BindInt("batchSize");           

            return model;
        }

        private string FormatFileSize(long bytes)
        {
            const int unit = 1024;
            if (bytes < unit) { return $"{bytes} B"; }

            var exp = (int)(Math.Log(bytes) / Math.Log(unit));
            return $"{bytes / Math.Pow(unit, exp):F2} {("KMGTPE")[exp - 1]}B";
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ImportModel));
        }
    }
}
