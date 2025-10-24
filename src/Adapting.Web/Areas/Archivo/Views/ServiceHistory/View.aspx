<%@ Import Namespace="Adapting.Network.Models.Portal" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ServiceHistoryFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/TabFunctions.js"),
            Url.Content("~/Content/Javascript/PopupLinkCaseFolderLib.js"),
            Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"),
            Url.Content("~/Content/Javascript/workflow-tooltip.js"))%>

    <script type="text/javascript">
        $(document).ready(function () {

            $("#aStats").click(function () {
                $.ajax({
                    type: "GET",
                    url: AppConfig.baseUrl + "Core/NetworkStats/ViewStats",
                    data: "contentId= " + $("#id").val(),
                    dataType: "html",
                    success: function (result) {
                        $("#statsDiv").empty();
                        $("#statsDiv").append(result);
                    }
                });
                $("#statsDiv").toggle();
            });
        });
    </script>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="LocationWrapper" runat="server">
    <div id="Ubicacion">
      <%--  <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false)%>--%>
    </div>
   <%-- <% Html.RenderPartial("Document", "CaseFolderHeader", Model.Item); %>--%>
</asp:Content>
<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%=Html.Tabs(Model.RigthTabsActions, "tabs1")%>

    <script src="<%= Url.Content("~/Content/Javascript/diff_match_patch.js") %>""></script>
    <script src="<%= Url.Content("~/Content/Javascript/Historico.js") %>""></script>
    <link rel="Stylesheet" href="<%= Url.Content("~/Content/Css/EventLogHistorico.css") %>" type="text/css">

    <%=Html.Hidden("id", Model.Id)%>
    <div id="tabBasicData" class="tab-content">
         
         <%using (Html.BeginForm("View", "Services", FormMethod.Post, new { id = "form", name = "form" }))
          {%>   
        
        <%=Html.Hidden("destinationFolder", "")%>
        <%=Html.Hidden("currentFolder", Model.Item.Id)%>
        <%=Html.Hidden("ids_check", Model.Item.Id)%>
        <%=Html.Hidden("Code", Model.Item.Code)%>
       
        <p>
            &nbsp;<strong><%=Model.Item.Name%></strong> ha sido visitado <%=Model.VisitsNumber%> veces (<%=Model.UsersNumber%> usuarios).
            <%
                if (Model.VisitsNumber > 0)
                {%>
            <a href="#" id="aStats">Ver detalle</a><%
                }%>
        </p>
        <div id="statsDiv" style="display: none">
        </div>
        <hr />
        <br />
        <%
                if (Model.Events.Count() > 0)
                {%>
        <%
                    Html.RenderPartial("StaticContentEventLog",
                                       new EventLogListViewModel {Username = "", Title = "", Items = Model.Events});%>
        <%
                }
                else
                {%>
        <p>&nbsp;<%=Html.Resource("Document, HistoricEmpty")%></p>
        <%
                }%>
        
        <br/><br />
        &nbsp;&nbsp;<%=Html.ImageActionLink("~/Content/Images/exportpdf.png", Html.Resource("Document, HistoryReport"),
                                           "ExportHistoryToPdf", "Services", Html.Resource("Document, HistoryReport"),
                                           new {Id = Model.Item.Id}, new {target = "_blank"})%>  
        <%=Html.ActionLink(Html.Resource("Document, HistoryReport"), "ExportHistoryToPdf", "Services",
                                      new {Id = Model.Item.Id}, new {target = "_blank"})%>

    </div>
    <%
                }
%>
          <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>  
          <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
          <div id="PopupLink" title="<%= Html.Resource("Document, LinkToCaseFolder") %>"></div>
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
