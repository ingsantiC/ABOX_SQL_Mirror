<%@ Import Namespace="Adapting.Core.Web.Models.Search" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<SearchBoxViewModel>" %>
<%//= Html.DropDownList("entityUser", new SelectList(Model.KnownEntities, "key", "value", Model.Entity.Name), "Seleccione entidad", new { Name = "entity" })%>
<%= Html.Hidden("userSearchBox", true)%>
<%= Html.Hidden("entities", Model.AvailableEntities)  %>
<%=Html.HelpTooltip("searchhelpsimple") %>
<%= Html.Hidden("module",Model.Module!=null? Model.Module.Name : string.Empty) %>
<%= Html.ImageActionLink(Url.Content("~/content/images/search.png"),Html.Resource("Core, AdvancedSearch"),"AdvancedSearch","Search",new {area = "Network",module = Model.Module.Name, entity = Model.Entity == null ? string.Empty : Model.Entity.Name}) %>
<%= Html.TextBox("query", Model.Query ?? Html.Resource("Core, SearchName") + "...",new {@style="width:120px" })%>
<% if (Model.ModuleEntities != null && Model.ModuleEntities.Any())
    {
%>
    <%= Html.DropDownList("entitySelected", new SelectList(Model.ModuleEntities, "key", "value", Model.DefaultSearch), Html.Resource("Core, SelectEntityInSearch"))%> 
    <%
    } %>

<script type="text/javascript">

    $(document).ready(function () {
        $("#entitySelected").change(function () {
            var selectedItemText = $(this).children("option:selected").val();
            if (selectedItemText.includes("Compressed")) {
                $("#Ebusqueda").css("width", "310px");
                $("#entitySelected").css("width", "39%");
            } else {
                $("#Ebusqueda").css("width", "270px");
                $("#entitySelected").css("width", "31%");
            }
        });


    });
</script>

<%--<%= Html.Button("search", string.Empty, HtmlButtonType.Submit,string.Empty,new{Title=Html.Resource("Core, Search")})%>--%>
