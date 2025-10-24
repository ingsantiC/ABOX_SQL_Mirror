<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<asp:content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/PopupLib.js")) %>
<script type="text/javascript">

    function ChangeDocumentType() {

        if (confirm('<%=Html.Resource("Messages, AreYouSureChangeDocumentProperties") %>')) {
            
            if ('<%=(Model.Item.EntityType != null && (Model.Item.EntityType as DocumentType) != null && (Model.Item.EntityType as DocumentType).Versionable)%>' == true) {
                if ($("#RejectCode").css("display") == "none" && $("#versionError").css("display") == "none") {
                    $("#form").submit();
                } else {
                    alert("Revise los errores");
                }
            }
            else {
                if ($("#RejectCode").css("display") == "none") {
                    $("#form").submit();
                } else {
                    alert("Revise los errores");
                }
            }
        }
    }

    window.addEventListener('DOMContentLoaded', (event) => {

        $("#checkMode").change(function () {

            var mode = "";
            var valueCheck = "";
            var checkMode = document.getElementById('checkMode');

            for (var i = 0; i < checkMode.children.length; i++) {
                if (checkMode.children[i].checked) {
                    mode = checkMode.children[i].value;
                }
            }

            $.ajax({
                type: "POST",
                url: AppConfig.baseUrl + "Document/Documents/GetClassByMode",
                data: "mode=" + mode,
                success: function (data) {

                    var body = data.options;
                    for (var i = 0; i < body.length; i++) {

                        valueCheck = valueCheck + `<option value="${body[i].Value}">${body[i].Text}</option>\n`;
                    }

                    document.getElementById('class').innerHTML = valueCheck;

                    var FolderCode ="<%= (Model.Item.Folder.Code) %>"
                    var EntityTypeCode = "<%= (Model.Item.EntityType.Code) %>"
                    var ClassCode = $("#class").val();
                    var URLD = window.location.host;
                    var urlP = location.protocol;

                    $.ajax({
                        type: "post",
                        url: urlP + "//" + URLD + "/Document/Documents/GetCode",
                        dataType: "json",
                        data: {
                            folderCode: FolderCode,
                            entityTypeCode: EntityTypeCode,
                            classCode: ClassCode,
                            mode: mode
                        },
                        success: function (response) {
                            
                            if (response != null || response != "") {

                                //document.getElementById("DocCode").innerHTML = data;
                                document.getElementById("NewDocumentCode").value = response;
                            }
                        }
                    });
                },
                error: function () {

                },
                async: true
            });
        });


        $("#class").change(function () {

            var FolderCode ="<%= (Model.Item.Folder.Code) %>"
            var EntityTypeCode = "<%= (Model.Item.EntityType.Code) %>"
            var ClassCode = $("#class").val();
            var URLD = window.location.host;
            var urlP = location.protocol;
            console.log("bau");

            $.ajax({
                type: "post",
                url: urlP + "//" + URLD + "/Document/Documents/GetCode",
                dataType: "json",
                data: {
                    folderCode: FolderCode,
                    entityTypeCode: EntityTypeCode,
                    classCode: ClassCode
                },
                success: function (response) {
                    if (response != "" || response != null) {
                        document.getElementById("NewDocumentCode").value = response;
                    }
                },
                error: function (err) {
                    console.log("falo: ", err)
                },
            });
        });
    });

    function CheckDocumentCode() {
        
        var documentCode = $("#NewDocumentCode").val();

        if (documentCode != null && documentCode != "") {
            $.ajax({
                type: "POST",
                url: AppConfig.baseUrl + "Document/Documents/ExistDocument",
                data: "documentCode=" + documentCode,
                success: function (data) {
                    if (!data) {
                        $("#NewDocumentCode").attr("class", "LocalizationValue");
                        $("#ApproveCode").css("display", "inline");
                        $("#RejectCode").css("display", "none");
                    } else {
                        $("#NewDocumentCode").attr("class", "input-validation-error");
                        $("#ApproveCode").css("display", "none");
                        $("#RejectCode").css("display", "inline");
                    }
                }
            });
        } else {
            $("#NewDocumentCode").attr("class", "LocalizationValue");
            $("#ApproveCode").css("display", "none");
            $("#RejectCode").css("display", "none");
        }
    }
    
    function checkVersion() {
        
        if (typeof $('#versionTextBox').val() != 'undefined') {
            if ('<%=Model.Item.VersionLabel%>' != $('#versionTextBox').val()) {
                $("#versionError").empty();

                $.ajax({
                    type: "POST",
                    url: AppConfig.baseUrl + "Document/Documents/ValidateVersion",
                    data: "documentCode=" + $("#code").val() + "&version=" + $("#versionTextBox").val(),
                    dataType: "json",

                    success: function(data) {
                        if (data.error) {
                            $("#versionTextBox").attr("class", "input-validation-error");
                            //var m = "Message, " + data.reason;
                            $("#versionError").append('<%=Html.Resource("Document, RepeatedVersionError") %>');
                            $("#versionError").show();
                        } else {
                            $("#versionTextBox").attr("class", "LocalizationValue");
                            $("#versionError").empty();
                            $("#versionError").hide();
                            $("#versionLabel").val($("#versionTextBox").val());
                            ChangeDocumentType();
                        }
                    }
                });
            } else {
                $("#versionTextBox").attr("class", "LocalizationValue");
                $("#versionError").empty();
                $("#versionError").hide();
                $("#versionLabel").val($("#versionTextBox").val());
                ChangeDocumentType();
            }
        }
    }


    function CheckVersionTrd(input, negate, oldimput) {

        var versionTrd = $("#NewVersionTrd").val();

        if (versionTrd != null && versionTrd != "") {
            if (versionTrd == oldimput || versionTrd == $("#trdVersion").val()) {
                success(input, false);
                return;
            }
            $.ajax({
                type: "POST",
                url: AppConfig.baseUrl + "Document/Folders/ExistVersionTrd",
                data: "versionTrd=" + versionTrd,
                success: function (data) {
                    if (negate ? data : !data) {
                        success(input, true);
                    } else {
                        success(input, false);
                    }
                }
            });
        } else {
            success(input, "none");
        }
    }

    function CheckDocumentCodetrd(input, negate, oldimput) {

        var documentCode = $(input).val();

        if (documentCode != null && documentCode != "") {
            if (documentCode == oldimput || documentCode == $("#entityTrd").val()) {
                success(input, false);
                return;
            }
            $.ajax({
                type: "POST",
                url: AppConfig.baseUrl + "Document/Documents/ExistDocumentEntityTrd",
                data: "documentCode=" + documentCode,
                success: function (data) {
                    if (negate ? data : !data) {
                        success(input, true);
                    } else {
                        success(input, false);
                    }
                }
            });
        } else {
            success(input, "none");
        }
    }
    function ChangeDocumentType() {

        if (confirm('<%=Html.Resource("Messages, AreYouSureChangeDocumentProperties") %>')) {

             if ($("#RejectCode").css("display") == "none") {
                 $("#form").submit();
             } else {
                 alert("Revise los errores");
             }
         }
     }

    function success(el, visible) {
        $(el).attr("class", visible == "none" || visible ? "LocalizationValue" : "input-validation-error");
        $(el).siblings("#ApproveCode").css("display", visible == "none" || !visible ? "none" : "inline");
        $(el).siblings("#RejectCode").css("display", visible == "none" || visible ? "none" : "inline");
    }

    $(document).ready(function() {
        $("#NewDocumentCode").focusout(function () {
            CheckDocumentCode();
        });
        $("#NewVersionTrd").focusout(function () {
            CheckVersionTrd(this, true, "<%=Model.Item.TrdVersionId.ToString()%>");
         });
        $("#NewTypeTrd").focusout(function () {
            CheckDocumentCodetrd(this, true, $("#typeTrd").val());
        });
    });
