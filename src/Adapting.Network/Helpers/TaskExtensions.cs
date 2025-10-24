using System;
using System.Text;
using Adapting.Core.Contents;
using Microsoft.Practices.ServiceLocation;
using Microsoft.Web.Mvc;

namespace Adapting.Network.Web.Helpers
{

    using System.Web.Mvc.Html;
    using System.Web.Mvc;
    using Core.Tasks;
    using Core.Web.Extensions;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Interfaces;
    using System.Collections.Generic;

    public static class TaskExtensions
    {
        private static ICustomFieldService _customFieldService;
        private static ICustomFieldService CustomFieldService
        {
            get { return _customFieldService ?? ServiceLocator.Current.GetInstance<ICustomFieldService>(); }
        }

        /// <summary>
        /// Crea el link correspondiente al origen de la tarea <paramref name="task"/>.
        /// </summary>
        /// <param name="html">Html helper.</param>
        /// <param name="task">Tarea referencia.</param>
        /// <returns>link correspondiente al origen de la tarea.</returns>
        public static string TaskSourceLink(this HtmlHelper html, Task task)
        {
            var result = MvcHtmlString.Empty;

            if (task != null)
            {
               if(string.IsNullOrEmpty(task.SourceCode))
               {
                   result = MvcHtmlString.Create(html.Resource("Core, Unassigned"));
               }
               else
               {
                    var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                    var content = contentService.GetContent(task.SourceId);
                    if (content != null)
                    {
                       result = html.ActionLink(string.Format("{0} ({1})", task.SourceName, task.SourceCode), "Show",
                                            task.SourceController,
                                            new
                                            {
                                                Id = task.SourceId,
                                                area =
                                            (!string.IsNullOrEmpty(task.SourceArea)) ? task.SourceArea : "Document"
                                            },
                                            null);
                    }else
                    {
                        result = MvcHtmlString.Create(html.Resource("Core, Deleted"));
                    }
               }
                
            }

            return result.ToHtmlString();
        }

        public static string TaskVersionSourceLink(this HtmlHelper html, Task task, string versionLabel)
        {
            var result = MvcHtmlString.Empty;

            if (task != null)
            {
                if (string.IsNullOrEmpty(task.SourceCode))
                {
                    result = MvcHtmlString.Create(html.Resource("Core, Unassigned"));
                }
                else
                {
                    var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                    var content = contentService.GetContent(task.SourceId);

                    if (content != null)
                    {
                        var formatedName = string.Format("{0} ({1})", task.SourceName, task.SourceCode);
                        var area = (!string.IsNullOrEmpty(task.SourceArea)) ? task.SourceArea : "Document";
                        MvcHtmlString link;

                        if (!string.IsNullOrEmpty(versionLabel))
                        {
                            var parameters = new { Id = task.SourceId, area, version = versionLabel };
                            link = html.ActionLink(formatedName, "Show", task.SourceController, parameters, null);
                        }
                        else
                        {
                            var parameters = new { Id = task.SourceId, area };
                            link = html.ActionLink(formatedName, "Show", task.SourceController, parameters, null);
                        }

                        var version = !string.IsNullOrEmpty(versionLabel)
                            ? string.Format(" - <b>Versión</b> {0}", versionLabel)
                            : string.Empty;

                        result = MvcHtmlString.Create(link + version);
                    }
                    else
                    {
                        result = MvcHtmlString.Create(html.Resource("Core, Deleted"));
                    }
                }
            }

            return result.ToHtmlString();
        }

