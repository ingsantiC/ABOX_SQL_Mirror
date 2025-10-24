<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.RequestFormViewModel>" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>


<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    
   
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Css/Bootstrap/css/bootstrap.min.css") %>">
    <script type="text/javascript" src="<%=Url.Content("~/Content/Css/Bootstrap/js/bootstrap.min.js")%>"></script>
    <script type="text/javascript">

        var fieldTemplate = "<div id='_ID_' style=\"display: flex;\"><input isrequired=\"_RQ_\" type=\"hidden\" id=\"rqvalue_ID_\" name=\"rqvalue_ID_\" value=\"\"><div id=\"Render_ID_\" style=\"float: left;\"></div></div>";

        var i = 1;
        var requestFormId = "<%=Model.Item.Id%>";

        function CreateField(id, html, isrequired) {
            $("#designArea").append(fieldTemplate.replace(/_ID_/g, id).replace(/_RQ_/g, isrequired));
            $('#Render' + id).html(html);
        }

        <%=Model.GetEntityTypeScript()%>

        $(document).ready(function () {

            //Creamos los fields
            <% foreach (var field in Model.Item.Fields.OrderBy(x => x.Id))
               {
                   %>
            CreateField("<%=field.Id%>", "<%=RequestFormFieldExtensions.GetHtmlToRender(field.HtmlCode)%>", "<%=field.IsRequired.ToString().ToLower()%>");
            <%
               }
            %>

            $("#EntityType").on("change", function () {
                ChangeType($(this).val());
            });
            $("#EntityType").change();
            //$("#formRequest").formValidation();
        });

        function ValidateForm() {
            if (!checkCaptcha()) {
                return false;
            } else {
                if (ValidateRequired()) {
                    $("#formRequest").submit();
                } else {
                    alert("Rellene todos los campos obligatorios");
                }
            }
        }

        function ValidateRequired() {
            var isValid = true;
            $("input[id^='rqvalue'][isrequired='true']:enabled").each(function () {
                if ($(this).val() === "") {
                    isValid = false;
                    $(this).parent().addClass("alert-danger");
                } else {
                    $(this).parent().removeClass("alert-danger");
                }
            });
            return isValid;
        }

        //CAPTCHA
        function checkCaptcha() {
            if ($("#captchaInput").length) {
                var why = "";

                if ($("#captchaInput").val() == "") {
                    why += "- Código de seguridad no puede estar vacío.";
                } else {
                    if (!ValidCaptcha()) {
                        why += "- El código de seguridad no es correcto.";
                    }
                }
                if (why != "") {
                    alert(why);
                    return false;
                }
                return true;
            } else {
                return true;
            }
        }

        $(document).ready(function() {

            //Generates the captcha function
            var a = 0;
            var b = 0;
            var c = Math.ceil(Math.random() * 15);
            while (a + b < c) {
                a = Math.ceil(Math.random() * 15);
                b = Math.ceil(Math.random() * 10);
            }
            
            //var d = Math.ceil(Math.random() * 9) + '';
            //var e = Math.ceil(Math.random() * 9) + '';

            var code = a + b - c;
            var operation = a + " + " + b + " - " + c;
            $("#resultCaptcha").val(code);
            $("#txtCaptchaDiv").html(operation);
        });

        // Validate the Entered input aganist the generated security code function
        function ValidCaptcha() {
            var str1 = $("#resultCaptcha").val().replace(" ", "");
            var str2 = $("#captchaInput").val().replace(" ", "");
            
            if (str1 == str2){
                return true;
            }else{
                return false;
            }
        }

    </script>
</asp:Content>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <p>Documento creado: <%= (!string.IsNullOrWhiteSpace(Model.DocumentCreatedId) ? Html.ActionLink(Model.DocumentCreatedId,"Show","Documents", new { area = "Document", id = Model.DocumentCreatedId}, new {}) : MvcHtmlString.Empty) %></p>
    <%
        using (Html.BeginForm("CreateDocument", "RequestForm", new { area = "Document", id = Model.Id }, FormMethod.Post, new { id = "formRequest", name = "formRequest" }))
        { %>
    <div id="typeArea"> <%=Html.DropDownList("EntityType", new SelectList(Model.Item.DocTypes.OrderByDescending(x => x.Name).ThenBy(x => x.Name), "Id", "Name.SingleString")) %></div>
    <div id="designArea">
    </div>
    <%= Html.AntiForgeryToken() %>
    <%= Html.Hidden("actionToRedirect", "") %>
    <%= Html.Hidden("relation", Model.DocumentIdToRelation) %>
    
    
    <div id="selectFile">
        <!-- Html.RenderPartial("SwfUploader", Model.UploadFileForm);%--> 
        <% Html.RenderPartial("DragAndDropUploader", Model.UploadFileForm); %>
    </div>
    <input class="date" type="date" value=""/>

    <div id="divf2">Test Field2</div>
    <span style="color:#DD0000">Resuelva la operación >></span><span id="txtCaptchaDiv" style="color:#008000"></span>
    <input type="hidden" id="resultCaptcha" />
    <input type="text" name="captchaInput" id="captchaInput" size="15" />

    <%=Html.Button("saveButton", Html.Resource("Document, CreateRequestForm"), HtmlButtonType.Button, "javaScript:ValidateForm();")%>
    <% } %>
</asp:Content>
