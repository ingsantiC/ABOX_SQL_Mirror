<%@ Import Namespace="Adapting.Network.Models.Contents" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.RequestFormListViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
                Url.Content("~/Content/Javascript/OrderFunctions.js"))%>
    
     <script type="text/javascript" language="javascript">
        controller = "Schemas";
        area = "Core";
    </script>
    
    <%using (Html.BeginForm("MultipleDelete", "RequestForm", FormMethod.Post, new { id = "form" }))
      { %>
    <%= Html.Hidden("isMoving") %>
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newSection", Html.Resource("Core, New") + " " + Html.Resource("Document, RequestForm").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("New", "RequestForm")))%>
            </div>
        </div>
        
        <div id="ajaxGrid">
            <%Html.RenderPartial("Grid", Model); %>
        </div>
                
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newSection", Html.Resource("Core, New") + " " + Html.Resource("Document, RequestForm").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New", "RequestForm") + "'")%>
            </div>
        </div>
    </div>
    <%} %>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="SchemasActionsContent"
    runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
