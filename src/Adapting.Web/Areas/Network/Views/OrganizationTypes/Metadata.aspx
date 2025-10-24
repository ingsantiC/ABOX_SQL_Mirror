<%@ Import Namespace="Adapting.Network.Web.Models.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.OrganizationTypeFormViewModel>" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <script type="text/javascript" language="javascript">
         controller = "Core/OrganizationTypes";
     </script>
     
    <%= Html.AddScript(
                    Url.Content("~/Content/Javascript/ListFunctions.js"), 
                    Url.Content("~/Content/Javascript/OrderFunctions.js"),
                    Url.Content("~/Content/Javascript/PopupLib.js"),
                    Url.Content("~/Content/Javascript/PopupSchemas.js"))%>         
    
    
    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    
    <div id="" class="tab-content">
       
         <%using (Html.BeginForm("AddSchemas", "OrganizationTypes", FormMethod.Post, new { id = "form" }))
           { %>
           <%=Html.Hidden("hEntityTypeId", Model.Id) %>
           <%=Html.Hidden("entity", Model.Item.Entity) %>
            <div id="ListContent">
                <div class="listadoentabs">
                     <div class="Caccioneslistado">
                                               
                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.SchemaViewModel.Schemas.Count(), "Caccionesmultiples")%>
                        
                        <div class="Caccionesindependientes">
                        <% if (Model.CanAddSchemas){ %>
                            <%=Html.Button("newSchema", Html.Resource("Core, AssociateSchema"), HtmlButtonType.Button, string.Format("SelectSchema('{0}')", Url.Action("SaveSchemas", "UserTypes", new { Id = Model.Item.Id })))%>
                          <%} %>
                        </div>
                    </div> 
                                    
                    <div id="ajaxSchemasGrid">
                        <%Html.RenderPartial("SchemasGrid", Model.SchemaViewModel); %>
                    </div>
                    <div class="Caccioneslistado">
                   
                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.SchemaViewModel.Schemas.Count(), "Caccionesmultiples")%>

                        <div class="Caccionesindependientes">
                          <% if (Model.CanAddSchemas){ %>
                            <%=Html.Button("newSchema", Html.Resource("Core, AssociateSchema"), HtmlButtonType.Button, string.Format("SelectSchema('{0}')", Url.Action("SaveSchemas", "UserTypes", new { Id = Model.Item.Id })))%>
                          <%} %>
                        </div>
                    </div>         
                </div>
            </div>  
            <%= Html.Hidden("cancel",Html.Resource("Core, cancel")) %>
            <%= Html.Hidden("accept",Html.Resource("Core, accept")) %>
            <%} %>
    </div>
    
    <% Html.RenderPartial("ViewEntitySuperiorActions", Model); %>
    
    <div id="PopupSchemas" title="<%= Html.Resource("Core, SelectSchemas") %>"></div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>