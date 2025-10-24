<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Membership.PermissionViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<%= Html.AddScript(Url.Content("~/Content/Javascript/ui.datepicker-es.js"),
                   Url.Content("~/Content/Javascript/ListFunctions.js")) %>
    
   
    <%using (Html.BeginForm("Step1", "Permissions", FormMethod.Get))
    {%>          
          <div id="Filtros">
            <% Html.RenderPartial("ListFilter"); %>
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
          </div>
    <%}%>
    
    <%using (Html.BeginForm("Step2", "Permissions", FormMethod.Post, new { id = "form" }))
    { %>
        <div id="ListContent">    
          <div class="Caccioneslistado">
              <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
             <div class="Caccionesindependientes"></div>
          </div> 
          <%=Html.ExtendedPager((Model.Items).AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Entities"), true,Model.Filter.IsActive)%>   
          <%
              Html.Grid((Model.Items.OrderBy(x => x.EntityNameTranslated)).AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                {
                    column.For(p => Html.CheckThis(p.Entity)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                    column.For(p => p.EntityNameTranslated).Named(Html.OrderbyLink(Html.Resource("Core, Entity"), "Entity"));
                    column.For(p => Html.Resource(string.Format("Core, {0}Module", p.Module))).Named(Html.OrderbyLink(Html.Resource("Core, Module"), "Module"));
                })
                .Empty(string.Format("<span class=\"tdempty\" >{0}</span>",Html.Resource("Core, NoPermissionsEntities")))
                .Render();
          
           %>
            
          <div class="Caccioneslistado">
             <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
             <div class="Caccionesindependientes"></div>
          </div>  
        <%=Html.ExtendedPager((Model.Items).AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Entities"), false, Model.Filter.IsActive)%>   
     </div>
    <%} %>

</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
        <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>