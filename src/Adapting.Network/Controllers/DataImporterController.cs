namespace Adapting.Network.Controllers
{
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Reflection;
    using Common;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Providers;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Newtonsoft.Json;
    using Adapting.Core.Application;
    using Adapting.Common.NH;
    using Adapting.Core.Web.Settings;
    using Adapting.Common.Culture;
    using System.Threading;
    using Adapting.Core.Template;
    using System.Collections;
    using System.IO;
    using System.Text.RegularExpressions;
    using Adapting.Core.Portal;
    using System.Text;

    [Area("Network")]
    [ManagesEntity("DataImporter")]
    [HandlerSerializerNotFound("Error", Order = 1)]
    public class DataImporterController : BaseController<DataImporterModel>
    {
        private static ITemplateService templateService { get; set; }
        private static ITemplateService TemplateService
        {
            get
            {
                return templateService ??
                       (templateService = ServiceLocator.Current.GetInstance<ITemplateService>());
            }
        }
        public IAuthorizationService AuthorizationService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IAuditService AuditService { get; set; }
        public IContentService ContentsService { get; set; }


        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        [IsVisible]
        public ActionResult Import(string entity, string overwrite, string batch, string updateClosed)
        {
            var model = new ImportModel
            {
                Entities = LoadEntities(KnowTypes.ImportableTypes),
                AjaxEntities = LoadEntities(KnowTypes.ImportableAjaxTypes),
                PageInfo = new PageInfo {Title = this.Resource("Core, Import")}
            };
            string  jsonResult = JsonConvert.SerializeObject(model.AjaxEntities.Select(x => x.Key).ToList());

            if (!string.IsNullOrEmpty(entity))
            {
                model.Entity = EntityRegistry.GetType(KnowTypes.ImportableTypes, entity);
            }

            if (!string.IsNullOrEmpty(overwrite))
            {
                model.Overwrite = overwrite.Equals("true");
            }

            if (!string.IsNullOrEmpty(updateClosed))
            {
                model.UpdateClosed = updateClosed.Equals("true");
            }

            model.batchSizeImport = !string.IsNullOrEmpty(batch) ? Int32.Parse(batch) : 20;


            return View("Import", model);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public ActionResult Import(ImportModel model)
        {
            try
            {
                model.ResultMessages = new List<string>();

                model.Validate(this);

                model.AjaxEntities = LoadEntities(KnowTypes.ImportableAjaxTypes);

                if (ModelState.IsValid)
                {
                    var importProvider = ServiceLocator.Current.GetInstance<ImportProvider>();

                    var serializer = importProvider.GetImporter(model.Entity);



                    Common.Interfaces.ImportResult importResult = null;
                    if (model.IsTest)
                    {
                        if (model.Entity == typeof(AclCacheEntry))
                        {
                            if (model.IsFirst)
                            {
                                model.initImport = 1;
                                model.batchSizeImport = 1;
                            }

                            importResult = serializer.Deserialize(model.Xml, model.Overwrite, string.Empty, model.initImport, model.batchSizeImport, true);

                        }
                        else
                        {
                            importResult = serializer.ValidateDeserialization(model.Xml, model.Overwrite, string.Empty, model.initImport,model.batchSizeImport, model.UpdateClosed);
                        }
                    }
                    else
                    {
                        importResult = serializer.Deserialize(model.Xml, model.Overwrite, string.Empty, model.initImport,
                          model.batchSizeImport, model.UpdateClosed);

                    }

                    if (model.AjaxEntities.ContainsKey(model.Entity.Name.ToLower()))
                    {
                        var htmlMessage = "";
                        if (importResult.ImportMessages.Any())
                        {
                            htmlMessage = string.Join("", importResult.ImportMessages);
                        }                        

                        var result = new
                        {
                            initial = model.initImport + model.batchSizeImport,
                            batchSizeValue = model.batchSizeImport,
                            importResult.final,
                            message = htmlMessage,
                            importResult.IsSuccess
                        };
                        

                        if (model.IsFirst)
                        {
                            //Obtener modulo de la entidad a importar 
                            var moduleName = "Network";
                            var moduleNameArray = model.Entity.Module.Name.Split('.');
                            if (moduleNameArray != null && moduleNameArray.Any())
                            {
                                moduleName = moduleNameArray[1];
                            }                            
                           
                            // Guardamos log de la importación
                            AuditService.RegisterAction(HttpContext.User, EventAction.Import, model.Entity, moduleName, 
                                string.Format("Importación de entidad ({0}) - Nombre del fichero: {1} - Tamaño del fichero:  {2} - Autor: {3}", 
                                model.Entity.Name, model.xmlFileName, model.xmlSize, HttpContext.User.Identity.Name));                            
                           
                        }    
                        
                                                              
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }

                    if (importResult.WarningMessages.Count == 1)
                    {
                        TempData[MessageType.Success] = importResult.WarningMessages[0];

                        model.ResultMessages = importResult.Summary;

                        model.IsTest = false;                        
                    }
                    else
                    {
                        TempData[MessageType.Warning] =
                            importResult.WarningMessages[importResult.WarningMessages.Count - 1];

                        importResult.WarningMessages.RemoveAt(importResult.WarningMessages.Count - 1);

                        model.ResultMessages = importResult.WarningMessages;
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");
                }

                model.Entities = LoadEntities(KnowTypes.ImportableTypes);

                model.PageInfo = new PageInfo {Title = this.Resource("Core, Import")};               
                    

                return View("Import", model);
            }
            catch (Exception e)
            {
                return new HttpStatusCodeResult(28, e.StackTrace);
            }
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        [IsVisible]
        public ActionResult AdvancedImport(string entity, string overwrite, string batch)
        {
            var model = new AdvancedImportModel
            {
                Entities = LoadEntitiesAdvanced(KnowTypes.ImportableTypes),
                AjaxEntities = LoadEntitiesAdvanced(KnowTypes.ImportableAjaxTypes),
                PageInfo = new PageInfo { Title = this.Resource("Core, Import") }
            };



            if (!string.IsNullOrEmpty(entity))
            {
                model.Entity = EntityRegistry.GetType(KnowTypes.ImportableTypes, entity);
            }

            if (!string.IsNullOrEmpty(overwrite))
            {
                model.Overwrite = overwrite.Equals("true");
            }

            model.batchSizeAdvancedImport = !string.IsNullOrEmpty(batch) ? Int32.Parse(batch) : 1;
            model.Cultures = GlobalSettings.Current.AvailableCultures;
            model.Body = new CultureString(Thread.CurrentThread.CurrentCulture.ToString(), "");


            return View("AdvancedImport", model);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public ActionResult AdvancedImport(AdvancedImportModel model)
        {
            try
            {

                model.ResultMessages = new List<string>();

                model.Validate(this);

                model.AjaxEntities = LoadEntitiesAdvanced(KnowTypes.ImportableAjaxTypes);
                model.Entities = LoadEntitiesAdvanced(KnowTypes.ImportableTypes);

                if (ModelState.IsValid)
                {                       
                                         
                    var importProvider = ServiceLocator.Current.GetInstance<ImportProvider>();

                    var serializer = importProvider.GetImporter(model.Entity);
                    if (model.IsTest) 
                    {
                        var importResultValidate = serializer.ValidateDeserializationAdvancedImport(model.Xml, model.Overwrite, model.Body.SingleString, model.IdTempFile, model.LastId, model.LastImportId);
                        if (model.AjaxEntities.ContainsKey(model.Entity.Name.ToLower()))
                        {

                            var htmlMessage = "";
                            if (importResultValidate.ImportMessages.Any())
                            {
                                htmlMessage = string.Join("</br> ", importResultValidate.ImportMessages);
                            }

                            var result = new
                            {
                                initial = model.initAdvancedImport + model.batchSizeAdvancedImport,
                                batchSizeValue = model.batchSizeAdvancedImport,
                                importResultValidate.final,
                                message = htmlMessage,
                                LastId = importResultValidate.LastId,
                                LastImportId = importResultValidate.LastImportId

                            };
                           

                            return Json(result, JsonRequestBehavior.AllowGet);
                        }


                        if (importResultValidate.WarningMessages.Count == 1)
                        {
                            TempData[MessageType.Success] = importResultValidate.WarningMessages[0];

                            model.ResultMessages = importResultValidate.Summary;

                            model.IsTest = false;

                            //Obtener modulo de la entidad a importar 
                            var moduleName = "Network";
                            var moduleNameArray = model.Entity.Module.Name.Split('.');
                            if (moduleNameArray != null && moduleNameArray.Any())
                            {
                                moduleName = moduleNameArray[1];
                            }

                            // Guardamos log de la importación
                            if (!model.xmlFileName.IsNullOrEmpty())
                            {
                                AuditService.RegisterAction(HttpContext.User, EventAction.Import, model.Entity, moduleName, string.Format("Importación de entidad ({0}) - Nombre del fichero: {1}", model.Entity.Name, model.xmlFileName));
                            }
                            else
                            {
                                AuditService.RegisterAction(HttpContext.User, EventAction.Import, model.Entity, moduleName, string.Format("Importación de entidad ({0})", model.Entity.Name));
                            }
                        }
                        else
                        {
                            TempData[MessageType.Warning] =
                                importResultValidate.WarningMessages[importResultValidate.WarningMessages.Count - 1];

                            importResultValidate.WarningMessages.RemoveAt(importResultValidate.WarningMessages.Count - 1);

                            model.ResultMessages = importResultValidate.WarningMessages;
                        }
                    }
                    else
                    {
                        var importResultImport= serializer.AdvancedImportDeserialize(model.Xml, model.Overwrite, string.Empty, model.initAdvancedImport,
                            model.batchSizeAdvancedImport, model.Body.SingleString, model.IdTempFile, model.LastId, model.LastImportId);
                        if (model.AjaxEntities.ContainsKey(model.Entity.Name.ToLower()))
                        {

                            var htmlMessage = "";
                            if (importResultImport.ImportMessages.Any())
                            {
                                htmlMessage = string.Join("</br> ", importResultImport.ImportMessages);
                            }

                            var result = new
                            {
                                initial = model.initAdvancedImport + model.batchSizeAdvancedImport,
                                batchSizeValue = model.batchSizeAdvancedImport,
                                importResultImport.final,
                                message = htmlMessage,
                                LastId = importResultImport.LastId,
                                LastImportId = importResultImport.LastImportId

                            };
                            if (importResultImport.final && !model.IsTest)
                            {
                                model.Xml.Position = 0;
                                var eventLog = CreateEventLogAndSaveFile(model);
                                //Guardar log
                                var messages = model.TotalResultMessages.Split('|');
                                var importMessages = messages.ToList();
                                importMessages.Add(htmlMessage);
                                SaveLogFile(importMessages, eventLog);
                            }

                            return Json(result, JsonRequestBehavior.AllowGet);
                        }


                        if (importResultImport.WarningMessages.Count == 1)
                        {
                            TempData[MessageType.Success] = importResultImport.WarningMessages[0];

                            model.ResultMessages = importResultImport.Summary;

                            model.IsTest = false;

                            //Obtener modulo de la entidad a importar 
                            var moduleName = "Network";
                            var moduleNameArray = model.Entity.Module.Name.Split('.');
                            if (moduleNameArray != null && moduleNameArray.Any())
                            {
                                moduleName = moduleNameArray[1];
                            }

                            // Guardamos log de la importación
                            if (!model.xmlFileName.IsNullOrEmpty())
                            {
                                AuditService.RegisterAction(HttpContext.User, EventAction.Import, model.Entity, moduleName, string.Format("Importación de entidad ({0}) - Nombre del fichero: {1}", model.Entity.Name, model.xmlFileName));
                            }
                            else
                            {
                                AuditService.RegisterAction(HttpContext.User, EventAction.Import, model.Entity, moduleName, string.Format("Importación de entidad ({0})", model.Entity.Name));
                            }
                        }
                        else
                        {
                            TempData[MessageType.Warning] =
                                importResultImport.WarningMessages[importResultImport.WarningMessages.Count - 1];

                            importResultImport.WarningMessages.RemoveAt(importResultImport.WarningMessages.Count - 1);

                            model.ResultMessages = importResultImport.WarningMessages;
                        }
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");
                }


                model.Entities = LoadEntitiesAdvanced(KnowTypes.ImportableTypes);

                model.PageInfo = new PageInfo { Title = this.Resource("Core, Import") };


                return View("AdvancedImport", model);
                
            }
            catch (Exception e)
            {
                return new HttpStatusCodeResult(28, e.Message);
            }
        }

        private EventLog CreateEventLogAndSaveFile(AdvancedImportModel model)
        {
            //Obtener modulo de la entidad a importar 
            var moduleName = "Network";
            var moduleNameaArray = model.Entity.Module.Name.Split('.');
            if (moduleNameaArray != null && moduleNameaArray.Any())
            {
                moduleName = moduleNameaArray[1];
            }

            EventLog eventLog;

            var urlHelper = new UrlHelper(System.Web.HttpContext.Current.Request.RequestContext);           

            // Guardamos log de la importación
            if (!model.xmlFileName.IsNullOrEmpty())
            {
                eventLog = AuditService.RegisterAction(HttpContext.User, EventAction.AdvancedImport, model.Entity, moduleName, string.Format("Importación avanzada de entidad ({0})", model.Entity.Name));
            }
            else
            {
                eventLog = AuditService.RegisterAction(HttpContext.User, EventAction.AdvancedImport, model.Entity, moduleName, string.Format("Importación avanzada de entidad ({0})", model.Entity.Name));
            }          

            //Guardar fichero Xml de importación en abox
            if (eventLog != null)
            {
                var file = new Adapting.Core.Contents.File
                {
                    Code = eventLog.Id.ToString(),
                    Size = model.Xml.Length,
                    Name = model.xmlFileName,
                    MimeType = MimeHelper.MimeType(model.xmlFileName),
                    Path = eventLog.Id + "_ImportFile.xml",
                    RepositoryName = FileRepository.ImportRepository             
                };               

                RepositoryService.GetRepository(FileRepository.ImportRepository).SaveContent(model.Xml, file);   
               
                // Guardamos en BD
                ContentsService.SaveFile(file, true);
                
            }

            return eventLog;
        }

        private void SaveLogFile(List<string> resultMessages, EventLog eventLog)
        {                    
            var importLog = Path.Combine(RepositoryService.GetRepository(FileRepository.ImportRepository).RootPath, eventLog.Id + "_ImportFile.log");
            using (var sw = new StreamWriter(importLog, true))
            {
                foreach (var resultMessage in resultMessages)
                {
                    if (!resultMessage.IsNullOrEmpty())
                    {
                        sw.WriteLine(DeleteHtmlTags(resultMessage).Trim());
                    }                    
                }
            }
        }     

        private string DeleteHtmlTags(string message)
        {
            return Regex.Replace(message, "<.*?>", " ");
        }


        [RequiresPermission("Export")]
        [IsVisible]
        public ActionResult Export(ExportModel model)
        {
            if (model.Entity == null)
            {
                return RedirectToAction("AdvancedExport");
            }

            bool isPersistentObjectWithGuidId = model.Entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>));

            var constructor = isPersistentObjectWithGuidId
                ? typeof(ExportModel<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { })
                : typeof(ExportModel<>).MakeGenericType(new[] { model.Entity }).GetConstructor(new Type[] { });


            if (constructor != null)
            {
                var exportModel = constructor.Invoke(new object[] { }) as ExportModel;

                if (exportModel != null)
                {
                    var repository = exportModel.GetType().GetProperty("Repository").GetValue(exportModel, null);

                    var getMethod = repository.GetType().GetMethod("Get");

                    var resultConstructor = typeof(XmlExportResult<>).MakeGenericType(new[] { model.Entity }).GetConstructor(new [] { model.Entity });

                    if (isPersistentObjectWithGuidId)
                    {
                        Guid id;
                        try
                        {
                            id = new Guid(model.Id);

                        }
                        catch (Exception e)
                        {
                            throw new Exception(e.Message);
                        }

                        var item = getMethod.Invoke(repository, new object[] { id });
                        exportModel.GetType().GetProperty("Item").SetValue(exportModel, item, null);


                        if (item == null)
                        {
                            throw new ResourceNotFoundException(model.Entity, model.Id);
                        }

                        if (!this.CheckStaticAccess(item, "View"))
                        {
                            TempData["error"] = this.Resource("Messages, DeniedPermission");

                            return this.RedirectToAction("Authorization", "Errors");
                        }

                        if (resultConstructor != null)
                            return resultConstructor.Invoke(new[] { item }) as ActionResult;
                    }
                    else
                    {
                        int id;

                        if (int.TryParse(model.Id, out id))
                        {
                            var item = getMethod.Invoke(repository, new object[] { id });
                            exportModel.GetType().GetProperty("Item").SetValue(exportModel, item, null);

                            if (item == null)
                            {
                                throw new ResourceNotFoundException(model.Entity, model.Id);
                            }

                            if (!this.CheckStaticAccess(item, "View"))
                            {
                                TempData["error"] = this.Resource("Messages, DeniedPermission");

                                return this.RedirectToAction("Authorization", "Errors");
                            }

                            if (resultConstructor != null)
                                return resultConstructor.Invoke(new[] { item }) as ActionResult;
                        }
                    
                    }
                }
            }
            throw new Exception("No se puede convertir a entero");
        }

        [RequiresPermission("Export")]
        [AcceptVerbs(new[] { "Post", "Get" })]
        public ActionResult InitAdvancedExport(ExportModel model)
        {

            model.PageInfo = new PageInfo
                                 {
                                     Title = this.Resource("Core, Export")
                                 };

            model.Entities = LoadEntities(KnowTypes.ExportableTypes);
            model.StaticContentsEntities = LoadStaticContentsEntities();
            
            return View("Export", model);
        }


        [RequiresPermission("Export")]
        [AcceptVerbs(new [] { "Post", "Get" })]
        public ActionResult AdvancedExport(ExportModel model)
        {
            model.PageInfo = new PageInfo
            {
                Title = this.Resource("Core, Export")
            };

            model.Entities = LoadEntities(KnowTypes.ExportableTypes);
            model.StaticContentsEntities = LoadStaticContentsEntities();

            model.Validate(this);
            
            if (ModelState.IsValid)
            {
                

                ConstructorInfo constructor = null;

                switch (model.Entity.Name)
                {
                    case "Evaluator":
                        constructor = typeof(ExportModelNotEntityBase<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { });
                        model.ListInfo.SetDefaults("Name", false);
                        break;
                    
                    case "AclCacheEntry":
                        constructor = typeof(ExportModel<,>).MakeGenericType(new[] { EntityRegistry.GetType(KnowTypes.ExportableTypes, "Folder"), typeof(Guid) }).GetConstructor(new Type[] { });
                        model.ListInfo.SetDefaults("DateCreated", false);
                        break;
                    case "ActionMenuEntry":
                        constructor = typeof (ExportModelNotEntityBase<,>).MakeGenericType(new[] {model.Entity, typeof (Guid)}).GetConstructor(new Type[] {});
                        model.ListInfo.SetDefaults("Module", false); 
                        break;

                    case "AboxReport":
                        constructor = typeof(ExportModelNotEntityBase<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { });
                        model.ListInfo.SetDefaults("Code", false);
                        break;
                    case "File":
                        constructor = typeof(ExportModelNotEntityBase<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { });
                        model.ListInfo.SetDefaults("Code", false);
                        break;
                    case "CaseFolderElement":
                        constructor = typeof(ExportModelNotEntityBase<,>).MakeGenericType(new[] { model.Entity, typeof(int) }).GetConstructor(new Type[] { });
                        model.ListInfo.SetDefaults("Code", false);
                        break;
                    case "MasterListElement":
                        constructor = typeof(ExportModelNotEntityBase<,>).MakeGenericType(new[] { model.Entity, typeof(int) }).GetConstructor(new Type[] { });
                        model.ListInfo.SetDefaults("Code", false);
                        break;
                    default:

                        var isPersistentObjectWithGuidId = model.Entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>));
                        constructor = isPersistentObjectWithGuidId
                            ? typeof(ExportModel<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { })
                            : typeof(ExportModel<>).MakeGenericType(new[] { model.Entity }).GetConstructor(new Type[] { });
                        model.ListInfo.SetDefaults("DateCreated", false);
                            break;
                }

                if (constructor != null)
                {
                    var exportModel = constructor.Invoke(new object[] { }) as ExportModel;

                    

                    if (exportModel != null)
                    {
                        exportModel.ListInfo = model.ListInfo;
                        exportModel.InitDate = model.InitDate;
                        exportModel.EndDate = model.EndDate;
                        exportModel.ParentCode = model.ParentCode;
                        exportModel.Evaluator = model.Evaluator;

                        exportModel.CodeEntitytype = model.CodeEntitytype;
                        exportModel.NameOrCode = model.NameOrCode;
                        exportModel.OrganizationType = model.OrganizationType;
                        exportModel.TrdVersionId = model.TrdVersionId;
                        exportModel.SiteWeb = model.SiteWeb;
                        exportModel.SiteWebModule = model.SiteWebModule;
                        exportModel.Filter();


                        exportModel.Entity = model.Entity;
                        exportModel.Entities = LoadEntities(KnowTypes.ExportableTypes);
                        exportModel.StaticContentsEntities = model.StaticContentsEntities;

                        return View("Export", exportModel);
                    }
                }
            }

            return View("Export", model);
        }

        [RequiresPermission("Export")]
        [IsVisible]
        public ActionResult MultipleExport(ExportModel model)
        {
            if (model.Entity == null)
            {
                return RedirectToAction("AdvancedExport");
            }

            ConstructorInfo constructor = null;
            switch (model.Entity.Name)
            {
                case "Evaluator":
                    constructor = typeof(ExportModelNotEntityBase<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { });
                    model.ListInfo.SetDefaults("Name", false);
                    break;
                case "AclCacheEntry":
                    constructor = typeof(ExportModelAclCacheEntry<,>).MakeGenericType(new[] { EntityRegistry.GetType(KnowTypes.ExportableTypes, "Folder"), typeof(Guid) }).GetConstructor(new Type[] { });
                    model.ListInfo.SetDefaults("DateCreated", false);
                    break;
                case "ActionMenuEntry":
                    constructor = typeof(ExportModelNotEntityBase<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { });
                    model.ListInfo.SetDefaults("Module", false);
                    break;
                case "AboxReport":
                    constructor = typeof(ExportModelNotEntityBase<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { });
                    model.ListInfo.SetDefaults("Code", false);
                    break;
                case "File":
                    constructor = typeof(ExportModelNotEntityBase<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { });
                    model.ListInfo.SetDefaults("Code", false);
                    break;
                case "CaseFolderElement":
                    constructor = typeof(ExportModelNotEntityBase<,>).MakeGenericType(new[] { model.Entity, typeof(int) }).GetConstructor(new Type[] { });
                    model.ListInfo.SetDefaults("Code", false);
                    break;
                case "MasterListElement":
                    constructor = typeof(ExportModelNotEntityBase<,>).MakeGenericType(new[] { model.Entity, typeof(int) }).GetConstructor(new Type[] { });
                    model.ListInfo.SetDefaults("Code", false);
                    break;
                default:
                    var isPersistentObjectWithGuidId = model.Entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>));
                    constructor = isPersistentObjectWithGuidId
                        ? typeof(ExportModel<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { })
                        : typeof(ExportModel<>).MakeGenericType(new[] { model.Entity }).GetConstructor(new Type[] { });
                    model.ListInfo.SetDefaults("DateCreated", false);
                        break;
            }

            if (constructor != null)
            {
                var exportModel = constructor.Invoke(new object[] { }) as ExportModel;

                if (model.Selected && exportModel != null)
                {
                    exportModel.GetType().GetProperty("SelectedIdsStrings").SetValue(exportModel, model.SelectedIdsStrings, null);
                }

               
                if (exportModel != null)
                {
                    exportModel.ListInfo = model.ListInfo;
                    exportModel.InitDate = model.InitDate;
                    exportModel.EndDate = model.EndDate;
                    exportModel.NameOrCode = model.NameOrCode;
                    exportModel.ParentCode = model.ParentCode;
                    exportModel.CodeEntitytype = model.CodeEntitytype;
                    exportModel.OrganizationType = model.OrganizationType;
                    exportModel.TrdVersionId = model.TrdVersionId;
                    exportModel.SiteWeb = model.SiteWeb;
                    exportModel.SiteWebModule = model.SiteWebModule;
                    exportModel.Filter();

                    var items = exportModel.GetType().GetProperty("Items").GetValue(exportModel, null);
                
                var inputType = typeof(IEnumerable<>).MakeGenericType(new[] { model.Entity });

                var resultConstructor = typeof(MultipleXmlExportResult<>).MakeGenericType(new[] { model.Entity }).GetConstructor(
                    new [] { inputType });

                    if (resultConstructor != null)
                    {
                        //Obtener modulo de la entidad a importar 
                        var moduleName = "Network";
                        var moduleNameArray = model.Entity.Module.Name.Split('.');
                        if (moduleNameArray != null && moduleNameArray.Any())
                        {
                            moduleName = moduleNameArray[1];
                        }                                 

                        var exportedCount = string.Format("Número de registros exportados: {0}", exportModel.ItemsCount);

                        var filters = string.Format("Entidad: {0} - Fecha alta desde: {1} - Fecha alta hasta: {2} - Nombre/Código: {3} - Código del tipo: {4} ", model.Entity.Name, model.InitDate, model.EndDate, model.NameOrCode, model.CodeEntitytype);

                        // Guardamos log de la exportación
                        AuditService.RegisterAction(HttpContext.User, EventAction.Export, model.Entity, moduleName, string.Format("Exportación de entidad - {1} - {0}", exportedCount, filters));

                        return resultConstructor.Invoke(new[] { items }) as ActionResult;
                    }                                                    
                }
            }
            throw new Exception("No se puede exportar");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult GetXsd()
        {
            // TODO (de momento nos descargamos un fichero de ejemplo)
            var repository = RepositoryService.GetRepository(FileRepository.TempRepository);

            return File(repository.RootPath + "FacturasVentas.xsd", "text/xml");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult GetData()
        {
            // TODO (de momento nos descargamos un fichero de ejemplo)
            var repository = RepositoryService.GetRepository(FileRepository.TempRepository);

            var format = HttpContext.Request.Form["format"];

            if (!string.IsNullOrEmpty(format) && format == "csv")
            {
                return File(repository.RootPath + "Data.csv", "application/vnd.ms-excel", "Data.csv");
            }

            return File(repository.RootPath + "Data.xml", "text/xml", "Data.xml");
        }

        [NonAction]
        private bool CheckStaticAccess(object item, string permission)
        {
            var content = item as StaticContent;

            if (content == null)
            {
                return true;
            }

            return this.AuthorizationService.CheckStaticAccess(permission, this.User, content);
        }

        [NonAction]
        private IDictionary<string, string> LoadEntities(KnowTypes types)
        {
            var result = new Dictionary<string, string>();

            foreach (var key in EntityRegistry.GetKeys(types))
            {
                var moduleName = EntityRegistry.GetModuleName(types, key);

                if (moduleName == "Network")
                {
                    moduleName = "Core";
                }
                result.Add(key, this.Resource(string.Format("{0}, {1}", moduleName, key)));
            }
            return result;
        }
        [NonAction]
        private IDictionary<string, string> LoadEntitiesAdvanced(KnowTypes types)
        {
            var result = new Dictionary<string, string>();

            foreach (var key in EntityRegistry.GetKeys(types))
            {
                var moduleName = EntityRegistry.GetModuleName(types, key);

                if (moduleName == "document" && key == "document")
                {
                    result.Add(key, this.Resource(string.Format("{0}, {1}", moduleName, key)));
                }

            }
            return result;
        }
        [NonAction]
        private List<String> LoadStaticContentsEntities()
        {
            return (
                from entity in EntityRegistry.GetKeys(KnowTypes.ExportableTypes)
                let tipo = EntityRegistry.GetType(KnowTypes.ExportableTypes, entity) 
                where tipo.IsSubclassOf(typeof (StaticContent)) select entity).ToList();
        }
        public static List<SelectListItem> test()
        {

            var template = TemplateService.FindAllTemplatesByEntity(TemplateEntity.Form).OrderByDescending(x => x.IsDefault).ThenBy(x => x.Name).ToList();
            List<SelectListItem> s2 = new List<SelectListItem>();
            foreach (var item in template)
            {
                s2.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.Name });

            }


            return s2;
        }
        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult SiteWebChildren(string siteWeb)
        {
            var sb = new StringBuilder();
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

            if (!int.TryParse(siteWeb, out int siteWebId))
                return Json(string.Empty);

            var site = siteService.GetSiteView(siteWebId);

            sb.Append("<select id=\"siteWebModule\" class=\"form-control\" name=\"siteWebModule\">");
            sb.Append("<option value=\"\">Seleccionar</option>");

            if (site?.Menus != null)
            {
                foreach (var module in site.Menus)
                {
                    sb.AppendFormat("<option value=\"{0}\">{1}</option>", module.Id, module.Name.SingleString);
                }
            }

            sb.Append("</select>");

            return Json(sb.ToString());
        }



    }
}
