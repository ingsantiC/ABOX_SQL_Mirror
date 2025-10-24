<%@ Import Namespace="Adapting.Network.Models.Contents" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<SchemaListViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
                Url.Content("~/Content/Javascript/OrderFunctions.js"))%>
    
     <script type="text/javascript" language="javascript">
        controller = "Schemas";
        area = "Core";
    </script>
	<script type="text/javascript">
				$(document).ready(function () {
					$("#pie").css("margin-top", "28%");
				});
	</script>
    
    <%
        if (string.IsNullOrEmpty(Model.EntityName) || Model.EntityName == "none")
        {
            using (Html.BeginForm("List", "Schemas", FormMethod.Get, new { id = "form2" }))
            {
            %><br />
            <br />
            <div id="chooseEntity">
                <label for="entity">
                    <strong>
                        <%= Html.S("SelectAnEntity") %></strong>
                </label>
                &nbsp;
                <%=Html.DropDownList("entity", Model.Entities, "-- " + Html.S("Entities") + " --", new { onchange = "$('#form2').submit();" })%>
            </div>
            <%}
        }else
        {                    
    %>
        
    <%using (Html.BeginForm("Search", "Fields", new { area="Network" }, FormMethod.Get))
      {%>
        <div id="Busqueda" style="right: 180px; margin-top: auto">
            <%=Html.Label(String.Format("{0}/{1} del {2}:", Html.Resource("Core, Name"), Html.Resource("Core, Code"), Html.Resource("Core, Metadata")), new { style="font-size: 100%"})%>
            <input style="margin-right: 5px" id="query" name="query" type="text" value="">
            <input title="Buscar" id="search" name="search" type="submit" value="Buscar">
        </div>
    <%}%>
        
    <%using (Html.BeginForm("MultipleDelete", "Schemas", FormMethod.Post, new { id = "form" }))
      { %>
    <%= Html.Hidden("entity", Model.EntityName) %>    
    <%= Html.Hidden("isMoving") %>
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newSection", Html.Resource("Core, New") + " " + Html.Resource("Core, Schema").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("New", "Schemas", new { entity = Model.EntityName })))%>
            </div>
        </div>
        
        <div id="ajaxGrid">
            <%Html.RenderPartial("Grid", Model); %>
        </div>
                
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newSection", Html.Resource("Core, New") + " " + Html.Resource("Core, Schema").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New", "Schemas", new { entity = Model.EntityName }) + "'")%>
            </div>
        </div>
    </div>
    <%} %>
    <%}%>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="SchemasActionsContent"
    runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
