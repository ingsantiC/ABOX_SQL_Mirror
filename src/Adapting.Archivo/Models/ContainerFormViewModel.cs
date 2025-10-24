using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Common.Util;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Models
{
    public class ContainerFormViewModel : FormViewModel<Container, Guid>
    {
        public override bool IsNew()
        {
            return (Id == Guid.Empty && (Code == Guid.Empty.ToString() || string.IsNullOrEmpty(Code)));
        }

        public IList<Container> Containers { get; set; }
        public IList<Container> RootContainer { get; set; }
        public IList<Container> SelectedPathContainer { get; set; }
        public Func<Container, bool> ExcludeContainers { get; set; }
        public IList<Container> UnlinkedContainers { get; set; }
        public string ContainerHierarchy { get; set; }
        public IList<ContainerType> AllContainerTypes { get; set; }
        public Dictionary<string, string> AllAlmacenes { get; set; } 
        public Container SelectedContainer { get; set; }
        public bool NewMode { get; set; }
        public bool CopyMode { get; set; }
        public bool MoveMode { get; set; }
        public bool ArchiveMode { get; set; }
        public bool LoadFullMode { get; set; }
        public string[] Cultures { get; set; }
        public bool IsCodeEditable { get; set; }
        public string Organization { get; set; }
        public bool IsMetadato { get; set; }
        public string LabelName { get; set; }
        public IDictionary<int, string> Digitos { get; set; }
        public int Digito { get; set; }
        public string Separador { get; set; }
        public string GeneratedCode { get; set; }
        /// <summary>
        /// Indica si se ha enviado el form con Guardar y Continuar
        /// </summary>
        public bool SaveAndContinue { get; set; }
        /// <summary>
        /// Propiedad para agregar el prefijo del nombre en el alta masiva de contenedores
        /// </summary>
        public string PrefixName { get; set; }

        /// <summary>
        /// Propiedad para agregar el prefijo del código en el alta masiva de contenedores
        /// </summary>
        public string PrefixCode { get; set; }
        public int Capacity { get; set; }
        public string Prefix { get; set; }
        public ContainerType EntityType { get; set; }
        public string Almacen { get; set; }

        public List<ArchiveViewerEntity> ResultContents { get; set; }
        public ListInfo StaticPageInfo { get; set; }
        public string OcupationElem { get; set; }
        public string AvailableElem { get; set; }
        public string CapacityElem { get; set; }
        public string OcupationML { get; set; }
        public string AvailableML { get; set; }
        public string CapacityML { get; set; }
        public string RegistrationDate { get; set; }
        public  IList<SelectListItem> TypeBox { get; set; }
        public string SelectBox { get; set; }


        public override void UpdateItem(Container item)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            item.Title = Item.Title;
            item.Code = Item.Code;
            if (Item.Parent != null)
            {
                item.EntityType = Item.EntityType;
                if (item.Parent != null && item.Parent != Item.Parent)
                {
                    switch (Item.EntityType.Code)
                    {
                        case "05":
                            archivoService.RestarJerarquia(item.Parent, item.NDocs, item.NFolios, 1, item.NFolders);
                            archivoService.SumarJerarquia(Item.Parent, item.NDocs, item.NFolios, 1, item.NFolders);
                            break;
                        case "06":
                            archivoService.RestarJerarquia(item.Parent, item.NDocs, item.NFolios, 0, 1);
                            archivoService.SumarJerarquia(Item.Parent, item.NDocs, item.NFolios, 0, 1);
                            break;
                        default:
                            archivoService.RestarJerarquia(item.Parent, item.NDocs, item.NFolios, item.NCajas, item.NFolders);
                            archivoService.SumarJerarquia(Item.Parent, item.NDocs, item.NFolios, item.NCajas, item.NFolders);
                            break;
                    }
                }
                item.Parent = Item.Parent;
                item.ParentContainer = Item.Parent;
            }
            item.Description = Item.Description;
            item.DateModified = DateTime.Now.ToUniversalTime();
            item.Organizations = Item.Organizations;
            item.CapacityElem = Item.CapacityElem;
            item.OcupationElem = Item.OcupationElem;
            item.AvailableElem = Item.AvailableElem;
            item.CapacityML = Item.CapacityML;
            item.OcupationML = Item.OcupationML;
            item.AvailableML = Item.AvailableML;
            item.SelectBox = Item.SelectBox;
            item.RegistrationDate = Item.RegistrationDate;
            // Solo permito cambiar la condición de protegido al super o partner
            if (HttpContext.Current != null && (HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)))
            {
                item.IsProtected = Item.IsProtected;
            }
            // Metadatos (añadimos los de tipo fichero que no se han actualizado)
            foreach (var fieldValue in item.FieldValues)
            {
                if ((fieldValue.Field.Type == FieldType.File || fieldValue.Field.Type == FieldType.Flash || fieldValue.Field.Type == FieldType.Image || fieldValue.Field.Type == FieldType.Video) && !Item.FieldValues.Contains(fieldValue))
                {
                    Item.FieldValues.Add(fieldValue);
                }
            }
            if (Item.Parent!=null)
            {
                var entityTypeParent = (ContainerType)item.Parent.EntityType;
                var entityType = (ContainerType)item.EntityType;
                Field field = customFieldService.GetField("Cod.Archivo.Almacen");
                var almacenParentContainer =Item.Parent.GetFieldValue("Cod.Archivo.Almacen");
                var almacenContainer = Item.GetFieldValue("Cod.Archivo.Almacen");
                var almacenPastContainer = item.GetFieldValue("Cod.Archivo.Almacen");

                if (entityTypeParent.AllowsDocuments && entityType.AllowsDocuments)
                {
                    if (!almacenParentContainer.Value.Equals(almacenContainer.Value))
                    {
                        Item.SetFieldValue(field, almacenParentContainer.Value);
                        if (Item.Code.StartsWith("F."))
                        {
                            var expediente = documentService.GetCaseFolder(Item.Code.Substring(2));
                            if (expediente != null)
                            {
                                expediente.SetFieldValue(customFieldService.GetField("Exp.UbicFisica.Almacen"), archivoService.GetAlmacenParaExpediente(almacenParentContainer.Value));
                                expediente.SetFieldValue(customFieldService.GetField("Exp.UbicFisica.SignaturaCaja"), Item.Code);
                            }
                        }
                      if(!IsNew()) archivoService.ActualizarAlmacenEnHijos(item, almacenParentContainer.Value, archivoService.GetAlmacenParaExpediente(almacenParentContainer.Value));
                    }
                }
                else
                {
                    if (almacenPastContainer!= null && almacenContainer != null && !almacenPastContainer.Value.Equals(almacenContainer.Value))
                    {
                        Item.SetFieldValue(field, almacenContainer.Value);

                      if (!IsNew()) archivoService.ActualizarAlmacenEnHijos(item, almacenContainer.Value, archivoService.GetAlmacenParaExpediente(almacenContainer.Value));
                    }
                }
                item.FieldValues = Item.FieldValues;
            }
        }

        public override void Validate(Controller controller)
        {

            base.Validate(controller);
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            bool error = false;
            if (IsNew())
            {
                if (archivoService.GetContainer(Item.Code) != null)
                {
                    controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                    error = true;
                }
            }
            else
            {
                var archivo = archivoService.GetContainer(Item.Code);
                if (archivo != null && archivo.Id != Id)
                {
                    controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                    error = true;
                }
            }

            if (Item.EntityType != null)
            {
                var entity = ((ContainerType)Item.EntityType).AllowsDocuments;
                if (Item.Parent != null)
                {
                    if (archivoService.GetCapacidadContenedoresRestante(Item.Parent) <= 0)
                    {
                        controller.ModelState.AddModelError("parentContainer", controller.Resource("Archivo, ContainerFull"));
                        error = true;
                    }
                    Field field = customFieldService.GetField("Cod.Archivo.Almacen");
                    var entityParent = ((ContainerType)Item.Parent.EntityType).AllowsDocuments;
                    if (!entityParent && entity && Item.Metadata[field].Value.Equals(string.Empty))
                    {
                        controller.ModelState.AddModelError("field" + field.Id + "_" + field.Schema.Id, controller.Resource("Archivo, AlmacenEmpty"));
                        error = true;
                    }

                    var almacenCurrentContainer = Item.GetFieldValue("Cod.Archivo.Almacen");
                    var almacenParentContainer = Item.Parent.GetFieldValue("Cod.Archivo.Almacen");

                    if (!(almacenParentContainer == null || almacenCurrentContainer == null || almacenParentContainer.Value == almacenCurrentContainer.Value))
                    {
                        //Ya no se validará el almacén, simplemente siempre se heredará del padre.
                        controller.TempData[MessageType.Warning] = "El almacén era diferente al padre, por esto se actualizará";
                    }

                    if (Item.Parent.EntityType.Code.CompareTo(Item.EntityType.Code) >= 0 && !Item.Parent.EntityType.Code.Equals("RootContainerType"))
                    {
                        controller.ModelState.AddModelError("hContainerId", "Jerarquía Inválida");
                        error = true;
                    }

                    var entityType = (ContainerType)Item.EntityType;
                    if (entityType.AllowsDocuments)
                    {
                        if (!((ContainerType)Item.Parent.EntityType).AllowsDocuments)
                            if (Item.Organizations == null)
                            {
                                controller.ModelState.AddModelError("hOrganizations", "Organización Inválida");
                                error = true;
                            }
                    }

                }
            }
            //----------------------------------------------------------------------------------------------------------------------------------------------------------------------
            if (IsNew())
            {
                if (((ContainerType)this.Item.EntityType).Name.SingleString.ToLower() == "caja")
                {
                    if (this.SelectBox == "0" || string.IsNullOrEmpty(this.SelectBox))
                    {
                        controller.ModelState.AddModelError("MasterListTypeofBox", "Por favor seleccionar un tipo de caja ");
                        error = true;
                    }
                    double OcupationBrother = 0;
                    var BrotherContainer = this.Item.Parent.Children;
                    if (((ContainerType)this.Item.Parent.EntityType).LinearMeters)
                    {
                        foreach(var Brother in BrotherContainer)
                        {
                            OcupationBrother += Brother.CapacityML;
                        }
                        OcupationBrother += double.Parse(this.SelectBox, CultureInfo.InvariantCulture) / 100;
                        if (OcupationBrother > this.Item.Parent.CapacityML)
                        {
                            controller.ModelState.AddModelError(string.Empty, "La capacidad del contenedor supera la del padre");
                            error = true;
                        }
                        if (!error)
                        {
                            this.Item.Parent.OcupationML = OcupationBrother;
                            this.Item.Parent.AvailableML = this.Item.Parent.CapacityML - this.Item.Parent.OcupationML;
                            this.Item.CapacityML = double.Parse(this.SelectBox, CultureInfo.InvariantCulture) / 100;
                            this.Item.Parent.RegistrationDate = DateTime.Now.ToString();
                            this.Item.AvailableML = this.Item.CapacityML - this.Item.OcupationML;
                        } 
                    }
                    else
                    {
                        if (this.Item.Parent.OcupationElem+1 > this.Item.Parent.CapacityElem)
                        {
                            controller.ModelState.AddModelError(string.Empty, "La capacidad del contenedor supera la del padre");
                            error = true;
                        }
                        if (!error)
                        {
                            this.Item.Parent.OcupationElem += 1;
                            this.Item.Parent.AvailableElem = this.Item.Parent.CapacityElem - this.Item.Parent.OcupationElem;
                            this.Item.Parent.RegistrationDate = DateTime.Now.ToString();
                            this.Item.CapacityML = double.Parse(this.SelectBox, CultureInfo.InvariantCulture) / 100;
                            this.Item.AvailableML = this.Item.CapacityML - this.Item.OcupationML;
                        }
                    }
                }
                else if(((ContainerType)this.Item.EntityType).LinearMeters)
                {
                    if (this.Item.CapacityML==0)
                    {
                        this.Item.CapacityML = ((ContainerType)this.Item.EntityType).CapacityContainer;
                    }
                    var BrotherContainer = this.Item.Parent.Children;
                    if (((ContainerType)this.Item.Parent.EntityType).LinearMeters)
                    {
                        double OcupationBrother = 0;
                        foreach (var Brother in BrotherContainer)
                        {
                            OcupationBrother += Brother.CapacityML;
                        }
                        OcupationBrother += this.Item.CapacityML;
                        if (OcupationBrother > this.Item.Parent.CapacityML)
                        {
                            controller.ModelState.AddModelError(string.Empty, "La capacidad del contenedor supera la del padre");
                            error = true;
                        }
                        else
                        {
                            if (!error)
                            {
                                this.Item.Parent.OcupationML = OcupationBrother;
                                this.Item.Parent.AvailableML = this.Item.Parent.CapacityML - this.Item.Parent.OcupationML;
                                this.Item.Parent.RegistrationDate = DateTime.Now.ToString();
                                this.Item.OcupationML = 0;
                                this.Item.AvailableML = this.Item.CapacityML - this.Item.OcupationML;
                            }
                        }
                    }
                    else
                    {

                        if (BrotherContainer.Count+1 > this.Item.Parent.CapacityElem)
                        {
                            controller.ModelState.AddModelError(string.Empty, "La capacidad del contenedor supera la del padre");
                            error = true;
                        }
                        else
                        {
                            if (!error)
                            {
                                this.Item.OcupationML = 0;
                                this.Item.AvailableML= this.Item.CapacityML - this.Item.OcupationML;
                                this.Item.Parent.OcupationElem = BrotherContainer.Count + 1;
                                this.Item.Parent.AvailableElem = this.Item.Parent.CapacityElem - this.Item.Parent.OcupationElem;
                                this.Item.Parent.RegistrationDate = DateTime.Now.ToString();
                            }
                        }
                    }
                }
                else
                {
                    if (((ContainerType)this.Item.Parent.EntityType).Name.SingleString.ToLower().Contains("raíz"))//TypeContainer.ToLower().Contains("bodega"))
                    {
                        if (this.Item.CapacityElem == 0)
                        {
                            this.Item.CapacityElem = ((ContainerType)this.Item.EntityType).CapacityContainer;
                        }
                        this.Item.OcupationElem = 0;
                        this.Item.AvailableElem = this.Item.CapacityElem - this.Item.OcupationElem;
                        this.Item.Parent.RegistrationDate = DateTime.Now.ToString();
                    }
                    else
                    {
                        var BrotherContainer = this.Item.Parent.Children.Count+1;
                        if (this.Item.CapacityElem == 0)
                        {
                            this.Item.CapacityElem = ((ContainerType)this.Item.EntityType).CapacityContainer;
                        }
                        if (BrotherContainer> this.Item.Parent.CapacityElem)
                        {
                            controller.ModelState.AddModelError(string.Empty, "La capacidad del contenedor supera la del padre");
                            error = true;
                        }
                        else
                        {
                            if (!error)
                            {
                                this.Item.OcupationElem = 0;
                                this.Item.AvailableElem = this.Item.CapacityElem - this.Item.OcupationElem;
                                this.Item.Parent.OcupationElem = BrotherContainer;
                                this.Item.Parent.AvailableElem = this.Item.Parent.CapacityElem - this.Item.Parent.OcupationElem;
                                this.Item.Parent.RegistrationDate = DateTime.Now.ToString();
                            }
                        }
                    }
                }
            }
            else
            {
                var Container = archivoService.GetContainer(this.Item.Code);
                if (Container == null)
                {
                    controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                    error = true;
                }
                else
                {
                    if (((ContainerType)Container.EntityType).Name.SingleString.ToLower() == "caja")
                    {
                        if (this.SelectBox == "0" || string.IsNullOrEmpty(this.SelectBox))
                        {
                            controller.ModelState.AddModelError("MasterListTypeofBox", "Por favor seleccionar un tipo de caja ");
                            error = true;
                        }
                        var newbox = double.Parse(this.SelectBox, CultureInfo.InvariantCulture) / 100;
                        if ((Container.Parent.OcupationML - Container.CapacityML) + newbox > Container.Parent.CapacityML)
                        {
                            controller.ModelState.AddModelError(string.Empty, "La capacidad del contenedor supera la del padre");
                            error = true;
                        }
                        if (!error)
                        {
                            Container.Parent.OcupationML = (Container.Parent.OcupationML-Container.CapacityML) + newbox;
                            Container.Parent.AvailableML = (Container.Parent.CapacityML - Container.Parent.OcupationML);
                            Container.CapacityML = newbox;
                            Container.AvailableML = Container.CapacityML - Container.OcupationML;
                        }
                        
                    }else if (((ContainerType)Container.EntityType).LinearMeters)
                    {
                        if (((ContainerType)this.Item.Parent.EntityType).LinearMeters)
                        {
                            if (this.Item.CapacityML == 0)
                            {
                                this.Item.CapacityML = ((ContainerType)this.Item.EntityType).CapacityContainer;
                            }
                            if ((Container.Parent.OcupationML - Container.CapacityML) + this.Item.CapacityML > Container.Parent.CapacityML)
                            {
                                controller.ModelState.AddModelError(string.Empty, "La capacidad del contenedor supera la del padre");
                                error = true;
                            }
                            if (!error)
                            {
                                Container.Parent.OcupationML = (Container.Parent.OcupationML - Container.CapacityML) + this.Item.CapacityML;
                                Container.Parent.AvailableML = (Container.Parent.CapacityML - Container.Parent.OcupationML);
                                Container.CapacityML = this.Item.CapacityML;
                                Container.AvailableML = Container.CapacityML - Container.OcupationML;
                            }
                        }
                    }
                }
                
            }
        }
        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Code }, { "SelectedTab", SelectedTab } };
        }
    }
}
