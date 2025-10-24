<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models.Portal" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderHistoryFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/TabFunctions.js"),
            Url.Content("~/Content/Javascript/PopupLinkCaseFolderLib.js"),
            Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"),
            Url.Content("~/Content/Javascript/workflow-tooltip.js"))%>
    
    <script src="<%= Url.Content("~/Content/Javascript/diff_match_patch.js") %>"></script>
    <script src="<%= Url.Content("~/Content/Javascript/Historico.js") %>"></script>
    <link rel="Stylesheet" href="<%= Url.Content("~/Content/Css/EventLogHistorico.css") %>" type="text/css">

    <script type="text/javascript">
        $(document).ready(function() {

            $("#aStats").click(function () {
                var contenido = "<%=Model.Item.Id%>";
                 $.ajax({
                     type: "POST",
                     url: AppConfig.baseUrl + "Core/NetworkStats/ViewStats",
                     data: { contentId: contenido },
                     dataType: "Json",
                     success: function (result) {
                         $("#statsGrid").empty();
                         $("#statsGrid").append(result);
                     }
                 });
                 $("#statsDiv").toggle();
            });

            $("#Messagelog").click(function () {
                var contenido = "<%=Model.Item.Id%>";
                $.ajax({
                    type: "POST",
                    url: AppConfig.baseUrl + "Core/MessageLog/ListTable",
                    data: { id: contenido },
                    dataType: "Json",
                    success: function (result) {
                        $("#MessageLogGrid").empty();
                        $("#MessageLogGrid").append(result);
                    }
                });
                $("#MessageLogDiv").toggle();
            });
            
            //Generar etiquetas
            var a = $('#Cmenu1>div[class=Cacciones]').find('a[href*="/Tags/CreateLabel/"]');
            a.click(function (e) {
                e.preventDefault();
                $("#popupLabelOptions").dialog("open");
                document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
            });
            //Fin Generar etiquetas
        });
    </script>
    
     <!--Generar etiquetas-->
     <%= Html.DrawPopupLabelOptions("popupLabelOptions", 
        "(function(firstPosition,elementsAmount,printers){ "+
            "var action='"+Url.Action("CreateLabel", "CustomTags", new { area = "Network", Id = Model.Item.Code, entity = "document"})+"';"+
            "if(action.indexOf(\"?\")!=-1){"+
                    "action+=\"&firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
            "}else{"+
                    "action+=\"?firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
            "}"+
            "window.location.href = action;"+
             "$('#popupLabelOptions').dialog('close');" +
            "return true;"+
        "})",
         "function(){$('#popupLabelOptions').dialog('close');}", true, true)
     %>
    <!--Fin generar etiquetas -->

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="LocationWrapper" runat="server">
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false)%>
    </div>
    <% Html.RenderPartial("Document", "CaseFolderHeader", Model.Item); %>
</asp:Content>
<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%=Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%=Html.Hidden("id", Model.Id)%>
    <div id="tabBasicData" class="tab-content">
         
         <%using (Html.BeginForm("View", "CaseFolders", FormMethod.Post, new { id = "form", name = "form" }))
          {%>   
        
        <%=Html.Hidden("destinationFolder", "")%>
        <%=Html.Hidden("currentFolder", Model.Item.Id)%>
        <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
        <%=Html.Hidden("ids_check", Model.Item.Id)%>
        <%=Html.Hidden("Code", Model.Item.Code)%>
       
        <p style="text-align:left;">
            &nbsp;<strong><%=Html.Label(Model.Item.Name)%></strong> ha sido visitado <%=Model.VisitsNumber%> veces.
              <% if (Model.VisitsNumber > 0) {%> <a href="#" id="aStats">Ver detalle</a> <% } %>
        </p>

        <p style="text-align:right;margin:-27px 17px 0 0">
            &nbsp; Registro de notificaciones enviadas (<%= Model.TotalMessage %>).
               <% if (Model.TotalMessage > 0) {%> <a href="#" id="Messagelog">Ver detalle</a> <% } %>
        </p>

        <!-- Divs Historico de visitas y MessageLog-->
        <div id="statsDiv" style="display: none">
             <div id="statsGrid"></div>
        </div>
        <div id="MessageLogDiv" style="display: none" >
                <div id="MessageLogGrid"></div>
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
                                           "ExportHistoryToPdf", "CaseFolders", Html.Resource("Document, HistoryReport"),
                                                         new { Id = Model.Item.Id }, new { rel = "external" })%>  
        <%=Html.ActionLink(Html.Resource("Document, HistoryReport"), "ExportHistoryToPdf", "CaseFolders",
                                                    new { Id = Model.Item.Id }, new { rel = "external" })%>

    </div>
    <%
                }
%>
     <%= Html.ActionLink(Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower()), Model.Item.Parent.GetType()==typeof(CaseFolder)?"CaseFolderExplore": "Explore", "Browser", new { Id = Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty }, new { })%>
          <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>  
          <div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
          <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
          <div id="PopupLink" title="<%= Html.Resource("Document, LinkToCaseFolder") %>"></div>
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions, Model.Item.Id.ToString())%>
</asp:Content>
