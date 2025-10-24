<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Document.Models.FiscalClosure" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<FiscalClosureModel>" %>

<asp:Content ContentPlaceHolderID="Head" runat="server">

    <script type="text/javascript">
        $(document).ready(function(){
            $("#PopupFolderSelection").dialog({
                bgiframe: true,
                modal: true,
                open: LoadPopupFolder,
                autoOpen: false,
                height: 530,
                width: 350,
                buttons: {
                    Cancel: function() {
                        $(this).dialog('close');
                    }
                }
            });
            
            $(".row").live("click",function(){
                    var idattr = $(this).attr("id");
                    
                    var id = idattr.substring("target-".length,idattr.length);
                    if (id != "") {
                        elems = $("#folders").val();
                        velems = elems.split(",");

                        var ids = "";
                        jQuery.each(velems, function(i, val) {
                            if (val != id) {
                                ids += val + ",";
                            }
                        });

                        $("#folders").val(ids);
                        $(this).remove();
                    }
            });
        });
        
        function LoadPopupFolder() {
            var url = "<%= Url.Action("ShowFiscalClosureFolders", "Browser") %>";
            var selecteds = $("#folders").val().trim();
            
            // Si termina con una coma, la quito (seguro q hay un comando más fácil...)
            if (selecteds == selecteds.substring(selecteds.length-2, selecteds.length-1)) {
                selecteds = selecteds.substr(0, selecteds.length - 1);
            }

            $("#PopupFolderSelection").load(url +"?selectedFolders="+selecteds);
        }        
    </script>

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.AddScript(Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
            Url.Content("~/Content/JavaScript/ListFunctions.js"),
                                Url.Content("~/Content/Javascript/PopupLib.js"))%>
        <%
            using (Html.BeginForm("SelectFolders", ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post, new { id = "form" }))
            {%>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabSelectFolders" class="selected">1.
                <%=Html.Resource("Document, SelectFolders")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectCertificate">2.
                <%=Html.Resource("Document, SelectCertificate")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectConfirm">3.
                <%=Html.Resource("Document, Confirm")%></a> </li>
        </ul>
    </div>
    <div id="tabSelectFolders" class="tab-content">
        <div id="Criteriospermisos">
            <%=Html.Resource("Document, SelectFiscalClosureFolders", Html.Resource("Workflow, " + DocumentSettings.Current.FiscalClosureDocumentStateName))%>
        </div>
        <div class="columnaselectorpermisos">
            <a href="#" onclick="$('#PopupFolderSelection').dialog('open');return false;" class="vermas">
                <%=Html.Resource("Document, SelectFolder")%></a>
        </div>
        <div id="Permisosseleccionados">
            <%=Html.Hidden("folders", Model.SelectFoldersString)%>
            <%=Html.ValidationMessage("SelectedFolders")%>
            <div id="picker-target-holder" class="picker-target-list" style="min-height: 50px; min-width: 100px;">
                <%
                    if (Model.SelectedFolders != null)
                    {
                        foreach (var folder in Model.SelectedFolders)
                        {
                            %>
                    <span class="row" id="target-<%=folder.Id%>"><%=folder.Title.SingleString%></span>
                        <%
                    }
            }
            %>
            </div>
        </div>
        <%=Html.SubmitButton("ContinueButton", Html.Resource("Core, Continue")) %>
        <%=Html.ActionLink(Html.Resource("Core, Cancel"), "Explore", "Browser", new {area = "Document"}, null) %>    
    </div>
    <%} %>
    <div id="PopupFolderSelection" title="Seleccione una carpeta">
    </div>
</asp:Content>
