<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@Import namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="System.Threading" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">  
 
  <%=Html.Include().Scripts(new[] { "TabFunctions.js", "workflow-tooltip.js", "PopupLib.js", "PopupLinkLib.js", "PopupSelectFolderLib.js", "CommentsFunctions.js", "PopupRebuildDocumentLib.js" }).Join().Compress().Render()%>

    <script type="text/javascript" src="<%=Url.Content("~/Content/Javascript/jssocials/jssocials.min.js")%>"></script>
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/font-awesome/css/font-awesome.min.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/jssocials/jssocials.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/jssocials/jssocials-theme-flat.css") %>" type="text/css" />

    <script type="text/javascript">

        function viewAndEditMethod(url) {
            $("#form").attr("action", url);
            $("#form").submit();
        }

        $(document).ready(function () {
            const config = "<%=GlobalSettings.Current.HasUserComments%>"
            

            $("#liComments").on("click", function () {
                $("#commentText").trigger("focus");
            });

            $("#linkPopup").css({ 'position': 'relative', 'left': '138px', 'bottom': '25px' });
            $("#share").jsSocials({
                showLabel: false,
                showCount: false,
                text: "<%= Html.Resource("Core, ContentSocialShareText").Replace("_twitter_", GlobalSettings.Current.TwitterUser).Replace("_title_", Html.Encode(Model.Item.Title != null ? Model.Item.Title.ToString(Thread.CurrentThread.CurrentCulture.Name) : "")) %>",
                shareIn: "popup",
                shares: ["email",
                {
                    share: "twitter",           // name of share
                    label: "Tweet"             // share button text (optional)
                    //via: "artem_tabalin",       // custom twitter sharing param 'via' (optional)
                    //hashtags: "jquery,plugin"   // custom twitter sharing param 'hashtags' (optional)
                }, "facebook", "googleplus", "linkedin", "pinterest", "stumbleupon"/*, "whatsapp"*/]
            });

            $("#relatedAction-ReferenciaMultiple").click(function () {
                var action = AppConfig.baseUrl +"Document/Documents/MultipleReferences/?Code<%=Model.Item.Code%>";
                $("#form").attr("action", action);
                $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
                $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
                $('#PopupCaseFolderMultipleSelection').dialog("open");
                return false;
            });

            $("#PopupCaseFolderMultipleSelection").dialog({
                bgiframe: true,
                modal: true,
                open: LoadDocumentMultipleSelector,
                autoOpen: false,
                height: 600,
                width: 900,
                buttons: {
                    Cancel: function () {
                        $(this).dialog('close');
                    },
                    Ok: function () {
                        var obj = $("#PopupCaseFolderMultipleSelection .row");
                        var id;
                        var ids = "";
                        jQuery.each(obj, function (i, val) {

                            id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                            ids += id + ",";
                        });

                        $("#directional").val($("#hBidirectional").val());
                        $("#targetCaseFolder").val(ids);

                        $('#form').submit();
                    }
                }
            });            
			
			//Popup referenciar anexo
            $("#linkPopup").click(function () {
                $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
                $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
                $('#PopupAnnexsForCommentary').dialog("open");
                return false;
            });

            $("#PopupAnnexsForCommentary").dialog({
                bgiframe: true,
                modal: true,
                open: LoadPopupAnnexsForCommentary,
                autoOpen: false,
                height: 350,
                width: 350,
                buttons: {
                    Cancel: function () {
                        $(this).dialog('close');
                    },
                    Ok: function () {
                        var obj = $("#PopupAnnexsForCommentary .row");
                        var id;
                        var ids = "";
                        jQuery.each(obj, function (i, val) {
                            id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                            ids += id.substring(7, id.length);
                        });

                        if (ids != "") {
                            $("#Popupseleccionados").css({ 'display': '' })
                            var selectedsdiv = $("#post_comment").find("#AnnexSelected");
                            selectedsdiv.append('<span class="row" >' + obj.text() + ' </span> ')

                            $("#IdAnnex").attr("value", ids)
                        }

                        $(this).dialog('close');
                    }
                }
            });

            
            if (config.toLocaleLowerCase() === 'true') {
                PopupHoverAnnex();

                //configuracion del observer.
                const observerOptions = { childList: true, subtree: true };

                //target al cual observar.
                let target = document.querySelector(".presentationComments");

                //instanciamos.
                let nodeObserver = new MutationObserver(PopupHoverAnnex);

                if (target != null) {
                    //ponemos a observar con sus configuraciones.
                    nodeObserver.observe(target, observerOptions);
                }
                
                function PopupHoverAnnex() {

                    var timerViewVisor;
                    var delayViewVisor = 1000;

                    $(".ImageAnnex").hover(function (e) {
                        var id = $(this).parent().attr("value");
                        var titlea = $(this).text();
                        if (titlea == "") {
                            titlea = $('.reduceFileName').text();
                        }
                        timerViewVisor = setTimeout(function () {
                            var urlAnnexComment = `${AppConfig.baseUrl}Core/File/ViewPdfWithMarkAsDowloaded/${titlea}?idFile=${id}`;


                            var d = $('#dialogviewer').clone().appendTo('body');
                            d.dialog({
                                title: titlea,
                                width: 540,
                                height: 550,
                                show: { effect: 'fade', duration: 250 },
                                beforeClose: function () {

                                },
                                open: function () {
                                    var object = "<iframe src=\"" + urlAnnexComment + "\" width = \"100%\" height = \"98%\"></iframe>";
                                    d.html(object);
                                },
                                close: function () {
                                    $(this).dialog('destroy').remove();
                                }
                            });
                        }, delayViewVisor);

                    }, function () {
                        // on mouse out, cancel the timer
                        clearTimeout(timerViewVisor);
                    });

                    //nodeObserver.disconnect();
                }
            }
	 
        });
		
        //Carga Anexos del documento
        function LoadPopupAnnexsForCommentary() {
            $("#PopupAnnexsForCommentary").load(AppConfig.baseUrl + "Document/DocumentAnnexes/ShowPopupAnnexForComents?docCode=<%=Model.Item.Code%>");
        }
        function LoadDocumentMultipleSelector() {
            var targetCaseFolder = $("#targetCaseFolder").val();
            var id = $("#Id").val();
            $("#PopupCaseFolderMultipleSelection").load(
                AppConfig.baseUrl + "Document/Browser/Explore",
                {
                    prefix: "CaseFolderMultipleSelection",
                    popupCaseFolderMultiResult: true,
                    relationsPopup: true,
                    popupSelectedCaseFolders: targetCaseFolder,
                    selectedFolder: id,
                    id: "<%=Model.Item != null ? Model.Item.Parent.Id.ToString() : string.Empty%>"
                }
            );
        }

    </script>
    
