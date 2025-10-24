<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderFormViewModel>" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>

<asp:Content ContentPlaceHolderID="LocationWrapper" ID="CaseFolderLocationContent" runat="server">
    
</asp:Content>    

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "FormMetadataEvents.js" }).Join().Compress().Render()%>
    <script type="text/javascript">
        var blockF5 = false;

        //Funcion que evita que el F5 recarge el proceso evitando que se creen registros duplicados
        document.onkeydown = function (e) {
            tecla = (document.all) ? e.keyCode : e.which;
            if (blockF5) {
                if (tecla === 116) {
                    alert("Opcion Deshabilitado mientras exista un proceso en ejecucion");
                    return false;
                }
            }

        }
        function CheckMetadatasNotEmpty(go) {
            var valid = true;
            $("tr[id^='trField'] > td[id^='tdfield'] > input[id^='field']").each(function (i, input) {
                if ($(input).val().trim() == "") {
                    $(input).css("background-color", "#F9D1D1");
                    valid = false;
                    //alert($(input).val());
                } else {
                    $(input).css("background-color", "#FFFFFF");
                }
            });

            if (go) {
                $("#hSaveAndContinue").val("true");
            }

            if (valid) {
                $("#form").submit();
            } else {
                alert("Todos los campos son obligatorios");
            }
            return false;
        };
        
        function getParameterByName(name, url) {
            name = name.replace(/[\[]/, "\\[").replace(/[\]]/, "\\]");
            var regex = new RegExp("[\\?&]" + name + "=([^&#]*)"),
                results = regex.exec(url ? url : window.location.href);
            return results == null ? "" : decodeURI(results[1]).replace(/\+/g, " ");
        }
        
        $(document).ready(function () {
            $('.OnSubmit').on('submit', function (e) {
                blockF5 = true;
            });
               <% if (ConfigurationManager.AppSettings["HideSaveButton"] != null && ConfigurationManager.AppSettings["HideSaveButton"].ToLower() == "true")
               {%>
                    $("[name='saveCloseButton']").hide();
                    $('#saveCloseButton').hide();

             <%}%>
            //Esto se hace porque al retroceder algunas variables guardan su estado anterior
            if ($('#quickNew').val() == 'true' || $('#quickNew').val() == 'True') {
                $('#hCaseFolderTypeId').val($('#OldCaseFolderTypeId').val());
            }
            
            if ($('#GoUrl').val() == "") {
                $("#GoUrl").val(getParameterByName("GoUrl"));
            }
			
			//ocutal campo Titulo si viene en la URL
            var previousTitle = getParameterByName("title", document.referrer);
            if(previousTitle && $("div.error")[0]){window.history.replaceState({},"realURL",document.referrer)}
            var hiddenTitle = getParameterByName("title").toLowerCase();
            if (hiddenTitle == "none" || hiddenTitle == "false"){
                $("#title").attr("hidden", "false");
            }

        });

        function CalculeCode() {

            $.ajax({
                type: "post",
                url: AppConfig.baseUrl + "Document/CaseFolders/GetCode",
                dataType: "json",
                data: { folderCode: "<%= (Model.Item.Folder.Code) %>", entityTypeCode: "<%= (Model.Item.EntityType.Code) %>" },
                success: function (result) {

                    //alert(result);
                    document.getElementById("cfCode").remove();
                    const a = document.createElement('a');
                    a.setAttribute("id", "cfCode");
                    a.textContent = result;
                    document.getElementById("ContenedorCode").appendChild(a);
                },
                error: function (ee) {
                    console.log(ee);
                }
            })
        }

    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<% using (Html.BeginForm("QuickSave", "CaseFolders", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data", Class ="OnSubmit" }))
   { %>

       <%= Html.Hidden("quickNew", true) %>
       <%= Html.Hidden("hSaveAndContinue", false) %>
       <%= Html.Hidden("hFolderId", string.Empty) %>
       <%=Html.Hidden("OldCaseFolderTypeId", Model.Item.EntityType.Id)%>
       <%= Html.Hidden("GoUrl", Model.GoUrl) %>
        <%= Html.Hidden("IsCodeEditable", Model.IsCodeEditable) %>
		<%= Html.Hidden("hDocumentToMoveId", Model.DocumentToMoveId) %>

        <div class="tabs">
            <ul>
                <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core,BasicData") %></a></li></ul>
        </div>
    
        <div id="tabBasicData" class="tab-content">
        <table>
            <tbody>
                <tr>
                    <td class="tcolumna1" style="width: 100px;">
                        <%= Html.Resource("Document, CaseFolderType")%>
                    </td>
                    <td class="tcolumna2">
                        <% if (Model.Item.EntityType != null && Model.Item.EntityType.Name != null && (Model.IsCaseFolderTypeFixed || !Model.Item.EntityType.Children.Any()))
                           { %>
                                <%=Model.Item.EntityType.Name.SingleString+
                                   Html.Hidden("hCaseFolderTypeId", Model.Item.EntityType.Id) %>
                        <%=Html.DrawTypeImage((Model.Item != null) ? Model.Item.EntityType.Id.ToString() : string.Empty,CaseFolderType.SmallEmptyCaseFolderImage, CaseFolderType.DefaultSmallEmptyFolderImageSource, string.Empty)%>
                        <% if(Model.Item.EntityType.IsLocked)
                           { %>
                        <%= Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked"))%>
                        <% } %>
                        <% }
                           else
                           { %>
                        <%= Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hCaseFolderTypeId", Url.Action("ShowPopupCaseFolderTypeSelection", "CaseFolderTypes", new {id = Model.Item.EntityType != null ? Model.Item.EntityType.Code : CaseFolderType.RootCode, hasExcludedCaseFolderTypes = true, newMode = Model.IsNew()}), Html.Resource("Core, SelectType"), Model.Item.EntityType, "740", "500") %>
                        <%= Html.ValidationMessage("caseFolderType") %>
                        <%=Html.Image("~/Content/Images/help.png", Html.Resource("Document, EditCaseFolderType")) %> 
                        <%=Html.DrawTypeImage((Model.Item != null) ? Model.Item.EntityType.Id.ToString() : string.Empty,CaseFolderType.SmallEmptyCaseFolderImage, CaseFolderType.DefaultSmallEmptyFolderImageSource, string.Empty)%>
                        <% if(Model.Item.EntityType.IsLocked)
                           { %>
                        <%= Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked"))%>
                        <% } %>
                        <%}%>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Core, Code")%>
                    </td>
                    <td class="tcolumna2" id ="ContenedorCode">
                        <% if (Model.IsNew() && Model.IsCodeEditable)
                       { %>
                            <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "CaseFolders", new { oldCode = Model.Item.Code ?? "" }), new { maxlength = 50 })%>
                            <%= Html.Hidden("generatedCode", Model.Item.Code) %>
                       <%}else{ %>
                        <a id='cfCode' href="#" onclick ="CalculeCode()"><%= Model.Item.Code %></a>
                        <%= Html.Hidden("code", Model.Item.Code) %>
                    <%} %>
                    </td>
                </tr>
                <tr id="title">
                    <td class="tcolumna1">
                        <%=Html.Resource("Document, Title")%>
                    </td>
                    <td class="tcolumna2">
					<%  var hiddenTitle = Request.QueryString["title"];
                            var valueTitle = "";
                            if (!string.IsNullOrEmpty(hiddenTitle) && (hiddenTitle.ToLower() == "none" || hiddenTitle.ToLower() == "false" || hiddenTitle.ToLower() == "true"))
                            {
                                valueTitle = Model.Item.EntityType.Name.SingleString;
                            }
                            else
                            {
                                valueTitle = Model.Item.Title.SingleString;
                            }
                        %>		 
                        <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "title", value = new CultureString(Thread.CurrentThread.CurrentCulture.Name, valueTitle), cultures = Model.Cultures, hideOtherCultures = true }); %>
                    </td>
                    <%=Html.ValidationMessage("title")%>    
                </tr>
            </tbody>
        </table>
        <div id="formMetadata" class="formMetadata">
            <% =Html.DrawCompulsoryMetadatasFromEntityType(Model.Item.EntityType, Model.Item) %>
        </div>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("author", this.ViewContext.HttpContext.User.Identity.Name)%>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Button, "javaScript:CheckMetadatasNotEmpty(false);")%>
        <%= Html.Button("saveCloseAndGoButton", Html.Resource("Core, SaveAndContinue"), HtmlButtonType.Button, "javaScript:CheckMetadatasNotEmpty(true);")%>
        <%= Html.Button("goBack", Html.Resource("Core, Back"), HtmlButtonType.Button, "history.go(-1);") %>
    </div>
        
    <%
   } %>
     

</asp:Content>


