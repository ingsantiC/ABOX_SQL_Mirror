using System.IO;
using Adapting.Core.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Network.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Common.Culture;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Settings;
    using Common.Providers;
    using Core.Web.Binding;
    using Models;
    public class AdvancedImportModelBinder : IFilteredModelBinder
    {
        private IUserService _userService;
        private IUserService UserService { get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); } }
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as AdvancedImportModel ?? new AdvancedImportModel();

            model.Id = helper.BindText("Id");
            var entityName = helper.BindText("entity");
            if (!string.IsNullOrEmpty(entityName))
            {
                model.Entity = EntityRegistry.GetType(KnowTypes.ImportableTypes, entityName);
            }

            model.Overwrite = helper.BindBool("overwrite");

            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["xmlFile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Xml = file.InputStream;
                    model.xmlFileName = file.FileName;
                    model.xmlsize = FormatFileSize(file.ContentLength);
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
                                    model.xmlFileName = Path.GetFileName(realPath);
                                    model.xmlsize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
                                }
                            }
                            else
                            {
                                var realPath = Path.Combine(dataRepository, xmlPath + ".xml");
                                if (System.IO.File.Exists(realPath))
                                {
                                    model.Xml = System.IO.File.OpenRead(realPath);
                                    model.xmlFileName = Path.GetFileName(realPath);
                                    model.xmlsize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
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
                                model.xmlsize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
                            }
                        }
                    }

                }
            }
            catch (KeyNotFoundException)
            {
                //Código para capturar excepción de tipo KeyNotFoundException
            }
            model.ImportId = helper.BindText("idImport");
            model.init = helper.BindInt("init");
            model.batchsize = 1;
            model.Cultures = GlobalSettings.Current.AvailableCultures;
            var body = helper.BindHtmlText("body");
            model.IsImportValid=helper.BindBool("importvalid");
            var cult = new CultureString(Thread.CurrentThread.CurrentCulture.ToString(), body);
            model.Body = cult;
            model.IdTempFile = helper.BindText("TempFileTemplate");
            model.LastId = helper.BindText("LastId");
            model.LastImportId = helper.BindText("LastImportId");
            model.TotalResultMessages = helper.BindText("totalResultMessages");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(AdvancedImportModel));
        }
        private string FormatFileSize(long bytes)
        {
            const int unit = 1024;
            if (bytes < unit) { return $"{bytes} B"; }

            var exp = (int)(Math.Log(bytes) / Math.Log(unit));
            return $"{bytes / Math.Pow(unit, exp):F2} {("KMGTPE")[exp - 1]}B";
        }
    }
    public class AdvancedImportValidateModelBinder : IFilteredModelBinder
    {
        private IUserService _userService;
        private IUserService UserService { get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); } }
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as AdvancedImportValidateModel ?? new AdvancedImportValidateModel();
            model.ImportId = helper.BindText("IdImport");
            model.init = helper.BindInt("init");
            model.batchsize = 1;

            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["xmlFile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Xml = file.InputStream;
                    model.xmlFileName = file.FileName;
                    model.xmlsize = FormatFileSize(file.ContentLength);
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
                                    model.xmlFileName = Path.GetFileName(realPath);
                                    model.xmlsize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
                                }
                            }
                            else
                            {
                                var realPath = Path.Combine(dataRepository, xmlPath + ".xml");
                                if (System.IO.File.Exists(realPath))
                                {
                                    model.Xml = System.IO.File.OpenRead(realPath);
                                    model.xmlFileName = Path.GetFileName(realPath);
                                    model.xmlsize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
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
                                model.xmlsize = FormatFileSize(System.IO.File.OpenRead(realPath).Length);
                            }
                        }
                    }

                }
            }
            catch (KeyNotFoundException)
            {
                //Código para capturar excepción de tipo KeyNotFoundException
            }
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
            return modelType.IsAssignableFrom(typeof(AdvancedImportValidateModel));
        }
    }
}
