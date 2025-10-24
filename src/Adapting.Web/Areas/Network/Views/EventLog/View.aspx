<%@ Import Namespace="Adapting.Network.Models.Portal" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Contents" %>


<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<EventLogFormViewModel>" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <script src="<%= Url.Content("~/Content/Javascript/diff_match_patch.js") %>""></script>
    <script src="<%= Url.Content("~/Content/Javascript/Historico.js") %>"></script>
    <link rel="Stylesheet" href="<%= Url.Content("~/Content/Css/EventLogHistorico.css") %>" type="text/css">

    <table class="grid">
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core, Date") %>:
            </td>
            <td class="tcolumna2">
                <%= Model.Item.Date.ToLocalTime() %>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1" style="width: 100px;">
                <%=Html.Resource("Core, User") %>:
            </td>
            <td class="tcolumna2">
                <%= Model.Item.UserName == "Web service" ? Model.Item.UserName : Html.ActionLink(Model.Item.UserName, "Show", "Users", new {Id=Model.Item.UserName}, null).ToHtmlString() %>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core, Action") %>:
            </td>
            <td class="tcolumna2">
                <%= Html.Resource("Core, " + Model.Item.Action) %>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core, EntityType") %>:
            </td>
            <td class="tcolumna2">
                <%= Html.GetTargetName(Model.Item)%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core, Entity") %>:
            </td>
            <td class="tcolumna2">
                <%=Html.GetEventLogLink(Model.Item)%>

            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core, Description") %>:
            </td>
            <td class="tcolumna2">
                <%= Html.Encode(Model.Item.Description) %>             

                <% if (Model.Item.Action.ToString() == "AdvancedImport")
                    { %>
                        <br />
                        <%= Html.Image(Url.Content("~/Content/Images/download.png"), Html.Resource("Document, IndexFolder")) %>&nbsp;
                        <%= Html.ActionLink(Html.Resource("Core, DownloadImportXmlFile"), "GetFileByPath", "File", new { area = "Network", filePath = string.Format("{0}_ImportFile.xml", Model.Item.Id), repository = FileRepository.ImportRepository }, null) %>
                        <br />
                        <%= Html.Image(Url.Content("~/Content/Images/download.png"), Html.Resource("Document, IndexFolder")) %>&nbsp;
                        <%= Html.ActionLink(Html.Resource("Core, DownloadImportLogFile"), "GetFileByPath", "File", new { area = "Network", filePath = string.Format("{0}_ImportFile.log", Model.Item.Id), repository = FileRepository.ImportRepository }, null) %>    
                
                <%   }
                    else if (Model.Item.Action.ToString() == "ImportTrdData")
                    {%>
                                <br />
                                         <%= Html.Image(Url.Content("~/Content/Images/download.png"), Html.Resource("XMl")) %>&nbsp;
                                         <%= Html.ActionLink(Html.Resource("Core, DownloadImportXmlFile"), "GetFileByPath", "File", new { area = "Network", filePath = string.Format("TrdFile/{0}/{1}_InsumoTrdData.xml", Model.Item.TargetId, Model.Item.Id), repository = FileRepository.ImportRepository }, null) %>
                                   <% } %>

            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core, Parameters") %>:
            </td>
            <td class="tcolumna2">
                <%= Html.ParseEventParams(Model.Item) %>
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
