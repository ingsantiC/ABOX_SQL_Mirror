<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Contents.StaticPermissionsViewModel>" %>

<asp:Content ContentPlaceHolderID="MainContent" ID="ContentViewUser" runat="server">
 <%=Html.Include().Scripts(new[] { "ListFunctions.js", "PopupsPermission.js","adapting.common.js", "adapting.network.popups.permissions.js"}).Join().Compress().Render()%>

    <script type="text/javascript">
        $(document).ready(function () {

            $("#addCurrentRoles").click(function () {
                var popupPermissions = adapting.network.popups.permissions;
                var url = '<%=Url.Action("AddCurrentRoles","StaticPermissions") %>';
                $.ajax({
                    url: url,
                    type: 'post',
                    dataType: "json",
                    data: 'contentId=' + $("#StaticContentsIds").val(),
                    success: function (data) {
                        $.each(data, function (i, val) {
                            if ($("#picker-target-holder").find("#target-" + val.entity + "_" + val.entityId).length == 0) {
                                var image = popupPermissions.getRoleImage(val.entity);
                                $("#picker-target-holder").append("<span id='target-" + val.entity + "_" + val.entityId + "' class='row' onclick=\"deleteElement  ('" + val.entityId + "','" + val.entity + "','" + val.dialogId + "');\">"+image+" " + val.roleName + "</span> ");
                                $("#" + val.dialogId).val($("#" + val.dialogId).val() + val.entityId + ",");
                            }
                        });

                    }
                });
            });

        });
        </script>

<%
    using (Html.BeginForm("Step2","StaticPermissions",FormMethod.Post))
    {%>
        <%= Html.Hidden("StaticContentsIds", Model.StaticContentsIds) %>     
        <%= Html.Hidden("urlReferer", Model.UrlReferer) %>   
        <div id="Criteriospermisos">
               <%= Html.Resource("Core, Step2Permissions") %> <br />
               <% foreach (var staticContent in Model.StaticContents)
                  {%>
                    <b><%= staticContent.Name%></b><br />
               <%} %>
        </div>
        <div id="Cselectorpermisos">
                <div class="columnaselectorpermisos">
                    <%= Html.Hidden("hRoles") %><a href="#" onclick="openDialogPopupRolesPermissions(); return false;"> <%= Html.Resource("Core, Select") + " " + Html.Resource("Core, Roles").ToLower()%></a>
                </div> 
                <div class="columnaselectorpermisos">
                    <%= Html.Hidden("hUsers") %><a href="#" onclick="openDialogPopupUsers(); return false;"> <%= Html.Resource("Core, Select") + " " + Html.Resource("Core, Users").ToLower() %></a>
                </div>
                <div class="columnaselectorpermisos">
                    <%= Html.Hidden("hOrganizations") %><a href="#" onclick="openDialogPopupOrganizations(); return false;"> <%= Html.Resource("Core, Select") + " " + Html.Resource("Core, Organizations").ToLower() %></a>
                </div>            
        </div>
                <b><%= Html.Resource("Core, Selected") %></b> <% if (!Model.IsMultipleAssignment) { %> (<a href="#" id="addCurrentRoles"><%= Html.Resource("Core, AddCurrentRoles") %></a>) <%} %>
                <div id="Permisosseleccionados">
                        <div id="picker-target-holder" class="picker-target-list" style="min-height:50px; min-width:100px;">
                			
		                </div>
		                <%=Html.ValidationMessage("picker-target-holder")%>
                    <span id="picker-target-title"></span>
                    <div style="min-height: 50px; min-width: 100px;" class="picker-target-list" id="Div1">
                    </div>
                    <%=Html.ValidationMessage("picker-target-holder")%>
                </div>
                   
                <%= Html.Hidden("accept",Html.Resource("Core, Accept")) %>
                <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
                <%=Html.SubmitButton("submitButton", Html.Resource("Core, Continue")) %>
                <a href="<%= Url.Content(Model.UrlReferer)%>"><%=Html.Resource("Core, Cancel") %></a><br/><br/>


               <% if (!Model.IsMultipleAssignment)
                  {%>             
                    <% Html.RenderPartial("ViewPermissions", Model); %><br />
                <%} %>                                                
  <%} %>

   <div id="popupUsers" title="<%= Html.Resource("Core, Users") %>"></div>      
   <div id="popupRolesPermissions" title="<%= Html.Resource("Core, Roles") %>"></div>
   <div id="PopuphOrganizations" title="<%= Html.Resource("Core, Organizations") %>"></div>
</asp:Content>
