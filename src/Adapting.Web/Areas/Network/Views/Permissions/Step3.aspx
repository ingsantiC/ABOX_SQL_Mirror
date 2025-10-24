<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Membership.PermissionViewModel>" %>

<asp:Content runat="server" ContentPlaceHolderID="Head">
    
    <script type="text/javascript">

        function CheckColumn(id) {

            $("[id*=" + id + "]").attr('checked', $("#ckAll_" + id).is(':checked'));
        }       

    </script>
    

</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" ID="ContentViewUser" runat="server">
    
    
    <% using (Html.BeginForm("Set","Permissions",new {area="Network"},FormMethod.Post,new { id = "form", name = "form" }))
    {  
    %>
    <%= Html.Hidden("selectedEntitiesNames", Model.SelectedEntitiesNames)%>
    <%= Html.Hidden("hUsers", Model.HiddenUsers) %>
    <%= Html.Hidden("hRoles", Model.HiddenRoles) %>
    <%= Html.Hidden("hOrganizations", Model.HiddenOrganizations) %>
    <div id="Asignacionpermisos">
    
    <table class="grid">
    <thead>
        <tr>
            <th scope="col"></th>
            <th scope="col"></th>
           <% foreach (var role in Model.SelectedRoles)
           {%>
                <th scope="col" class="tcolumnacheck">
                    <%= Html.CheckBox("ckAll_" + role.Id, new { onclick = "CheckColumn('" + role.Id + "')" })%>
                    <%= Html.Image(Url.Content("~/Content/Images/roles_16x16.png"), role.Name)%>
                    <%=role.Name %>
                </th>
           <%} %>
            <% foreach (var user in Model.SelectedUsers)
           {%>
                <th scope="col" class="tcolumnacheck">
                    <%= Html.CheckBox("ckAll_" + user.Id, new { onclick = "CheckColumn('" + user.Id + "')" })%>
                    <%= Html.Image(Url.Content("~/Content/Images/user.png"), user.Name) %>
                    <%=user.Name%>
                </th>
           <%} %>
            <% foreach (var organization in Model.SelectedOrganizations)
           {%>
                <th scope="col" class="tcolumnacheck">
                    <%= Html.CheckBox("ckAll_" + organization.Id, new { onclick = "CheckColumn('" + organization.Id + "')" })%>
                    <%= Html.Image(Url.Content("~/Content/Images/organizations_16x16.png"), organization.Name) %>
                    <%=organization.Name%>
                </th>
           <%} %>
           
        </tr>
        </thead>
        <tbody>
        <%
        foreach (var entity in Model.SelectedEntities)
        {%>
           <tr class="<% if (Model.SelectedEntities.IndexOf(entity) % 2 == 0 ){%> gridrow <%}else{%> gridrow_alternate <%}%>">
           
                <td rowspan="<%=Model.TraslatedEntitiesPermissions[entity.EntityName].Count == 0 ? 1 :Model.TraslatedEntitiesPermissions[entity.EntityName].Count %>"  ><b><%= Html.Resource(entity.Module + ", "+ entity.EntityName) %></b></td>
               <%  bool hasPermissions = Model.TraslatedEntitiesPermissions.ContainsKey(entity.EntityName) &&
                                              Model.TraslatedEntitiesPermissions[entity.EntityName] != null &&
                                              Model.TraslatedEntitiesPermissions[entity.EntityName].Count > 0;

                        var firstPermission = hasPermissions ? Model.TraslatedEntitiesPermissions[entity.EntityName][0] : null;

                        bool highlight = firstPermission != null &&
                                        (firstPermission.Action == "Edit" ||
                                         firstPermission.Action == "Delete" ||
                                         firstPermission.Action == "View" ||
                                         firstPermission.Action == "New");
                    %>
                    <td>
                        <% if (highlight) { %><b><% } %>
                        <%= firstPermission != null ? firstPermission.TranslatedAction : string.Empty %>
                        <% if (highlight) { %></b><% } %>
                    </td>
                   <%if (Model.TraslatedEntitiesPermissions.ContainsKey(entity.EntityName) &&
                            Model.TraslatedEntitiesPermissions[entity.EntityName].Count > 0 &&
                            Model.SelectedRoles != null)
                        {
                            var entityPermission = Model.TraslatedEntitiesPermissions[entity.EntityName][0];

                            foreach (var role in Model.SelectedRoles)
                            {
                                string checkboxName = entityPermission.Entity + "_" + entityPermission.Action + "_r_" + role.Id;
                                string viewDataKey = entity.EntityName + "_r_" + role.Id + "_ActionsChecked";
                                string checkedValue = ViewData[viewDataKey].ToString() ?? "";
                                bool isChecked = checkedValue.Contains("_" + entityPermission.Action + ",");

                        %>
                                <td class="tcolumnacheck">
                                    <%= Html.CheckBox(checkboxName, isChecked) %>
                                </td>
                        <%  }
                        }  %>
                    <% if (Model.TraslatedEntitiesPermissions.ContainsKey(entity.EntityName) &&
                            Model.TraslatedEntitiesPermissions[entity.EntityName].Count > 0  &&
                            Model.SelectedUsers != null)
                        {
                            var entityPermission = Model.TraslatedEntitiesPermissions[entity.EntityName][0];

                            foreach (var user in Model.SelectedUsers)
                            {
                                string checkboxName = entityPermission.Entity + "_" + entityPermission.Action + "_u_" + user.Id;
                                string viewDataKey = entity.EntityName + "_u_" + user.Id + "_ActionsChecked";
                                string checkedValue = ViewData[viewDataKey].ToString() ?? "";
                                bool isChecked = checkedValue.Contains("_" + entityPermission.Action + ",");

                        %>
                                <td class="tcolumnacheck">
                                    <%= Html.CheckBox(checkboxName, isChecked) %>
                                </td>
                        <%}
                        } %>

                       <% if (Model.TraslatedEntitiesPermissions.ContainsKey(entity.EntityName) &&
                                Model.TraslatedEntitiesPermissions[entity.EntityName].Count > 0 &&
                                Model.SelectedOrganizations != null)
                            {
                                var entityPermission = Model.TraslatedEntitiesPermissions[entity.EntityName][0];

                                foreach (var organization in Model.SelectedOrganizations)
                                {
                                    string checkboxName = entityPermission.Entity + "_" + entityPermission.Action + "_o_" + organization.Id;
                                    string viewDataKey = entity.EntityName + "_o_" + organization.Id + "_ActionsChecked";
                                    string checkedValue = ViewData[viewDataKey].ToString() ?? "";
                                    bool isChecked = checkedValue.Contains("_" + entityPermission.Action + ",");

                            %>
                                    <td class="tcolumnacheck">
                                        <%= Html.CheckBox(checkboxName, isChecked) %>
                                    </td>
                            <% }
                            }%>

               <% if (Model.TraslatedEntitiesPermissions[entity.EntityName].Count == 0)
                { %>
                 <td></td>
                <%} %>

           </tr>
           <%
               for (int numPermission = 1; numPermission < Model.TraslatedEntitiesPermissions[entity.EntityName].Count; numPermission++)
            {%>
                <tr class="<% if (Model.SelectedEntities.IndexOf(entity) % 2 == 0 ){%> gridrow <%}else{%> gridrow_alternate <%}%>">
                    <td><%if (Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action == "Edit" || Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action == "Delete" || Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action == "View" || Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action == "New")
                          {%><b><%} %><%=Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].TranslatedAction%><%if (Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action == "Edit" || Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action == "Delete" || Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action == "View" || Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action == "New"){%></b><%} %></td>
                    <% foreach (var role in Model.SelectedRoles)
                       {%>
                       <td class="tcolumnacheck">
                            <%= Html.CheckBox(Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Entity + "_" + Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action + "_r_" + role.Id, ViewData[entity.EntityName + "_r_" + role.Id + "_ActionsChecked"].ToString().Contains("_" + Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action + ","))%>
                       </td>
                    <%} %>
                    <% foreach (var user in Model.SelectedUsers)
                       {%>
                        <td class="tcolumnacheck">
                           <%= Html.CheckBox(Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Entity + "_" + Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action + "_u_" + user.Id, ViewData[entity.EntityName + "_u_" + user.Id + "_ActionsChecked"].ToString().Contains("_" + Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action + ","))%>
                        </td>
                    <%} %>
                    <% foreach (var organization in Model.SelectedOrganizations)
                       {%>
                       <td class="tcolumnacheck">
                            <%= Html.CheckBox(Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Entity + "_" + Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action + "_o_" + organization.Id, ViewData[entity.EntityName + "_o_" + organization.Id + "_ActionsChecked"].ToString().Contains("_" + Model.TraslatedEntitiesPermissions[entity.EntityName][numPermission].Action + ","))%>
                       </td>
                    <%} %>
                </tr>
            <%}%> 

            
        <%} %>
        </tbody>
    </table>

    <br/>
    <%=Html.SubmitButton("submitButton", Html.Resource("Core, AssignPermissions"))%>
    <%=Html.ActionLink(Html.Resource("Core, Cancel"),"Step1")%>
    <%}%>
    
</div>

   
</asp:Content>

