<%@ Import Namespace="Adapting.Network.Models.Portal"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.FolderHistoryFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"),
        Url.Content("~/Content/Javascript/PopupLinkFolderLib.js"),
        Url.Content("~/Content/Javascript/TabFunctions.js"))%>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="LocationWrapper" runat="server">
        <div id="Ubicacion">
            <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false)%>
        </div>
        <% Html.RenderPartial("Document", "FolderHeader", Model.Item); %>                
</asp:Content>

<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <script src="<%= Url.Content("~/Content/Javascript/diff_match_patch.js") %>"></script>
    <script src="<%= Url.Content("~/Content/Javascript/Historico.js") %>"></script>
    <link rel="Stylesheet" href="<%= Url.Content("~/Content/Css/EventLogHistorico.css") %>" type="text/css">

    <%= Html.Hidden("id", Model.Id) %>
    
    <div id="tabBasicData" class="tab-content">      
        <%using (Html.BeginForm("View", "Folders", FormMethod.Post, new { id = "form", name = "form" }))
          {%>   
        <%=Html.Hidden("destinationFolder", "")%>
        <%=Html.Hidden("currentFolder", Model.Item.Id)%>
        <%=Html.Hidden("ids_check", Model.Item.Id)%>
        <%=Html.Hidden("Code",Model.Item.Code) %>
       
        <br />
        <%
              if (Model.Events.Count() > 0)
              {%>
        <%
                  Html.RenderPartial("StaticContentEventLog", new EventLogListViewModel() {Username = "", Title = "", Items = Model.Events});%>
        <%
              }
              else
              {%>
        <p>&nbsp;<%=Html.Resource("Document, HistoricEmpty")%></p>
        <%
              }%>

        <br/><br />
        &nbsp;&nbsp;<%=Html.ImageActionLink("~/Content/Images/exportpdf.png",
                                                     Html.Resource("Document, HistoryReport"), "ExportHistoryToPdf",
                                                     "Folders", Html.Resource("Document, HistoryReport"),
                                                                   new { Id = Model.Item.Id }, new { rel = "external" })%>  
        <%=Html.ActionLink(Html.Resource("Document, HistoryReport"), "ExportHistoryToPdf",
                                                              "Folders", new { Id = Model.Item.Id }, new { rel = "external" })%>

    </div>
        
        
    <%=
                  Html.ActionLink(Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower()), "Explore",
                                  "Browser", new {Id = Model.Item.Id}, new {})%>
<%}%>
      <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
      <div id="PopupLink" title="<%= Html.Resource("Document, LinkToFolder") %>"></div>  
      <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
