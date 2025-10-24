<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Portal.MenuListViewModel>" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


<%= Html.AddScript(
                    Url.Content("~/Content/Javascript/ListFunctions.js"), 
                    Url.Content("~/Content/Javascript/OrderFunctions.js"))%>
                    
<script type="text/javascript">
   controller = "Menus";
   area = "Core";
</script>
          
          
 <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
 <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
 
    <div id="" class="tab-content">
        <div class="listadoentabs">   
     
    <%using (Html.BeginForm("List", "Menus", FormMethod.Post, new { id = "form"}))
     {%>
         <div id="ListContent">
            <div class="Caccioneslistado">
                <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                <div class="Caccionesindependientes">
                  <%=Html.Button("newMenu",Html.Resource("Core, New") + " " + Html.Resource("Core, Menu").ToLower(),HtmlButtonType.Button, "location.href='" + Url.Action("New", "Menus", new { siteViewId = Model.SiteView != null ? Model.SiteView.Id : 0 }) + "'")%>
                </div>
            </div>
    
            <div id="ajaxGrid">
                 <%Html.RenderPartial("Grid", Model); %>
            </div>
          
            <div class="Caccioneslistado">
                <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                <div class="Caccionesindependientes">
                  <%=Html.Button("newMenu",Html.Resource("Core, New") + " " + Html.Resource("Core, Menu").ToLower(),HtmlButtonType.Button, "location.href='" + Url.Action("New", "Menus", new { siteViewId = Model.SiteView != null ? Model.SiteView.Id : 0 }) + "'")%>
                </div>
          </div>
        </div>           
    <% }%>
   </div>
 </div>  
 <% Html.RenderPartial("ViewEntitySuperiorActions", Model); %>
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
        <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
