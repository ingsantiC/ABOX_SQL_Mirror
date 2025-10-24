<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.UserStaticContentsStatsViewModel>" %>

<%@ Import Namespace="Adapting.Network.Models.Contents" %>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">   
        <%= Html.AddScript( Url.Content("~/Content/Javascript/ListFunctions.js")) %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
   <%using (Html.BeginForm("List", "StaticContentLogs", FormMethod.Get))
      {%>
    <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>
            <% if (Model.Filter.IsActive)
              { %>
                    <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='{0}'",Url.Action("ResetFilter","StaticContentLogs",new {Id=Model.Item.Id})))%>
             <%} %>

            <a href="javascript:;" id="showFilters" class="vermas" <% if(((UserStaticContentsFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, MoreFilters") %></a>
            <a href="javascript:;" id="hideFilters" class="vermenos" <% if(!((UserStaticContentsFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, HideFilters") %></a>

        </fieldset>
    </div>
    <%}%>

   
    <div id="ListContent">
        
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Registers"), true, false)%>
        <%
            Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                             {
                                 column.For(p => p.StaticContent.Name).Named(Html.Resource("Core, Content"));
                                 column.For(p => p.StaticContent.Code).Named(Html.Resource("Core, Code"));
                                 column.For(p => Html.Resource(p.Module + "," + p.Target.Name)).Named(Html.Resource("Core, EntityType"));
                                 column.For(p => Html.ParseDate(p.Date.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, Date"), "Date"));
                                 column.For(p => p.Ip).Named(Html.OrderbyLink("Ip", "Ip"));   
                         })
                         .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Registers").ToLower())))
                         .Render(); 
            
        %>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Registers"), false, false)%>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="EvenLogActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
