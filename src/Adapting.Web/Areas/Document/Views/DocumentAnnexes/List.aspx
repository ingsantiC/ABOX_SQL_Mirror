<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<DocumentAnnexListViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(/*Url.Content("~/Content/Javascript/ListFunctions.js"),*/
             Url.Content("~/Content/Javascript/PopupLib.js")  ,
             Url.Content("~/Content/Javascript/PopupLinkLib.js"),
             Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"),
             Url.Content("~/Content/Javascript/workflow-tooltip.js"),
             
             Url.Content("~/Content/Javascript/TabFunctions.js"),
             Url.Content("~/Content/Javascript/CommentsFunctions.js"),
             Url.Content("~/Content/Javascript/PopupRebuildDocumentLib.js")
	    )%>
    
    

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="LocationWrapper" runat="server">
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Document.Folder, false) %>
    </div>
    <% Html.RenderPartial("Document", "DocumentHeader", Model.Document); %>
</asp:Content>
<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">
    <% if(((DocumentType)Model.Document.EntityType).FormTemplates.Count == 1 )
       {
           var firstOrDefault = ((DocumentType) Model.Document.EntityType).FormTemplates.FirstOrDefault();
           if (firstOrDefault != null)
               %>
               <%=Html.Hidden("DocumentFormTemplate", firstOrDefault.Id.ToString())%>
    <%}%>
    <!--%=Html.Include().Scripts(new[] { "TabFunctions.js", "workflow-tooltip.js", "PopupLib.js", "PopupLinkLib.js", "PopupSelectFolderLib.js", "CommentsFunctions.js", "PopupRebuildDocumentLib.js" }).Join().Compress().Render()%-->
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%= Html.Hidden("Id", Model.Document.Id) %>    
    <div id="tabBasicData" class="tab-content">
        <div class="listadoentabs">
            <div id="ListContent">
                <%using (Html.BeginForm("MultipleDelete", "DocumentAnnexes", FormMethod.Post, new { id = "form", name = "form" }))
                  {%>
                <%= Html.Hidden("itemId", Model.Document.Id) %>
                <%= Html.Hidden("Code", Model.Document.Code) %>
                <%= Html.Hidden("hDocumentTypeId", Model.Document.EntityType != null ? Model.Document.EntityType.Id : Guid.Empty)%>
                <%= Html.Hidden("version", Model.Document.VersionLabel)%>
                <%= Html.Hidden("destinationFolder","") %>
                <%= Html.Hidden("currentFolder", Model.Document.Folder.Id)%>
                <%= Html.Hidden("currentEnvironmentFolder", Model.Document.Parent == null ? Guid.Empty : Model.Document.Parent.Id)%>
                <%=Html.Hidden("ids_check", Model.Document.Id)%>
                <div class="Caccioneslistado">
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples") %>
                    <div class="Caccionesindependientes">
                        <% if (Model.CanEditDocument)
                           { %>
                        <%=Html.Button("newAnnexe",
                                            Html.Resource("Core, New") + " " + Html.Resource("Document, annex").ToLower(),
                                            HtmlButtonType.Button, string.Format("location.href='New?itemId={0}'", Model.Document.IsActiveVersion ? Model.Document.Code : Model.Document.Id.ToString()))%>
                        <% } %>
                    </div>
                </div>
               <% Html.RenderPartial("DocumentAnnexesGrid", Model); %>
                
                <div class="Caccioneslistado">
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                    <div class="Caccionesindependientes">
                        <% if (Model.CanEditDocument)
                           { %>
                        <%=Html.Button("newAnnexe",
                                           Html.Resource("Core, New") + " " + Html.Resource("Document, annex").ToLower(),
                                           HtmlButtonType.Button, string.Format("location.href='New?itemId={0}'", Model.Document.IsActiveVersion ? Model.Document.Code : Model.Document.Id.ToString()))%>
                        <% } %>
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
    <!-- tab-content -->
    <%= Html.ActionLink(Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower()), Model.Document.Parent.GetType()==typeof(CaseFolder)?"CaseFolderExplore": "Explore", "Browser", new { Id = Model.Document.Parent != null ? Model.Document.Parent.Id : Guid.Empty }, new { })%>
    <div id="PopupLink" title="<%= Html.Resource("Document, LinkToDocument") %>"></div>
    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
    <div id="PopupHolderSelection" title="Seleccione un documento esperado"></div>
    <div id="PopupRebuildDocument" title="<%= Html.Resource("Document, RebuildDocFromTemplate") %>"></div>
    
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
