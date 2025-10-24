<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="System.Threading" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%= Html.Resource("Core, BasicData") %></a></li></ul>
    </div>
    <input type="hidden" name="schemaId" id="schemaId" value="<%= Model.Item.Schema.Id %>" />
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Schema") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Schema.Name.SingleString %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <strong>
                        <%=Html.Resource("Core, Format") %></strong>:
                </td>
                <td class="tcolumna2">
                    <%= Html.Resource("Core, " + Model.Item.Type) %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Code") %>
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Code %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Name") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Name.ToString(Thread.CurrentThread.CurrentCulture.Name) %>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Description") %>:
                </td>
                <td class="tcolumna2">
                    <%= HttpUtility.HtmlDecode(Model.Item.Description.SingleString)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Searchable") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Searchable ? Html.Resource("Core, Yes") : Html.Resource("Core, No") %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Compulsory") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Compulsory ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Featured") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Featured ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Compressible") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Compressible ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>
                </td>
            </tr>
            <%if (Model.Item.ViewRoles.Count > 0)
                {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Visible")%>
                </td>
                <td class="tcolumna2">
                    <ul>
                        <%
                                foreach (Role role in Model.Item.ViewRoles)
                                {
                        %>
                        <li>
                            <%=role.Name%></li>
                        <%
                                }
                                
                        %>
                    </ul>
                </td>
            </tr>
            <%} %>
            <%if (Model.Item.EditRoles.Count > 0)
                {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Editable")%>
                </td>
                <td class="tcolumna2">
                    <ul>
                        <%
                                foreach (Role role in Model.Item.EditRoles)
                                {
                        %>
                        <li>
                            <%=role.Name%></li>
                        <%
                                }
                                
                        %>
                    </ul>
                </td>
            </tr>
            <%} %>
            <%if (!string.IsNullOrEmpty(Model.Item.MinValue) || !string.IsNullOrEmpty(Model.Item.MaxValue))
        {%>
            <tr>
                <td class="tcolumna1">
                    <% if (Model.Item.Type == "Boolean" && !string.IsNullOrEmpty(Model.Item.MaxValue.ToString()))
                        { %>
                        <%=Html.Resource("Core, BooleanCode")%>:
                    <%}
                        else
                        { %>
                            <%=Html.Resource("Core, Values")%>:
                    <%} %>
                </td>
                <td class="tcolumna2">
                    <% if (Model.Item.Type == "Boolean" && !string.IsNullOrEmpty(Model.Item.MaxValue.ToString()))
                        { %>
                         <%=Model.Item.MaxValue %>                    
                    <%}
                        else
                        { %>
                            <%= Model.Item.ViewMinMaxValues(Html, Model.Item) %>
                    <%} %>
                </td>
            </tr>
            <%}%>
            <% if (!string.IsNullOrEmpty(Model.Item.DefaultValue))
           { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, DefaultValue")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.ViewDefaultValue(Html, Model.Item) %>
                </td>
            </tr>
            <%} %>
            
           <% Html.RenderExitingPartial("Network", Model.Item.Type + "FieldView", Model); %>  
            
            
        </table>
    </div>
    <!-- Fin #tabBasicData -->
    <% Html.RenderPartial("ViewActions", Model); %>
    
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
