<%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<ContainerTypeFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <script type="text/javascript" language="javascript">
        controller = "Archivo/ContainerTypes";
    </script>

    <%= Html.AddScript(
                    Url.Content("~/Content/Javascript/ListFunctions.js"),                    
                    Url.Content("~/Content/Javascript/PopupLib.js"),
                    Url.Content("~/Content/Javascript/PopupSchemas.js"))%>
    
    <%= Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <%= Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <div id="" class="tab-content">
        <%using (Html.BeginForm("AddSchemas", "ContainerTypes", FormMethod.Post, new { id = "form" }))
          { %>
        <%=Html.Hidden("hEntityTypeId", Model.Item.Id)%>
        <%=Html.Hidden("entity", Model.Item.Entity) %>
         <%=Html.Hidden("Code", Model.Item.Code) %>
        <div id="ListContent">
            <div class="listadoentabs">
                 <div class="Caccioneslistado">
                     <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.SchemaViewModel.Schemas.Count(), "Caccionesmultiples")%>

                     <div class="Caccionesindependientes">
                         <%=Html.Button("newSchema", Html.Resource("Core, AssociateSchema"), HtmlButtonType.Button, string.Format("SelectSchema('{0}')", Url.Action("SaveSchemas", "ContainerTypes", new { Id = Model.Item.Code })))%>
                     </div>
                </div> 
                <div id="ajaxSchemasGrid">
                    <%Html.RenderPartial("SchemasGrid", Model.SchemaViewModel); %>
                </div>
                <div class="Caccioneslistado">
                   <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.SchemaViewModel.Schemas.Count(), "Caccionesmultiples")%>

                   <div class="Caccionesindependientes">
                       <%=Html.Button("newSchema", Html.Resource("Core, AssociateSchema"), HtmlButtonType.Button, string.Format("SelectSchema('{0}')", Url.Action("SaveSchemas", "ContainerTypes", new { Id = Model.Item.Code })))%>
                   </div>
                </div> 
            </div>
        </div>
            <%= Html.Hidden("cancel",Html.Resource("Core, cancel")) %>
            <%= Html.Hidden("accept",Html.Resource("Core, accept")) %>
        <%} %>
    </div>
    <%=Html.ActionLink(Html.Resource("Core,Cancel"), "List", "ContainerTypes")%>

    <% Html.RenderPartial("ViewEntitySuperiorActions", Model); %>
    <div id="PopupSchemas" title="<%= Html.Resource("Core, SelectSchemas") %>">
    </div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
