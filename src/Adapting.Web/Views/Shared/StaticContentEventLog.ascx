<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Network.Models.Portal" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.Portal.EventLogListViewModel>" %>
<style>
 
.event-content {
    text-align: left;
    white-space: normal;
    word-wrap: break-word;
    overflow-wrap: break-word;
    max-width: 1100px;
}


    </style>
<%foreach (var eventLog in Model.Items)
           {%>
               <table class="grid">
                    <caption>
                        <%= Html.ParseEvent(eventLog)%> <a id="cap-<%=eventLog.Id %>" href="javascript:DisplaySchema('<%=eventLog.Id %>');" class="desplegado"></a>
                    </caption>
                    <tr><td>
                    <table id="sec-table-<%=eventLog.Id %>" class="schema_table visible_schema_table">
                        <tr>
                            <td class="tcolumna1" style="width: 100px;">
                                <%= Html.Resource("Document, Author") %>:
                            </td>
                            <td class="tcolumna2">
                                <%= eventLog.UserName %>
                            </td>
                        </tr>
                        <tr>
                            <td class="tcolumna1">
                                <%= Html.Resource("Core, Date") %>:
                            </td>
                            <td class="tcolumna2">
                                <%=Html.ParseDate(eventLog.Date.ToLocalTime()) %>
                            </td>
                        </tr>
                        <tr>
                            <td class="tcolumna1">
                                <%= Html.Resource("Core, Parameters") %>:
                            </td>
                            <td class="tcolumna2">
                                <%=Html.ParseEventParams(eventLog) %>
                            </td>
                        </tr>
                        <tr>
                            <td class="tcolumna1">
                                <%= Html.Resource("Core, Description") %>:
                            </td>
                            <td class="tcolumna2">
                                <%= Html.Encode(eventLog.Description) %>
                                <% if (eventLog.Action.ToString() == "ImportWorkflow")
                                    { %>
                                        <% var idFile = EventLogListViewModel.GetLastItemValue(((string)eventLog.Parameters)); %>
                                         <br />
                                         <%= Html.Image(Url.Content("~/Content/Images/download.png"), Html.Resource("XMl")) %>&nbsp;
                                         <%= Html.ActionLink(Html.Resource("Core, DownloadImportXmlFile"), "GetFileByPath", "File", new {area = "Network", filePath = string.Format("{0}",idFile), repository = Adapting.Network.NetworkModule.WorkflowRepository }, null) %>
                               
                                <% }%>
                                <% if (eventLog.TargetName.ToLower() == "valores iniciales")
                                    { %>
                                         <br />
                                         <%= Html.Image(Url.Content("~/Content/Images/download.png"), Html.Resource("XMl")) %>&nbsp;
                                         <%= Html.ActionLink(Html.Resource("Core, DownloadImportXmlFile"), "GetFileByPath", "File", new {area = "Network", filePath = string.Format("TrdFile/{0}_ImportFileValueInitial.xml",eventLog.Id), repository = FileRepository.ImportRepository }, null) %>
                               
                                <% } else if(eventLog.Action.ToString()== "ImportTrdPermission") {%>
                                <br />
                                         <%= Html.Image(Url.Content("~/Content/Images/download.png"), Html.Resource("XMl")) %>&nbsp;
                                         <%= Html.ActionLink(Html.Resource("Core, DownloadImportXmlFile"), "GetFileByPath", "File", new {area = "Network", filePath = string.Format("{0}_ImportFileAutomatic.xml",eventLog.Id), repository = FileRepository.ImportRepository }, null) %>
                                   <% } 
                                else if(eventLog.Action.ToString()== "ImportTrdData") {%>
                                <br />
                                         <%= Html.Image(Url.Content("~/Content/Images/download.png"), Html.Resource("XMl")) %>&nbsp;
                                         <%= Html.ActionLink(Html.Resource("Core, DownloadImportXmlFile"), "GetFileByPath", "File", new {area = "Network", filePath = string.Format("TrdFile/{0}/{1}_InsumoTrdData.xml",eventLog.TargetId, eventLog.Id), repository = FileRepository.ImportRepository }, null) %>
                                   <% } %>
                            </td>
                        </tr>
                   </table>
                   </td></tr>
               </table> 
           <%}    
        %>
        <br />