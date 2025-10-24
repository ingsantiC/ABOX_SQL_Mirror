<%@ Import Namespace="Adapting.Network.Models.Search" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<SavedSearchFormViewModel>" %>

<%@ Import Namespace="Adapting.Document.Helpers" %>

<asp:Content ID="header" ContentPlaceHolderID="Head" runat="server">

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Name") %>:
                </td>
                <td class="tcolumna2">
                    <%= string.IsNullOrEmpty(Model.Item.Name) ? Html.Resource("Core, EmptyName") : Model.Item.Name %> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Code") %>
                </td>
                <td class="tcolumna2">
                    <%=string.IsNullOrEmpty(Model.Item.Code) ? Html.Resource("Core, EmptyCode") : Model.Item.Code %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Module") %>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.ModuleName %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Entity") %>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.EntityName %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Category") %>:
                </td>
                <td class="tcolumna2">
                    <%=(Model.Item.SavedSearchCategory != null) ? Model.Item.SavedSearchCategory.Name.ToString() : string.Empty%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, SearchString") %>:
                </td>
                <td class="tcolumna2">
                    <% if (Model.Item.IsSearch())
                       {
                           Html.RenderAction("GetQuery", "Search", Model.CriteriaTableRouteValues);
                       }
                       else
                       {
                           %>
                    <%=Model.Item.SearchUrl %>
                    <%
                       } %>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, SearchResults")%>:
                </td>
                <td class="tcolumna2">
                <%=Html.ActionLink(Html.Resource("Core, GotoEntity", Html.Resource("Core, SearchResults")), "Apply", "SavedSearches", new { Model.Item.Id, area = "Network" }, new { title = Html.Resource("Core, GotoEntity", Html.Resource("Core, SearchResults")) })%>
                </td>
            </tr>            
        </table>
    </div>
    <% Html.RenderPartial("ViewActions", Model); %>    

</asp:Content>
