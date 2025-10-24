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
        var labelName = '<%=Model.LabelName %>';
        $("#PopuphContainerId a").live("click", function () {
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            return false;
        });

        function ClosePopup(containerCode, containerName) {
            $.ajax({
                url: AppConfig.baseUrl + 'Archivo/Containers/GetContainerId',
                type: 'post',
                dataType: 'json',
                data: 'code=' + containerCode,
                success: function (data) {
                    $("#" + labelName).val(data);
                    let fieldId = labelName.replace('field', '').split('_')[0];
                    let codeEntity = $("#Id").val()
                    let containerId = data[0];
                    ChangeContainerField(fieldId, codeEntity, containerId);
                }
            });

            $("#txt" + labelName).empty();
            $("#txt" + labelName).append(containerName);
            $('#Popup' + labelName).dialog("close");
        }

        function ChangeContainerField(fieldId, codeEntity, containerId) {
            $.ajax({
                url: AppConfig.baseUrl + 'Archivo/Containers/AssignCaseFolderToContainer',
                type: 'post',
                dataType: 'json',
                data: { containerId: containerId, codeCaseFolder: codeEntity, codeField: fieldId },
                success: function (data) {
                    console.log("ok", data);
                }
            });
        }

        function GetContainer(codigo) {
            $.ajax({
                url: AppConfig.baseUrl + 'Archivo/Containers/GetContainerJson',
                type: 'post',
                dataType: 'json',
                data: 'code=' + codigo,
                success: function (data) {
                    var json = $.parseJSON(data);
                    if (json == null) {
                        alert("no se encontro");
                    } else {
                        $("#" + labelName).val(json.Id);
                        $("#txt" + labelName).empty();
                        $("#txt" + labelName).append(json.Name);

                        let fieldId = labelName.replace('field', '').split('_')[0];
                        let codeEntity = $("#Id").val()
                        let containerId = json.Id;
                        ChangeContainerField(fieldId, codeEntity, containerId);

                        $('#Popup' + labelName).dialog("close");
                    }
                },
                error: function (error) {
                    alert("no se encontro");
                }
            });
        }

        function loadTree() {
            let value = $("#id").val();

            $(".container_tree")
                .load(AppConfig.baseUrl + 'Archivo/Containers/ShowContainerTree?containerLink=true', function () { });
        }

        $("#viewtree_container").click(function (e) {
            e.preventDefault();

            loadTree();
        });
        
        $("#Popup" + labelName).dialog({
            bgiframe: true,
            modal: true,
            autoOpen: false,
            buttons:
                 [
                    {
                        id: "Ok",
                        text: "Buscar",
                        click:function() {
                            GetContainer($("#searchContainerLink").val());
                        }
                    },
                     {
                         id: "Cancel",
                         text: $("#cancel").val(),
                         click: function () {
                             $(this).dialog('close');
                         }
                     }
                 ]
        });
    </script>
    
    <%=Html.Hidden("mode", "field")%>
    <%=Html.Hidden("full",true) %>
    <div>
    <%=Html.TextBox("searchContainerLink") %>
    <%=Html.Image("~/Content/Images/help.png",Html.Resource("Archivo, SearchContainerLinkHelp")) %>
    <br>
    <br>
    <hr>
    </div>
    <button type="button" id="viewtree_container"><%=Html.Resource("Core, ViewTree") %></button>
    <div class="container_tree">

    </div>
     <%--<%= Html.RenderContainerTree("popupbrowser", "container", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootContainer, c => ("<a href=\"javaScript:ClosePopup('" + c.Id + "','" + c.Name.RemoveQuotes() + "'); \">" + Html.NombreEnPopUp(c, "capCont") + "</a>"))%>--%>
    <%=Html.Hidden("browserHasCaseFolders", true)%>
    <%=Html.Hidden("mode", "")%>
</asp:Content>