<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Membership.PermissionViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<asp:Content ContentPlaceHolderID="MainContent" ID="ContentViewUser" runat="server">
<br />
<% using (Html.BeginForm("Step3","Permissions",new {area="Network"},FormMethod.Post,new { id = "form", name = "form" }))
   {%>
        <%if (Model.Modules.Count()>0)
        {
            var grid = 0;
            foreach (var module in Model.Modules)
            {%>
        
               <strong ><%=module.Value %></strong>
                <table class="grid">
                    <thead>
                        <tr>
                            <th><%=Html.Resource("Core, Entity")%></th>
                            <th><%=Html.Resource("Core, Actions")%></th>
                        </tr>
                    </thead>
                    <%

                    foreach (var permission in Model.Permissions.Where(x=>x.Key.Module==module.Key).OrderBy(x=>x.Key.EntityNameTranslated))
                    {
                        var value = permission.Value;
                        grid++;
                        foreach (var p in permission.Value.Split(','))
                        {
                            // Traducimos para mostrar los nombres de las acciones
                            value = value.Replace(p.Trim(), Html.Resource("Core, " + p.Trim()));%>
                                <%=Html.Hidden(permission.Key + "_" + p.Trim() + "_u_" + Model.ItemId, "true")%>           
                         <%
                        }%>
                        <tr class="<% if (grid % 2 == 0 ){%> gridrow <%}else{%> gridrow_alternate <%}%>">
                            <td><%=permission.Key.EntityNameTranslated%></td>
                            <td><%=value%></td>
                        </tr>
                        <%
                    }%>    
                </table>
            <br />
            <%} %>

    <div id="actions">    
        <%=Html.Hidden("selectedEntitiesNames", Model.EntitiesNames)%>
        <%=Html.Hidden("h" + Model.EntityType, Model.ItemId)%>    

        <% if (!Model.IsPassiveUser){ %>
            <%=Html.SubmitButton("EditPermissions", Html.Resource("Core, Edit") + " " + Html.Resource("Core, Permissions"))%>   
        <%}%>

        <%=Html.ActionLink(Html.Resource("Core,Cancel"), "Show", Model.EntityType, new {Id = Model.ItemId}, new {})%> 
    </div>
    <%} else {%>
        <h4>No tiene ningún permiso asignado</h4>
        <br/>
        <%=Html.ActionLink(Html.Resource("Core,Cancel"), "Show", Model.EntityType, new {Id = Model.ItemId}, new {})%> 
    <%}%>
        
<%} %>

</asp:Content>