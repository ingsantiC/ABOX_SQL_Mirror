<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.ContentsCollectorModel>" %>

<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
 <%= Html.Include().Scripts(new[] { "ListFunctions.js" }).Join().Compress().Render()%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="LocationWrapper" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData">
                <%=Html.Resource("Core, SelectedContents")%></a> </li>
        </ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <div class="listadoentabs">
            <div id="ListContent">
                <%using (Html.BeginForm("Summary", "ContentsCollector", FormMethod.Post, new { id = "form", name = "form" }))
                  {%>
                <div class="Caccioneslistado">
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.ContentsCollector.GetContents().Count(), "Caccionesmultiples")%>
                    <div class="Caccionesindependientes">
                        <%= Html.Button("confirm", Html.Resource("Core, ConfirmSelection"), HtmlButtonType.Button, "location.href='" + Url.Action(Model.ContentsCollector.ConfirmationAction,
                                                             Model.ContentsCollector.SourceController,
                                                             new
                                                                 {
                                                                     Area = Model.ContentsCollector.SourceArea,
                                                                     Id = Model.ContentsCollector.SourceEntity.Id
                                                                 })+ "'")%>
                    </div>
                </div>
                              <%=Html.ExtendedPager(Model.ContentsCollector.GetContents().AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Contents"), true, false)%>   

                <%
                      Html.Grid(Model.ContentsCollector.GetContents().AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                          .Columns(column =>
                                       {
                                           column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                           column.For(p => p.Name).Encode(false).Named(Html.OrderbyLink<StaticContent>(Html.Resource("Core, Name"), x => x.Name));
                                           column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                                       })
                                       .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Document, Annexes").ToLower())))
                                       .Render();
                %>
                 <%=Html.ExtendedPager(Model.ContentsCollector.GetContents().AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Contents"), false, false)%>   
                <div class="Caccioneslistado">
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.ContentsCollector.GetContents().Count(), "Caccionesmultiples")%>
                    <div class="Caccionesindependientes">
                        <%= Html.Button("confirm", Html.Resource("Core, ConfirmSelection"), HtmlButtonType.Button, "location.href='" + Url.Action(Model.ContentsCollector.ConfirmationAction,
                                                             Model.ContentsCollector.SourceController,
                                                             new
                                                                 {
                                                                     Area = Model.ContentsCollector.SourceArea,
                                                                     Id = Model.ContentsCollector.SourceEntity.Id
                                                                 })+ "'")%>
                    </div>
                </div>
                <% if (Model.Items.Count() > 0)
                   { %>
                <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Annexes"), false, false)%>
                <% } %>
                <%}%>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
