<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.News.Domain" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.StaticContentCategoryListViewModel>" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>


<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">   
        <%= Html.Include().Scripts(new[] { "ListFunctions.js" }).Join().Compress().Render()%>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <%using (Html.BeginForm("List", "Categories", FormMethod.Get, new {Id="formFilter"}))
    {%>
          <div id="Filtros">
            <fieldset id="Filtroscampos1">
                <% Html.RenderPartial("ListFilter", Model.Filter); %>                            
                <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
                
                <%if (Model.Filter.IsActive)
                { %>
                    <%= Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='{0}'", Url.Action("ResetFilter", new { area = "News" })))%>
                <%} %>
                
            </fieldset>
          </div>    
    <%}%>
    
    <%using (Html.BeginForm("List", "Categories", FormMethod.Post, new { id = "form" }))
     {%>
     <div id="ListContent">   
            <div class="Caccioneslistado">
                    <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                <div class="Caccionesindependientes">
                  <%=Html.Button("newCategory",
                                   Html.Resource("Core, NewF") + " " + Html.Resource("News, category").ToLower(),
                                   HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                </div>
            </div>
            <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, Categories"), true, false)%>      
            <%
            Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                             {
                                 column.For(p => p.IsProtected ? string.Empty : Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                 column.For(p => Html.EditViewLink(p.Name, "Show", "Edit", "Categories", new { Id = p.Id })).Encode(false).Named(Html.OrderbyLink<Category>(Html.Resource("Core, Name"), x => x.Name));
                                 column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                             })
                             .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("News, Categories").ToLower()))
                             .Render(); 
           %>
            <div class="Caccioneslistado">
                    <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                <div class="Caccionesindependientes">
                  <%=Html.Button("newCategory",
                                   Html.Resource("Core, NewF") + " " + Html.Resource("News, category").ToLower(),
                                                         HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                </div>
            </div>
            <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, Categories"), false, false)%>     
        </div>
    <%}%>
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="CategoriesActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
