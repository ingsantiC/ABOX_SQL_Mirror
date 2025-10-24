<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<StaticPermissionsViewModel>" %>
<%@ Import Namespace="Adapting.Network.Web.Models.Contents" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<% if (Model.AllPermissions.Count() > 0)
   { %>
<table class="grid">
     
    <caption><%=Html.Resource("Core, Permissions")%> <%=  Model.IsInheritanceBroken ? string.Format(" ({0})", Html.Resource("Core, InheritanceBroken")) : string.Empty%></caption>
    
    <% foreach (var rolePermissions in Model.AllPermissions.OrderBy(x=>x.Value.Name)) 
       {%>
         
            <tr>
               <td class="tcolumna1" style="width: 150px">                                                
                        <%= rolePermissions.Value.Name%>
                        <%= Html.Image(Url.Content("~/Content/Images/" + rolePermissions.Value.ImageEntityName), rolePermissions.Value.Name)%>
                    </td>
                    <td class="tcolumna2">
                        <% if (Model.LocalPermissions.ContainsKey(rolePermissions.Key))
                           {%>
                                <strong style="text-transform: none"><%=Html.Resource(string.Format("Core, Permissions{0}", Html.StaticPermissionName(Model.LocalPermissions[rolePermissions.Key].PermissionInfo)))%></strong>
                        <%}
                           else
                           {%>   
                                <%= Html.Resource(string.Format("Core, Permissions{0}", Html.StaticPermissionName(Model.AllPermissions[rolePermissions.Key].PermissionInfo))) %>
                        <% }%>
                    </td>                     
            </tr>
        
         <% } %>
</table>
<% } %>

<br />

<% if (!Model.IsInheritanceBroken){ %> 
    <p> <%=Html.Resource("Core, PermissionsCaption")%> </p>
<% } %>
