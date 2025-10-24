using NHibernate.Util;

namespace Adapting.Core.Web.Models.Tasks
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Tasks;
    using Membership;
    using Common.Validation;
    using Core.Workflow;
    using Adapting.Core.Contents;
    using System.Linq;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Common.Culture;
    using System.Globalization;

    public class TaskFormViewModel : FormViewModel<Task, Guid>
    {
        public bool AssignPermission { get; set; }
        public string ComeFrom { get; set; }

        public IList<RelatedActionsGroup> ContentLinksRelatedActions { get; set; }

        public string DescriptionToAdd { get; set; }

        public string AudiTaskToAdd { get; set; }
        public string LoadAudiTask { get; set; }
        public string LoadedDescription { get; set; }

        public SelectList Priorities { get; set; }

        public IList<User> Users { get; set; }
        public IList<User> UsersSupervisor { get; set; }

        /// <summary>
        /// Usuario que crea la tarea.
        /// </summary>
        public User UserCreate { get; set; }

        /// <summary>
        /// Usuario que crea la tarea.
        /// </summary>
        public User UserSupervisor { get; set; }

        /// <summary>
        /// Usuario que realiza la tarea.
        /// </summary>
        public User UserComplete { get; set; }

        /// <summary>
        /// Usuario que archiva la tarea.
        /// </summary>
        public User UserArchive { get; set; }

        public IList<Organization> Organizations { get; set; }

        public Workflow WorkflowSource { get; set; }

        /// <summary>
        /// Indica que se debe ocultar la asignación a roles
        /// </summary>
        public bool HideRoles { get; set; }

        /// <summary>
        /// Indica que se debe ocultar la asignación a usuarios
        /// </summary>
        public bool HideUsers { get; set; }

        /// <summary>
        /// Indica que se debe ocultar la asignación a organizaciones
        /// </summary>
        public bool HideOrganizations { get; set; }


        /// <summary>
        /// Indica si se deben mostrar todas las tareas o solo las propias. A parte de esto se valida el permiso.
        /// </summary>
        public bool ShowAll { get; set; }

        public SelectList ProgressValues { get; set; }

        public IList<TaskCategory> Categories { get; set; }

        /// <summary>
        /// Indica si el usuario actual es supervisor de tareas (tiene más privilegios que la edición de tareas)
        /// </summary>
        public bool IsSupervisor { get; set; }

        public bool IsSupervisorOrIsCurrentTaskCreator { get; set; }

        /// <summary>
        /// Si la tarea tiene un origen, obtiene o establece los estados del workflow asociado a ese item
        /// </summary>
        public SelectList SelectListStates { get; set; }

        /// <summary>
        /// Indica el sufijo de la transición a ejecutar
        /// </summary>
        public string SuffixOfTransition { get; set; }

        public string IndexTaskMass { get; set; }

        public string NextState { get; set; }

        public IList<KeywordNetwork> Keywords { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(Task item)
        {
            //Se crea un objeto temporal que almacene las propiedades de la anterior
            Task oldTask = new Task()
            {
                Name = item.Name,
                AlarmDate = item.AlarmDate,
                Category = item.Category,
                ExpirationDate = item.ExpirationDate,
                IsArchived = item.IsArchived,
                Priority = item.Priority,
                Roles = item.Roles
            };

            var user = HttpContext.Current != null ? HttpContext.Current.User : null;
            var userName = (user != null) ? user.Identity.Name : null;

            item.AlarmDate = (Item.AlarmDate != null) ? Item.AlarmDate.Value.ToUniversalTime() : Item.AlarmDate;
            item.ExpirationDate = (Item.ExpirationDate != null) ? Item.ExpirationDate.Value.ToUniversalTime() : Item.ExpirationDate;

            if (!item.IsArchived && Item.IsArchived)
            {
                item.UserArchive = userName;
            }

            item.IsArchived = Item.IsArchived;            


            if (!item.IsArchived)
            {
                item.UserArchive = null;
                item.ArchivedTime = null;
                item.Progress = Item.Progress;
            }
            else
            {
                item.Progress = "100 %";

                // Si no estaba archivada, anoto fecha
                if (item.ArchivedTime == null)
                {
                    item.ArchivedTime = DateTime.Now.ToUniversalTime();
                }
            }

            if (!item.IsCompleted && Item.IsCompleted)
            {
                item.UserComplete = userName;
            }

            item.IsCompleted = Item.IsCompleted;

            if (!item.IsCompleted)
            {
                item.CompletedTime = null;
                item.UserComplete = null;
            }
            else
            {                

                // Si no estaba realizada, anoto fecha
                if (item.CompletedTime == null)
                {
                    item.CompletedTime = DateTime.Now.ToUniversalTime();                    
                }
            }

            item.Name = Item.Name;
            item.Priority = Item.Priority;
            item.Roles = Item.Roles;
            item.SourceCode = Item.SourceCode;
            item.SourceController = Item.SourceController;
            item.SourceId = Item.SourceId;
            item.SourceArea = Item.SourceArea;
            item.Supervisor = Item.Supervisor;
            item.WorkflowId = Item.WorkflowId;
            item.TransitionName = Item.TransitionName;
            item.Category = Item.Category;
            item.Link = Item.Link;
            item.SelfArchivedState = Item.SelfArchivedState;
            item.VersionLabel = Item.VersionLabel;
            item.Keywords = null;
            foreach (var key in Item.Keywords)
            {
                if (item.Keywords != null)
                {
                    if (!item.Keywords.Contains(key))
                    {
                        item.Keywords.Add(key);
                    }
                }
                else
                {
                    item.Keywords = new List<KeywordNetwork>();
                    item.Keywords.Add(key);
                }

            }
            //Metodo designado para realizar la auditoria de las tarea en el parametro autitask
            if (oldTask.Name != null)
            {
                var compare = comparetask(oldTask, item);
                if (compare.Count >= 1)
                {
                    var convercomparetask = string.Join(",", compare);
                    AudiTaskToAdd = $"Cambio el: {convercomparetask}";
                }
            }
        }
        protected IList<string> comparetask(Task oldTask, Task Itemnew)
        {
            var listcompare = new List<string>();
            List<string> notypes = new List<string> { "DateCreated", "DateModified", "Id", "SourceId", "State" };
            foreach (var key in oldTask.GetType().GetProperties().Where(x=> !notypes.Any(s => s==x.Name )))
            {
                try
                {
                    var valueoldtask = oldTask.GetType().GetProperty(key.Name).GetValue(oldTask, null);
                    if (valueoldtask != null)
                    {
                        var valueitemnew = Itemnew.GetType().GetProperty(key.Name).GetValue(Itemnew, null);
                        var compareroltask = true;
                        //Porpiedades a evaluar en cada una de las iteracciones de la tarea
                        switch (key.Name)
                        {
                            case "Roles":
                                List<string> listItemnew = new List<string>(Itemnew.Roles.Select(x => x.Code));
                                List<string> listoldTask = new List<string>(oldTask.Roles.Select(x => x.Code));
                                compareroltask = listItemnew.SequenceEqual(listoldTask);
                                if (!compareroltask)
                                {
                                    var valuelistcompare = "Asignada a de: " + valueoldtask + " a la actual --- ";
                                    listcompare.Add(valuelistcompare);
                                }
                                break;
                            case "ExpirationDate":
                                if (valueoldtask is DateTime && valueitemnew is DateTime)
                                {
                                    var datevalueoldtask = (DateTime)valueoldtask;
                                    var datevalueitemnew = (DateTime)valueitemnew;
                                    if (datevalueoldtask != datevalueitemnew)
                                    {
                                        var valuelistcompare = "Fecha de expiracion de: " + datevalueoldtask + " a la actual --- ";
                                        listcompare.Add(valuelistcompare);
                                    }
                                }
                                break;
                            case "AlarmDate":
                                if (valueoldtask is DateTime && valueitemnew is DateTime)
                                {
                                    var datevalueoldtask = (DateTime)valueoldtask;
                                    var datevalueitemnew = (DateTime)valueitemnew;
                                    if (datevalueoldtask != datevalueitemnew)
                                    {
                                        var valuelistcompare = "Fecha de alarma de: " + datevalueoldtask + " a la actual --- ";
                                        listcompare.Add(valuelistcompare);
                                    }
                                }
                                break;
                            case "Category":
                                if (valueoldtask is TaskCategory && valueitemnew is TaskCategory)
                                {
                                    var datevalueoldtask = (TaskCategory)valueoldtask;
                                    var datevalueitemnew = (TaskCategory)valueitemnew;
                                    if (datevalueoldtask != datevalueitemnew)
                                    {
                                        var valuelistcompare = "Categoria de: " + datevalueoldtask.Name.SingleString + " a la actual --- ";
                                        listcompare.Add(valuelistcompare);
                                    }
                                }
                                break;
                            case "Priority":
                                if (valueoldtask is TaskPriority && valueitemnew is TaskPriority)
                                {
                                    var datevalueoldtask = (TaskPriority)valueoldtask;
                                    var datevalueitemnew = (TaskPriority)valueitemnew;
                                    if (datevalueoldtask != datevalueitemnew)
                                    {
                                        var valuelistcompare = "Prioridad de: " + datevalueoldtask + " a la actual --- ";
                                        listcompare.Add(valuelistcompare);
                                    }
                                }
                                break;
                            case "IsArchived":
                                if (valueoldtask is bool && valueitemnew is bool)
                                {
                                    var datevalueoldtask = (bool)valueoldtask;
                                    var datevalueitemnew = (bool)valueitemnew;
                                    if (datevalueoldtask != datevalueitemnew)
                                    {
                                        var valuelistcompare = "Archivada de: " + datevalueoldtask + " a la actual --- ";
                                        listcompare.Add(valuelistcompare);
                                    }
                                }
                                break;
                            default:
                                if (valueoldtask is Common.Culture.CultureString && valueitemnew is Common.Culture.CultureString)
                                {
                                    var datevalueoldtask = valueoldtask as Common.Culture.CultureString;
                                    var datevalueitemnew = valueitemnew as Common.Culture.CultureString;
                                    if (datevalueoldtask.SingleString != datevalueitemnew.SingleString)
                                    {
                                        var valuelistcompare = "";
                                        if (key.Name == "Name")
                                        {
                                            valuelistcompare = "Nombre de la tarea de: " + datevalueoldtask.SingleString + " a: " + datevalueitemnew.SingleString + " --- ";
                                        }
                                        else
                                        {
                                            valuelistcompare = key.Name + " de: " + datevalueoldtask.SingleString + " a: " + datevalueitemnew.SingleString + " --- ";
                                        }
                                        listcompare.Add(valuelistcompare);
                                    }
                                }
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error caching data: {ex.Message}");
                }
            }
            return listcompare;
        }


        public override void Validate(Controller controller)
        {
            string message;
            if (!string.IsNullOrEmpty(Item.Link))
            {
                Item.Link = Item.Link.Insert(0, Item.Link.StartsWith("http") ? "" : "http://");
                if(!ValidationHelpers.IsValidUrl(Item.Link, out message))
                    controller.ModelState.AddModelError("Link", message);
            }

            if (!Item.IsArchived && !string.IsNullOrEmpty(Item.SourceCode) && string.IsNullOrEmpty(Item.SelfArchivedState))
            {
                controller.ModelState.AddModelError("selfArchivedStates", "Debes indicar un estado de auto-archivo");
            }

            if (Item.Roles.Any())
            {
                var userInactive = false;

                foreach (var rol in Item.Roles)
                {
                    if (rol.RoleType.Name == "User")
                    {
                        foreach (var user in rol.Users)
                        {
                            if (!user.Enabled)
                            {
                                userInactive = true;
                            }
                        }
                    }
                }

                if (userInactive)
                {
                    controller.ModelState.AddModelError("roles", "No se pueden asignar tareas a usuarios inactivos.");
                }
            }

            base.Validate(controller);
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Id }, { "SelectedTab", this.SelectedTab }, { "showAll", this.ShowAll } };
        }
    }
}
