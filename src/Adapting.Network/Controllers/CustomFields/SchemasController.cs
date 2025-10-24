using System.IO;
using System.Text;
using Adapting.Core.Contents;
using Adapting.Network.Web.Helpers;

namespace Adapting.Network.Web.Controllers.CustomFields
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Exceptions;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Web.Settings;
    using Network.Models.Contents;
    using System.Web;

    [Area("Network")]
    [ManagesEntity("Metadata")]
    public class SchemasController : CommonController<Schema, int, SchemaListViewModel, SchemaFormViewModel>
    {
        public IContentService ContentsService { get; set; }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvaliable(string code)
        {
            return Json(!CustomFieldService.ExistsSchema(code));
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        //AQUI ES---
        public JsonResult DrawFieldsBySection(int id, string contentId)
        {
            var sb = new StringBuilder();

            var schema = CustomFieldService.GetSchema(id);

            if(schema != null)
            {
                var content = ContentsService.GetContent(new Guid(contentId));

                if(content != null)
                {
                    TextWriter writer = new StringWriter();

                    var helper =
                        new HtmlHelper(
                            new ViewContext(this.ControllerContext,
                                            new WebFormView(this.ControllerContext, "View"),
                                            new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

                    helper.ViewData.Model = new StaticContentFormViewModel()
                                                {
                                                    Item = content,
                                                    Id = content.Id
                                                };
                    var nameschema = schema.Name.SingleString;
                    int.TryParse(schema.NumbersColumns, out int cantidadcolumnas);
                    double metadatos = schema.Fields.Count;
                    int contmetadatos = 0;
                    int columnsnumber = 1;
                    double cantmetadatos = 1;
              

                    if (cantidadcolumnas != 0)
                    {

                        cantmetadatos = metadatos / Convert.ToDouble(cantidadcolumnas);
                        cantmetadatos = (int)Math.Ceiling(cantmetadatos);
                    }
                    else
                    {
                        cantidadcolumnas = 1;
                        cantmetadatos = metadatos;
                    }

                    if (cantidadcolumnas == 1)
                    {
                        var fields = schema.Fields.OrderBy(x => x.Position).ToList();
                        for (int j = 1; j <= cantidadcolumnas; j++)
                        {
                            sb.Append("<tbody style=\"width: 100%;\">");
                            for (int i = 1; i <= cantmetadatos; i++)
                            {
                                if (contmetadatos < fields.Count)
                                {
                                    sb.Append(CustomFieldExtensions.ViewField(helper, schema, fields[contmetadatos], content));
                                    contmetadatos++;
                                }

                            }
                            if (j == cantidadcolumnas)
                            {
                                sb.Append("<tr><td></td><td class=\"tcolumna2\">");
                                sb.Append(string.Format("<a href=\"#inicioanclas\">&uarr; {0}</a></td></tr>",
                                                        helper.Resource("Core, Up")));
                            }
                            sb.Append("</tbody>");
                            columnsnumber++;
                        }
                    }
                    if (cantidadcolumnas == 2)
                    {
                        var fields = schema.Fields.OrderBy(x => x.Position).ToList();
                        for (int j = 1; j <= cantidadcolumnas; j++)
                        {
                            sb.Append("<tbody style=\"width: 50%;\">");
                            for (int i = 1; i <= cantmetadatos; i++)
                            {

                                if (contmetadatos < fields.Count)
                                {
                                    sb.Append(CustomFieldExtensions.ViewField(helper, schema, fields[contmetadatos], content));
                                    contmetadatos++;
                                }

                            }
                            if (j == cantidadcolumnas)
                            {
                                sb.Append("<tr><td></td><td class=\"tcolumna2\">");
                                sb.Append(string.Format("<a href=\"#inicioanclas\">&uarr; {0}</a></td></tr>",
                                                        helper.Resource("Core, Up")));
                            }
                            sb.Append("</tbody>");
                            columnsnumber++;
                        }
                    }

                    if (cantidadcolumnas == 3)
                    {

                        var fields = schema.Fields.OrderBy(x => x.Position).ToList();
                        for (int j = 1; j <= cantidadcolumnas; j++)
                        {
                            sb.Append("<tbody style=\"width: 33%;\">");
                            for (int i = 1; i <= cantmetadatos; i++)
                            {
                                if (contmetadatos < fields.Count)
                                {
                                    sb.Append(CustomFieldExtensions.ViewField(helper, schema, fields[contmetadatos], content));
                                    contmetadatos++;
                                }
                            }
                            if (j == cantidadcolumnas)
                            {
                                sb.Append("<tr><td></td><td class=\"tcolumna2\">");
                                sb.Append(string.Format("<a href=\"#inicioanclas\">&uarr; {0}</a></td></tr>",
                                                        helper.Resource("Core, Up")));
                            }
                            sb.Append("</tbody>");
                            columnsnumber++;
                        }
                    }
                }
            }

            return Json(new { data = sb.ToString()});
        }


        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DrawFieldsBySectionFeatured(int id, string contentId)
        {
            var result = "No se ha podido cargar los datos";

            var schema = CustomFieldService.GetSchema(id);

            if (schema != null)
            {
                var content = ContentsService.GetContent(new Guid(contentId));

                if (content != null)
                {
                    result = "";

                    TextWriter writer = new StringWriter();

                    var helper =
                        new HtmlHelper(
                            new ViewContext(this.ControllerContext,
                                            new WebFormView(this.ControllerContext, "View"),
                                            new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

                    helper.ViewData.Model = new StaticContentFormViewModel()
                    {
                        Item = content,
                        Id = content.Id
                    };

                    var featuredFields = schema.Fields.Where(x => x.Featured && x.Type != FieldType.SigninContent && x.Type != FieldType.SignToken && x.Type != FieldType.SignPdf).OrderBy(x => x.Position);
                    foreach (Field field in featuredFields)
                    {
                        //CustomFieldExtensions.ViewField(helper, schema, field, null);
                        //Comprobamos si el usuario tiene el rol necesario para ver el campo o es algún administrador
                        result += CustomFieldExtensions.ViewField(helper, schema, field, content);
                    }

                    result += "<tr><td></td><td class=\"tcolumna2\">";
                    result += string.Format("<a href=\"#inicioanclas\">&uarr; {0}</a></td></tr>",
                                            helper.Resource("Core, Up"));
                }
            }

            return Json(new { data = result });
        }

        private void VerifyAndReOrder(IEnumerable<Schema> schemas)
        {
            //aqui
            var currentPosition = 1;
            bool reorder = false;
            foreach (var schema in schemas.OrderBy(x => x.Position))
            {
                if (!reorder)
                {
                    if (schema.Position != currentPosition)
                    {
                        schema.Position = currentPosition;
                        reorder = true;
                    }
                }
                else
                {
                    schema.Position = currentPosition;
                }
                currentPosition++;
            }
        }

        protected override void OnList(SchemaListViewModel model)
        {
            if (string.IsNullOrEmpty(model.ListInfo.SortColumn))
            {
                model.ListInfo.SortColumn = "Position";
                model.ListInfo.SortAscending = false;
            }

            model.EntityName = Request.Params["entity"] ?? string.Empty;

            if (!string.IsNullOrEmpty(model.EntityName) && model.EntityName != "none")
            {
                model.Items = CustomFieldService.FindSchemasByEntityName(model.EntityName).OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending).ToList();
                VerifyAndReOrder(model.Items);
            }
            else
            {
                model.Items = new List<Schema>();
                var entityTranslations = new Dictionary<string, string>();
                foreach (var entity in CustomFieldService.FindAllTypesOfEntities())
                {
                    entityTranslations.Add(entity, this.Resource("Core, " + entity));
                }
                model.Entities = new SelectList(entityTranslations.OrderBy("Value"), "Key", "Value", model.EntityName);
            }

            model.Items = model.Items.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);
        }

        protected override void OnNew(SchemaFormViewModel model)
        {
            model.Item = new Schema { Code = CustomFieldService.GenerateSchemaCode() };
        }

        protected override IList<RelatedAction> GetListRightTabs(SchemaListViewModel model)
        {
            var filter = model.Filter as SchemaFilter;
            var relatedActionList = new List<RelatedAction>();

            if (filter != null && filter.SortableList && filter.EntityType != null)
            {
                switch (model.EntityName)
                {
                    case "CaseFolder":
                        relatedActionList.Add(
                        new RelatedAction(this.Resource("Document, Structure"),
                                          this.Url.Action("List", "CaseFolderElements",
                                                          new { CaseFolderTypeId = filter.EntityType.Id }), string.Empty));

                        relatedActionList.Add(new RelatedAction(this.Resource("Core, MetadataSchemas"),
                                          this.Url.Action("List", "Schemas"), new { Class = "selected" }, string.Empty));
                        break;
                    default:
                        relatedActionList.Add(new RelatedAction(this.Resource("Core, MetadataSchemas"),
                                         this.Url.Action("List", "Schemas"), new { Class = "tabgrande selected" }, string.Empty));

                        break;
                }
            }

            return relatedActionList;
        }

        protected override IList<RelatedAction> GetListLeftTabs(SchemaListViewModel model)
        {
            var filter = model.Filter as SchemaFilter;

            var relatedActionList = new List<RelatedAction>();

            if (filter != null && filter.SortableList && filter.EntityType != null)
            {
                switch (model.EntityName)
                {
                    case "CaseFolder":
                        relatedActionList.Add(new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show", string.Format("{0}Types", model.EntityName), new { Id = filter.EntityType.Id }), string.Empty));
                        break;
                    default:
                        relatedActionList.Add(new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show", string.Format("{0}Types", model.EntityName), new { Id = filter.EntityType.Id }), new { Class = "tabgrande" }, string.Empty));
                        break;
                }
            }

            return relatedActionList;
        }
        //MUESTRA TODOS LOS ESQUEMAS EXISTENTES
        protected override ActionResult GetListResult(SchemaListViewModel model)
        {
            var filter = model.Filter as SchemaFilter;

            if (filter != null && filter.SortableList && filter.EntityType != null)
            {
                var pageInfo = new PageInfo
                                   {

                                       Title = this.Resource("Core, Type") + "," + filter.EntityType.Name
                                   };


                model.PageInfo = pageInfo;

                model.Items = model.Items.OrderBy("Position", false);

                model.ButtonActions = new List<ListAction>
                                          {
                                              new ListAction("MultipleRemove", this.Resource("Core, RemoveEntity", this.Resource("Core, MetadataSchema")), new { entity = model.EntityName, typeId = filter.EntityType.Id})
                                          };

                model.DropDownActions = new List<ListAction>();

                model.CancelAction = new ListAction("List", this.Resource("Core, BackToList"), new { Controller = "DocumentTypes" });

                foreach (var item in model.Items)
                {
                    model.selectedIds += item.Id + ",";
                }

                return View("SortableList", model);
            }

            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id", "Fields" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id" };

                return new XmlResult<Schema>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Schemas")},
                                             {"Types", this.Resource("Core, EntityTypes")},
                                             {"Code", this.Resource("Core, Code")}
                                         };

                return new PdfResult(model.Items, "Listado de esquemas", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"Types", this.Resource("Core, Types")}                                                  
                                            };

                return new PrintPreviewResult(model.Items, "Listado de esquemas", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        protected override Schema LoadItem(SchemaFormViewModel model)
        {
            return CustomFieldService.GetSchema(model.Id);
        }

        protected override void LoadFormModelData(SchemaFormViewModel model)
        {
            model.IsCodeEditable = CustomFieldService.IsSchemaCodeEditable();
           
            model.EntityName = Request.Params["entity"] ?? string.Empty;
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }


        protected override bool OnMultipleDelete(SchemaListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    CustomFieldService.DeleteSchema(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleRemove()
        {
            if (!RouteParams.ContainsKey("entity"))
            {
                RouteParams.Add("entity", Request.Params["entity"]);
            }

            var typeId = Request.Params["typeId"];
            if (!RouteParams.ContainsKey("type"))
            {
                RouteParams.Add("type", typeId);
            }

            if (!RouteParams.ContainsKey("sortable"))
            {
                RouteParams.Add("sortable", "true");
            }

            if (typeId.IsGuid())
            {
                var guidTypeId = new Guid(typeId);
                var type = CustomFieldService.GetEntityType(guidTypeId);

                var selectedSchemas = new List<Schema>();

                selectedSchemas.BindCheckBoxList("Ids_Check", ValueProvider, x => CustomFieldService.GetSchema(x), this);

                foreach (var selected in selectedSchemas)
                {

                    type.Schemas.Remove(selected);

                    // Reordenamos los esquemas del expediente
                    foreach (var schema in type.Schemas)
                    {
                        if (schema.Position > selected.Position)
                        {
                            schema.Position--;
                            CustomFieldService.UpdateSchema(schema);
                        }
                    }
                }

                CustomFieldService.UpdateEntityType(type);

                // TODO :: reordenar las secciones
            }

            TempData["success"] = this.Resource("Messages, DeleteOK");

            return RedirectToAction("List", RouteParams);
        }

        protected override void OnEdit(SchemaFormViewModel model)
        {
        }

        protected override void OnSave(SchemaFormViewModel model, Schema item)
        {
            LoadFormModelData(model);
            item.StatesWithoutEdition = Request.Params["statesWithoutEdition"] ?? string.Empty;

            if (model.IsNew())
            {
                item.Position = CustomFieldService.FindSchemasByEntityName(item.Entity).Count + 1;
            }

            CustomFieldService.SaveSchema(item);
        }


        protected override void OnDelete(SchemaFormViewModel model, Schema schema)
        {

            try
            {
                CustomFieldService.DeleteSchema(schema);
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(SchemaFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(SchemaFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Metadata_Edit" }))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id, entity = model.Item.Entity }));
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id, entity = model.Item.Entity }));
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(SchemaFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, BackToList"),
                                  new
                                      {
                                          entity = model.EntityName
                                      });

        }

        protected override IList<RelatedAction> GetFormRightTabs(SchemaFormViewModel model)
        {
            return new List<RelatedAction>{
                                              new RelatedAction(this.Resource("Core, Metadatas"),this.Url.Action("List","Fields", new {schemaId=model.Item.Id, entity=model.EntityName}),new {Class="tabgrande"}, string.Empty)
                                          };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(SchemaFormViewModel model)
        {
            var formLeftTabs = new List<RelatedAction>
                                            {
                                                new RelatedAction(this.Resource("Core, BasicData"),this.Url.Action("Show","Schemas", new {schemaId=model.Item.Id}),new {Class="tabgrande selected"}, string.Empty)
                                            };
            return formLeftTabs;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(SchemaFormViewModel model)
        {


            if (model.Item == null)
            {
                return new List<RelatedActionsGroup>();
            }

            var actionsGroup = new List<RelatedActionsGroup>();

            var group = new RelatedActionsGroup { Title = this.Resource("Core, Actions") };

            var createCopyAction = new RelatedAction(this.Resource("Core, Duplicate"),
                                                     Url.Action("CreateCopy", "Schemas", new { Id = model.Item.Id, entity = model.Item.Entity }),
                                                     string.Empty);

            group.RelatedActions = new List<RelatedAction> { createCopyAction };

            actionsGroup.Add(group);

            return actionsGroup;

        }


        protected override IViewFilter<Schema> BindFilter()
        {
            var filter = new SchemaFilter();

            UpdateModel(filter);

            filter.EntityName = Request.Params["entity"] ?? string.Empty;

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                                    {
                                        new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                                    };
        }

        protected override IList<ListAction> GetDropDownActions()
        {

            var actions = new List<ListAction>();

            var entity = Request.Params["entity"] ?? string.Empty;

            if (!string.IsNullOrEmpty(entity))
            {
                var copyAction = new ListAction("CreateCopyMultiple", this.Resource("Core, Duplicate"),
                                this.Resource("Message, SchemaCopyWarning"), new { entity = entity });

                actions.Add(copyAction);

            }

            return actions;
        }

        protected override PageInfo GetPageInfo(SchemaFormViewModel model)
        {
            return new PageInfo
                       {
                           Title =
                               model.IsNew()
                                   ? string.Format("{0} : {1}", this.Resource("Core, Schema"), this.Resource("Core, New"))
                                   : this.Resource("Core, Schema") + "," + model.Item.Name.SingleString,
                           Header = this.Resource("Core, Network"),
                           SubHeader = this.Resource("Core, Schemas")
                       };
        }

        protected override PageInfo GetListPageInfo(SchemaListViewModel model)
        {
            return new PageInfo
                       {

                           Title = string.Format("{0},{1}",
                                                 this.Resource("Core, List"),
                                                 model.EntityName == "none"
                                                     ? string.Empty
                                                     : string.Format("{0} {1}", this.Resource("Core, Schemas"), this.Resource("Core, " + model.EntityName)))

                       };
        }

        [RequiresPermission("Duplicate")]
        [IsVisible]
        public ActionResult CreateCopyMultiple(SchemaListViewModel model)
        {
            foreach (var schema in model.Items)
            {
                CopySchema(schema);
            }

            TempData["success"] = this.Resource("Messages, CopyOK");

            return RedirectToAction("List", new { entity = model.EntityName });

        }

        [RequiresPermission("Duplicate")]
        [IsVisible]
        public ActionResult CreateCopy(SchemaFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Schema), model.Id);
            }

            model.Item = CopySchema(model.Item);

            TempData["success"] = this.Resource("Messages, CopyOK");

            return RedirectToAction("Show", new { Id = model.Item.Id });

        }

        [NonAction]
        private Schema CopySchema(Schema schema)
        {
            var copy = CustomFieldService.CreateAndSaveSchemaCopy(schema);

            return copy;
        }

        /// <summary>
        /// Muestra el popup de schemas
        /// </summary>
        /// <returns></returns> 
        [RequiresPermission("View")]
        public ActionResult ShowSchemasPopup(SchemasPopupViewModel model, ListInfo listInfo)
        {
            model.ListInfo = listInfo;
            model.ListInfo.SetDefaults("Name", false);

            if (!string.IsNullOrEmpty(model.Entity))
            {
                model.All = CustomFieldService.FindSchemasByEntityName(model.Entity).OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending).ToList();

            }

            if (model.EntityTypeId.IsGuid())
            {
                var entityType = CustomFieldService.GetEntityType(new Guid(model.EntityTypeId));

                model.All = CustomFieldService.FindSchemasByEntityName(entityType.Entity).OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending).ToList();
                model.All = model.All.Except(CustomFieldService.FindAllSchemas(entityType));

            }

            model.Filter = BindFilter();

            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.All = model.Filter.Apply(model.All).ToList();
                    }
                }
                else
                {
                    TempData["error"] = this.Resource("Messages, FilterError");
                }
            }

            if (model.SinglePopup)
            {
                return View("PopupSingleSchema", model);
            }

            return View("SchemasPopup", model);
        }


        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveUp(SchemaListViewModel model)
        {
            var item = CustomFieldService.GetSchema(model.Id);

            var previusElement = CustomFieldService.GetPreviousSchema(item);

            CustomFieldService.ToggleSchemaElementPosition(item, previusElement);

            model.Items = CustomFieldService.FindSchemasByEntityName(item.Entity).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveDown(SchemaListViewModel model)
        {
            var item = CustomFieldService.GetSchema(model.Id);

            var nextElement = CustomFieldService.GetNextSchema(item);

            CustomFieldService.ToggleSchemaElementPosition(item, nextElement);

            model.Items = CustomFieldService.FindSchemasByEntityName(item.Entity).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveTop(SchemaListViewModel model)
        {
            var item = CustomFieldService.GetSchema(model.Id);

            var firstElement = CustomFieldService.GetFirstSchema(item);

            CustomFieldService.ToggleSchemaElementPosition(item, firstElement);

            model.Items = CustomFieldService.FindSchemasByEntityName(item.Entity).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveBottom(SchemaListViewModel model)
        {
            var item = CustomFieldService.GetSchema(model.Id);

            var lastElement = CustomFieldService.GetLastSchema(item);

            CustomFieldService.ToggleSchemaElementPosition(item, lastElement);

            model.Items = CustomFieldService.FindSchemasByEntityName(item.Entity).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult Grid(SchemaListViewModel model)
        {
            OnList(model);

            return View("Grid", model);
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetEntityTypesInfo(string Id)
        {
            Schema item = null;
            if (!string.IsNullOrEmpty(Id))
            {
                item = int.TryParse(Id, out var idInt) ? CustomFieldService.GetSchema(idInt) : CustomFieldService.GetSchema(Id);
            }

            if (item == null) return Json(new { error = true, reason = "Schema no found" });

            StringBuilder result1 = new StringBuilder("<div id=\"tooltipsterdiv\" style=\"height: 200px; overflow-y: scroll;\"><table><tbody><caption style=\"background: none;border: none;\">" + this.Resource("Core, EntityTypes") + "</caption>");
            const string formatDivs = "<tr><td class=\"tcolumna2\"><strong>(<a href=\"{1}\" target=\"_blank\">{0}</a>) - {2}</strong></td></tr>";
            foreach (var type in item.Types)
            {
                result1.AppendLine(string.Format(formatDivs, type.Code, GetEntityTypeLink(type), HttpUtility.HtmlEncode(type.Name.SingleString)));
                result1.AppendLine("</br>");
            }
            result1.AppendLine("</tbody></table></div>");

            return Json(new { error = false, reason = result1.ToString() });
        }

        private string GetEntityTypeLink(EntityTypeBase entityType)
        {
            if (entityType == null) return "#";
            
            switch (entityType.Entity.ToLower())
            {
                case "folder":
                    return Url.Action("Show", "FolderTypes", new { area = "Document", id = entityType.Id });
                    
                case "container":
                    return Url.Action("Show", "ContainerTypes", new { area = "Archivo", id = entityType.Id });
                    
                case "document":
                    return Url.Action("Show", "DocumentTypes", new { area = "Document", id = entityType.Id });
                    
                case "casefolder":
                    return Url.Action("Show", "CaseFolderTypes", new { area = "Document", id = entityType.Id });
                    
                case "article":
                    return Url.Action("Show", "ArticleTypes", new { area = "News", id = entityType.Id });
                    
                case "organization":
                    return Url.Action("Show", "OrganizationTypes", new { id = entityType.Id });
                    
                case "webpage":
                    return Url.Action("Show", "WebPageTypes", new { area = "News", id = entityType.Id });
                    
                case "service":
                    return Url.Action("Show", "ServiceTypes", new { area = "Archivo", id = entityType.Id });
                    
                case "user":
                    return Url.Action("Show", "UserTypes", new { id = entityType.Id });
                    
            }
            return "#";
        }
    }
}