        public static string TaskEntityTypeSourceLink(this HtmlHelper htmlEntityType, Task taskEntityType)
        {
            var resultEntityType = MvcHtmlString.Empty;

            if (taskEntityType != null)
            {
                if (string.IsNullOrEmpty(taskEntityType.SourceCode))
                {
                    resultEntityType = MvcHtmlString.Create(htmlEntityType.Resource("Core, Unassigned"));
                }
                else
                {
                    var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                    var content = contentService.GetContent(taskEntityType.SourceId);

                    if (content != null)
                    {
                        var entityType = content as IWorkflableContent;

                        var formatedNameEntityType = string.Format("{0} ({1})", entityType.EntityType.Name.SingleString , entityType.EntityType.Code);

                        string area = (!string.IsNullOrEmpty(taskEntityType.SourceArea)) ? taskEntityType.SourceArea : "Document"; ;
                        MvcHtmlString linkEntityType;

                        var parametersEntityType = new { Id = entityType.EntityType.Id, area };
                        linkEntityType = htmlEntityType.ActionLink(formatedNameEntityType, "Show", taskEntityType.SourceController == "Documents" ? "DocumentTypes" : "CaseFolderTypes", parametersEntityType, null);


                        resultEntityType = MvcHtmlString.Create(linkEntityType + string.Empty);
                    }
                    else
                    {
                        resultEntityType = MvcHtmlString.Create(htmlEntityType.Resource("Core, Deleted"));
                    }
                }
            }

            return resultEntityType.ToHtmlString();
        }
        public static string MetadataForTask(this HtmlHelper html,Task task,string Metadata)
        {
            var result = MvcHtmlString.Empty;
            try
            {
                
                var ContentService = ServiceLocator.Current.GetInstance<IContentService>();
                var UserService = ServiceLocator.Current.GetInstance<IUserService>();
                var Content = ContentService.GetContent(task.SourceId);
                
                if (Content != null)
                {
                    var FieldValue = Content.GetFieldValue(Metadata);
                    if (FieldValue != null)
                    {
                        switch (FieldValue.Field.Type)
                        {
                            case "OrganizationDataBaseLink":
                                var Organization = Content.GetFieldValue(Metadata);
                                var organizationValue = UserService.GetOrganization(new Guid(Organization.Value));
                                result = MvcHtmlString.Create(string.Format("<span>{0}({1})</span>", organizationValue.Name, organizationValue.Code));
                                break;
                            case "ContactDataBaseLink":
                                try
                                {
                                    var datosContact = CustomFieldService.GetValueMetadataContactDataBaseLink(FieldValue,false);
                                    if (datosContact != null)
                                    {
                                        result = MvcHtmlString.Create(string.Format("<span>{0}({1})</span>", datosContact.Name, datosContact.Code));
                                    }
                                    else
                                    {
                                        result = MvcHtmlString.Create("<span></span>");
                                    }
                                }
                                catch(Exception e)
                                {
                                    result = MvcHtmlString.Create("<span>"+e.Message.ToString()+"</span>");
                                }
                                
                                break;
                            case "CustomOrganizationDataBaseLink":
                                var customOrganization = Content.GetFieldValue(Metadata);
                                var customorganizationValue = UserService.GetOrganization(new Guid(customOrganization.Value));
                                result = MvcHtmlString.Create(string.Format("<span>{0}({1})</span>", customorganizationValue.Name, customorganizationValue.Code));
                                break;
                            default:
                                result = MvcHtmlString.Create(string.Format("<span>{0}</span>", FieldValue.RawValue));
                                break;
                        }
                    }
                    else
                    {
                        result = MvcHtmlString.Create("<span></span>");
                    }
                }
                else
                {
                    result = MvcHtmlString.Create("<span></span>");
                }
            }
            catch (Exception)
            {
                result = MvcHtmlString.Create("<span></span>");
            }
            return result.ToHtmlString();
        }
        public static bool IsMetadataContact(string MetadataCode)
        {
            var metadato1 = CustomFieldService.GetField(MetadataCode);
            if (metadato1.Type == "ContactDataBaseLink")
            {
                return true;
            }
                return false;
        }
        public static bool IsShowColumn(string Propierty, string ListMetadataHidden)
        {
            var listSplitMetadata= ListMetadataHidden.Split(',');
            foreach (var item in listSplitMetadata)
            {
                if (item.Equals(Propierty))
                {
                    return false;
                }
                
            }           
            return true;
        }
        public static string MetadataContactForTask(this HtmlHelper html, string TypeContact, string Metadato)
        {
            var result = MvcHtmlString.Empty;
            try
            {

                var ContentService = ServiceLocator.Current.GetInstance<IContentService>();
                var types = TypeContact.Split(',');
                foreach (var type in types)
                {
                    var datosContact = CustomFieldService.GetBaseContactService(type);
                    var contact = datosContact.GetBaseContact(Guid.Parse(Metadato));
                    if (contact != null)
                    {
                        result = MvcHtmlString.Create(string.Format("<span>{0}({1})</span>", contact.Name, contact.Code));
                        return result.ToHtmlString();
                    }
                    else
                    {
                        result = MvcHtmlString.Create("");
                    }
                }
               
            }catch(Exception)
            {
                result = MvcHtmlString.Create("");
            }
                    
            return result.ToHtmlString();
        }

        public static string NameMetadataForTask(this HtmlHelper html,string metadata)
        {
            var result = MvcHtmlString.Empty;
            try
            {
                var CustomField = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                var Field = CustomField.GetField(metadata);
                result = MvcHtmlString.Create(Field.Name.SingleString);
            }
            catch (Exception)
            {
                result= MvcHtmlString.Create(metadata);
            }
            return result.ToHtmlString();
        }
        public static string TaskSourceFolder(this HtmlHelper html, Task task)
        {
            var result = MvcHtmlString.Empty;

            if (task != null)
            {
                if (string.IsNullOrEmpty(task.SourceCode))
                {
                    result = MvcHtmlString.Create(html.Resource("Core, Unassigned"));
                }
                else
                {
                    var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                    var content = contentService.GetContent(task.SourceId);
                    if (content != null)
                    {
                        var folder = content.Parent;
                        var sc = folder as StaticContent;
                        var type = sc.GetTypeUnproxied().Name.ToLower();
                        if (folder != null && (type == "folder" || type == "casefolder"))
                        {
                            while (folder.GetType().Name.Equals("CaseFolder"))
                            {
                                folder = folder.Parent;
                            }
                            result =
                                MvcHtmlString.Create(string.Format("<span title=\"{0}\">{1}</span>", PathSource(folder)
,
                                                                   folder.Reference));
                        }
                        else
                        {
                            result = MvcHtmlString.Create(html.Resource("Core, Unassigned"));
                        }
                    }
                    else
                    {
                        result = MvcHtmlString.Create(html.Resource("Core, Deleted"));
                    }

                }
            }

            return result.ToHtmlString();
        }

