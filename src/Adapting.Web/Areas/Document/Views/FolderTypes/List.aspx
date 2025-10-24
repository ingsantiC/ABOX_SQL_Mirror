<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.FolderTypeListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>

    <%using (Html.BeginForm("List", "FolderTypes", FormMethod.Get))
    {%>          
          <div id="Filtros">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
          </div>
    <%}%>

    <%using (Html.BeginForm("MultipleDelete", "FolderTypes", FormMethod.Post, new { id = "form" }))
    { %>
        <div id="ListContent">    
          <div class="Caccioneslistado">

                <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>

            <div class="Caccionesindependientes">
             <% if (Model.IsNewFolderTypeEnabled)
{%>
              <%=Html.Button("newFolderType",
                                  Html.Resource("Core, NewEntity", Html.Resource("Document, FolderType").ToLower()),
                                  HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
              <%
}%>
            </div>
          </div> 
          <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize),Html.Resource("Document, FolderTypes"), true, Model.Filter.IsActive)%>   
          <%
             Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                         {
                             column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                             column.For(p => !p.IsProtected || (p.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)))
                                                   ? Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "FolderTypes", new { Id = p.Id })
                                                   : Html.ActionLink(p.Name.SingleString, "Show", "FolderTypes", new { Id = p.Id }, null).ToHtmlString()
                                                   ).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name"));

                             column.For(p => Html.ShowImageByEntity(p.Id.ToString(), FolderType.SmallEmptyFolderImage, FileRepository.ImageTypeRepository, FolderType.DefaultSmallEmptyFolderImageSource, string.Empty, string.Empty)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                             column.For(p => p.Code).Named(Html.OrderbyLink<CaseFolderType>(Html.Resource("Core, Code"), x => x.Code));
                             column.For(
                                 p =>
                                 Html.ActionLink(p.Schemas.Count.ToString(), "ListSchemas", "FolderTypes", new {id = p.Id},null)).Encode(false).Named(Html.OrderbyLink<FolderType>("Esquemas propios", x => x.Schemas.ToString())); 
                             column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                         })
                .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, FolderTypes").ToLower())))
                .Render();
           %>
          <div class="Caccioneslistado">

                <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>

            <div class="Caccionesindependientes">
                         <% if (Model.IsNewFolderTypeEnabled)
{%>
               <%=Html.Button("newFolderType",
                                  Html.Resource("Core, NewEntity", Html.Resource("Document, FolderType").ToLower()),
                                  HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
               <%
}%>
            </div>
            
          </div>  
          <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, FolderTypes"), false, Model.Filter.IsActive)%>
        </div>
    <%} %>

</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
        <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
