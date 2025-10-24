<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Common.Util"%>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerFormViewModel>" %>
    
<asp:Content ContentPlaceHolderID="ContentBody" ID="FolderPopupBody" runat="server">
   <%= Html.AddScript(Url.Content("~/Content/Javascript/jquery-ui-treeview.js"),
                     Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
                     Url.Content("~/Content/JavaScript/BrowserContainerLib.js"))%> 
    
    <script type="text/javascript">

        $("#popupbrowser a").live("click", function () {
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            return false;
        });

        function ClosePopup(containerId, containerName) {
            $("#destinationContainer").val(containerId);
            $("#form").submit();

            $("#popupbrowser a").click(function () {
                //Protección para clicks repetidos.
                return false;
            });
        }
    </script>
    <%=Html.Hidden("mode", "capCont")%>
    <%=Html.Hidden("full",true) %>
     <%= Html.RenderContainerTree("popupbrowser#full", "container", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootContainer, c => ("<a href=\"javaScript:ClosePopup('" + c.Code + "','" + c.Name.RemoveQuotes() + "'); \">" + Html.NombreEnPopUp(c, "capCont") + "</a>"), Model.SelectedPathContainer, Model.ExcludeContainers)%>
    <%=Html.Hidden("browserHasCaseFolders", true)%>
    </asp:Content>