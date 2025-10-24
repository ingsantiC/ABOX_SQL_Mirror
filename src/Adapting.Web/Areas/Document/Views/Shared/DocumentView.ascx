<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Core.Contents"%>
<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>   

<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<DocumentFormViewModel>" %>


<!--Add-->
   <!--Generar etiquetas-->
   <script type="text/javascript">
       $(document).ready(function () {
           $("#grid1, #grid2").css({
               display: "flex",
               width: "49%"
           });
           //var a = $('#Cmenu1>div[class=Cacciones]:has([id=Cacciones-acciones])').find('a[href*="/Tags/CreateLabel/"]');
           var a = $('#Cmenu1>div[class=Cacciones]').find('a[href*="/Tags/CreateLabel/"]');
           a.click(function (e) {
               e.preventDefault();
               $("#popupLabelOptions").dialog("open");
               document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
           });

           //...................................................................
           const divContentDescriptionViewShow = document.querySelector(".divContentDescriptionViewShow");
           const LinkAmpliarContraer = document.getElementById("LinkAmpliarContraer");


           //Comprobar si el elemto "divContentDescriptionViewShow" tiene contenido.
           if (divContentDescriptionViewShow.childElementCount < 1) {
               LinkAmpliarContraer.style.display = "none"
               divContentDescriptionViewShow.style.height = "auto";
               divContentDescriptionViewShow.style.overflow = "auto";
           }

           //Comprobar si el alto es mayor a 250px
            if (divContentDescriptionViewShow.clientHeight > 250) {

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
                
            }
           

           //......................................................................................

           $('td.tcolumna2').each(function () {
               if ($(this)[0].textContent == ' 01/01/2010 0:00') {
                   $(this)[0].textContent = ''
               }

           })

           //Ocultar jerarquia de DocumentType

           $.ajax({
               url: AppConfig.baseUrl + "Document/DocumentTypes/DrawEntityTypeInheritanceBuilder/",
               type: 'post',
               data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=DocumentTypes' + '&urlBase=' + AppConfig.baseUrl +'&hiddenHierarchyDocumentType=false',
                cache: false,
                success: function (data) {
                    $("#textDocumentType").empty();
                    $("#textDocumentType").append(data);
                },
                error: function (error) {
                    console.log(error)
                }
           });

           $("#hideOrShowDocumentType").click(function (e) {
               e.preventDefault();
               // Obtener el texto actual del elemento <a>
               var textoHideOrShow = $("#hideOrShowDocumentType");
               if (textoHideOrShow.text() === "Mostrar") {
                   $.ajax({
                       url: AppConfig.baseUrl + "Document/DocumentTypes/DrawEntityTypeInheritanceBuilder/",
                       type: 'post',
                       data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=DocumentTypes' + '&urlBase=' + AppConfig.baseUrl+'&hiddenHierarchyDocumentType=true',
                       cache: false,
                       success: function (data) {
                          $("#textDocumentType").empty();
                          $("#textDocumentType").append(data);
                           textoHideOrShow.text("Ocultar"); // Cambiar el texto del enlace
                       },
                       error: function (error) {
                          console.log(error)
                       }
                  });
                
               }
               else {
                   $.ajax({
                       url: AppConfig.baseUrl + "Document/DocumentTypes/DrawEntityTypeInheritanceBuilder/",
                       type: 'post',
                       data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=DocumentTypes' + '&urlBase=' + AppConfig.baseUrl + '&hiddenHierarchyDocumentType=false',
                        cache: false,
                        success: function (data) {
                            $("#textDocumentType").empty();
                            $("#textDocumentType").append(data);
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
<div id="dialog" title="Basic dialog">

</div>    
       
<!--EndAdd-->

        <table class="grid" id="grid1">
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Code")%>:</td>
                <td class="tcolumna2"><%=Model.Item.Code%> <%=Html.IdentificationInformationExpander("additionalIdentificationInformation", Model.Item.Id)%></td>
                
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, DocumentType")%>:</td>
                <td class="tcolumna2">
                    <%--Realzia la jerarquia de tipos documental--%>
                    <%=Html.ShowImageLink(Model.Item.EntityType.Image, FileRepository.ImageTypeRepository,
                                         Model.Item.EntityType.Name.SingleString,
                                         new Guid(DocumentType.DefaultDocTypeImageId), "width='16'",
                                         Url.Action("Show", "DocumentTypes",
                                                    new {area = "Document", id = Model.Item.EntityType.Id}, null))%>
                    <div id="textDocumentType" style="display: contents">  </div>

                    <%--Imagen de bloqueo--%>
                    <%if (Model.Item.EntityType != null && Model.Item.EntityType.IsLocked)
                      { %>
                      <%=Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, BlockedDocumentType"))%>
                    <% } %>
                    
                     <%if (Model.CaseFolderHolder != null)
                        { %>
                            <div style="display: inline-block" moredetails = "Document/Documents/GetMinCaseFolderHolderInfo">
                                <%=Html.Image(Url.Content("~/Content/Images/Check-Verde.png"), new { Id = Model.CaseFolderHolder.Id })%>
                            </div>
                    <%} %>
                   <%-- ToolTyp--%>
                    <div style="display: inline-block" moredetails = "Document/Documents/GetMinDocumentTypeInfo">
                    <%=Html.Image("~/Content/Images/help.png",new {Id = Model.Item.EntityType.Id})%>
                    </div>
                    <%--Mostrar o ocultar jerarquia--%>
                    <div style="display: inline-block">
                        <a href="#" id="hideOrShowDocumentType">Mostrar</a>
                    </div>
                </td>
            </tr>
             <tr>
                 <% if (Model.Item.Class!=null){ %>
                <td class="tcolumna1"><%=Html.Resource("Core, Class")%>:</td>
                <td class="tcolumna2"><%=Model.Item.Class.Name%> (<%=Html.Resource("Document,"+Model.Item.Class.Mode)%>) </td>
                <%} %>
            </tr>
 
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Name")%>:</td>
                <td class="tcolumna2"><%=Html.Encode(Model.Item.Title.SingleString)%></td>
            </tr>  
       
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, Author")%>:</td>
                <td class="tcolumna2" moredetails="Document/Documents/GetMinUserInfo">
                <%= Html.ActionLink(Model.AuthorName + " ["+ Model.Item.Author + "]","Show", "Users", new { Id = Model.Item.Author, Area = "Network" }, null) %>
                <%=Html.Image("~/Content/Images/help.png",new {Id = Model.Item.Author})%>
            </td>
            </tr> 
            <tr>
                <td class="tcolumna1">
                <%
                    if (Model.Item.Folder is CaseFolder)
                    {%>
                    <%=Html.Resource("Document, CaseFolder")%>:
                <%
                    }
                    else
                    {%>
                    <%=Html.Resource("Document, ParentFolder")%>:
                <%
                    }%>
                </td>
                <td class="tcolumna2" moredetails="true">
                    <div id="textParent" style="display: contents">  </div>
                  <%-- <%=Html.DrawFolderInheritance(Model.Item, "Browser")%>--%>
                     <%-- ToolTyp Information--%>
                    <%=Html.SubfolderInformationImage(Model.Item.Parent, true, Model.Item.Folder is CaseFolder) %>
                     <%--Mostrar o ocultar jerarquia--%>
                    <div style="display: inline-block">
                        <a href="#" id="hideOrShowParent">Mostrar</a>
                    </div>
                </td>
            </tr> 
<%
                    if (Model.HoldersReference != null && Model.HoldersReference.Count() > 0){%>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, ReferencedFrom")%>:</td>
                <td class="tcolumna2">
                    <%=Html.DrawDocumentHolderReferences("referencesToDocument",
                                                                              Model.HoldersReference, Model.Item.Id, 10)%>                 
                </td>
            </tr> 
            <%
                    }
%>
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
                     <td class="tcolumna2"><%=Html.ActionLink(DocumentFormViewModel.ViewEntityTypeTrd(Model.Item.TrdEntityType),"Show","DocumentTypes",new {Id= Model.Item.TrdEntityType}, new {})%> </td>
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
                <td class="tcolumna2"><%= Model.Item.DateModified.ToLocalTime() %> </td>
            </tr>
                <%if (GlobalSettings.Current.ShowOfficialDate) {%> 
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, OfficialDateDocument") %>:</td>              
                <td class="tcolumna2"><%= Model.Item.OfficialDate.HasValue ? Model.Item.OfficialDate.Value.ToLocalTime().ToString() : string.Empty %></td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Description") %>:
                    <br />
                    <br />
                    <a id="LinkAmpliarContraer" href="#" style="cursor:pointer;">AMPLIAR</a>
                </td>
                <td class="tcolumna2 ColumnDescriptionViewShow">
                    <%--<a id="LinkAmpliarContraer" href="#" style="cursor:pointer;">AMPLIAR</a>--%>
                    <div class="divContentDescriptionViewShow" style="overflow: hidden">
                         <%= HttpUtility.HtmlDecode(Model.Item.Description.ToString())%>
                    </div>
                </td>

                
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, NumberOfPages") %>:</td>
                <td class="tcolumna2">
                    <%=Model.NumberOfPages %>
                </td>
            </tr>
        </table>

        <table class="grid" id="grid2">

        <% if ((DocumentSettings.Current.HasRecords && Model.Item.IsRecord) ){ %>
        
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, RecordDateCreated")%>:</td>
                <td class="tcolumna2">
                    <%=Html.Image(Url.Content("~/Content/Images/record.png"), Html.Resource("Document, Record"))%>&nbsp;
                    <%= Model.Item.RecordDateCreated.HasValue ? Model.Item.RecordDateCreated.Value.ToLocalTime().ToString() : string.Empty %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, RecordAuthor")%>:</td>
                <td class="tcolumna2"><%= Model.Item.RecordAuthor %></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, RecordDateHashChecked")%>:</td>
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

        <%=Html.CustomSignFields(Model.Item.EntityType, Model.Item,false)%>
        <%=Html.CustomFeaturedFields(Model.Item.EntityType, Model.Item, false)%>
         