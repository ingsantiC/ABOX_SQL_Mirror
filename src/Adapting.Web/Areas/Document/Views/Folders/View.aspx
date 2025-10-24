<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.FolderFormViewModel>" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Models" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">  
    <%= Html.AddScript(Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"),
                Url.Content("~/Content/Javascript/PopupLib.js"),
                Url.Content("~/Content/Javascript/PopupLinkFolderLib.js"),
                Url.Content("~/Content/Javascript/ui.datepicker-es.js"),
                Url.Content("~/Content/Syncfusion/javascript/ej.culture.es-ES.min.js"),
                Url.Content("~/Content/Javascript/PopupCreateZipLib.js")) %>
    <%= Html.AddScript("~/Content/Javascript/TabFunctions.js", Url.Content("~/Content/Javascript/EditFunctions.js"))%>
    
    <script type="text/javascript">

        $(document).ready(function () {
            $("#relatedAction-zip a").attr("href", "#");
        });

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
                            $("#Datosdocumento").addClass("recordno");
                            $("#Datosdocumento").attr("title", "Fallo en verificación de índice");
                        }
                        else {
                            $("#Datosdocumento").addClass("recordyes");
                            $("#Datosdocumento").attr("title", "Índice original verificado");
                            $("#tdRecordDateHashChecked").html("<%=DateTime.Now.ToLocalTime()%>");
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

</asp:Content>

<asp:Content ContentPlaceHolderID="LocationWrapper" ID="FolderLocationContent" runat="server">
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item, false) %>
    </div>
    
    <% Html.RenderPartial("Document", "FolderHeader", Model.Item); %>
</asp:Content>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
  
   <%= Html.Hidden("exceptionFolder",Model.Id)%>
    <%= Html.CustomFieldTabs(Model.Item.EntityType, Model.Item, false) %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>  
    <div id="tabBasicData" class="tab-content" style="overflow:hidden">
    
    <table class="grid" id="grid1">
            <% if (!string.IsNullOrEmpty(Model.Item.Code))
           { %>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, Code") %>:</td>
            <td class="tcolumna2"><%= Model.Item.Code %> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%></td>
        </tr>
        <%} %> 
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Document, FolderType")%>:</td>
            <td>
                <%= Html.FolderTypeLink(Model.Item.EntityType) %>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, Name") %>:</td>
            <td class="tcolumna2"><%= Html.Encode(Model.Item.Name)%></td>
        </tr> 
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
                <% if (Model.Item.Parent == null)
                   {%>
                       <%= Html.Resource("Core, None") %>
                       <%
                   }else
                   {%>
                        <%=Html.DrawFolderInheritance((Model.Item!=null)?Model.Item.Parent:null, "Browser")%>
                        <%=Html.SubfolderInformationImage(Model.Item.Parent, true) %>
                  <%}%>                   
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
            <td class="tcolumna1"><%= Html.Resource("Core, DateCreated") %>:</td>
            <td class="tcolumna2"><%= Model.Item.DateCreated.ToLocalTime()  %> </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, DateModified") %>:</td>
            <td class="tcolumna2"><%= Model.Item.DateModified.ToLocalTime()  %> </td>
        </tr>
        <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner)) {%>
             <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, protected") %>:</td>
                <td class="tcolumna2"><%= Model.Item.IsProtected ? Html.Resource("Core, yes") : Html.Resource("Core, no") %></td>
             </tr>
             <% } %>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, Description") %>:</td>
            <td class="tcolumna2"><%= HttpUtility.HtmlDecode(Model.Item.Description.SingleString)%></td>
        </tr>   
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, State") %>:</td>
            <td class="tcolumna2"><%= Model.Item.IsClosed ? Html.Resource("Workflow, ClosedF") : Html.Resource("Workflow, OpenedF") %></td>
        </tr> 
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Workflow, Closed")%>:</td>
            <td class="tcolumna2"><%= Model.Item.IsClosed ? Html.Resource("Core, Yes") : Html.Resource("Core, No") %></td>
        </tr>
           <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, AllowEditTrd") %>:</td>
                <td class="tcolumna2">
                            <% 
                                if (Model != null && Model.Item != null && !string.IsNullOrEmpty(Model.Item.AllowEditTrd)) 
                                {
                                    string url = string.Empty;
                                    string[] parts = Model.Item.AllowEditTrd.Split('|');
                                    Guid idFolder;

                                    // Verifica que tenga al menos 3 partes
                                    if (parts.Length >= 3)
                                    {
                                        for (int i = 0; i < parts.Length; i++)
                                        {
                                            if (i == 2 && Guid.TryParse(parts[i], out idFolder))
                                            {
                                                // Genera el enlace al folder
                                                url += Html.ActionLink(FolderFormViewModel.ViewFolder(idFolder), "Show", "Folders", new { Id = idFolder }, null);
                                            }
                                            else
                                            {
                                                url += parts[i] + (i < parts.Length - 1 ? "|" : "");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        url = "Formato inválido";
                                    }
                                    %>
                                        <%= url %>
                                    <% 
                                } 
                            %>
                        </td>
                 </tr>

    </table>

        <% if ((DocumentSettings.Current.HasRecords && Model.Item.IsRecord) ){ %>
            <table class="grid" id="grid2">       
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
                
                        <% if(Model.CanEditContent)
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
        </table>
        <%} %>
        <%--// TODO -- Implementar información de cierre--%>
        <% if (false && Model.Item.IsClosed) { %>
    <table class="grid" id="grid2">
        <tr>
            <td class="tcolumna1">Fecha/hora cierre:</td>
            <td class="tcolumna2">
                <%=Html.Image(Url.Content("~/Content/Images/record.png"), Html.Resource("Document, Record"))%>
                <%= DateTime.Now %>
             </td>
        </tr>
        <tr>
            <td class="tcolumna1">Autor cierre:</td>
            <td class="tcolumna2"><%= this.ViewContext.HttpContext.User.Identity.Name %></td>
        </tr>
        <tr>
            <td class="tcolumna1">Comentario cierre:</td>
            <td class="tcolumna2"></td>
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
      
    </table>       
        <%} %>  
   
    </div>

    <%= Html.CustomFields(Model.Item.EntityType, Model.Item, false) %>

    <div id="PopupLink" title="<%= Html.Resource("Document, LinkToFolder") %>"></div>
    
    <% Html.RenderPartial("FoldersViewActions", Model); %>
    <br />  
    
    <% // Formulario necesario para ejecutar acciones relacionadas como Copiar a, o Mover %>
    <%using (Html.BeginForm("View", "Folders", FormMethod.Get, new { id = "form", name = "form" }))
       {%>
     <%= Html.Hidden("currentFolder", Model.Item.Id)%>
     <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
     <%= Html.Hidden("destinationFolder","") %>   
     <%=Html.Hidden("ids_check",Model.Item.Id)%>  
     <%=Html.Hidden("Code",Model.Item.Code) %>
    <%}%>
    
    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
    <div id="PopupCreateZip" title="<%= Html.Resource("Document, CreateZip") %>"></div>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>