<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Network.Models.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<RoleFormViewModel>" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<asp:Content ID="ContentRoleHead" ContentPlaceHolderID="Head" runat="server">    
    <%= Html.AddScript(Url.Content("~/Content/Javascript/PopupLib.js"))%>    
    <script type="text/javascript">    
        function OnCloseDialog() {
            $.ajax({
                type: "GET",
                url: AppConfig.baseUrl + "Roles/UpdateUsers",
                data: "roleId= " + $("#roleId").val()  + "&userIds=" + $("#hUsers").val(),
                dataType: "html"
            });
        }
    </script>
</asp:Content>
    
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">                
    <%= Html.Hidden("roleId", Model.Item.Id) %>
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="selected"><%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>    
    
    <div id="tabBasicData" class="tab-content">
    
    <table class="grid">
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Name") %>:</td>
            <td class="tcolumna2"><%: HttpUtility.HtmlDecode(Model.Item.Name) %></td>
        </tr> 
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, Code") %>:</td>
            <td class="tcolumna2"><%= Model.Item.Code%> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%></td>
        </tr>
        <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner)) {%>
             <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, protected") %>:</td>
                <td class="tcolumna2"><%= Model.Item.IsProtected ? Html.Resource("Core, yes") : Html.Resource("Core, no") %></td>
             </tr>
        <% } %>
        <% if (!string.IsNullOrEmpty(Model.Item.Description))
           { %>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, Description") %>:</td>
            <td class="tcolumna2"><%= Model.Item.Description %></td>
        </tr>
        <%} %>
        <%if (Model.Item.Code != Role.All && Model.Item.Code != Role.Registered)
          { %>
        <tr>
            <td class="tcolumna1" ><%=Html.Resource("Core, NumEntity", Html.Resource("Core, Users"))%>:</td>
            <td class="tcolumna2">
                      <%= Html.ActionLink(Model.UserCount.ToString(), "List", "Users", new { role = Model.Item.Id.ToString(), state="all" }, null)%>
                      (<%= Html.Resource("Core, Actives")%>: <%=Html.ActionLink(Model.ActiveUserCount.ToString(), "List", "Users", new { role = Model.Item.Id.ToString(), state = "enabled" }, null)%> )              
            </td>
        </tr>   
        <%} %>
        <% if (GlobalSettings.Current.HasUserTypes)
           {%>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, UserTypes")%>:</td>
            <td class="tcolumna2"> 
                <ul>
                    <% foreach (var userType in Model.Item.UserTypes)
                        { %>
                                <li><%= Html.ActionLink(userType.Name.SingleString, "Show", "UserTypes", new { Id = userType.Id }, null)%></li>                                
                    <%  } %>
                </ul>
            </td>
        </tr>
        <%} %>
        
        
        
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, Permissions")%>:</td>
            <td class="tcolumna2"> 
                <a href="<%= Url.Action("Show", "Permissions", new { roleId = Model.Item.Id })%>"><%= Html.Resource("Core, View") + " " + Html.Resource("Core, Permissions").ToLower() %></a>                    
            </td>
        </tr>
    </table> 
       </div> <!-- Fin #tabBasicData -->                         
        
        <% Html.RenderPartial("ViewActions", Model); %>
        
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>

