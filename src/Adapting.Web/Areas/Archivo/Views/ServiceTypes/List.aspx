<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ServiceTypeListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>

     <%using (Html.BeginForm("List", "ServiceTypes", FormMethod.Get))
    {%>          
          <div id="Filtros">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
          </div>
    <%}%>

    <%using (Html.BeginForm("MultipleDelete", "ServiceTypes", FormMethod.Post, new { id = "form" }))
    { %>
        <div id="ListContent">    
          <div class="Caccioneslistado">

                <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>

            <div class="Caccionesindependientes">
              <%= Html.Button("newServiceType", Html.Resource("Core, NewEntity", Html.Resource("Archivo, ServiceType").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
            </div>
          </div> 
          <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Archivo, ServiceType"), true, Model.Filter.IsActive)%>   
          <%
             Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                         {
                             column.For(p => (!p.Code.Equals("RootServiceType") ? Html.CheckThis(p.Id) : string.Empty)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                             column.For(p => !p.IsProtected || (p.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)))
                                                   ? Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "ServiceTypes", new { Id = p.Code })
                                                   : Html.ActionLink(p.Name.SingleString, "Show", "ServiceTypes", new { Id = p.Code }, null).ToHtmlString()
                                                   ).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name"));
                                         
                             column.For(p => p.Code).Named(Html.OrderbyLink<ServiceType>(Html.Resource("Core, Code"), x => x.Code));
                             column.For(
                                 p =>
                                 Html.ActionLink(p.Schemas.Count.ToString(), "ListSchemas", "ServiceTypes", new { id = p.Id }, null)).Encode(false).Named(Html.OrderbyLink<ServiceType>("Esquemas propios", x => x.Schemas.ToString())); 
                             column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                         })
                .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Archivo, ServiceType").ToLower())))
                .Render();
           %>
          <div class="Caccioneslistado">

                <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>

            <div class="Caccionesindependientes">
               <%= Html.Button("newServiceType", Html.Resource("Core, NewEntity", Html.Resource("Archivo, ServiceType").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
            </div>
            
          </div>  
          <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Archivo, ServiceType"), false, Model.Filter.IsActive)%>
        </div>
    <%} %>

</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
        <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
