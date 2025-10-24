using Adapting.Common.Interfaces;

namespace Adapting.Core.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Security.Principal;
    using System.Text.RegularExpressions;
    using System.Web;
    using System.Web.Mvc;

    using Adapting.Common.Culture;
    using Adapting.Core.Contents;
    using Adapting.Core.Interfaces;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Portal;
    using Adapting.Core.Web.Binding;
    using Adapting.Core.Web.Controllers;
    using Adapting.Core.Web.Settings;

    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using NHibernate.Burrow;
    using File = Adapting.Core.Contents.File;

    public static class CustomFieldHelper
    {
        public static void BindFriendlyUrl<T>(T entity, ModelBindingContext bindingContext) where T : IHasFriendlyUrl
        {
            var helper = new ModelBindingHelper(bindingContext);

            entity.FriendlyUrl = helper.BindCultureString("friendlyUrl");

            if (entity.FriendlyUrl != null && entity.FriendlyUrl.Any())
            {
                entity.HasFriendlyUrl = true;
            }
        }

        public static void LoadFriendlyUrl<T>(T entity) where T : IHasFriendlyUrl
        {
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

            var content = entity as StaticContent;

            IList<FriendlyRoute> routes = new List<FriendlyRoute>();
            if (content != null)
            {
                routes = siteService.GetFriendlyRoutes(content);
            }

            var menu = entity as MenuEntry;

            if (menu != null)
            {
                routes = siteService.GetFriendlyRoutes(menu);
            }

            if (routes != null && routes.Count > 0)
            {
                var friendlyroutes = routes.ToDictionary(friendlyRoute => friendlyRoute.Culture, friendlyRoute => friendlyRoute.Url);

                var defaultLanguage = GlobalSettings.Current.AvailableCultures[0];

                if (!friendlyroutes.ContainsKey(defaultLanguage))
                {
                    friendlyroutes.Add(defaultLanguage, string.Empty);
                }

                var friendlyroute = new CultureString(friendlyroutes, defaultLanguage);

                entity.FriendlyUrl = friendlyroute;
            }
        }

        public static void BindSeoFields<T>(T entity, ModelBindingContext bindingContext) where T : IHasSeoEntity
        {

            var helper = new ModelBindingHelper(bindingContext);

            entity.MetaTitle = helper.BindCultureString("metaTitle");
            entity.MetaDescription = helper.BindCultureString("metaDescription");


            var listorder = helper.BindText("listOrder");

            if (!string.IsNullOrEmpty(listorder))
            {
                List<string> listOrder = listorder.Split(',').ToList();


                entity.MetaKeyWords.Clear();
                var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

                int pos = 0;

                foreach (var p in listOrder)
                {
                    var id = p.Substring(9); // El 9 es por el numero de caracteres de liElement.

                    int intId;

                    var listElement = new MetaTagListElement();

                    if (int.TryParse(id, out intId))
                    {
                        listElement = siteService.GetListElement(intId);


                        if (listElement != null)
                        {
                            listElement.Value = helper.BindCultureString("listElement" + intId);
                        }
                    }
                    else
                    {

                        listElement.Value = helper.BindCultureString("listElement" + id);
                    }

                    if (listElement != null && listElement.Value != null && listElement.Value.Any())
                    {
                        listElement.Position = pos;
                        entity.MetaKeyWords.Add(listElement);
                        pos++;
                    }


                }

            }
        }

        public static void BindCustomFields(StaticContent content, CommonController controller, IDictionary<string, HttpPostedFileBase> files, ICustomFieldService customFieldService)
        {
            BindCustomFields(content, controller.ValueProvider, controller.Request, files, customFieldService);
        }

        public static void BindCustomFields(StaticContent content, IValueProvider values, HttpRequestBase request, IDictionary<string, HttpPostedFileBase> files, ICustomFieldService customFieldService)
        {
            var _userService = ServiceLocator.Current.GetInstance<IUserService>();
            var _contentService = ServiceLocator.Current.GetInstance<IContentService>();
            string entityNameSource = string.Empty;
            content.FieldValues.Clear();

            var keys = request.Form.AllKeys.Union(request.QueryString.AllKeys.Where(x => x != null)).ToList();
            var param = request.RequestContext.RouteData.Values.Where(x => x.Key.ToLower().StartsWith("field")).Select(x => x.Key).ToList();
            if (param.Any())
            {
                keys.AddRange(param);
            }

            bool isNewContent = true;
            if (content != null)
                isNewContent = _contentService.GetContentByCode(content.Code) == null;
            // Bind de todos los campos variables del formulario (excepto los de tipo fichero)
            foreach (var key in keys)
            {
                if (key.StartsWith("field"))
                {
                    var fieldId = key.Substring(5, key.IndexOf('_') - 5);
                    var field = customFieldService.GetField(int.Parse(fieldId));
                    if (content != null)
                    {

                        var propertiesSource = content.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                        entityNameSource = GetPropertyValue(propertiesSource, content, "EntityDiscriminator");
                        if (entityNameSource.ToLower() == "document" || entityNameSource.ToLower() == "casefolder" || entityNameSource.ToLower() == "folder")
                        {
                            var userActual = _userService.GetUser(HttpContext.Current.User.Identity.Name);
                            var roles = userActual.Roles;
                            var rolAll = _userService.GetRole(Role.All);


                            if (HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)) { }
                            else
                            {
                                if (!field.EditRoles.Contains(rolAll))
                                {

                                    if (!roles.Any(role => field.EditRoles.Contains(role)))
                                    {
                                        if (!isNewContent)
                                              continue;
                                           
                                    }

                                }
                            }
                        }
                    }
                    

                    var value = values.GetValue(key).AttemptedValue;

                    if (!isNewContent && field.Compulsory && string.IsNullOrEmpty(value) && (entityNameSource.ToLower() == "document" || entityNameSource.ToLower() == "casefolder" || entityNameSource.ToLower() == "folder"))
                    {
                        continue;
                    }

                    if (field.Type == FieldType.Boolean)
                    {
                        value = (value == "no" || value == "false") ? "false" : ((value == "yes" || value == "true") ? "true" : string.Empty);
                    }

                    if (value != null || field.Compulsory)
                    {
                        var fieldValue = (from f in content.FieldValues where f.Field == field select f).FirstOrDefault();

                        if (fieldValue != null)
                        {
                            fieldValue.AuditWithReference(content, "Actualización de metadatos.");
                            fieldValue.Value = fieldValue.Value + "," + value;
                        }
                        else
                        {
                            fieldValue = new FieldValue { Field = field, Value = value };
                            fieldValue.AuditWithReference(content, "Actualización de metadatos.");
                            content.FieldValues.Add(fieldValue);
                        }
                    }
                }
            }

            // Bind de todos los campos variables de tipo fichero (descargables, imagenes, etc.)
            if (request.Files == null)
            {
                return;
            }

            foreach (var fileKey in request.Files.AllKeys)
            {
                if (!fileKey.StartsWith("field"))
                {
                    continue;
                }

                var fieldId = fileKey.Substring(5, fileKey.IndexOf('_') - 5);
                var schemaId = fileKey.Substring(
                    fileKey.IndexOf('_') + 1,
                    fileKey.Length - fileKey.IndexOf('_') - 1);
                var field = customFieldService.GetField(int.Parse(fieldId));

                HttpPostedFileBase file = request.Files["field" + fieldId + "_" + schemaId];

                if (file != null && file.ContentLength > 0)
                {
                    var value = Path.GetFileName(file.FileName);
                    files.Add("field" + fieldId + "_" + schemaId, file);

                    var fieldValue = new FieldValue { Field = field, Value = value ?? string.Empty };
                    fieldValue.AuditWithReference(content, "Actualización de metadatos.");
                    content.FieldValues.Add(fieldValue);
                }
            }
        }
        public static void ValidateCustomFields(StaticContent content, EntityTypeBase entityType, IValueProvider values, ModelStateDictionary modelState, IPrincipal user)
        {
            ValidateCustomFields(content, entityType, values, modelState, user, false);
        }

        public static void ValidateCustomFields(StaticContent content, EntityTypeBase entityType, IValueProvider values, ModelStateDictionary modelState, IPrincipal user, bool onlyFormSchemas)
        {
            if (entityType != null)
            {
                var schemas = entityType.Schemas;

                // La mejora #3275 requiere que solo se validen los metadatos de los esquemas que estan marcados para que se muestren en el el formulario de creación a partir de los metadatos de un tipo.

                //No se validan los metadatos que esten en esquemas bloqueados por estados del workflow riquet #4826
                try
                {
                    schemas = schemas.Where(x => !ValidateSchemaBlockedByStates(values.GetValue("state")?.AttemptedValue, x)).ToList();
                } catch (Exception) {
                    //Código para capturar excepción
                }

                foreach (var schema in schemas)
                {
                    foreach (var field in schema.Fields)
                    {
                        var check = true;
                        if (onlyFormSchemas)
                        {
                            check = field.Compulsory || field.Schema.ShowInForm;
                        }

                        if (!check) continue;
                        var fieldValue = new FieldValue();
                        if (content.Metadata.Keys.Contains(field))
                        {
                            fieldValue = (FieldValue)content.Metadata[field];
                        }

                        // No validamos los campos que están en una sección oculta
                        if (!field.Schema.Hidden)
                        {
                            // Tampoco validamos los campos que el usuario no tiene permiso para editar
                            foreach (Role role in field.EditRoles)
                            {
                                if ((user != null && user.IsInRole(role.Code)) || role.Code == Role.All)
                                {
                                    var fieldName = "field" + field.Id + "_" + field.Schema.Id;
                                    var fieldType = field.Type;

                                    if (fieldType == FieldType.File || fieldType == FieldType.Image || fieldType == FieldType.Video || fieldType == FieldType.Flash)
                                    {
                                        FileValidateCustomField(values, fieldName, fieldValue, modelState);
                                    }
                                    else
                                    {
                                        modelState.SetModelValue(fieldName, values.GetValue(fieldName));
                                        ValidationHelpers.ValidateCustomField(fieldValue, schema, field,
                                            modelState, content);
                                    }
                                }
                            }
                        }
                    }
                }

                var propInfo = entityType.GetType().GetProperty("Parent");

                if (propInfo != null)
                {
                    var parent = propInfo.GetValue(entityType, null);
                    if (parent != null)
                    {
                        ValidateCustomFields(content, (EntityTypeBase)parent, values, modelState, user, onlyFormSchemas);
                    }
                }
            }
        }

        private static void FileValidateCustomField(IValueProvider values, string fieldName, FieldValue fieldValue, ModelStateDictionary modelState)
        {
            ValueProviderResult valueProviderResult = values.GetValue(fieldName);
            HttpPostedFileBase file = null;

            if (valueProviderResult != null)
            {
                string name = valueProviderResult.RawValue.GetType().Name;

                if (name == "HttpPostedFileBase[]")
                {
                    var rawValue = valueProviderResult.RawValue;
                    file = (rawValue as HttpPostedFileBase[])[0];
                }
            }

            ValidationHelpers.ValidateCustomField(fieldValue, modelState, file);
        }

        [Obsolete("Pasar un ToValueProvider() al form")]
        public static void ValidateCustomFields(StaticContent content, FormCollection form, ModelStateDictionary modelState, IPrincipal user)
        {
            ValidateCustomFields(content, null, form.ToValueProvider(), modelState, user);
        }

        public static void SaveCustomFields(StaticContent content, HttpRequestBase request, IDictionary<string, HttpPostedFileBase> files, ICustomFieldService customFieldService)
        {
            // Esto se hace así para que se modifique la fecha de modificación del content cuando sólo se actualizan los metadatos.
            content.DateModified = DateTime.Now.ToUniversalTime();

            if (content.DateCreated == DateTime.MinValue)
            {
                content.DateCreated = DateTime.Now.ToUniversalTime();
            }

            foreach (var fieldValue in content.FieldValues)
            {
                // Si se trata de un fichero, lo guardamos físicamente
                if (fieldValue.Field.Type == FieldType.File || fieldValue.Field.Type == FieldType.Image || fieldValue.Field.Type == FieldType.Video)
                {
                    var fieldName = "field" + fieldValue.Field.Id + "_" + fieldValue.Field.Schema.Id;

                    if (files.ContainsKey(fieldName))
                    {
                        var guid = Guid.NewGuid();

                        var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

                        var file = new File
                        {
                            Name = Path.GetFileName(files[fieldName].FileName),
                            Code = "field_" + fieldName + "_" + DateTime.Now.Ticks,
                            Path = guid + "_" + Path.GetFileName(files[fieldName].FileName),
                            Size = files[fieldName].ContentLength,
                            MimeType = files[fieldName].ContentType,
                            Parent = content
                        };

                        repositoryService.GetRepository(FileRepository.CustomFileRepository).SaveContent(files[fieldName].InputStream, file);

                        var contentService = ServiceLocator.Current.GetInstance<IContentService>();

                        contentService.SaveFile(file, true);

                        fieldValue.Value = file.Id.ToString();
                    }
                }

                fieldValue.AuditWithReference(content, "Actualización de metadatos.");
                customFieldService.SaveFieldValue(fieldValue);
            }
        }

        private static bool ValidateSchemaBlockedByStates(string workflowState, Schema schema)
        {
            var isSchemaBlockedByStates = false;

            if (!string.IsNullOrEmpty(workflowState) && !string.IsNullOrEmpty(schema.StatesWithoutEdition))
            {
                var states = schema.StatesWithoutEdition;
                if (states.Contains(','))
                {
                    states = string.Join("|", states.Split(',').Select(state => state.Trim()).ToArray());
                }
                isSchemaBlockedByStates = Regex.IsMatch(workflowState, states);
            }
            return isSchemaBlockedByStates;
        }

        public static void AssingTrdVersion(Organization item){
            //Añadimos TrdVersionId
            var IdTrdVersion = sendq($"SELECT top(1) Id FROM TrdVersions WHERE IsActive='1'").List<Guid>();
            if (IdTrdVersion.Any())
            {
                if (item.Content.TrdVersionId == Guid.Empty)
                {
                    item.Content.TrdVersionId = IdTrdVersion.FirstOrDefault();
                }
            }
        }

        public static Guid SearchTrdVersion()
        {
            // Obtiene el primer Id de TrdVersions activo
            var idTrdVersion = sendq("SELECT TOP 1 Id FROM TrdVersions WHERE IsActive = 1")
                               .List<Guid>()
                               .FirstOrDefault();

            return idTrdVersion;

        }


        private static IQuery sendq(string querystring)
        {
            var bf = CreateSession();
            var session = (bf.GetSession());
            IQuery query = session.CreateSQLQuery(querystring);
            return query;
        }
        private static BurrowFramework CreateSession()
        {
            var burrowFramework = new BurrowFramework();

            if (!burrowFramework.WorkSpaceIsReady)
            {
                burrowFramework.InitWorkSpace();
            }

            return burrowFramework;
        }

        private static string GetPropertyValue(PropertyInfo[] properties, object item, string propertyName)
        {
            var property = properties.FirstOrDefault(x => x.Name == propertyName);

            if (property != null)
            {
                var valueProperty = property.GetValue(item, null);
                return valueProperty.ToString();
            }

            return string.Empty;
        }
    }
}