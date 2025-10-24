<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="System.Globalization" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.SiteViewViewModel>" %>

<%@ Import Namespace="Adapting.Network" %>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function() {
            $("#Caccionesficha").append("<a href=\"javascript:history.back()\"><%= Html.Resource("Core, Cancel") %></a>");
        });
        
    </script>
    <div id="tabBasicData" class="tab-content">    
    <table class="grid">
            <% if (Model.Id != 0)
               { %>
            <tr>
                <td class="tcolumna1">
                </td>
                <td class="tcolumna2">
                    <h3>
                        <a href="<%= Model.SiteViewUrl %>" rel="external">
                            <%= Html.Resource("Core, GoToSiteView") %></a>
                    </h3>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Name") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Name%>
                </td>
            </tr>
            <%if (!string.IsNullOrEmpty(Model.Item.DefaultLanguage))
              { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core,DefaultLanguage") %>
                </td>
                <td class="tcolumna2">
                    <%= new CultureInfo(Model.Item.DefaultLanguage).DisplayName%>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Logo")%>:
                </td>
                <td class="tcolumna2">
                    <%if (Model.Item.Logo != null)
                      {	%>
                    <%= Html.ShowImage(Model.Item.Logo.Id, NetworkModule.SiteViewLogoRepository,Model.Item.Logo.Name) %>
                    <%} %>
                </td>
            </tr>
        </table>
    </div>
    <div>
    <% Html.RenderPartial("ViewActions", Model); %>
    </div>
</asp:Content>
