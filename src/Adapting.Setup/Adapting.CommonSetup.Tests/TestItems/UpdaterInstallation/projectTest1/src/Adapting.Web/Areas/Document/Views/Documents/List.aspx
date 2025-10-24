<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentListViewModel>" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"))%>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <form name="searchForm" action="<%= Url.Action("Search", "Search", new {area="Network"}) %>" method="get">    
        <div id="Busqueda">
            <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Document", entity = "Document" });%>        
        </div>    
    </form>
    
     <%using (Html.BeginForm("List", "Documents", FormMethod.Get))
    {%>          
          <div id="Filtros">
            <fieldset id="Filtroscampos1"> 
                <% Html.RenderPartial("ListFilter", Model.Filter); %>
                <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
                
                <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>
                <%if (Model.Filter.IsActive)
                 {%>
                    <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='{0}'", Url.Action("ResetFilter", new { paseSize = Model.ListInfo.PageSize})))%>
                <%} %>
               <a href="javascript:;" id="showFilters" class="vermas" <% if(((DocumentFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, MoreFilters") %></a>
               <a href="javascript:;" id="hideFilters" class="vermenos" <% if(!((DocumentFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, HideFilters") %></a>

            </fieldset>
          </div>
    <%}%>
    
    
    <%using (Html.BeginForm("MultipleDelete", "Documents", FormMethod.Post, new { id = "form", name = "form" }))
      {%>
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%=Html.Button("newDocument",
                                           Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(),
                                           HtmlButtonType.Button, "location.href='New_Step1'")%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Documents"), true, Model.Filter.IsActive)%>
        <% Html.RenderPartial("Document", "DocumentsGrid", Model); %>
        <div class="Caccioneslistado">
            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%=Html.Button("newDocument",
                                           Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(),
                                           HtmlButtonType.Button, "location.href='New_Step1'")%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.Where(x => x.IsActiveVersion).AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Documents"), false, false)%>
    </div>
    <%}%>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="DocumentActionsContent"
    runat="server">
    <%=Html.DrawActionBox(Url, Model.RelatedActions)%>
</asp:Content>
