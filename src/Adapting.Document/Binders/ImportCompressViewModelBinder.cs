using Adapting.Common.Providers;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Web.Binding;
using Adapting.Document.Models;
using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Mvc;

namespace Adapting.Document.Binders
{
    public class ImportCompressViewModelBinder : IFilteredModelBinder
    {
        private IUserService _userService;
        private IUserService UserService { get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); } }
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as ImportCompressViewModel ?? new ImportCompressViewModel();

            var entityName = helper.BindText("entity");
            entityName = string.IsNullOrEmpty(entityName) ? controllerContext.HttpContext.Request.QueryString["entity"] : entityName;

            if (!string.IsNullOrEmpty(entityName))
            {
                model.Entity = EntityRegistry.GetType(KnowTypes.ImportableTypes, entityName);
            }

            model.overwrite = helper.BindBool("overwrite");

            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["xmlFile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Xml = file.InputStream;
                    model.XmlFileName = file.FileName;
                    model.XmlSize = FormatFileSize(file.ContentLength);

                }
                else
                {
                    var xmlPath = helper.BindText("xmlPath");
                    if (!string.IsNullOrEmpty(xmlPath))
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
                                    model.XmlFileName = Path.GetFileName(realPath);
                                    model.XmlSize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
                                }
                            }
                            else
                            {
                                var realPath = Path.Combine(dataRepository, xmlPath + ".xml");
                                if (System.IO.File.Exists(realPath))
                                {
                                    model.Xml = System.IO.File.OpenRead(realPath);
                                    model.XmlFileName = Path.GetFileName(realPath);
                                    model.XmlSize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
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
                                model.XmlFileName = Path.GetFileName(realPath);
                                model.XmlSize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
                            }
                        }
                    }
                }
            }
            catch (KeyNotFoundException)
            {
                //Código para capturar excepción de tipo KeyNotFoundException
            }

            model.Token = helper.BindText("tokenClient");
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
            return modelType.IsAssignableFrom(typeof(ImportCompressViewModel));
        }
    }
}