</script>
    
    <div id="Previsualizar">
        <a href="#" class="vermas"><%=Html.Resource("Core, Preview") %></a>
    </div>
    <%
        using (Html.BeginForm("ChangeDocumentPropertiesAction", "Documents", FormMethod.Post, new { id = "form", name = "form"}))
        {
    %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%= Html.Resource("Core, BasicData") %></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            
            <tr>
                <td class="tcolumna1">
                    <% =Html.Resource("Document, CurrentDocumentCode")%>
                </td>
                <td class="tcolumna2" id="DocCode">
                    <% =Model.Item.Code%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <% =Html.Resource("Document, NewDocumentCode")%>
                </td>
            
                <td class="tcolumna2">                                                
                    <% =Html.TextBox("NewDocumentCode",String.Empty,new {size = "50%", Class = "LocalizationValue"})%>
                    <% =Html.Image("~/Content/Images/approve.png", Html.Resource("Core, ApproveCode"), new { id = "ApproveCode", style="display: none;height:25px;width:25px;"}) %>
                    <span id ="RejectCode" style="display : none" class="field-validation-error"><% =Html.Resource("Core, RejectCode")%></span>
                    <!--=Html.Image("~/Content/Images/reject.png", , new { id = "RejectCode", style="display: none;height:25px;width:25px;"})-->
                </td>
            </tr>
            
             <% if(Model.Item.EntityType != null && (Model.Item.EntityType as DocumentType) != null && (Model.Item.EntityType as DocumentType).Versionable)
               { %>
                <tr>
                    <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Version", Html.Resource("Document, Version")) %>
                    <%= Html.HelpTooltip("WrongVersion", 0) %>
                        </td>
                    <td class="tcolumna2">
                    <%=Html.TextBox("versionTextBox", Model.Item.VersionLabel)%>
                    <span id ="versionError" style="display : none" class="field-validation-error"></span>             
                    </td>
                </tr>
            <% } %>

            <% if(DocumentSettings.Current.IsDocumentRegistryEnabled)
               {%>
                <tr>
                    <td class="tcolumna1">
                        <%= Html.Label(Model.Item, "IsRegistered", Html.Resource("Document, Mode")) %>
                        <%= Html.HelpTooltip("DocumentModeDontChangeCode", 0) %>
                    </td>
                    <td class="tcolumna2">   
                        <div id='checkMode'>
                        <%= Html.RadioButton("mode", DocumentRegistryMode.Normal,
                                                            Model.Item.Mode == DocumentRegistryMode.Normal) %> <%= (Html.Resource("Document, Normal") +
                                            (Model.Item.Mode == DocumentRegistryMode.Normal
                                                    ? " (" + Html.Resource("Core, Current") + ")"
                                                    : "")) %>
                        <%= Html.RadioButton("mode", DocumentRegistryMode.In,
                                                            Model.Item.Mode == DocumentRegistryMode.In) %> <%= Html.Resource("Document, In") +
                                            (Model.Item.Mode == DocumentRegistryMode.In
                                                ? " (" + Html.Resource("Core, Current") + ")"
                                                : "") %>
                        <%= Html.RadioButton("mode", DocumentRegistryMode.Out,
                                                            Model.Item.Mode == DocumentRegistryMode.Out) %> <%= Html.Resource("Document, Out") +
                                            (Model.Item.Mode == DocumentRegistryMode.Out
                                                ? " (" + Html.Resource("Core, Current") + ")"
                                                : "") %>
                            </div>
                    </td>
                    </tr>
            <% } %>

             <% if (Model.Item.Class!=null){ %>
                <td class="tcolumna1"><%=Html.Resource("Core, Class")%>:</td>
                <td class="tcolumna2">
                <% var list = Model.GetClassByMode(Model.Item.Class.Mode.ToString(),Html);%>
                       <%=Html.DropDownList("class", list) %>
                    </td>
                <%}else{ %>
                    <td class="tcolumna1"><%=Html.Resource("Core, Class")%>:</td>
                    <td class="tcolumna2">
                        <select id="class" name="class">
                          <option value=""></option>
                        </select>
                     </td>
                <%}%>

            <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, DateCreated") %></td>
                <td class="tcolumna2"><%=Html.DateTimePicker("NewDateCreated", Model.Item.DateCreated.ToLocalTime()) %> </td>
            </tr>
              <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Version Trd Actual: ")%>
                </td>
                <td class="tcolumna2">
                   <%  var versiontrd=DocumentsController.GetTrdVersionId(Model.Item.TrdVersionId); %>
                     <%=Html.Resource(versiontrd)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Nueva version Trd:")%>
                </td>
                <td class="tcolumna2">            
                   
                    <%=Html.DropDownList("NewVersionTrd", Model.TrdVersionlist(), "Seleccionar version Trd", new {  Class = "LocalizationValue" })%>             
                    <% =Html.Image("~/Content/Images/approve.png", Html.Resource("Core, ApproveCode"), new { id = "ApproveCode", style="display: none;height:25px;width:25px;"}) %>
                    <span id ="RejectCode" style="display : none" class="field-validation-error"><% =Html.Resource("Core, InvalidCode")%></span>
                    <!--=Html.Image("~/Content/Images/reject.png", , new { id = "RejectCode", style="display: none;height:25px;width:25px;"})-->
                </td>
            </tr>
            <% var isDoc = true; %>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Tipo Trd Actual: ")%>
                </td>
                <td class="tcolumna2">
                    <%var entityTrd = DocumentsController.GetEntityTrd(Model.Item.Id, isDoc);%>
                     <%=Html.Resource(entityTrd)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Nueva Tipo Trd:")%>
                </td>
                <td class="tcolumna2">            
                   
                    <% =Html.TextBox("NewTypeTrd",String.Empty,new {size = "50%", Class = "LocalizationValue"})%>                    
                    <% =Html.Image("~/Content/Images/approve.png", Html.Resource("Core, ApproveCode"), new { id = "ApproveCode", style="display: none;height:25px;width:25px;"}) %>
                    <span id ="RejectCode" style="display : none" class="field-validation-error"><% =Html.Resource("Core, InvalidCode")%></span>
                    <!--=Html.Image("~/Content/Images/reject.png", , new { id = "RejectCode", style="display: none;height:25px;width:25px;"})-->
                </td>
            </tr>
         

        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("code", Model.Item.Code)%>
        <%= Html.Hidden("actualVersion", Model.Item.VersionLabel)%>
        <%= Html.Hidden("versionLabel", "")%>
        <%= Html.Hidden("id", Model.Item.Id)%>
        <%= Html.Hidden("trdVersion", Model.Item.TrdVersionId.ToString())%>
        <%= Html.Hidden("typeTrd", entityTrd)%>
        <%= Html.Hidden("accept",Html.Resource("Core, Accept")) %>
        <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
        <%= Html.Hidden("selectedTab", Model.SelectedTab)%>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveButton", Html.Resource("Core, Save"), HtmlButtonType.Button, (Model.Item.EntityType != null && (Model.Item.EntityType as DocumentType) != null && (Model.Item.EntityType as DocumentType).Versionable) ? "javaScript:checkVersion();" : "javaScript:ChangeDocumentType();")%>
        <%= Html.ActionLink(Html.Resource("Core, Cancel"),"Show","Documents",new{Id=Model.Item.Id},null)%>
    </div>
    <%} %>
</asp:content>