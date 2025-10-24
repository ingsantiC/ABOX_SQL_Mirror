<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.RequestFormViewModel>" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>


<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">

    <link rel="stylesheet" href="<%= Url.Content("~/Content/Css/Bootstrap/css/bootstrap.min.css") %>">
    <script type="text/javascript" src="<%=Url.Content("~/Content/Css/Bootstrap/js/bootstrap.min.js")%>"></script>
    <script type="text/javascript" src="<%= Url.Content("~/Content/Syncfusion/javascript/ej.culture.es-ES.min.js") %>"></script>
    <script type="text/javascript">
        
        var fieldTemplate = "<div id='_ID_' style=\"margin: 20px 0 40px 10px;\"><fieldset class=\"scheduler-border\" style=\"display: flex;border: 2px solid darkgrey;border-right: none;padding: 10px 10px 15px 10px;\"><legend class=\"scheduler-border\" style=\"margin: 0 10px;font-size: 15px;padding: 0 6px;border-bottom: none;\">ID: _ID_</legend><input type=\"hidden\" id=\"rqvalue_ID_\" name=\"rqvalue_ID_\" value=\"\"><div id=\"Design_ID_\"><div id='Result_ID_'></div><div id='Edit_ID_' style=\"float: left;\"><textarea rows=\"5\" cols=\"100\" id='textareadesg_ID_'></textarea></div><div id=\"Config_ID_\" dtype=\"_DT_\" style=\"float: right; margin-left: 5px\"><strong style=\"margin-right:5px;\">Tipo:</strong>_FT_<a style=\"display: block\" onclick=\"javascript:openPopupLink(_ID_);return false;\">Ver metadatos asociados</a></div></div></fieldset></div>";

        var i = 2;
        var requestFormId = "<%=Model.Item.Id%>";
        var isUpdatingByType = false;
        var isFirstTime = true;


        var ftDropDown = "<%=RequestFormFieldExtensions.GetHtmlToRenderWithoutbl("<script type=\"text/javascript\">$(\"#FieldType_ID_\").on(\"change\", function() { if(!isFirstTime){ isUpdatingByType = true; $(\"#textareadesg_ID_\").blur(); } });<\\/script>" + Html.DropDownList("FieldType_ID_", new SelectList(RequestFormFieldExtensions.TypesOfField())).ToHtmlString())%>";

        function CreateField(id, type, html, htmlCode) {
            var template = fieldTemplate.replace(/_FT_/g, ftDropDown);
            template = template.replace(/_DT_/g, type);
            template = template.replace(/_ID_/g, id);
            $("#designArea").append(template);
            var textarea = $('#textareadesg' + id);
            var resultarea = $('#Result' + id);
            var typeCombo = $('#FieldType' + id);
            textarea.val(html);
            resultarea.html(htmlCode);
            //valueData.val(html);
            textarea.blur(function () {
                UpdateField(id, "Html", textarea.val(), typeCombo, resultarea, textarea);
                isUpdatingByType = false;
            });
        }

        function AddField() {
            $.ajax({
                type: "POST",
                url: AppConfig.baseUrl + "Document/RequestForm/AddOrUpdateField",
                data: "requestFormId=" + requestFormId,
                success: function (data) {
                    if (!data.error) {
                        if (data.id !== "") {
                            CreateField(data.id,"","","");
                        }
                    } else {
                        alert(data.message);
                    }
                }
            });
        }

        function UpdateField(rqFieldId, attr, value, type, resultarea, textarea) {
            $.ajax({
                type: "POST",
                url: AppConfig.baseUrl + "Document/RequestForm/AddOrUpdateField",
                data: "requestFormId=" + requestFormId + "&rqFieldId=" + rqFieldId + "&attr=" + attr + "&value=" + value + "&type=" + (isUpdatingByType ? type.val() : ""),
                success: function (data) {
                    if (!data.error) {
                        //alert("exitoso: " + data.message);
                        resultarea.html(data.htmlCode);
                        if (data.hasDataBox) {
                            textarea.prop('disabled', false);
                            textarea.val(data.htmlText);
                        } else {
                            textarea.prop('disabled', true);
                            textarea.val("");
                        }
                    } else {
                        alert(data.message);
                    }
                }
            });
        }

        $(document).ready(function () {

            //Creamos los fields
            <% foreach (var field in Model.Item.Fields.OrderBy( x => x.Id))
               {
                   %>
            CreateField("<%=field.Id%>", "<%=field.Type%>", "<%=RequestFormFieldExtensions.GetHtmlToRender(field.HtmlText)%>", "<%=RequestFormFieldExtensions.GetHtmlToRender(field.HtmlCode)%>");
                   <%
               }
            %>

            $("div[id^='Config']:not(dtype='')").each(function () {
                var dtype = $(this).attr("dtype");
                $(this).find("select").val(dtype);
            });

            $("div[id^='Config']:not(dtype='')").promise().done(function () {
                isFirstTime = false;
            });

            $("#addField").on("click", function () {
                AddField();
            });

        });

        var originalContent;

        function MetadataTypeRelationPopup(idField) {
            $("#PopupLink").dialog({
                bgiframe: true,
                modal: true,
                open: loadPopupLink(idField),
                autoOpen: false,
                height: 240,
                width: 580,
                position: "center",
                close: function (event, ui) {
                    $("#newDialog-form").html(originalContent);
                }
            });
        }

        function loadPopupLink(idField) {
            originalContent = $("#PopupLink").html();
            var url = AppConfig.baseUrl + "Document/RequestForm/ShowMetadataPopup";
            $("#PopupLink").load(url, { Id: requestFormId, FieldId: idField });

        }
        function openPopupLink(idField) {
            MetadataTypeRelationPopup(idField);
            $("#PopupLink").dialog("open");
            $("#PopupLink").dialog('option', 'buttons', { "Cancelar": function () { $(this).dialog("close"); } });
            $("#link").select();
        }


    </script>
</asp:Content>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    
    <div id="tabBasicData" class="tab-content">
        <div id="designArea">
            <%--DIV PARA PRUEBAS DE LA PLANTILLA--%>
            <%--<div id="99999" style="margin: 20px 0 40px 10px;"><fieldset style="display: flex;border: 2px solid darkgrey; padding: 10px 10px 15px 10px; border-right: none;"><legend style="margin: 0 10px;font-size: 15px;padding: 0 6px; border-bottom: none;">ID: 99999</legend>
                <div style="float: left;"><div id="Result99999"></div><div id="Edit99999"><textarea rows="5" cols="100" id="textareadesg99999"></textarea></div></div><div style="margin-left: 5px"><strong style="margin-right:5px;">Tipo:</strong><%=Html.DropDownList("FieldType_ID_", new SelectList(RequestFormFieldExtensions.TypesOfField())) %></div></fieldset></div>--%>
        </div>
        <div id="designfoot">
            <%=Html.Image("~/Content/Images/add_field.png", new { id = "addField", style = "cursor:pointer; margin-left: auto;margin-right: auto;display: block;"}) %>
        </div>
    </div>
    <!-- Fin #tabBasicData -->
    <% Html.RenderPartial("ViewActions", Model); %>
    <div id="PopupLink" title="<%= Html.Resource("Core, Metadatas") %>"></div>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