</asp:Content>

<asp:Content ID="ContentViewDocument" ContentPlaceHolderID="LocationWrapper" runat="server">
 
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Folder, false) %>
    </div>
   <% Html.RenderPartial("Document", "DocumentHeader", Model.Item); %>
</asp:Content>
   
<asp:Content ID="ViewDocumentMainContent" ContentPlaceHolderID="MainContent" runat="server">
    <% if(((DocumentType)Model.Item.EntityType).FormTemplates.Count == 1 )
       {
           var firstOrDefault = ((DocumentType) Model.Item.EntityType).FormTemplates.FirstOrDefault();
           if (firstOrDefault != null)
           {%>
               <%=Html.Hidden("DocumentFormTemplate", firstOrDefault.Id.ToString())%>       
    <% }
       }%>

     <% if(Model.CanChangeDocumentTypeOnHolder)
        {%>
            <%= Html.Hidden("messageToShowOnChangeTypeHolder",Html.Resource("Messages, ChangeTypeForHolder")) %> 
     <% }%>

   <%using (Html.BeginForm("View", "Documents", FormMethod.Get, new { id = "form", name = "form" }))
{%>
                      
    <%= Html.CustomFieldTabsWithComments( Model.Item.EntityType, Model.Item, false) %>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>   
    <%= Html.Hidden("version", Model.Item.VersionLabel)%>
    <%= Html.Hidden("Code", string.IsNullOrEmpty(Model.Code) ? Model.Item.Code : Model.Code) %> 
    <%= Html.Hidden("id", Model.Id) %> 
    <%= Html.Hidden("destinationFolder","") %>
    <%= Html.Hidden("hHoldersId")%>
    <%= Html.Hidden("hholdersReference")%>
    <%= Html.Hidden("currentFolder", Model.Item.Folder.Id)%>
    <%= Html.Hidden("hDocumentTypeId", Model.Item.EntityType.Id)%>
    <%= Html.Hidden("bidirectional")%>
    <%= Html.Hidden("targetCaseFolder")%>
    <% if(Model.CanChangeDocumentTypeOnHolder)
       {%>
            <%= Html.Hidden("changeDocumentTypeFromHolder", true) %>
    <% }else
       { %>
            <%= Html.Hidden("changeDocumentTypeFromHolder", false) %>
    <% } %>
    <%=Html.Hidden("usingDocFree",false)%>
    <%=Html.Hidden("newDocTypeToDocFree",string.Empty)%>
    <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
    <%=Html.Hidden("ids_check",Model.Item.Id)%>
    
    <div class="tab-content" id="tabBasicData" style="overflow:hidden">
        <%Html.RenderPartial("DocumentView", Model); %>
    </div> <!-- Fin #tabContent0 -->  
            
    <% // Mostramos los campos variables %>
    <%= Html.CustomFields(Model.Item.EntityType, Model.Item, false, "tabMetadata") %>
    
    <% if (GlobalSettings.Current.HasUserComments){%>
           <div id="tabComments" class="tab-content hidden_tabcontent">
            <div id="share" <% if (GlobalSettings.Current.TwitterUser.IsNullOrEmpty()) { %>style="display: none" <% } %>></div>
            <% if(Model.Item != null) {%>
               <%= Html.DrawCommentList(Url, User, Model.Item) %>
            <%} %>
            <a href="#" id="linkPopup">Referenciar Anexo</a>
        </div>
 
    <% } %>
            <% Html.RenderPartial("DocumentViewActions", Model); %>

    <%=Html.Hidden("auditValue", "")%> 

<% }%>

<div id="PopupLink" title="<%= Html.Resource("Document, LinkToDocument") %>"></div>
<div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
<div id="PopupRebuildDocument" title="<%= Html.Resource("Document, RebuildDocFromTemplate") %>"></div>
<div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
<div id="PopupHolderSelection" title="Seleccione un documento esperado"></div>
<div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
<div id="PopupMotiveAction" title="<%= Html.Resource("Core, MotiveAction") %>"></div>
<div id="PopupCaseFolderMultipleSelection" title="Selector multiple de expediente"></div>
<div id="PopupAnnexsForCommentary" title="Referenciar Anexo"></div>
<div id="dialogviewer"></div>

</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions, Model.Item.Id.ToString(), Model.Item.IsLocked, Model.Item.LockedBy != null ? Model.Item.LockedBy.ToString():"")%>
</asp:Content>