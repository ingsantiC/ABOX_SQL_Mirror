<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.RequestFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Code") %>
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Code %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Name")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Name%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    Autor del contenido:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.DefaultUser != null ? Model.Item.DefaultUser.UserName : ""%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    Plantilla de la pagina:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Template != null ? Model.Item.Template.Name : ""%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    Tipos asociados:
                </td>
                <td class="tcolumna2">
                    
                    <% if (Model.Item.DocTypes != null && Model.Item.DocTypes.Any())
                       {%>
                    <%= Model.Item.DocTypes.Count %>&nbsp; (<%=Html.DrawEntityTypesWithLink(Model.Item.DocTypes,"Document")%>)
                    <%}
                       else
                       { %>
                    (<%= Html.Resource("Core, None") %>)
                    <% } %>
                </td>
            </tr>
        </table>
    </div>
    <!-- Fin #tabBasicData -->
    <% Html.RenderPartial("ViewActions", Model); %>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
