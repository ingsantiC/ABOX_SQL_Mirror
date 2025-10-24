using Adapting.Core.Contents;
using FluentNHibernate.Utils;

namespace Adapting.Core.Models.Workflow
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Util;
    using Web.Models;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;
    using Web.Extensions;
    using System.Drawing;
    using System.Xml.Serialization;
    using BPMN;
    using Adapting.Core.Application;

    public class WorkflowFormViewModel : FormViewModel<Workflow, Guid>
    {
        public HttpPostedFileBase PostedFile { get; set; }

        public bool IsCodeEditable { get; set; }

        /// <summary>
        /// Propiedad para mostrar información de los estados en la vista
        /// </summary>
        public string StatesInfo { get; set; }

        /// <summary>
        /// Propiedad para mostrar información de las transiciones en la vista
        /// </summary>
        public string TransitionsInfo { get; set; }

        /// <summary>
        /// Contenido del xml de configuración
        /// </summary>
        public string XmlContent { get; set; }

        /// <summary>
        /// Entidades que tienen workflows y su traducción al idioma de la aplicación
        /// </summary>
        public IDictionary<string, string> Entities { get; set; }

        public bool IsDMN { get; set; }

        /// <summary>
        /// Imagen que representa la imagen del workflow.
        /// </summary>
        public HttpPostedFileBase WorkflowImage { get; set; }

        public Image BpmnImage { get; set; }
        public IList<EventLog> Events { get; set; }

        public bool HaveBpmnFile {
            get
            {
                if (this.Item.WorkflowFile == null) return false;
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                if (contentService.GetFile(this.Item.WorkflowFile.Code + "_BPMN") == null) return false;
                return true;
            }
        }

        /// <summary>
        /// Para validar el xml necesitamos almacenarlo temporalmente
        /// </summary>
        public string TempXmlPath { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code));
        }

        public override void UpdateItem(Workflow item)
        {
            item.Name = this.Item.Name;
            item.IsAvailable = this.Item.IsAvailable;
            item.IsFrozen = this.Item.IsFrozen;
            item.IsProtected = this.Item.IsProtected;
            item.Code = this.Item.Code.SanitizeUrlParam();
            item.EntityName = this.Item.EntityName;
            item.ExternalReport = this.Item.ExternalReport;

            if (this.Item.WorkflowFile != null)
            {
                item.WorkflowFile = this.Item.WorkflowFile;
            }
        }

        public override void Validate(Controller controller)
        {
            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

            if (string.IsNullOrEmpty(Item.EntityName))
            {
                controller.ModelState.AddModelError("entity",controller.S("NoEntity", "Messages"));
            }

            if (string.IsNullOrEmpty(Item.Code))
            {
                controller.ModelState.AddModelError("Code", controller.S("NoCode", "Messages"));
            }

            if (workflowService.FindWorkflowByCodeExceptActual(Item.Code, this.Id).Count() > 0)
            {
                controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
            }

            var bpmnPath = "";
            var isDmn = false;

            if (Item.WorkflowFile != null && Path.GetExtension(Item.WorkflowFile.Path) != ".xml")
            {
                if (Path.GetExtension(Item.WorkflowFile.Path) == ".bpmn")
                {
                    var reader = new StreamReader(PostedFile.InputStream);
                    var xmlBpmn = reader.ReadToEnd();

                    Image bpmnImagen = null;

                    bpmnPath = workflowService.BpmnToXml(xmlBpmn,PostedFile.FileName, out bpmnImagen, Item);

                    BpmnImage = bpmnImagen;
                }
                else if (Path.GetExtension(Item.WorkflowFile.Path) == ".dmn")
                {
                    isDmn = true;
                    // Implementar aqui DmnToXml
                }
                else
                {
                    Item.WorkflowFile = null;
                    controller.ModelState.AddModelError("workflowFile", controller.S("XmlBadExtension", "Messages"));
                }
            }

            if (IsNew() && Item.WorkflowFile == null)
            {
                controller.ModelState.AddModelError("workflowFile", controller.S("XmlExtension", "Messages"));
            }
            else
            {
                isDmn = !isDmn ? this.IsDMN : isDmn;
                // Siempre validamos el xml antes de guardarlo
                var tempXmlPath = isDmn ? Path.GetTempFileName() + ".dmn" : Path.GetTempFileName() + ".xml";

                if (PostedFile != null || !string.IsNullOrWhiteSpace(bpmnPath))
                {
                    if (!string.IsNullOrWhiteSpace(bpmnPath))
                    {
                        // Obtenemos datos del fichero xml nuevo
                        tempXmlPath = bpmnPath;
                    }
                    else
                    {
                        // Obtenemos datos del fichero xml nuevo
                        var buffer = new byte[PostedFile.InputStream.Length];

                        PostedFile.InputStream.Read(buffer, 0, buffer.Length);

                        File.WriteAllBytes(tempXmlPath, buffer);                                                
                    }
                }
                else
                {
                    using (var tempFile = File.CreateText(tempXmlPath))
                    {
                        // Obtenemos datos si se ha editado online                                          
                        tempFile.Write(this.XmlContent);
                    }
                }

                if (!isDmn)
                {
                    var xmlValidation = workflowService.ValidateXml(tempXmlPath);

                    if (!xmlValidation.IsSuccess)
                    {
                        controller.ModelState.AddModelError("workflowFile", xmlValidation.Message);
                    }
                }

                TempXmlPath = tempXmlPath;
            }
           
            base.Validate(controller);
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Code } };
        }

    }
}
