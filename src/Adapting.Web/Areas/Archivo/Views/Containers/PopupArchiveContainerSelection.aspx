<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Common.Util"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Archivo.Domain" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerFormViewModel>" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="ScriptSetup" runat="server">
    <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "BrowserContainerLib.js" }).Join().Compress().Render()%>
</asp:Content>



<asp:Content ContentPlaceHolderID="ContentBody" ID="ContentBody" runat="server">
   
    <script type="text/javascript">
        $("#popupbrowsercontainer a").live("click", function () {
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            return false;
        });
        function ClosePopup(containerId, containerName) {
            $("#hContainerId").val(containerId);
            $("#destinationContainer").val(containerId);
            $("#txthContainerId").empty();
            $("#txthContainerId").append(containerName);
            $('#PopuphContainerId').dialog("close");
            
            <%if(Model.ArchiveMode)
              { %>
                $('#form').submit();
            <% } else
              {%>
                    $('#closeBox').show();
              <%}%>

        }
    </script>

   
   <div style = "background-color:#E9F3F9; color:#2E6E9E; padding:5px; margin-bottom:5px;">
     <p style="padding-bottom:0px; color:#2E6E9E;">Restricciones para archivar documentos: </p>
        <ul style="margin:12px;">        
            <li>El contenedor debe permitir documentos</li>
            <li>Los documentos y el contenedor deben ser de la misma oficina productora, al igual que el almacén</li>
            <li>Espacio disponible para almacenar la cantidad de documentos deseada</li>
            <li>El documento debe tener formato papel</li>  
        </ul>
    </div>
 

    <%=Html.Hidden("mode", "capDocs")%>
    <%=Html.Hidden("full",true) %>
     <%= Html.RenderContainerTree("popupbrowsercontainer#full", "container", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootContainer, c => ("<a href=\"javaScript:ClosePopup('" + c.Code + "','" + c.Name.RemoveQuotes() + "'); \">" + Html.NombreEnPopUp(c, "capDocs") + "</a>"))%>
    <%=Html.Hidden("browserHasCaseFolders", true)%>
</asp:Content>