<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderFormViewModel>" %>
<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Helpers"%>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Models" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">  
    <%= Html.Include().Scripts(new[] { "TabFunctions.js", "EditFunctions.js", "PopupSelectFolderLib.js", "PopupLinkCaseFolderLib.js", "PopupLib.js", "workflow-tooltip.js", "CommentsFunctions.js" }).Join().Compress().Render()%>
    <script type="text/javascript" src="<%=Url.Content("~/Content/Javascript/jssocials/jssocials.min.js")%>"></script>
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/font-awesome/css/font-awesome.min.css") %>" type="text/css"/>
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/jssocials/jssocials.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/jssocials/jssocials-theme-flat.css") %>" type="text/css" />
</asp:Content>

<asp:Content ContentPlaceHolderID="LocationWrapper" ID="CaseFolderLocationContent" runat="server">
    <div id="Ubicacion">
        <label><%= Html.Resource("Document, Location") %>: </label>
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false) %>
    </div>
    <% Html.RenderPartial("Document", "CaseFolderHeader", Model.Item); %>

</asp:Content>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript("~/Content/Javascript/TabFunctions.js", Url.Content("~/Content/Javascript/EditFunctions.js"))%>    

		<!--Add-->
    <!--Extension para etiquetado-->
    <script type="text/javascript">
        $(document).ready(function () {
            var a = $('#Cmenu1>div[class=Cacciones]').find('a[href*="/Tags/CreateLabel/"]');
            a.click(function (e) {
                e.preventDefault();
                $("#popupLabelOptions").dialog("open");
                document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
            });

            $("#share").jsSocials({
                showLabel: false,
                showCount: false,
                text: "<%= Html.Resource("Core, ContentSocialShareText").Replace("_twitter_", GlobalSettings.Current.TwitterUser).Replace("_title_",Model.Item.Title.SingleString)%>",
                shareIn: "popup",
                shares: ["email",
                {
                    share: "twitter",           // name of share
                    label: "Tweet"             // share button text (optional)
                    //via: "artem_tabalin",       // custom twitter sharing param 'via' (optional)
                    //hashtags: "jquery,plugin"   // custom twitter sharing param 'hashtags' (optional)
                }, "facebook", "googleplus", "linkedin", "pinterest", "stumbleupon"/*, "whatsapp"*/]
            });

            //.......................................................................
            const divContentDescriptionViewShow = document.querySelector(".divContentDescriptionViewShow");
            const LinkAmpliarContraer = document.getElementById("LinkAmpliarContraer");


            //Comprobar si el elemto "divContentDescriptionViewShow" tiene contenido.
            if (divContentDescriptionViewShow.childElementCount < 1) {
                LinkAmpliarContraer.style.display = "none"
                divContentDescriptionViewShow.style.height = "auto";
                divContentDescriptionViewShow.style.overflow = "auto";
            }

            if (divContentDescriptionViewShow.clientHeight > 250) {

                console.log("mayor a 250px")
                LinkAmpliarContraer.style.display = "auto"
                divContentDescriptionViewShow.style.height = "250px";
                divContentDescriptionViewShow.style.overflow = "hidden";

                LinkAmpliarContraer.addEventListener("click", (e) => {
                    e.preventDefault();

                    if (!document.querySelector(".contenidoTrue")) {

                        divContentDescriptionViewShow.classList.add("contenidoTrue")
                        divContentDescriptionViewShow.style.height = "auto";
                        divContentDescriptionViewShow.style.overflow = "auto";
                        LinkAmpliarContraer.textContent = "CONTRAER"

                    } else {

                        divContentDescriptionViewShow.classList.remove("contenidoTrue");
                        divContentDescriptionViewShow.style.height = "250px";
                        divContentDescriptionViewShow.style.overflow = "hidden";
                        LinkAmpliarContraer.textContent = "AMPLIAR"
                    }
                });

            } else {
                LinkAmpliarContraer.style.display = "none"
                console.log("menor a 250px")
            }

            //.............................................................................

            //Ocultar jerarquia de CaseFolderType

            $.ajax({
                url: AppConfig.baseUrl + "Document/CaseFolderTypes/DrawEntityTypeInheritanceBuilder/",
                type: 'post',
                data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=CaseFolderTypes' + '&urlBase=' + AppConfig.baseUrl + '&hiddenHierarchyDocumentType=false',
               cache: false,
               success: function (data) {
                   $("#textCaseFolderType").empty();
                   $("#textCaseFolderType").append(data);
               },
               error: function (error) {
                   console.log(error)
               }
           });

            $("#hideOrShowCaseFolderType").click(function (e) {
                e.preventDefault();
                // Obtener el texto actual del elemento <a>
                var textoHideOrShow = $("#hideOrShowCaseFolderType");
                if (textoHideOrShow.text() === "Mostrar") {
                    $.ajax({
                        url: AppConfig.baseUrl + "Document/CaseFolderTypes/DrawEntityTypeInheritanceBuilder/",
                        type: 'post',
                        data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=CaseFolderTypes' + '&urlBase=' + AppConfig.baseUrl + '&hiddenHierarchyDocumentType=true',
                       cache: false,
                       success: function (data) {
                           $("#textCaseFolderType").empty();
                           $("#textCaseFolderType").append(data);
                           textoHideOrShow.text("Ocultar"); // Cambiar el texto del enlace
                       },
                       error: function (error) {
                          console.log(error)
                       }
                  });
                
               }
               else {
                   $.ajax({
                       url: AppConfig.baseUrl + "Document/CaseFolderTypes/DrawEntityTypeInheritanceBuilder/",
                       type: 'post',
                       data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=CaseFolderTypes' + '&urlBase=' + AppConfig.baseUrl + '&hiddenHierarchyDocumentType=false',
                       cache: false,
                       success: function (data) {
                           $("#textCaseFolderType").empty();
                           $("#textCaseFolderType").append(data);
                           textoHideOrShow.text("Mostrar"); // Cambiar el texto del enlace
                       },
                       error: function (error) {
                           console.log(error)
                       }
                   });

               }
            });

            //Ocultar jerarquia de Parent

            $.ajax({
                url: AppConfig.baseUrl + "Document/Documents/DrawFolderInheritanceBuilder/",
                type: 'post',
                data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=Browser' + '&urlBase=' + AppConfig.baseUrl + '&showFolderImages=true&hiddenHierarchyFolder=true',
               cache: false,
               success: function (data) {
                   $("#textParent").empty();
                   $("#textParent").append(data);
               },
               error: function (error) {
                   console.log(error)
               }
           });

            $("#hideOrShowParent").click(function (e) {
                e.preventDefault();
                // Obtener el texto actual del elemento <a>
                var textoHideOrShow = $("#hideOrShowParent");
                if (textoHideOrShow.text() === "Mostrar") {
                    $.ajax({
                        url: AppConfig.baseUrl + "Document/Documents/DrawFolderInheritanceBuilder/",
                        type: 'post',
                        data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=Browser' + '&urlBase=' + AppConfig.baseUrl + '&showFolderImages=true',
                       cache: false,
                       success: function (data) {
                           $("#textParent").empty();
                           $("#textParent").append(data);
                           textoHideOrShow.text("Ocultar"); // Cambiar el texto del enlace
                       },
                       error: function (error) {
                          console.log(error)
                       }
                  });
                
               }
               else {
                   $.ajax({
                       url: AppConfig.baseUrl + "Document/Documents/DrawFolderInheritanceBuilder/",
                       type: 'post',
                       data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=Browser' + '&urlBase=' + AppConfig.baseUrl + '&showFolderImages=true&hiddenHierarchyFolder=true',
                       cache: false,
                       success: function (data) {
                           $("#textParent").empty();
                           $("#textParent").append(data);
                           textoHideOrShow.text("Mostrar"); // Cambiar el texto del enlace
                       },
                       error: function (error) {
                           console.log(error)
                       }
                   });

               }
           });

        });
    </script>
    <%= Html.DrawPopupLabelOptions("popupLabelOptions", 
        "(function(firstPosition,elementsAmount,printers){ "+
            "var action='"+Url.Action("CreateLabel", "CustomTags", new { area = "Network", Id = Model.Item.Code, entity = "document"})+"';"+
            "if(action.indexOf(\"?\")!=-1){"+
                    "action+=\"&firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
            "}else{"+
                    "action+=\"?firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
            "}"+
            "window.location.href = action;"+
             "$('#popupLabelOptions').dialog('close');" +
            "return true;"+
        "})",
         "function(){$('#popupLabelOptions').dialog('close');}", true, true)%>
    
    <!--Generar etiquetas de metadatos OrganizationDataBaseLink-->
    <%= Html.DrawPopupLabelOptions("popupLabelMetadataOptions", "javaScript:fCreateLabelForMetadata();",
                      "function(){$('#popupLabelMetadataOptions').dialog('close');}", true, true)%>
    <%= Html.Hidden("orgId") %>
    <%= Html.Hidden("code", Model.Item.Code) %>
