<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.KeywordListViewModel>" %>


<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">    
    <%= Html.Include().Scripts(new[] { "ListFunctions.js", "jquery.autocomplete.min.js" }).Join().Compress().Render()%>
    
    <script type="text/javascript">
        $().ready(function() {
            $("#filterString").autocomplete(AppConfig.baseUrl + "Document/Keywords/GetKeywords", {
                width: 300,
                matchContains: true
            });
        });
	</script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">    
     <%using (Html.BeginForm("List", "Keywords", FormMethod.Get, new {Id="formFilter"}))
    {%>
          <div id="Filtros">
            <fieldset id="Filtroscampos1">
                <% Html.RenderPartial("ListFilterWithEntity", Model.Filter); %>   
                
                <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
                
                <%if (Model.Filter.IsActive)
                { %>
                    <%= Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='{0}'", Url.Action("ResetFilter", new { area = "Document", paseSize = Model.ListInfo.PageSize})))%>
                <%} %>
                
            </fieldset>
          </div>          
    
    
    <table id="list2" class="scroll" cellpadding="0" cellspacing="0"><tr><td>&nbsp;</td></tr></table> 
    <div id="pager2" class="scroll" style="text-align:center;"></div> 
    
    <%}%>
    
    
    <%using (Html.BeginForm("MultipleDelete", "Keywords", FormMethod.Post, new { id = "form" }))
    { %>
        <div id="ListContent">
            <div class="Caccioneslistado">
                
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                
                <div class="Caccionesindependientes">
                  <%= Html.Button("newKeyword", Html.Resource("Core, NewF") + " " + Html.Resource("Document, Keyword").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                </div>
            </div>
              <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Keywords"), true, false)%>   
         <%
        Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
            .Columns(column =>
                         {
                             column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));                             
                             column.For(p => Html.EditViewLink(p.Word.ToString(), "Show", "Edit", "Keywords", new { Id = p.Id })).Encode(false)
                                .Named(Html.OrderbyLink(Html.Resource("Document, Keyword"),"Word"));
                             column.For(p => p.Code).Named(Html.OrderbyLink(Html.Resource("Document, Code"), "Code"));
                             column.For(p => HttpUtility.HtmlDecode(p.Definition.ToString())).Encode(false).Named(Html.Resource("Document, Definition"));
                             column.For(p => p.EntityTypeFilter).Named(Html.Resource("Document, EntityTypeFilter"));
                            
                             column.For(p => p.DateCreated).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                         })
                         .Empty(string.Format("<span class=\"tdempty\" >{0}</span>",Html.Resource("Core, NoEntityFound", Html.Resource("Document, Keywords").ToLower())))
                         .Render(); 
            
           %> 
            <div class="Caccioneslistado">

                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>

                <div class="Caccionesindependientes">
                  <%= Html.Button("newKeyword", Html.Resource("Core, NewF") + " " + Html.Resource("Document, Keyword").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                </div>
            </div> 
            <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Keywords"), false, false)%>
        </div>
    <%} %>    
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
        <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>

