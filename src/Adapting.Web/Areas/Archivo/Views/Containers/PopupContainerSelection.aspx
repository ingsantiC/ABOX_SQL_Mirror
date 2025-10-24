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
        $("#PopuphContainerId a").live("click", function () {
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            return false;
        });

        function ClosePopup(containerId, containerName) {
            $("#hContainerId").val(containerId);
            $("#txthContainerId").empty();
            $("#txthContainerId").append(containerName);
            $('#PopuphContainerId').dialog("close");
            $.ajax({
                url: AppConfig.baseUrl + 'Archivo/Containers/IsContainerAvalible',
                type: 'post',
                dataType: 'json',
                data: 'parentId=' + containerId + '&id=' + $("#Container").val() + '&code=' + $("#code").val() + '&codeType=' + $("#codeType").val() + '&isEdit='+$('#isEdit').val(),
                success: function (data) {
                    console.log(data);
                    if (!data[1]) {
                        $("#hContainerId").removeClass("input-validation-error");
                        $("#errorMsg").remove();
                        $("#hContainerId").addClass("input-validation-error");
                        var errorCode = "<span class=\"field-validation-error\" id=\"errorMsg\" style=\"padding:4px\"> Jerarquía no válida </span>";
                        $(errorCode).insertAfter("#hContainerId");
                    }
                    else {
                        $("#hContainerId").removeClass("input-validation-error");
                        $("#errorMsg").remove();
                        document.getElementById("code").value = data[1];
                    }


                }


            });
              
          
        }
    </script>
 
    <%=Html.Hidden("mode", "capCont")%>
    <%=Html.Hidden("full",true) %>
    <%= Html.RenderContainerTree("popupbrowser#full", "container", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootContainer, c => ("<a href=\"javaScript:ClosePopup('" + c.Code + "','" + c.Name.RemoveQuotes() + "'); \">" + c.Name + " (" + c.Code + ") " + "</a> <b>Libre (" + Html.ObtenerCapacidadRestanteConts(c) + "/" + Html.ObtenerCapacidadTotalContenedores(c.EntityType) + ")</b>"), Model.SelectedPathContainer, Model.ExcludeContainers)%>
     <%--<%= Html.RenderContainerTree("popupbrowser", "container", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootContainer, c => ("<a href=\"javaScript:ClosePopup('" + c.Id + "','" + c.Name.RemoveQuotes() + "'); \">" + Html.NombreEnPopUp(c, "capCont") + "</a>"))%>--%>
    <%=Html.Hidden("browserHasCaseFolders", true)%>
    <%=Html.Hidden("mode", "")%>
</asp:Content>