<!--EndAdd-->

          <script type="text/javascript">

              //function ShowOrhidenReportCasefolder() {
              //    if ($('#gridReport').is(':hidden')) {
              //        document.getElementById('gridReport').style.display = 'block';
              //    } else {
              //        document.getElementById('gridReport').style.display = 'none';
              //    }
              //}

              function VerifyRecord() {

                  var isRecord = $("#IsRecord").val();
                  var url = '<%=Url.Action("VerifyRecord","Folders",new {area="Document"}) %>';

                  if (isRecord == "True") {
                      $.ajax({
                          url: url,
                          type: 'post',
                          dataType: "json",
                          data: 'id=' + $("#currentFolder").val(),
                          success: function (data) {
                              if (!data) {
                                  $("#Datoscasefolder").addClass("recordno");
                                  $("#Datoscasefolder").attr("title", "Fallo en verificación de índice");
                                  alert("Record no valido ❌");
                              }
                              else {
                                  $("#Datoscasefolder").addClass("recordyes");
                                  $("#Datoscasefolder").attr("title", "Índice original verificado");
                                  $("#tdRecordDateHashChecked").html("<%=DateTime.Now.ToLocalTime()%>");
                                  alert("Record valido ✅");
                                  // Actualizamos fecha de comprobación del Hash
                                  /*$.ajax({
                                      url: '<!--%=Url.Action("UpdateRecordCheckHashDate","Documents", new {area="Document", id = Model.Id}) %>',
                                      type: 'post',
                                      dataType: "json",
                                      data: '',
                                      success: function (data) {
                                          if (data) {
                                              $("#tdRecordDateHashChecked").html("<!--%=DateTime.Now.ToLocalTime()%>");
                                          }
                                      }
                                  });*/
                              }
                          }
                      });
                  }

              }
          </script>
    <%= Html.CustomFieldTabsWithComments(Model.Item.EntityType, Model.Item, false) %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>  
    <%= Html.Hidden("exceptionFolder",Model.Id)%>
    <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
    <div id="tabBasicData" class="tab-content" style="overflow:hidden">
        <table class="grid" id="grid1">
         <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, Code")%>:</td>
            <td class="tcolumna2"><strong><%= Model.Item.Code %></strong> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%></td>
        </tr>
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Document, CaseFolderType")%></td>
            <td class="tcolumna2"  moredetails="Document/Documents/GetMinCaseFolderTypeInfo">
                 <div style="display: inline-block">
            <%= Html.ShowImageByEntity((Model.Item != null && Model.Item.EntityType!=null) ? Model.Item.EntityType.Id.ToString(): string.Empty,CaseFolderType.SmallEmptyCaseFolderImage, FileRepository.ImageTypeRepository, CaseFolderType.DefaultSmallEmptyFolderImageSource, string.Empty, string.Empty)%>
                </div>
                     <%/*= Html.ShowImageLink(Model.Item.EntityType.Image, FileRepository.ImageTypeRepository, Model.Item.EntityType.Name.SingleString, new Guid(DocumentType.DefaultDocTypeImageId), "width='16'", Url.Action("Show", "CaseFolderTypes", new { area = "Document", id = Model.Item.EntityType.Id }, null))*/%>  
                  <div id="textCaseFolderType" style="display: contents">  </div>
                <%if (Model.Item.EntityType != null && Model.Item.EntityType.IsLocked)
                { %>
                <%=Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, BlockedCasefolderType"))%>
                <%} %>
                <%if (Model.Item.EntityType != null)
                { %>
                <%=Html.Image("~/Content/Images/help.png",new {Id = Model.Item.EntityType.Id})%>
                <%} %>
                 <%--Mostrar o ocultar jerarquia--%>
                    <div style="display: inline-block">
                        <a href="#" id="hideOrShowCaseFolderType">Mostrar</a>
                    </div>
            </td>
        </tr>
        <%--<tr>
            <td class="tcolumna1"><%= Html.Resource("Core, Name") %>:</td>
            <td class="tcolumna2"><%= Html.Encode(Model.Item.Name) %></td>
        </tr>--%>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Document, Author")%>:</td>
            <td class="tcolumna2" moredetails="Document/Documents/GetMinUserInfo">
                <%= Html.ActionLink(Model.AuthorName + " ["+ Model.Item.Author + "]","Show", "Users", new { Id = Model.Item.Author, Area = "Network" }, null) %>
                <%=Html.Image("~/Content/Images/help.png",new {Id = Model.Item.Author})%>
            </td>
        </tr> 
         <tr>
            <td class="tcolumna1"><%= Html.Resource("Document, ParentFolder") %>:</td>
            <td class="tcolumna2" moredetails="true">
                  <div id="textParent" style="display: contents">  </div>
                <%=Html.SubfolderInformationImage(Model.Item.Parent, true, Model.Item.Folder is CaseFolder) %>
                <%--Mostrar o ocultar jerarquia--%>
                <div style="display: inline-block">
                        <a href="#" id="hideOrShowParent">Mostrar</a>
                </div>
            </td>
        </tr> 
        <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, Keywords")%>:</td>
                <td class="tcolumna2">
                    <%
                        foreach (var keyword in Model.Item.Keywords)
                        {%>
                            <%=Html.ActionLink(keyword.Word.ToString(Thread.CurrentThread.CurrentCulture.Name),"Show","Keywords",new {Id=keyword.Id}, new {})%>, 
                        <%} %>
                    
                </td>
        </tr> 

         
        <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, VersionTrd") %>:</td>

            <%if (Model.Item.TrdVersionId != Guid.Empty) { %>
                    <td class="tcolumna2"><%=Html.ActionLink(DocumentFormViewModel.ViewTrd(Model.Item.TrdVersionId),"Show","TrdVersions",new {Id= Model.Item.TrdVersionId}, new {})%> </td>
            <%}else{ %>
                <td class="tcolumna2"></td>
            <%}%>
        </tr>

        <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, EntityTypeTrd") %>:</td>

            <%if (Model.Item.TrdEntityType != Guid.Empty) { %>
                    <td class="tcolumna2"><%=Html.ActionLink(CaseFolderFormViewModel.ViewEntityTypeTrd(Model.Item.TrdEntityType),"Show","CaseFolderTypes",new {Id= Model.Item.TrdEntityType}, new {})%> </td>
            <%}else{ %>
                <td class="tcolumna2"></td>
            <%}%>
        </tr>

        <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, DateCreated") %>:</td>
            <td class="tcolumna2"><%= Model.Item.DateCreated.ToLocalTime()  %> </td>
        </tr>
         <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, DateModified") %>:</td>
            <td class="tcolumna2"><%= Model.Item.DateModified.ToLocalTime()  %> </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, Description")%>:</td>
            <td class="tcolumna2">
                <b><a id="LinkAmpliarContraer" href="#" style="cursor:pointer;">AMPLIAR</a></b>
                <div class="divContentDescriptionViewShow" style="overflow: hidden">
                     <%= HttpUtility.HtmlDecode(Model.Item.Description.SingleString) %>
                </div>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Workflow, Closed")%>:</td>
            <td class="tcolumna2"><%= Model.Item.IsClosed ? Html.Resource("Core, Yes") : Html.Resource("Core, No") %></td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Document, Completed")%>:</td>
            <td class="tcolumna2"><%= Model.Item.IsCompleted ? Html.Resource("Core, Yes") : Html.Resource("Core, No") %></td>
        </tr>
        </table>
        <table class="grid" id="grid2">

        <% if ((DocumentSettings.Current.HasRecords && Model.Item.IsRecord) ){ %>
        
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, IndexDateCreated")%>:</td>
                <td class="tcolumna2">
                    <%= Model.Item.RecordDateCreated.HasValue ? Model.Item.RecordDateCreated.Value.ToLocalTime().ToString() : string.Empty %>
                </td>
                <% if (Model.CanEditContent)
                   { %>
                        <td class="tcolumna2" >
                            <%= Html.Image(Url.Content("~/Content/Images/record.png"), Html.Resource("Document, IndexFolder")) %>&nbsp;
                            <a href="javascript:VerifyRecord();"><%= Html.Resource("Core, CheckIndex") %></a>
                        </td>
                <% } %>
            </tr>
            <% if (Model.Item.RecordFile != null)
               { %>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, IndexAuthor") %>:</td>
                <td class="tcolumna2"><%= Model.Item.RecordAuthor %></td>
                <% if (Model.CanEditContent)
                   { %>
                        <td class="tcolumna2" >
                            <%= Html.Image(Url.Content("~/Content/Images/download.png"), Html.Resource("Document, IndexFolder")) %>&nbsp;
                            <%= Html.ActionLink(Html.Resource("Core, Download"), "GetFile", "File", new {area = "Network", id = Model.Item.RecordFile.Id, repository = Model.Item.RecordFile.RepositoryName}, null) %>
                        </td>
                <% } %>
            </tr>
            <% } %>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, IndexDateHashChecked")%>:</td>
                <td class="tcolumna2" id="tdRecordDateHashChecked"><%= Model.Item.RecordDateHashChecked.HasValue ? Model.Item.RecordDateHashChecked.Value.ToLocalTime().ToString() : string.Empty %></td>
            </tr>
        <%} %>
            
        <% if (Model.Item.IsLabeled){ %>

        <tr>
            <td class="tcolumna1"><%= Html.Resource("Document, LabeledDate")%>:</td>
            <td class="tcolumna2">
            <%= Html.Image(Url.Content("~/Content/Images/label.png"), Html.Resource("Document, DocumentLabeled", Model.Item.LabeledDate))%>
            <%= Model.Item.LabeledDate %>
            </td>
        </tr>    

        <%} %>    
        
        </table>
        

        <%--<div style="width: 40%; margin-left: 2%">
        <a onclick="ShowOrhidenReportCasefolder()" href="javascript:void(0);">Informacion documentos por tipo</a>
            </div>
        <div id="gridReport" style="width: 40%; margin-left: 2%; display: none">
        <table class="grid">
            <% if (Model.Item.Documents.Any())
               {%><thead>
                    <tr>
                <th class="tcolumnagran" scope="col">Codigo</th>
                <th class="tcolumnagran" scope="col">Nombre</th>
                <th class="tcolumnapeq" scope="col">Nº de documentos</th>
                </tr>
                   </thead>
                <%
               
             foreach (var groupDoc in Model.Item.Documents.GroupBy(x=> x.EntityType))
                {%>
            <tbody>
                <tr>
                    <td class="gridrow"><%= groupDoc.Key.Code%></td>
                    <td class="gridrow"><%= groupDoc.Key.Name.ToString() %></td>
                    <td class="gridrow"><%= Model.Item.Documents.Count(x => x.EntityType.Code == groupDoc.Key.Code) %></td>
                </tr>
             </tbody>
            <% }
            } %>
        </table>
        </div>--%>
        
        <table class="grid" id="grid2">
        <% if (false && Model.Item.IsClosed)
           { %>
        
        <tr>
            <td class="tcolumna1">Fecha/hora cierre:</td>
            <td class="tcolumna2"><%=Html.Image(Url.Content("~/Content/Images/record.png"), Html.Resource("Document, Record"))%>&nbsp;<%= DateTime.Now %></td>
        </tr>
        <tr>
            <td class="tcolumna1">Autor cierre:</td>
            <td class="tcolumna2"><%= this.ViewContext.HttpContext.User.Identity.Name %></td>
        </tr>
        <tr>
            <td class="tcolumna1">Comentario cierre:</td>
            <td class="tcolumna2">Expediente cerrado tras verificación 0456</td>
        </tr>
        <tr>
            <td class="tcolumna1">Cierre fiscal:</td>
            <td class="tcolumna2"><%= Html.Resource("Core, No") %></td>
        </tr>
        <tr>
            <td class="tcolumna1">Certificado digital:</td>
            <td class="tcolumna2">515wef16w54ef16w1fw65f1</td>
        </tr>
        <tr>
            <td class="tcolumna1">Carpetas afectadas:</td>
            <td class="tcolumna2"><%= Model.Item.Name %></td>
        </tr>
        <tr>
            <td class="tcolumna1">Fecha desde:</td>
            <td class="tcolumna2"><%= DateTime.Now %></td>
        </tr>
        <tr>
            <td class="tcolumna1">Fecha hasta:</td>
            <td class="tcolumna2"><%= DateTime.Now.AddYears(4) %></td>
        </tr>    
        
        <%} %>
        </table>    
        
        <%=Html.CustomSignFields(Model.Item.EntityType, Model.Item, false)%>    
        <%=Html.CustomFeaturedFields(Model.Item.EntityType, Model.Item, false)%>   
    </div>
     <%= Html.CustomFields(Model.Item.EntityType, Model.Item, false) %>     
    
    <% if (GlobalSettings.Current.HasUserComments){%>
        <div id="tabComments" class="tab-content hidden_tabcontent">
            <div id="share" <% if (GlobalSettings.Current.TwitterUser.IsNullOrEmpty()) { %>style="display: none" <% } %>></div>
            <%=Html.DrawCommentList(Url, User, Model.Item)%>
		</div>
    <% } %>
    
    <% Html.RenderPartial("CaseFoldersViewActions", Model); %>

    <% // Formulario necesario para ejecutar acciones relacionadas como Copiar a, o Mover %>
    <%using (Html.BeginForm("View", "CaseFolders", FormMethod.Get, new { id = "form", name = "form" }))
       {%>
     <%= Html.Hidden("currentFolder", Model.Item.Id)%>
     <%= Html.Hidden("destinationFolder","") %>   
     <%=Html.Hidden("ids_check",Model.Item.Id)%>  
     <%=Html.Hidden("Code", Model.Item.Code)%>
     <%=Html.Hidden("auditValue", "")%>

    <%}%>

    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
    <div id="PopupLink" title="<%= Html.Resource("Document, LinkToCaseFolder") %>"></div>
    <div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
    <div id="PopupMotiveAction" title="<%= Html.Resource("Core, MotiveAction") %>"></div>
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions, Model.Item.Id.ToString())%>
</asp:Content>