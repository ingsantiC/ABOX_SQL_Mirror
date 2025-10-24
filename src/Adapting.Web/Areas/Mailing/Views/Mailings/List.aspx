<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"  Inherits="System.Web.Mvc.ViewPage<Adapting.Mailing.Models.MailingListViewModel>" %>
<%@ Import Namespace="Adapting.Mailing.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript( Url.Content("~/Content/Javascript/ListFunctions.js")) %>
   
    <%using (Html.BeginForm("List", "Mailings", FormMethod.Get,new{Area="Mailing"}))
    {%>          
          <div id="Filtros">
            <fieldset id="Filtroscampos1"> 
                <% Html.RenderPartial("ListFilter", Model.Filter); %>
                <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
                
                <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>
                <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='{0}'", Url.Action("ResetFilter", new { paseSize = Model.ListInfo.PageSize})))%>
            </fieldset>
          </div>
    <%}%>
    
    <%using (Html.BeginForm("MultipleDelete", "Roles", FormMethod.Post, new { id = "form" }))
    { %>
        <div id="ListContent">
            <div class="Caccioneslistado">
                
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, 1, "Caccionesmultiples")%>
                
                <div class="Caccionesindependientes">
                  <%= Html.Button("newMailing", Html.Resource("Core, NewEntity", Html.Resource("Mailing, SingularMailing").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                </div>
            </div>
              <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Mailing, Mailings"), true, Model.Filter.IsActive)%>   
         <%
        Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
            .Columns(column =>
                         {
                             column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                             column.For(p => p.IsSended ? Html.ActionLink(p.Subject.Shorten(250), "Show", new { Area = "Mailing", Controller = "Mailings", Id = p.Id }).ToHtmlString() : Html.EditViewLink(p.Name, "Show", "Edit", "Mailings", new { Id = p.Id })).Encode(false).Named(Html.OrderbyLink<Mailing>(Html.Resource("Core, Name"), x => x.Name));
                             // Muestra icono si el documento esta bloqueado
                             // Muestra icono si el documento esta archivado          
                             column.For(p => Html.Image(Url.Content("~/Content/Images/closed.png"), Html.Resource("Document, archived"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsSended).Encode(false);          

                             column.For(p => p.Code).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code"));
                             column.For(p => p.IsSended ? Html.Resource("Core, Yes") : Html.Resource("Core, No")).Named(Html.Resource("Mailing, Sent"));
                             column.For(p => p.SendDate.HasValue ? Html.ParseDate(p.SendDate.Value) : Html.Resource("Mailing, Not_Sent")).Named(Html.OrderbyLink(Html.Resource("Mailing, SendDate"), "SendDate"));
                             column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime()))
                                 .Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));

                         })
                         .Empty(string.Format("<span class=\"tdempty\" >{0}</span>",Html.Resource("Core, NoEntityFound", Html.Resource("Mailing, Mailings").ToLower())))
                         .Render(); 
            
           %> 
            <div class="Caccioneslistado">

                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions,1, "Caccionesmultiples")%>

                <div class="Caccionesindependientes">
                  <%= Html.Button("newMailing", Html.Resource("Core, NewEntity", Html.Resource("Mailing, Mailings").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                </div>
            </div> 
            <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Mailing, Mailings"), false, Model.Filter.IsActive)%>
        </div>
    <%} %>   
</asp:Content>