        public static string PathSource(INode folder)
        {
            var path = "";

            var isRoot = false;
            while (!isRoot)
            {
                path = folder.Name + ">" + path;
                var parentFolder = folder.Parent;

                if (folder == parentFolder)
                {
                    // Protección contra bucles infinitos
                    break;
                }

                if (folder.Parent == null)
                {
                    isRoot = true;
                    path = path.Remove(path.Length - 1);
                }
                else
                {
                    folder = folder.Parent;
                }
            }
            return MvcHtmlString.Create(path).ToHtmlString();
        }

        public static MvcHtmlString GetDateAndIconExpired(this HtmlHelper html, Task task, string formatDate)
        {
            return DateAndIcon(html, task, formatDate, "expired");
        }
        public static MvcHtmlString GetDateAndIconAlarm(this HtmlHelper html, Task task, string formatDate)
        {
            return DateAndIcon(html, task, formatDate, "alarm");
        }
        private static MvcHtmlString DateAndIcon(this HtmlHelper html, Task task, string formatDate, string expiredOrAlarm)
        {
            var result = new StringBuilder();
            var fecha = "";
            MvcHtmlString iconAlarma = null;
            MvcHtmlString iconCampana = null;
            if (task != null)
            {
                
                if(task.ExpirationDate.HasValue)
                {
                    if (expiredOrAlarm.ToLower() == "expired")
                    {
                        fecha = html.ParseDate(task.ExpirationDate.Value.ToLocalTime(), formatDate);
                    }
                    else
                    {
                        fecha = task.AlarmDate.HasValue ? html.ParseDate(task.AlarmDate.Value.ToLocalTime(), formatDate) : html.Resource("Core, Never");
                    }
                    
                    var taskService = ServiceLocator.Current.GetInstance<ITaskService>();
                    var stateExpiration = taskService.StateExpirationDate(task);
                    if (TaskAlertState.AlertLvl0 != stateExpiration)
                    {
                        switch (stateExpiration)
                        {
                            case TaskAlertState.AlertLvl1:
                            case TaskAlertState.AlertLvl2:
                                if (expiredOrAlarm.ToLower() == "alarm")
                                    iconAlarma = html.Image("~/Content/Images/alarms.png",html.Resource("Core, TaskExpirationAlarm",task.ExpirationDate.Value.ToLocalTime()));
                                break;
                            case TaskAlertState.AlertLvl3:
                                if (expiredOrAlarm.ToLower() == "expired")
                                    iconCampana = html.Image("~/Content/Images/alert_task.png", html.Resource("Core, TaskExpired"));
                                break;
                        }
                    }
                }
                else
                {
                    fecha = html.Resource("Core, Never");
                }

                result.Append(string.Format(fecha + " {0} {1}", iconAlarma, iconCampana));
            }

            return new MvcHtmlString(result.ToString());
        }

        public static MvcHtmlString DrawTaskStateWithSemaphore(this HtmlHelper html,Task task,bool drawState)
        {
            var result = new StringBuilder();
            var taskService = ServiceLocator.Current.GetInstance<ITaskService>();
            var stateExpiration = taskService.StateExpirationDate(task);

            if(drawState) result.Append(html.Resource("core," + task.State));

            if (TaskAlertState.AlertLvl0 != stateExpiration)
            {
                switch (stateExpiration)
                {
                    case TaskAlertState.AlertLvl1:
                        result.Append($"<div style=\"background-color: #64FF37; text-align: center;border-radius: 10px 10px 10px 10px;\">{html.Resource("Core,StateExpiration1")}");
                        break;
                    case TaskAlertState.AlertLvl2:
                        result.Append($"<div style=\"background-color: #FFF064; text-align: center;border-radius: 10px 10px 10px 10px;\">{html.Resource("Core,StateExpiration2")}");
                        break;
                    case TaskAlertState.AlertLvl3:
                        result.Append($"<div style=\"background-color: #FF0000; text-align: center;border-radius: 10px 10px 10px 10px;\">{html.Resource("Core,StateExpiration3")}");
                        break;
                }
                result.Append("</div>");
            }
            return new MvcHtmlString(result.ToString());
        }
    }
}
