<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.SchemaFormViewModel>" %>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <script type="text/javascript">
        function tooltipsterReady(data, origin, continueTooltip) {
            $("#tooltipsterdiv").find('br').remove();
        }
    </script>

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
                    <%= Model.Item.Name.SingleString%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Entity")%>:
                </td>
                <td class="tcolumna2">
                    <%= Html.Resource("Core, " + Model.Item.Entity)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    Tipos asociados:
                </td>    
                    <% if (Model.Item.Types.Count > 0)
                       {%>
                            <td class="tcolumna2" moredetails="Core/Schemas/GetEntityTypesInfo">
                            <a id="<%=Model.Item.Id%>" href="#"><%=Model.Item.Types.Count%></a>
                    <%}
                       else
                       { %>
                            <td class="tcolumna2">
                            (<%= Html.Resource("Core, None") %>)
                    <% } %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core,Hidden") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Hidden ? Html.Resource("Core, Yes") : Html.Resource("Core, No") %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, ShowInForm") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.ShowInForm ? Html.Resource("Core, Yes") : Html.Resource("Core, No") %>
                </td>
            </tr>
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
               {%>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, protected") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.IsProtected ? Html.Resource("Core, yes") : Html.Resource("Core, no") %>
                </td>
            </tr>
            <% } %>
            <% if (!string.IsNullOrEmpty(Model.Item.StatesWithoutEdition))
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, StatesWithoutEdition") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.StatesWithoutEdition %>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Order") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Position%>
                </td>
            </tr>
           
            <% if (!string.IsNullOrEmpty(Model.Item.Description))
               { %>
          <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Description") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Description %>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, NumbersColumns") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.NumbersColumns %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, NumEntity", Html.Resource("Core, Fields"))%>:
                </td>
                <td class="tcolumna2">
                    <a href="<%=Url.Action("List","Fields", new{ schemaId = Model.Item.Id.ToString(), entity=Model.EntityName}) %>">
                        <span id="txtNumUsers">
                            <%= Model.Item.Fields.Count%></span> </a>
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
