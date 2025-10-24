namespace Adapting.Network.Web.Controllers.CustomFields
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Exceptions;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Helpers;
    using Models.Contents;
    using Common.Attributes;
    using Common.Util;
    using Core.Contents;
    using Core.Web.Metadata;
    using Network.Models;
    using Network.Models.Contents;
    using System.Web.Mvc.Html;
    using System.Text;
    using Microsoft.Practices.ServiceLocation;
    using System.IO;
    using Adapting.Network.Providers;
    using Adapting.Core.Application;
    using System.Text.RegularExpressions;
    using NHibernate;
    using NHibernate.Burrow;

    [Area("Network")]
    [ManagesEntity("Metadata")]
    public class FieldsController : CommonController<FieldViewModel>
    {
        private readonly ICustomFieldService customFieldService;
        private readonly IUserService userService;
        private readonly IRepositoryService RepositoryService;
        private readonly IContentService ContentsService;
        private readonly IConfigurationService ConfigurationService;
        public FieldProvider FieldProvider { get; set; }
        public BaseContactProvider BaseContactProvider { get; set; }

        private Dictionary<string,string> _dictionaryElementsCode = new Dictionary<string, string>();

        public FieldsController(ICustomFieldService customFieldService, IUserService userService, IRepositoryService repositoryService, IContentService contentsService, IConfigurationService configurationService)
        {
            this.customFieldService = customFieldService;
            this.userService = userService;
            this.RepositoryService = repositoryService;
            this.ContentsService = contentsService;
            this.ConfigurationService = configurationService;
        }

        protected override void LoadModel(int id)
        {
            base.LoadModel(id);

            if (Model.FindAllListElements == null)
            {
                Model.FindAllListElements = customFieldService.FindAllListElements().ToList();
            }

            Model.Item = customFieldService.GetField(id);

            if (Model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Field), id.ToString());
            }

            Model.Cultures = GlobalSettings.Current.AvailableCultures;
            Model.Sortable = Request.Params["sortable"] ?? string.Empty;
            Model.EntityName = Request.Params["entity"] ?? string.Empty;
        }

        protected override void BindModel()
        {
            base.BindModel();

            if (Model.FindAllListElements == null)
            {
                Model.FindAllListElements = customFieldService.FindAllListElements().ToList();
            }

            if (Model.Item.Code != null)
            {
                Model.OldCode = Model.Item.Code;
            }

            UpdateModel(
                Model.Item,
                new[] { "compulsory", "searchable", "featured", "compressible", "position", "code", "LevelConfidentiality" },
                Form.ToValueProvider());


            if(Model.Item.Code!=null)
            {
                Model.Item.Code = Model.Item.Code.Trim();
                Model.Item.Code = Model.Item.Code.SanitizeUrlParam();
            }

            Model.Cultures = GlobalSettings.Current.AvailableCultures;

            Model.Item.Name = BindingHelpers.BindTagCultureString(Model.Item.Name, "name", Form, this);

            Model.Item.Description = BindingHelpers.BindTagCultureString(Model.Item.Description, "description", Form, this);

            ModelState.SetModelValue("schemaId", Form.GetValue("schemaId"));
            ModelState.SetModelValue("fieldType", Form.GetValue("fieldType"));
            ModelState.SetModelValue("format", Form.GetValue("fieldType")); // Todo :: No es gran cosa, pero algo hay que poner

            if (!string.IsNullOrEmpty(this.Form["schemaId"]))
            {
                this.RouteParams.Add("schemaId", Form["schemaId"]);
                Model.Item.Schema = customFieldService.GetSchema(int.Parse(this.Form["schemaId"]));

                if (Model.Item.Id == 0)
                {
                    var lastField = customFieldService.GetLastField(Model.Item);
                    Model.Item.Position = lastField != null ? lastField.Position + 1 : 1;
                }
            }

            // Bind de roles con permiso de lectura
            Model.Item.ViewRoles.Clear();
            string roleIds = Form["hViewRoles"];
            if (!string.IsNullOrEmpty(roleIds))
            {
                foreach (var id in roleIds.Split(','))
                {
                    if (id != string.Empty)
                    {
                        Guid roleId;

                        Model.Item.ViewRoles.Add(Guid.TryParse(id, out roleId)
                                                     ? userService.GetRole(roleId)
                                                     : userService.GetRole(id));
                    }
                }
            }
            // Bind list Format
            string format = Request.QueryString["format"];

            if (Model.ListInfo == null)
            {
                Model.ListInfo = new ListInfo();
            }

            Model.ListInfo.Format = string.IsNullOrEmpty(format) ? string.Empty : format;


            // Bind de roles con permiso de edición
            Model.Item.EditRoles.Clear();
            roleIds = Form["hEditRoles"];
            if (!string.IsNullOrEmpty(roleIds))
            {
                foreach (var id in roleIds.Split(','))
                {
                    if (id != string.Empty)
                    {
                        Guid roleId;

                        Model.Item.EditRoles.Add(Guid.TryParse(id, out roleId)
                                                    ? userService.GetRole(roleId)
                                                    : userService.GetRole(id));
                    }
                }
            }

            if (!string.IsNullOrEmpty(this.Form["fieldType"]))
            {
                string fieldType = this.Form["fieldType"];

                Model.Item.DefaultValue = Form[fieldType + "DefaultValue"];

                Model.Item.MinValue = Form[fieldType + "MinValue"];
                Model.Item.MaxValue = Form[fieldType + "MaxValue"];

                if (fieldType == FieldType.MasterList)
                {
                    var masterListId = string.IsNullOrEmpty(this.Form["masterListCmb"]) ? Guid.Empty : new Guid(Form["masterListCmb"]);

                    Model.Item.MasterList = customFieldService.GetMasterList(masterListId);

                    this.ModelState.SetModelValue("masterListCmb", this.Form.ToValueProvider().GetValue("masterListCmb"));

                    UpdateModel(
                        Model.Item,
                        new[] { "showChildLists" },
                        Form.ToValueProvider());
                }
                else if (fieldType == FieldType.List)
                {
                    // Si es de tipo lista obtenemos los valores y el orden de los elementos

                    if (!string.IsNullOrEmpty(Form["listOrder"]))
                    {
                        List<string> listOrder = Form["listOrder"].Split(',').ToList();

                        Model.Item.ListElements.Clear();

                        int pos = 0;

                        foreach (var p in listOrder)
                        {
                            var id = p.Substring(9); // El 9 es por el numero de caracteres de liElement.

                            int intId;

                            var listElement = new ListElement();

                            if (int.TryParse(id, out intId))
                            {
                                listElement = customFieldService.GetListElement(intId);
                                if (listElement != null)
                                {
                                    listElement.Value = BindingHelpers.BindTagCultureString(listElement.Value,
                                                                                            "listElement" + intId,
                                                                                            Form, this);
                                    var code = Form["listElementCode" + intId];

                                    listElement.Code = code;
                                }
                            }
                            else
                            {
                                listElement.Value = BindingHelpers.BindTagCultureString(listElement.Value, "listElement" + id, Form, this);

                                var code = Form["listElementCode" + id];
                                if (string.IsNullOrEmpty(code))
                                {
                                    code = id.TrimStart("New".ToCharArray());
                                }

                                listElement.Code = code;
                            }

                            if (listElement != null)
                            {
                                listElement.Position = pos;


                                Model.Item.ListElements.Add(listElement);
                            }

                            pos++;
                        }

                    }
                }
                else
                {
                    //Para ningun caso
                }
                

                if (((Model.Item.Type != FieldType.Image && Model.Item.Type != FieldType.File) && Model.Item.Type != FieldType.Video) && Model.Item.Type != FieldType.Flash)
                {
                    ModelState.SetModelValue(Model.Item.Type + "DefaultValue", this.Form.ToValueProvider().GetValue(Model.Item.Type + "DefaultValue"));
                    ModelState.SetModelValue(Model.Item.Type + "MaxValue", this.Form.ToValueProvider().GetValue(Model.Item.Type + "MaxValue"));
                }
            }
        }

        protected override void ValidateModel()
        {
            base.ValidateModel();

            if (Model.OldCode != Model.Item.Code)
            {
                var fields = customFieldService.FindFieldByCodeExceptActual(Model.Item.Code, Model.Id);

                if (fields.Count > 0)
                {
                    ModelState.AddModelError("code", this.Resource("Messages, CodeEntity", Model.Item.Code));
                }
            }

            if (Model.Item.Schema == null)
            {
                ModelState.AddModelError("schemaId", "Debe seleccionar una sección.");
            }

            if (Model.Item.Id == 0)
            {
                if (customFieldService.GetField(Model.Item.Code) != null)
                {
                    ModelState.AddModelError("code", this.Resource("Messages, CodeEntity", Model.Item.Code));
                }
            }
            else
            {
                if (Model.OldCode != Model.Item.Code)
                {
                    var fields = customFieldService.FindFieldByCodeExceptActual(Model.Item.Code, Model.Id);

                    if (fields.Count > 0)
                    {
                        ModelState.AddModelError("code", this.Resource("Messages, CodeEntity", Model.Item.Code));
                    }
                }
            }


            if (FieldProvider != null)
            {
                // Obtenemos el tipo del campo a validar
                var thisType = FieldProvider.GetFieldType(Model.Item.Type);

                // Cambiamos el tipo para que entre en el método Validate adecuado
                var field = (Field)Convert.ChangeType(Model.Item, thisType);

                var results = field.ValidateDefinition();

                foreach (var error in results)
                {
                    ModelState.AddModelError(field.Type + error.Key, error.Value);
                }

                if (field.Type == FieldType.List)
                {
                    var listField = (ListField)Model.Item;

                    int cont = 1;

                    var listElements = new Dictionary<string, string>();

                    while (!string.IsNullOrEmpty(this.Form["listElement" + cont]))
                    {
                        listElements.Add("listElement" + cont, this.Form["listElement" + cont]);
                        cont++;
                    }

                    var listValues = new List<string>();

                    var listElementError = false;
                    var listElementRemove = new List<string>();

                    foreach (var element in listField.ListElements)
                    {
                        var state = ValidateListElement(element.Code, element.Id.ToString(), Model.FindAllListElements);

                        if (!state)
                        {
                            listElementError = true;
                        }

                        listValues.Add(element.Value.ToString(CultureInfo.CurrentCulture.Name));

                        if (element.Field == null && listElementError)
                        {
                            listElementRemove.Add(element.Value.ToString(CultureInfo.CurrentCulture.Name));
                            _dictionaryElementsCode.Add(element.Code, element.Id.ToString());
                        }
                    }

                    foreach (var element in _dictionaryElementsCode)
                    {
                        var elementremove = Model.Item.ListElements.ToList()
                                    .Find(x => x.Code.Equals(element.Key) && x.Id.ToString().Equals(element.Value));

                        Model.Item.ListElements.Remove(elementremove);
                    }

                    foreach (var element in listElementRemove)
                    {
                        listValues.Remove(element);
                    }

                    Model.ListValues = listValues.ToString();

                }
                else if(field.Type == FieldType.MasterList)
                {

                    var masterField = (MasterListField)Model.Item;

                    if (masterField.MasterList == null)
                    {
                        ModelState.AddModelError("masterList", "Debe seleccionar una lista");
                    }
                }
                else
                {
                    //Para ningun caso
                }
            }
        }

        private bool ValidateListElement(string code, string id, List<ListElement> findAllListElements)
        {
            if (!string.IsNullOrEmpty(code))
            {
                var findElement = findAllListElements.Find(x => x.Code == code && x.Id.ToString() != id);

                if (findElement != null)
                {
                    ModelState.AddModelError("listElementCode" + id, this.Resource("Messages, CodeEntity", code));

                    return false;
                }
            }
            else
            {
                ModelState.AddModelError("listElementCode" + id, this.Resource("Messages, CodeEntity", code));

                return false;
            }

            return true;
        }

        /// <summary>
        /// Controlador para añadir un campo a una sección
        /// </summary>
        /// <param name="fieldId"></param>
        /// <param name="schemaId"></param>
        /// <returns></returns>
        [RequiresPermission("View")]
        public ActionResult AddToSection(int? fieldId, int? schemaId)
        {
            if (fieldId.HasValue)
            {
                Model.Item = customFieldService.GetField(fieldId.Value);
            }
            if (schemaId.HasValue)
            {
                Model.CurrentSchema = customFieldService.GetSchema(schemaId.Value);
            }

            Model.Items = customFieldService.FindAllFields();
            Model.Schemas = customFieldService.FindAllSchemas();

            var newField = (Field)Model.Item.Clone();

            newField.Schema = Model.CurrentSchema;
            customFieldService.SaveField(newField);

            TempData["success"] = "El campo ha sido añadido correctamente a la sección <b>" + newField.Schema.Name + "</b>";

            Model.Item = newField;

            return View("View", Model);
        }

        protected override void OnBeforeCreate()
        {
            var result = this.ValueProvider.GetValue("fieldType");

            Model.Item = result != null
                             ?
                                 (Field)Activator.CreateInstance(FieldProvider.GetFieldType(result.AttemptedValue))
                             :
                                 new StringField();

            base.OnBeforeCreate();
        }

        protected override void OnNew()
        {
            var result = this.ValueProvider.GetValue("fieldType");

            Model.Item = result != null
                             ?
                                 (Field)Activator.CreateInstance(FieldProvider.GetFieldType(result.AttemptedValue))
                             :
                                 new StringField();


            Model.Cultures = GlobalSettings.Current.AvailableCultures;

            Model.FieldTypes = GetFieldTypes();

            if (Model.Item.Type == FieldType.ContactDataBaseLink)
            {
                var types = GetContactTypes();
                var joinTypes = string.Join(",", types.ToArray());
                joinTypes = string.IsNullOrEmpty(joinTypes) ? string.Empty : "{ \"contactTypes\": [ " + joinTypes + " ] }";        
                Model.ContactTypes = joinTypes;
            }

            Model.Roles = userService.FindAllRoles(false).ToList();

            var sectionResult = this.ValueProvider.GetValue("schemaId");
            var schemaId = sectionResult != null
                                ? int.Parse(sectionResult.AttemptedValue)
                                : int.Parse(Request["schemaId"]);

            if (schemaId != 0)
            {
                Model.Item.Schema = customFieldService.GetSchema(schemaId);
                Model.CurrentSchema = Model.Item.Schema;
            }

            Model.Item.Code = CustomFieldService.GenerateFieldCode(Model.Item.Schema);

            Model.MasterList = new SelectList(customFieldService.FindAllMasterLists(), "Id", "Name", new { onchange = "" });

            if (Model.Item.Type == FieldType.MasterList)
            {
                var htmlHelper = GetNewHtmlHelper(this.ControllerContext);
                Model.MasterListDefinitionHtml = GetHtmlMasterListDefinition(htmlHelper, Model.Item, "");
            }

            Model.Sortable = Request.Params["sortable"] ?? string.Empty;
            Model.EntityName = Request.Params["entity"] ?? string.Empty;

            Model.AllRole = userService.GetRole(Role.All);

            SetFormAction(Model);

            this.LoadFormContext(Model);
        }      

        protected override void OnCreate()
        {
            base.OnCreate();

            Model.Item.Schema.AddField(Model.Item);

            customFieldService.SaveField(Model.Item);

            // Si el elemento es de tipo lista guardamos los valores
            if (Model.Item.Type == FieldType.List)
            {
                var field = (ListField)Model.Item;

                foreach (var element in field.ListElements)
                {
                    element.Field = field;
                    customFieldService.SaveListElement(element);
                }
            }
        }

        /// <summary>
        /// Obtiene el selectList para pintar el combo de tipos
        /// </summary>
        /// <returns></returns>
        private SelectList GetFieldTypes()
        {
            var dictFieldTypes = new Dictionary<string, string>();

            if (FieldProvider != null)
            {
                foreach (var name in FieldProvider.FindAllFieldTypes())
                {
                    dictFieldTypes.Add(name, this.Resource("Core, " + name));
                }
            }

            return new SelectList(dictFieldTypes.OrderBy("Value"), "Key", "Value", Model.Item == null ? FieldType.String : Model.Item.Type ?? FieldType.String);
        }


        /// <summary>
        /// Obtiene el listado de tipos para pintar el combo de tipos del metadato ContactDataBaseLink
        /// </summary>
        /// <returns></returns>

        private List<string> GetContactTypes()
        {
            var contactTypes = new List<string>();

            if (BaseContactProvider != null)
            {
                foreach (var contactType in BaseContactProvider.FindAllContactTypes())
                {
                    contactTypes.Add("{ \"code\": \"" + contactType + "\", \"name\": \"" + this.Resource("Core, " + contactType) + "\" }");
                }              
            }     

            return contactTypes;
        }

        protected override void OnEdit()
        {
            Model.Cultures = GlobalSettings.Current.AvailableCultures;

            Model.FieldTypes = GetFieldTypes();

            Model.Roles = userService.FindAllRoles(false).ToList();

            Model.AllRole = userService.GetRole(Role.All);

            if (Model.Item.Type == FieldType.ContactDataBaseLink)
            {
                var types = GetContactTypes();
                var joinTypes = string.Join(",", types.ToArray());
                joinTypes = string.IsNullOrEmpty(joinTypes) ? string.Empty : "{ \"contactTypes\": [ " + joinTypes + " ] }";
                Model.ContactTypes = joinTypes;             
            }

            if (Model.Item.Type == FieldType.List)
            {
                var field = (ListField)Model.Item;

                var listOrder = string.Empty;

                foreach (var element in field.ListElements)
                {
                    listOrder += element.Position + ",";
                }

                Model.ListOrder = listOrder;
            }

            if (Model.Item.Type == FieldType.MasterList && Model.Item.MasterList != null)
            {
                var masterListField = (MasterListField)Model.Item;
           
                var htmlHelper = GetNewHtmlHelper(this.ControllerContext);

                Model.MasterListDefinitionHtml = GetHtmlMasterListDefinition(htmlHelper, Model.Item, "");
          
                Model.MasterList = new SelectList(customFieldService.FindAllMasterLists(), "Id", "Name", masterListField.MasterList == null ? Guid.Empty : masterListField.MasterList.Id);
                if (!Model.Item.RawDefaultValue.IsNullOrEmpty())
                {

                    var references = Model.Item.RawDefaultValue.Split(',');

                    var listlevel = 1;

                    var currentList = masterListField.MasterList;

                    var rootReference = string.Empty;

                    foreach (var reference in references)
                    {
                        if (listlevel == 1)
                        {
                            Model.MasterLists = new Dictionary<Guid, SelectList>
                                                        {
                                                            {
                                                                currentList.Id, new SelectList(
                                                                currentList.ListElements.OrderBy(
                                                                    x => x.Value.SingleString),
                                                                "Reference",
                                                                "Value.SingleString",
                                                                reference)
                                                                }
                                                        };
                        }
                        else
                        {
                            {
                                var result =
                                    currentList.ListElements.Where(
                                        x => x.Code == rootReference && x.ChildList != null).SingleOrDefault();

                                if (result != null)
                                {
                                    Model.MasterLists.Add(result.ChildList.Id,
                                        new SelectList(
                                            result.ChildList.ListElements.OrderBy(x => x.Value.SingleString),
                                            "Reference", "Value.SingleString", reference));

                                    currentList = result.ChildList;
                                }
                            }
                        }

                        rootReference = reference;
                        listlevel++;

                    }
                }
            }
            else
            {
                Model.MasterList = new SelectList(customFieldService.FindAllMasterLists(), "Id", "Name");
            }

            SetFormAction(Model);

            this.LoadFormContext(Model);

        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            customFieldService.UpdateField(Model.Item);

            // Si el elemento es de tipo lista guardamos los valores
            if (Model.Item.Type == FieldType.List)
            {
                var listField = (ListField)Model.Item;
                int pos = 0;
                foreach (var element in listField.ListElements)
                {
                    pos++;
                    element.Position = pos;
                    element.Field = listField;
                    var elementCode = element.Code;

                    customFieldService.UpdateListElement(element);
                }

                customFieldService.DeleteAllOrphanListElements();
            }

            RouteParams.Add("sortable", Model.Sortable);
            RouteParams.Add("entity", Model.EntityName);
        }

        private void VerifyAndReOrder(Schema schema)
        {
            //aqui
            int currentPosition = 1;
            bool reorder = false;
            foreach( var field in schema.Fields.OrderBy(x => x.Position))
            {
                if(!reorder)
                {
                    if (field.Position != currentPosition)
                    {
                        field.Position = currentPosition;
                        reorder = true;
                    }
                }
                else
                {
                    field.Position = currentPosition;
                }
                currentPosition++;
            }
        }

        protected override void OnDelete()
        {
            base.OnDelete();

            // Pasamos la sección para saber a que listado tenemos que volver
            if (!RouteParams.ContainsKey("schemaId"))
            {
                RouteParams.Add("schemaId", Model.Item.Schema == null ? 0 : Model.Item.Schema.Id);
            }

            if (!RouteParams.ContainsKey("entity"))
            {
                RouteParams.Add("entity", Model.Item.Schema == null ? string.Empty : Model.Item.Schema.Entity);
            }

            var validateIfHasValuesEntry = ConfigurationService.GetConfigurationEntry("Network", "PreventDeleteMetadataWhenHasValues");

            bool.TryParse(validateIfHasValuesEntry.Value, out var validateIfHasValues);            

            var hasFieldValues = false;

            if (!Model.Item.Schema.IsProtected && validateIfHasValues)
            {
                hasFieldValues = customFieldService.HasFieldValues(Model.Item);
            }
            if (!hasFieldValues)
            {
                try
                {
                    customFieldService.DeleteField(Model.Item);
                }
                catch (OperationNotPossibleException ex)
                {
                    TempData[MessageType.Error] = ex.Message;
                }
            }
            else
            {
                TempData[MessageType.Error] = string.Format("No se pudo eliminar el metadato {0} ({1}) porque tiene valores asignados. <br />", Model.Item.Name.ToString(), Model.Item.Code);          
            }           
        }

        protected override void OnMultipleDelete()
        {
            base.OnMultipleDelete();

            var fields = new List<Field>();

            fields.BindCheckBoxList("Ids_Check", Form, x => customFieldService.GetField(x), this);

            var error = false;
            var msgError = string.Empty;
            var validateIfHasValuesEntry = ConfigurationService.GetConfigurationEntry("Network", "PreventDeleteMetadataWhenHasValues");
            bool.TryParse(validateIfHasValuesEntry.Value, out var validateIfHasValues);

            foreach (var field in fields)
            {

                var hasFieldValues = false;

                //Validar si tiene valores asignados
                if(!field.Schema.IsProtected && validateIfHasValues)
                {
                    hasFieldValues = customFieldService.HasFieldValues(field);
                }

                if (!hasFieldValues)
                {
                    try
                    {
                        Model.Item = field;
                        OnDelete();
                    }
                    catch (OperationNotPossibleException ex)
                    {
                        msgError += ex.Message + "<br />";
                        error = true;
                    }
                }
                else
                {

                    Model.Item = field;

                    // Pasamos la sección para saber a que listado tenemos que volver
                    if (!RouteParams.ContainsKey("schemaId"))
                    {
                        RouteParams.Add("schemaId", Model.Item.Schema == null ? 0 : Model.Item.Schema.Id);
                    }

                    if (!RouteParams.ContainsKey("entity"))
                    {
                        RouteParams.Add("entity", Model.Item.Schema == null ? string.Empty : Model.Item.Schema.Entity);
                    }

                    msgError += string.Format("No se pudo eliminar el metadato {0} ({1}) porque tiene valores asignados. <br />", field.Name.ToString(), field.Code);
                    error = true;
                }
                
            }

            if (error)
            {
                TempData[MessageType.Error] = msgError;
            }
            else
            {
                TempData[MessageType.Success] = "Los elementos seleccionados han sido borrados con éxito.";
            }
        }

        protected override void OnList()
        {


            if (string.IsNullOrEmpty(Model.ListInfo.SortColumn))
            {
                Model.ListInfo.SortColumn = "Position";
                Model.ListInfo.SortAscending = false;
            }

            var schemaId = Request.Params["schemaId"];

            if (!string.IsNullOrEmpty(schemaId))
            {
                Model.CurrentSchema = customFieldService.GetSchema(int.Parse(schemaId));
                Model.Items = Model.CurrentSchema.Fields;
                VerifyAndReOrder(Model.CurrentSchema);
            }
            else
            {
                Model.Items = customFieldService.FindAllFields();
            }

            Model.EntityName = Request.Params["entity"];

            Model.Sortable = Request.Params["sortable"] ?? string.Empty;

            Model.CancelAction = Model.Sortable.ToLower() == "true" ? new ListAction("List",
                                                this.Resource("Core, BackToList"),
                                                new { Controller = "Schemas", entity = Model.EntityName, sortable = true, type = Model.EntityType })
                                                :
                                                new ListAction("List",
                                                this.Resource("Core, BackToList"),
                                                new { Controller = "Schemas", entity = Model.EntityName });

            Model.Items = Model.Items.OrderBy(Model.ListInfo.SortColumn, Model.ListInfo.SortAscending);

            SetLeftTabs();
            SetRightTabs();

            //Carga las acciones del listado y de las pestañas
            base.OnList();

            Model.PageInfo.Title = string.Format("{0},{1}",
                                                 this.Resource("Core, Schemas"),
                                                 Model.CurrentSchema.Name.SingleString);

            Model.PageInfo.Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("Core, Schemas"),
                                                           "List",
                                                           new
                                                               {
                                                                   Controller = "Schemas",
                                                                   entity = Model.EntityName
                                                               })
                                        };

            Model.RelatedActions = this.GetListRelatedActions(Model);
        }

        protected override ActionResult GetResult(string listFormat)
        {
            if (listFormat == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id", "FieldValues", "DefaultValue", "MinValue", "MaxValue", "Label" };

                return new CsvResult(Model.Items, excludedCsvProperties);
            }
            else if (listFormat == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id", "FieldValues", "DefaultValue", "MinValue", "MaxValue", "Label" };

                return new XmlResult<Field>(Model.Items, excludedXmlProperties);
            }
            else if (listFormat == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Code", this.Resource("Core, Code")},
                                             {"Name", this.Resource("Core, Name")},
                                             {"Schema", this.Resource("Core, Schema")},
                                             {"Label", this.Resource("Core, Label")},
                                             {"Type", this.Resource("Core, Type")},
                                             {"DefaultValue", this.Resource("Core, DefaultValue")}
                                         };

                return new PdfResult(Model.Items, "Listado de campos", properties);
            }
            else if (listFormat == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Code", this.Resource("Core, Code")},
                                                {"Name", this.Resource("Core, Name")},
                                                {"Label", this.Resource("Core, Label")},
                                                {"Type", this.Resource("Core, Type")},
                                                {"DefaultValue", this.Resource("Core, DefaultValue")}
                                            };
                return new PrintPreviewResult(Model.Items, "Listado de campos", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", Model);
        }

        internal IList<RelatedActionsGroup> GetListRelatedActions(FieldViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, Print"), string.Format("{0}&{1}", Url.Action("List", "Fields", new { format = ListFormat.Print }), this.Request.QueryString), new { Rel = "external" }, "print"),
                           new RelatedAction(this.Resource("Core, ExportPdf"), string.Format("{0}&{1}", Url.Action("List", "Fields", new { format = ListFormat.Pdf }), this.Request.QueryString), new { Rel = "external" }, "exportPdf"),
                           new RelatedAction(this.Resource("Core, ExportXml"), string.Format("{0}&{1}", Url.Action("List", "Fields", new { format = ListFormat.Xml }), this.Request.QueryString), new { Rel = "external" }, "exportxml"),
                           new RelatedAction(this.Resource("Core, ExportCsv"), string.Format("{0}&{1}", Url.Action("List", "Fields", new { format = ListFormat.Csv }), this.Request.QueryString), new { Rel = "external" }, "exportcsv")
                       };

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") } };
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult Grid()
        {
            OnList();

            return View("Grid", Model);
        }

        [HttpGet]
        [RequiresPermission("View")]
        public virtual ActionResult Search(string query)
        {
            List<Field> fields = new List<Field>();
            if (!query.IsNullOrEmpty())
            {
                foreach (var field in customFieldService.FindAllFields())
                {
                    if (field.Code.RemoveAccentsAndLowercase().Contains(query.RemoveAccentsAndLowercase()) || field.Name.ToString().RemoveAccentsAndLowercase().Contains(query.RemoveAccentsAndLowercase()))
                    {
                        fields.Add(field);
                    }
                }
            }
            Model.Items = fields;
            Model.SearchValue = query;

            return View("ListSearchField", Model);
        }

        protected override void OnShow()
        {
            base.OnShow();

            if (FieldProvider != null)
            {
                // Obtenemos el tipo del campo a validar
                var thisType = FieldProvider.GetFieldType(Model.Item.Type);

                // Cambiamos el tipo para que entre en el método Validate adecuado
                Model.Item = (Field)Convert.ChangeType(Model.Item, thisType);


                if (Model.Item.Type == FieldType.List)
                {
                    int defaultListElementId = 0;

                    if (int.TryParse(Model.Item.DefaultValue, out defaultListElementId))
                    {
                        Model.ListDefaultValue = customFieldService.GetListElement(defaultListElementId);
                    }
                }
            }
        }

        protected override PageInfo GetPageInfo(FieldViewModel model)
        {
            return new PageInfo
                       {
                           Title =
                               model.Item.Id == 0
                                   ? string.Format("{0} : {1}", this.Resource("Core, Metadata"), this.Resource("Core, New"))
                                   : string.Format("{0},{1}", this.Resource("Core, Metadata"), model.Item.Name.SingleString),
                           Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("Core, Schemas"), "List",
                                                           new {Controller = "Schemas",entity = model.EntityName})
                                        }


                       };
        }

        [RequiresPermission("Edit")]
        public ActionResult ChangeFieldFormat(FormCollection form)
        {
            this.Form = form;

            return RedirectToAction("New", new RouteValueDictionary { { "fieldType", this.Form["fieldType"] }, { "schemaId", this.Form["schemaId"] } });
        }

        /// <summary>
        /// Borra el fichero para los campos de tipo Descargable o Imagen
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [RequiresPermission("")]
        public ActionResult DeleteFile(int id)
        {
            var fieldValue = customFieldService.GetFieldValue(id);

            if (fieldValue != null && fieldValue.Value.IsGuid() &&
                (fieldValue.Field.Type == FieldType.Image || fieldValue.Field.Type == FieldType.File ||
                 fieldValue.Field.Type == FieldType.Flash || fieldValue.Field.Type == FieldType.Video))
            {
                var file = ContentsService.GetFile(new Guid(fieldValue.Value));

                if (file != null)
                {
                    // Borrado físico
                    RepositoryService.DeleteFile(FileRepository.CustomFileRepository, file.Id);

                    // Quitamos dependencias con StaticContent
                    file.FieldValues.Remove(fieldValue);

                    // Borrado lógico
                    ContentsService.DeleteFile(file);
                }

                fieldValue.Value = string.Empty;
                customFieldService.UpdateFieldValue(fieldValue);
            }

            return Json(true);
        }

        protected override void SetListActions()
        {
            var buttonActions = new List<ListAction>
                                    {
                                        new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { schemaId = Model.CurrentSchema != null ? Model.CurrentSchema.Id : 0 })
                                    };

            Model.ButtonActions = buttonActions;

            var dropdownActions = new List<ListAction>();

            if (Model.CurrentSchema != null)
            {
                var action = new ListAction("CreateCopyMultiple", this.Resource("Core, Duplicate"),
                                            new { schemaId = Model.CurrentSchema.Id, entity = Model.EntityName });


                var copyto = new ListAction("CopyTo", this.Resource("Core, CopyTo"));


                dropdownActions.Add(action);
                dropdownActions.Add(copyto);

            }

            Model.DropDownActions = dropdownActions;

        }

        protected override void SetViewActions()
        {
            var buttonActions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Metadata_Edit" }))
            {
                buttonActions.Add(new ListAction("Edit", this.Resource("Core, Edit"),
                                                 new
                                                     {
                                                         Id = Model.Item.Id,
                                                         type = Model.EntityType,
                                                         entity = Model.EntityName,
                                                         sortable = Model.Sortable
                                                     }));
                buttonActions.Add(new ListAction("Delete", this.Resource("Core, Delete"),
                                                 this.Resource("Core, AlertDelete"),
                                                 new
                                                     {
                                                         Id = Model.Item.Id,
                                                         type = Model.EntityType,
                                                         entity = Model.EntityName,
                                                         sortable = Model.Sortable
                                                     }));
            }

            Model.ButtonActions = buttonActions;

            Model.CancelAction = Model.Sortable.ToLower() == "true" ? new ListAction("List",
                                                this.Resource("Core, Cancel"),
                                                new { Controller = "Fields", schemaId = Model.Item.Schema.Id, entity = Model.EntityName, sortable = true, type = Model.EntityType })
                                                :
                                                new ListAction("List",
                                                this.Resource("Core, Cancel"),
                                                new { Controller = "Fields", schemaId = Model.Item.Schema.Id, entity = Model.EntityName });


            if (Model.Item != null && Model.Item.Schema != null)
            {
                //Añadimos la acción relacionada para duplicar el campo.
                var actionsGroup = new List<RelatedActionsGroup>();

                var group = new RelatedActionsGroup { Title = this.Resource("Core, Actions") };

                var createCopyAction = new RelatedAction(this.Resource("Core, Duplicate"),
                                         Url.Action("CreateCopy", "Fields", new { Id = Model.Item.Id, entity = Model.EntityName, schemaId = Model.Item.Schema.Id }),
                                         string.Empty);

                group.RelatedActions = new List<RelatedAction> { createCopyAction };

                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Field_Edit" }))
                {
                    group.RelatedActions.Add(new RelatedAction(this.Resource("Core, ChangeEntity", new object[] { this.Resource("Core, Schema").ToLower() }), this.Url.Action("EditFieldSchema", "Fields", new { area = "Network", Id = Model.Item.Id, entity = Model.EntityName }), string.Empty));
                }

                actionsGroup.Add(group);

                Model.RelatedActions = actionsGroup;
            }




        }

        protected override void SetLeftTabs()
        {

            var leftTabsActions = Model.Sortable.ToLower() == "true" ? new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Schemas",new {Id=Model.CurrentSchema.Id,entity=Model.EntityName, type=Model.EntityType, sorteable=true}),new {Class="tabgrande"},string.Empty)
                                      }
                                      :
                                      new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Schemas",new {Id=Model.CurrentSchema.Id, entity=Model.EntityName}),new {Class="tabgrande"},string.Empty)
                                      };

            Model.LeftTabsActions = leftTabsActions;

        }

        protected override void SetRightTabs()
        {
            var rigthTabsActions = new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("List","Fields",new {Id=Model.CurrentSchema.Id, entity=Model.EntityName}),new {Class="tabgrande selected"},string.Empty)
                                      };

            Model.RigthTabsActions = rigthTabsActions;
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvaliable(string code)
        {
            return Json(!customFieldService.ExistsField(code));
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeNotAvaliable(string code)
        {
            if(!string.IsNullOrWhiteSpace(code))
            {
                return Json(customFieldService.ExistsField(code));
            }
            else
            {
                return Json(true);
            }
        }

        [RequiresPermission("Edit")]
        public ActionResult IsListElementCodeAvaliable(string code, int idElement)
        {
            return Json(IsListElementCodeAviliable(code, idElement));
        }

        private bool IsListElementCodeAviliable(string code, int idElement)
        {
            if (!string.IsNullOrEmpty(code))
            {
                var listElements = customFieldService.FindAllListElements();
                var listElement = listElements.ToList().Find(x => x.Code.Equals(code) && x.Id != idElement);

                return listElement == null;
            }
            
            return false;
        }

        /// <summary>
        /// Obtiene los elementos de la lista hija (si la tiene)
        /// </summary>
        /// <param name="code">Código del elemento padre</param>
        /// <param name="masterListId"></param>
        /// <param name="fieldId"></param>
        /// <returns>Vector JSON de elementos de la lista hija (si tiene)</returns>
        [RequiresPermission("View")]
        public ActionResult GetChildMasterListData(string code, Guid masterListId)
        {
            var result = new List<object>();

            var masterList = customFieldService.GetMasterList(masterListId);

            var childMasterList = masterList.ListElements.Where(x => x.Code == code && x.ChildList != null).FirstOrDefault();

            if (childMasterList != null)
            {
                result.Add(new { Id = childMasterList.ChildList.Id });

                var resultElments = new List<object>();
                foreach (var element in childMasterList.ChildList.ListElements)
                {
                    resultElments.Add(new { reference = element.Code, value = element.Value.SingleString });
                }
                result.Add(new { elements = resultElments });
            }

            return Json(result);
        }

        [RequiresPermission("View")]
        public ActionResult GetChildMasterListData2(string id, string masterListId, string fieldId, string showChildLists)
        {
            var result = new List<object>();

            var masterList = customFieldService.GetMasterList(new Guid(masterListId));

            int intFieldId;

            if (int.TryParse(fieldId, out intFieldId))
            {
                var field = customFieldService.GetField(intFieldId);

                bool show = false;

                if (bool.TryParse(showChildLists, out show))
                {

                    if ((field != null && field.ShowChildLists) || show)
                    {
                        int elementId;
                        if (int.TryParse(id, out elementId))
                        {
                            var childMasterList =
                                masterList.ListElements.Where(x => x.Id == elementId && x.ChildList != null).
                                    FirstOrDefault();

                            var hasElements = false;
                            var chilMasterListId = string.Empty;
                            if (childMasterList != null)
                            {
                                chilMasterListId = childMasterList.ChildList.Id.ToString();
                                hasElements = childMasterList.ChildList.ListElements.Count > 0;
                            }

                            result.Add(new {Id = chilMasterListId});
                            result.Add(new {hasElements = hasElements});

                            return Json(result);
                        }
                    }
                }
            }

            return Json(false);
        }


        [RequiresPermission("View")]
        public ActionResult GetMasterListData(Guid masterListId)
        {
            var masterlist = customFieldService.GetMasterList(masterListId);
            var result = new List<object> { new { Id = masterlist.Id } };

            var resultElments = new List<object>();

            foreach (var element in masterlist.ListElements.OrderBy(x => x.Value.SingleString))
            {
                resultElments.Add(new { reference = element.Code, value = element.Value.SingleString });
            }

            result.Add(new { elements = resultElments });

            return Json(result);

        }


        [RequiresPermission("View")]
        public ActionResult GetChildMasterListId(string masterListId, string reference)
        {
            var result = new List<object>();

            var masterListElement = customFieldService.GetMasterListElementByReferenceAndMasterListId(new Guid(masterListId), reference);

            if (masterListElement == null)
            {
                result.Add(new { hasChildMasterList = false });
            }
            else
            {
                if (masterListElement.ChildList == null)
                {
                    result.Add(new { hasChildMasterList = false });
                }
                else
                {
                    result.Add(new { hasChildMasterList = true, masterListId = masterListElement.ChildList.Id.ToString() });
                }
            }

            return Json(result);
        }

        [RequiresPermission("View")]
        public ActionResult GetChildListData(string code, Guid masterListId)
        {
            var result = new List<object>();
            var masterList = customFieldService.GetMasterList(masterListId);
            var childMasterList =
                masterList.ListElements.Where(x => x.Code == code && x.ChildList != null).FirstOrDefault();

            if (childMasterList != null)
            {
                result.Add(new { Id = childMasterList.ChildList.Id });

                var resultElments = new List<object>();
                foreach (var element in childMasterList.ChildList.ListElements.OrderBy(x => x.Value.SingleString))
                {
                    resultElments.Add(new { reference = element.Code, value = element.Value.SingleString });
                }
                result.Add(new { elements = resultElments });
            }

            return Json(result);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveUp(string id)
        {
            int fieldIdInt;
            if (int.TryParse(id, out fieldIdInt))
            {
                LoadModel(fieldIdInt);

                var previousField = customFieldService.GetPreviousField(Model.Item);

                customFieldService.ChangeEntryPositions(Model.Item, previousField);

                Model.Items = customFieldService.FindFieldsBySection(Model.Item.Schema.Code).OrderBy("Position", false);

                TempData["success"] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid", Model);
        }


        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveDown(string id)
        {
            int fieldIdInt;
            if (int.TryParse(id, out fieldIdInt))
            {
                LoadModel(fieldIdInt);

                var nextField = customFieldService.GetNextField(Model.Item);

                customFieldService.ChangeEntryPositions(Model.Item, nextField);

                Model.Items = customFieldService.FindFieldsBySection(Model.Item.Schema.Code).OrderBy("Position", false);

                TempData["success"] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid", Model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveTop(string id)
        {
            int fieldIdInt;
            if (int.TryParse(id, out fieldIdInt))
            {
                LoadModel(fieldIdInt);

                var oldPosition = Model.Item.Position;

                Model.Item.Position = 1;
                customFieldService.UpdateField(Model.Item);

                // Actualizamos las posiciones de los campos de esa sección
                foreach (var field in Model.Item.Schema.Fields)
                {
                    if (field != Model.Item && field.Position < oldPosition)
                    {
                        field.Position++;
                        customFieldService.UpdateField(field);
                    }
                }

                Model.Items = customFieldService.FindFieldsBySection(Model.Item.Schema.Code).OrderBy("Position", false);

                TempData["success"] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid", Model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveBottom(string id)
        {
            int fieldIdInt;
            if (int.TryParse(id, out fieldIdInt))
            {
                LoadModel(fieldIdInt);

                var lastField = customFieldService.GetLastField(Model.Item);

                var oldPosition = Model.Item.Position;

                Model.Item.Position = lastField.Position;

                foreach (var field in customFieldService.FindAllFields().Where(x => x.Position > oldPosition))
                {
                    if (field != Model.Item)
                    {
                        field.Position--;
                        customFieldService.UpdateField(field);
                    }
                }

                customFieldService.UpdateField(Model.Item);

                Model.Items = customFieldService.FindFieldsBySection(Model.Item.Schema.Code).OrderBy("Position", false);

                TempData["success"] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid", Model);
        }



        private void LoadFormContext(FieldViewModel model)
        {
            model.IsSearchable = FieldProvider.IsSearchableField(Model.Item.Type);

            model.IsCodeEditable = CustomFieldService.IsSchemaCodeEditable();
        }

        [RequiresPermission("Edit")]
        [HttpPost]
        [ValidateInput(true)]
        public ActionResult ChangeFieldSchema(int id, int schemaId)
        {
            LoadModel(id);

            if (Model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Field), id);
            }

            var newSchema=customFieldService.GetSchema(schemaId);

            if (Model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Schema), schemaId);
            }

            customFieldService.ChangeFieldSchema(Model.Item, newSchema);

            return RedirectToAction("List", new { Id = Model.Id,schemaId=newSchema.Id,entity=Model.EntityName });
        }

        [RequiresPermission("Copy")]
        [IsVisible]
        public ActionResult CopyTo(FieldListModel model)
        {

            if (model.Items != null && model.Schema != null)
            {
                foreach (var field in model.Items)
                {
                    CopyField(field, model.Schema);
                }

                TempData["success"] = this.Resource("Messages, CopyOK");

                return RedirectToAction("List", new { entity = model.EntityName, schemaId = model.Schema.Id });
            }


            throw new ResourceNotFoundException("No ha seleccionado un esquema para mostrar los campos.");
        }

        [RequiresPermission("Duplicate")]
        [IsVisible]
        public ActionResult CreateCopyMultiple(FieldListModel model)
        {

            if (model.Items != null && model.Schema != null)
            {
                foreach (var field in model.Items)
                {
                    CopyField(field, model.Schema);
                }

                TempData["success"] = this.Resource("Messages, CopyOK");

                return RedirectToAction("List", new { entity = model.EntityName, schemaId = model.Schema.Id });
            }


            throw new ResourceNotFoundException("No ha seleccionado un esquema para mostrar los campos.");
        }

        [RequiresPermission("Duplicate")]
        [IsVisible]
        public ActionResult CreateCopy(int id)
        {

            this.LoadModel(id);


            if (Model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Field), Model.Id);
            }

            Model.EntityName = Request["entity"];

            Model.Item = CopyField(Model.Item, Model.Item.Schema);

            TempData["success"] = this.Resource("Messages, CopyOK");

            return RedirectToAction("Show", new { Id = Model.Item.Id, entity = Model.EntityName });

        }

        [NonAction]
        private Field CopyField(Field field, Schema schema)
        {
            var copy = CustomFieldService.CreateAndSaveFieldCopy(field, schema);

            return copy;
        }

        [RequiresPermission("Edit")]
        [HttpGet]
        public ActionResult EditFieldSchema(int id,string entity)
        {
            LoadModel(id);

            if (Model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Field), id);
            }

            var schemas = (!string.IsNullOrEmpty(entity)) ? customFieldService.FindSchemasByEntityName(entity) : new List<Schema>();

            Model.Schemas = (schemas.Count > 0) ? schemas.OrderBy(x => x.Position).ToList() : schemas;

            Model.PageInfo = GetChangeFieldSchemaPageInfo(Model);

            return View("ChangeFieldSchema", Model);
        }

        private PageInfo GetChangeFieldSchemaPageInfo(FieldViewModel model)
        {
            return new PageInfo
            {
                Title = string.Format("{0} : {1}", this.Resource("Core, ChangeEntity", new object[] { this.Resource("Core, Schema").ToLower() }), model.Item.Name.SingleString)
            };
        }

        private MvcHtmlString GetHtmlMasterListDefinition(HtmlHelper helper, Field field, string masterListGuid)
        {
            var sb = new StringBuilder();
            var sbFunctions = new StringBuilder();
            MasterListField masterListField = null;
            MasterList masterList = null;
            var listValue = "";

            Guid masterListId;
            Guid.TryParse(masterListGuid, out masterListId);

            if (field == null)
            {
                if (masterListId != null && masterListId != Guid.Empty)
                {
                    masterList = customFieldService.GetMasterList(masterListId);
                }
            }
            else
            {
                masterListField = field as MasterListField;
                if(masterListField != null)
                {
                    masterList = masterListField.MasterList;
                }
                listValue = field.DefaultValue;
            }

            var isNew = Guid.Empty;
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var isOtherUser = !authorizationService.IsAllAccessUser(HttpContext.User);

            if (masterList != null)
            {
                var listlevel = 1;
                var rootReference = string.Empty;
                var scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);
                var urlHelper = new UrlHelper(HttpContext.Request.RequestContext);
                var showChildLists = true;
                var masterListName = "";
                var regFilterAllList = "";

                if (field != null)
                {
                    showChildLists = field.ShowChildLists;

                    masterListName = field.MasterList.Name;

                    if (!string.IsNullOrEmpty(field.MinValue))
                    {
                        var userService = ServiceLocator.Current.GetInstance<IUserService>();
                        var user = userService.GetUser(HttpContext.User.Identity.Name);
                        var fieldUser = user.Content.GetFieldValue(field.MinValue);
                        if (fieldUser != null && !string.IsNullOrEmpty(fieldUser.Value))
                        {
                            regFilterAllList = fieldUser.Value;
                        }
                    }
                }

                sbFunctions.Append("<script src=\"" + urlHelper.Content("~/Content/Javascript/adapting.common.js") + "\"> </script>");
                sbFunctions.Append("<script src=\"" + urlHelper.Content("~/Content/Javascript/adapting.extensions.fields.masterList.js") + "\"> </script>");

                sbFunctions.Append("<script type=\"text/javascript\"> var masterList = adapting.extensions.fields.masterList;");

                var url = GetPath("GetMasterListElementsJson");

                var fieldNameBinder = string.Format("{0}DefaultValue", FieldType.MasterList);

                sb.Append($"<div id=\"container_f{fieldNameBinder}\">");
                sb.Append(helper.Hidden(fieldNameBinder, listValue));

                sbFunctions.Append("$(document).ready(function() {");
                var hasChild = true;
                var splitValues = listValue.Split(',');
                do
                {
                    var reference = "";

                    if (listlevel <= splitValues.Length)
                    {
                        reference = splitValues[listlevel - 1];
                    }

                    if (listlevel == 1)
                    {
                        var fieldName = string.Format("{0}DefaultValue_{1}", FieldType.MasterList, listlevel);

                        var currentListElement = masterList.ListElements.SingleOrDefault(x => x.Id.ToString() == reference);

                        sbFunctions.Append($"masterList.createAutocomplete(\"f{fieldName}\",\"{url}\",\"{regFilterAllList}\",\"{masterList.Code}\",\"{showChildLists}\",{isNew.ToString().ToLower()}, {isOtherUser.ToString().ToLower()});");
                        if (currentListElement == null) hasChild = false;
                        if (currentListElement != null && currentListElement.ChildList == null) hasChild = false;

                        sb.Append(helper.TextBox("f" + fieldName, currentListElement != null ? currentListElement.Value.SingleString : string.Empty, new { placeholder = currentListElement != null ? currentListElement.MasterList.Name : masterListName }));
                        sb.Append(helper.Hidden("f" + fieldName + "_Value", currentListElement != null ? currentListElement.Id.ToString() : string.Empty));
                    }
                    else
                    {
                        var result = masterList.ListElements.SingleOrDefault(x => x.Id.ToString() == rootReference && x.ChildList != null);

                        if (result != null)
                        {
                            var fieldName = string.Format("{0}DefaultValue_{1}", FieldType.MasterList, listlevel);

                            masterList = result.ChildList;

                            var defaultValue = masterList.ListElements.FirstOrDefault(x => x.Id.ToString() == reference);

                            sbFunctions.Append($"masterList.createAutocomplete(\"f{fieldName}\",\"{url}\",\"{regFilterAllList}\",\"{masterList.Code}\",\"{showChildLists}\",{isNew.ToString().ToLower()}, {isOtherUser.ToString().ToLower()});");
                            sb.Append(helper.TextBox("f" + fieldName, defaultValue != null ? defaultValue.Value.SingleString : string.Empty, new { placeholder = defaultValue != null ? defaultValue.MasterList.Name : result.MasterList.Name }));
                            sb.Append(helper.Hidden("f" + fieldName + "_Value", defaultValue != null ? defaultValue.Id.ToString() : string.Empty));
                        }
                        else
                        {
                            hasChild = false;
                        }
                    }

                    rootReference = reference;

                    listlevel++;
                    if (!showChildLists)
                    {
                        hasChild = false;
                    }

                } while (hasChild);

                sb.Append("</div>");
                sbFunctions.Append("});");

            }

            return MvcHtmlString.Create(sbFunctions + "</script>" + sb);
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMasterListDefinitionElements(string id)
        {
            var htmlHelper = GetNewHtmlHelper(this.ControllerContext);
            var result = GetHtmlMasterListDefinition(htmlHelper, null, id);

            return Json(new { error = false, html = result.ToString() });
        }


        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public JsonResult ValidateMetadataAdvanceTextField(string idField, string idContent, string attemptedValue)
        {
            try
            {
                Field field = null;
                if (int.TryParse(idField, out int id))
                {
                    field = customFieldService.GetField(id);
                }
                else
                {
                    field = customFieldService.GetField(idField);
                }
           
                if (field != null)
                {
                    if (ValidarRegex(field.MinValue, attemptedValue))
                    {
                        if (bool.TryParse(field.MaxValue, out bool r) && r)
                        {
                            var query = sendq($"SELECT Top 1 contentId FROM FieldValues  with (nolock) where fieldId={field.Id} and value = '{attemptedValue}'").List<Guid>();
                                if (query.Count >= 1)
                                {
                                    var resulDocCode = ContentsService.GetContent(query.FirstOrDefault());
                                    if (resulDocCode != null && query.FirstOrDefault().ToString() != idContent)
                                        return Json(new { error = true, msg = $"Valor ingresado existente en el documento: {resulDocCode?.Code ?? ""}" });

                                }
                        }
                        
                    }
                    else
                    {
                        return Json(new { error = true, msg = "El campo no cumple con el formato especificado" });
                    }
                }
                else
                {
                    return Json(new { error = true, msg = $"Metadato no encontrado con el id: {idField}" });
                }
            }
            catch(Exception e)
            {
                return Json(new { error = true, msg = $"Se produjo un error al momento de validar, mas informacion del error: {e}" });
            }
            
            return Json(new { error = false, msg = ""});
        }

        private bool ValidarRegex(string exp, string text)
        {
            if (string.IsNullOrEmpty(exp)) return true;
            Regex regex = new Regex(exp);
            if (!regex.IsMatch(text))
            {
                return false;
            }
            return true;
        }

        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public JsonResult CheckDuplicityIntField(string idField, string idContent, string attemptedValue)
        {
            try
            {
                var contentIds = sendq($"SELECT TOP 5 contentId FROM FieldValues  with (nolock) where fieldId={idField} and  value = '{attemptedValue}' and  contentId != '{idContent}'").List<Guid>();
                if(!contentIds.Any())
                {
                    return Json(new { error = false, msg = $"" }, JsonRequestBehavior.AllowGet);
                }

                List<string> codeList = new List<string>();
                foreach (var id in contentIds)
                {
                    var resultCf = ContentsService.GetContent(id);
                    if (resultCf == null)
                        continue;

                    codeList.Add(resultCf.Code);
                }

                if(codeList.Any())
                {
                    codeList.Add("...");
                    return Json(new { error = true, msg = $"El valor ingresado ({attemptedValue}), existe en Expediente(s): {string.Join(", ", codeList)}" },
                                        JsonRequestBehavior.AllowGet
                    );
                }
                else
                {
                    return Json(new { error = false, msg = $"" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception e)
            {
                return Json(new { error = true, msg = $"No se pudo verificar valor existente en expedientes. {e.Message}" }, 
                                JsonRequestBehavior.AllowGet
                );
            }
        }
        private IQuery sendq(string querystring)
        {
            var bf = CreateSession();
            var session = (bf.GetSession());
            IQuery query = session.CreateSQLQuery(querystring);
            return query;
        }
        private BurrowFramework CreateSession()
        {
            var burrowFramework = new BurrowFramework();

            if (!burrowFramework.WorkSpaceIsReady)
            {
                burrowFramework.InitWorkSpace();
            }

            return burrowFramework;
        }

        private HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                        new WebFormView(controllerContext, "View"),
                        new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }

        private static string GetPath(string nameMethod)
        {
            var uri = System.Web.HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            string protocol = url.Split('/')[0];
            string host = url.Split('/')[2];
            string path = url.Split('/')[3];

            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? $"/Core/MasterListElements/{nameMethod}" : $"/{path}/Core/MasterListElements/{nameMethod}";

            return string.Format("{0}//{1}{2}", protocol, host, showPath);
        }
    }
}