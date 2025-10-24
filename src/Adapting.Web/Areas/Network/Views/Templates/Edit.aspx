<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Template.TemplateFormViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
    <%=Html.Include().Scripts(new[] { "EditFunctions.js", "TabFunctions.js" }).Join().Compress().Render()%>
    <%=Html.AddScript(Url.Content("~/Content/CodeMirror/codemirror.js"))%>
    <link rel="stylesheet" href="<%= Url.Content("~/Content/CodeMirror/style.css") %>"
        type="text/css" />
    <script type="text/javascript">
        function GetTemplateContent(id, index, language, editLanguage) {
            $("#language").html(editLanguage);
            $.ajax({
                url: '<%= Url.Action("GetTemplateContent","Templates") %>',
                type: 'post',
                dataType: "json",
                data: 'id=' + id + '&index=' + index,
                success: function (data) {
                    $('#xmldiv').show();
                    $('#activeLanguage').val(language);
                    $('.CodeMirror-wrapping').hide();
                    var editor = CodeMirror.fromTextArea('templateContent', {
                        height: "330px",
                        parserfile: "parsexml.js",
                        stylesheet: '<%= Url.Content("~/Content/CodeMirror/xmlcolors.css") %>',
                        path: '<%= Url.Content("~/Content/CodeMirror/") %>',
                        continuousScanning: 500,
                        lineNumbers: true,
                        content: data
                    });
                }
            });
        }

        $(document).ready(function () {
            $("#type").live("change", function () {
                if ($("#type").val() == "Notify" || $("#type").val() == "List") {
                    $("#default").show();
                }
                else {
                    $("#default").hide();
                }
            });
        });
    
    </script>
</asp:Content>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("Save", "Templates", new { }, FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {%>
    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <%= Html.HiddenFor(x => x.Id) %>
    <%=Html.Hidden("activeLanguage",string.Empty)%>
    <%= Html.Hidden("oldCode",Model.Item.Code ?? "")%>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Entity") %>
                    *:
                </td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("entity", new SelectList(Model.AllTemplateEntities, "Id", "Name", Model.Item.Entity))%>
                    <%=Html.ValidationMessage("entity")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Type") %>
                    *:
                </td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("type", new SelectList(Model.AllTemplatesTypes, "Id", "Name", Model.Item.TemplateType))%>
                    <%=Html.ValidationMessage("type")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Name") %>
                    *:
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("name", Model.Item.Name, new { size = "106" })%>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" >
                    <%=Html.Resource("Core, Code") %>*:
                </td>
                <td class="tcolumna2">
                    <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "Templates", new { oldCode = Model.Item.Code ?? "" }), new { maxlength = 50 })%>
                    <%=Html.ValidationMessage("code")%>
                </td>
            </tr>
            <tr id="default" style="display: <%=Model.ShowIsDefault ? "" : "none" %>">
                <td class="tcolumna1">
                    <%=Html.Resource("Core, DefaultTemplate")%>
                    *:
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("isDefault", Model.Item.IsDefault)%>
                </td>
            </tr>
            <%=Html.TemplateFiles(Url,Model,true) %>
        </table>
    </div>
    <br />
    <span id="language"></span>
    <div id="xmldiv" class="xmleditor" style="display: none">
        <%= Html.TextArea("templateContent", string.Empty, 40, 100, new { style = "display:none" })%>
    </div>
    <br />
    <!-- Fin #tabBasicData -->
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("params", "") %>
        <%=Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit,"saveCloseMethod(\'" + Url.Action("List", "Templates", new { }) + "')")%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"))%>
        <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "Templates", new { }, null)%>
    </div>
    <%} %>
    <div id="PopupFolderSelection" title="Seleccione una carpeta">
    </div>
</asp:Content>
