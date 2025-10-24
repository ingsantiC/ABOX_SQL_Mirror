<%@ Import Namespace="Adapting.Core.Web.Models.Search" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<SearchBoxViewModel>" %>
<%= Html.Hidden("entities", Model.AvailableEntities)  %>
<%= Html.Hidden("module", Model.Module.Name)%>

<%= Html.TextBox("query", Model.Query ?? Html.Resource("Core, Search") + "...") %>

    <% if (Model.ModuleEntities != null && Model.ModuleEntities.Any())
    {
    %>
    <%= Html.DropDownList("entitySelected", new SelectList(Model.ModuleEntities, "key", "value", Model.DefaultSearch), Html.Resource("Core, SelectEntityInSearch"))%> 
    <%
    } %>
    <select id="selectBaseContacts" name="selectBaseContacts" Hidden>
        <option value="EspContact"> <%=Html.Resource("Core, EspContact")%> </option>
        <option value="EstateContact"> <%=Html.Resource("Core, EstateContact")%> </option>
        <option value="BusinessContact"> <%=Html.Resource("Core, BusinessContact")%> </option>
        <option value="UserContact"> <%=Html.Resource("Core, UserContact")%> </option>
    </select>
<%= Html.SubmitButton("searchAdmin", Html.Resource("Core, Search"), new { Title = Html.Resource("Core, Search") })%>

<% if (Model.Entity != null)
   {%>
<span id="vermasbusqueda">
    <%=Html.ActionLink(Html.Resource("Core, GotoEntity", Html.Resource("Core, AdvancedSearch")), "AdvancedSearch", "Search", new { area = "Network", module = Model.Module.Name, entity = Model.Entity == null ? string.Empty : Model.Entity.Name }, new { Class = "vermas", Title = Html.Resource("Core, GotoEntity", Html.Resource("Core, AdvancedSearch")) })%>
</span> 
<%}else
   { %>
    <span id="Span1">

    <%=Html.ActionLink(Html.Resource("Core, GotoEntity", Html.Resource("Core, AdvancedSearch")), "AdvancedSearch", "Search", new { area = "Network", module = Model.Module.Name, entity = "Document" }, new { Class = "vermas", Title = Html.Resource("Core, GotoEntity", Html.Resource("Core, AdvancedSearch")) })%>
    </span> 
<% }%>
<script type="text/javascript">
    var defaultText = '<%= Html.Resource("Core, Search")+"..." %>';
    $('#query').focus(function () { if ($(this).val() == defaultText) $(this).val(''); });
    $("#query").live("click", function () {
        $(this).val('');
    });
</script>

<script type="text/javascript">
    window.addEventListener('DOMContentLoaded', (event) => {

            if ($("#Busqueda > #entitySelected")[0].value == "basecontact") {

                $("#selectBaseContacts").removeAttr("Hidden");
            }
            
            
            $("#Busqueda > #entitySelected").change(function () {
                
                if ($("#Busqueda > #entitySelected")[0].value == "basecontact") {

                    $("#selectBaseContacts").removeAttr("Hidden");
                }
                else {
                    $("#selectBaseContacts").attr("Hidden","true");
                }
                
            });
           
            if ($("#Busqueda > #entitySelected")[0].innerHTML.toString().toLowerCase().search(/basecontact/) >= 0) {
                $("#searchAdmin").click(function () {

                    if ($("#Busqueda > #entitySelected")[0].value == "") {

                        alert("Debe seleccionar una entidad");

                        return false;
                    }
                })
            }
            
        });
</script>
