<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Core.Application"%>
<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<IList<ConfigurationEntry>>" %>
  <%=Html.Include().Scripts(new[] { "ListFunctions.js", "PopupsPermission.js" }).Join().Compress().Render()%>

<script type="text/javascript">

    $(document).ready(function () {

        $("#SubmitButton").click(function () {
            var obj = $("#picker-target-holder > .row");
            var ids = "";
            var roles = "";
            $("#rolesName").remove();

            jQuery.each(obj, function (i, val) {
                var id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                roles = roles + ", " + val.innerHTML;
                ids += id + ",";
            });

            $('#Network_RoleForComment').attr("name", "Network.RoleForComment");
            $('#Network_RoleForComment').attr("value", ids);
            $('#hRoles').attr("value", ids);

        });

        var obj = $("#picker-target-holder > .row");
        var ids = "";
        var roles = "";
        $("#rolesName").remove();

        jQuery.each(obj, function (i, val) {
            var id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
            roles = roles + ", " + val.innerHTML;
            ids += id + ",";
        });


        $('#hRoles').attr("value", ids);



    });


</script>
<table>
<%
    foreach(var entry in Model)
    {
        %>
        <tr>
            <td class="tcolumna1" style="width:350px"> <%= Html.Resource("Configuration, " + entry.Keyword) %> </td>
            <td class="tcolumna2">
            <%
                if (entry.Format == FieldType.List)
                {
                    // TODO :: combo con los posibles valores de la entrada de configuraci�n %>                                
                    <%= Html.TextBox(entry.Section + "." + entry.Keyword, entry.Value, new { size = "50" })%>
                    <%
                } else if (entry.Format == FieldType.Boolean)
                {
                    %>
                        <%= Html.CheckBox(entry.Section + "." + entry.Keyword, entry.Value == "1" || entry.Value.ToLower() == "true") %>
                    <%
                } else if (entry.Format == "Password")
                {
                    %>
                        <%= Html.Password(entry.Section + "." + entry.Keyword, entry.Value, new { size = "50" })%>
                    <%
                } else if (entry.Format == "MaxActiveUsers")
                {
                        %>
                <%= Html.MaxUsers(false,entry.Value,entry.Section + "." + entry.Keyword)%>
                <%
                } else if (entry.Format == "MaxPassiveUsers")
                {
                        %>
                <%= Html.MaxUsers(true,entry.Value,entry.Section + "." + entry.Keyword)%>
                <%
                } else if (entry.Format == FieldType.Memo)
                {
                %>
                    <%= Html.TextArea(entry.Section + "." + entry.Keyword, entry.Value, new { cols = 20, rows = 5, style="width:330px" })%>
                <%
                }else if(entry.Format == FieldType.RoleLink)
                {
                    %>

                     <div id="mainContainerhRoles">
                        <%=Html.Hidden("RoleLinkDefaultValue", "")%>
                         <div class="columnaselectorpermisos">
                            <%= Html.Hidden("hRoles") %><a href="#" onclick="openDialogPopupRolesPermissions();return false;"><%=Html.Resource("Core, SelectEntityPermissions",Html.Resource("Core, Roles").ToLower()) %></a>
                        </div>
                        <br /><br />

                         <%= Html.Resource("Core, Selected") %></b>
                            <div id="Permisosseleccionados">
                                <span id="picker-target-title"></span>
                                <div style="min-height: 50px; min-width: 100px;" class="picker-target-list" id="picker-target-holder"> 
                                <% string ids = string.Empty;
                                    if (!string.IsNullOrEmpty(entry.Value))
                                    {
                                        foreach (var item in entry.Value.Split(','))
                                        {
                                            if (string.IsNullOrEmpty(item)) continue;
                                            ids += item +",";
                                        }
                                    }

                                %>
                                <%= Html.DrawRolsOnRoleLinkViewConfiguration(ids,"hRoles")%>
                               
                                <%= Html.Hidden("Network_RoleForComment") %>   
                            </div>
                          </div>
                        
                       <%-- <b><%=Html.Resource("Core, Selected")%></b>
                        <div id="Permisosseleccionados">
                            <div id="picker-target-holder-hRoles" class="picker-target-list" style="min-height: 50px;min-width: 100px;">
                                <% string ids = string.Empty;
                                    if (!string.IsNullOrEmpty(entry.Value))
                                    {
                                        foreach (var item in entry.Value.Split(','))
                                        {
                                            ids += item +",";
                                        }
                                    }
                                    %>
                                <%= Html.DrawRolsOnRoleLinkView(ids,"hRoles")%>
                                <%= Html.Hidden("Network_RoleForComment") %>   
                            </div>--%>
                       <%-- </div>--%>
                    </div>


                <%

                }
                else
                {
                    %>                          
                      <%= Html.TextBox(entry.Section + "." + entry.Keyword, entry.Value, new { size = "50" })%>                            
                    <%
                }
            %>
                        
            <%if (Html.Resource(string.Format("Configuration, {0}Help", entry.Keyword)) != string.Format("Configuration, {0}Help", entry.Keyword))
            {%>
                <%=Html.HelpTooltip(Html.Resource(string.Format("Configuration, {0}Help", entry.Keyword)), 0,false, string.Format("{0}Help", entry.Keyword), Html.S(entry.Keyword, "Configuration"))%>
            <%}%>
            </td>
            
        </tr> 
        <%
    }
%>
</table>
 <div id="popupRolesPermissions" title="Roles">
    </div>