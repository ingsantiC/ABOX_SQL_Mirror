<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Core.Contents"%>
<%@ Import Namespace="Adapting.Core.Web.Models"%>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderRelationListViewModel>" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">	
    <%= Html.Include().Scripts(new[] { "ListFunctions.js", "jquery-ui-treeview.js", "jquery.treeview.async.js", "PopupLib.js", "PopupLinkCaseFolderLib.js", "PopupSelectFolderLib.js","workflow-tooltip.js" }).Join().Compress().Render()%>

    <script type="text/javascript">
        $(document).ready(function () {
            //Generar etiquetas
            var a = $('#Cmenu1>div[class=Cacciones]').find('a[href*="/Tags/CreateLabel/"]');
            a.click(function (e) {
                e.preventDefault();
                $("#popupLabelOptions").dialog("open");
                document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
            });
            //Fin Generar etiquetas

            //Cambiar el método del formulario al cliquear los botones de acciones añadidos. Tiquet #4816.
            $("#Caccionesficha button").on('mousedown', function () {$('#form').attr("method", "get"); });
        });
    </script>
    <!--Generar etiquetas-->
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
         "function(){$('#popupLabelOptions').dialog('close');}", true, true)
     %>
    <!--Fin Generar etiquetas-->

</asp:Content>


<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper" runat="server">   
      
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false) %>
    </div>
    
    <% Html.RenderPartial("Document", "CaseFolderHeader", Model.Item); %>
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">   
    
    <script type="text/javascript">

        $(document).ready(function () {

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

                        $("#bidirectional").val($("#hBidirectional").val());
                        $("#targetCaseFolder").val(ids);

                        $('#form').submit();
                    }                    
                }
            });
        });
        

        function SelectCaseFolder(action) {
            $("#form").attr("action", action);
            $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
            $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());  
            $('#PopupCaseFolderMultipleSelection').dialog("open");

        }

        function LoadDocumentMultipleSelector() {
            $("#PopupCaseFolderMultipleSelection").load(AppConfig.baseUrl + "Document/Browser/Explore", { prefix: "CaseFolderMultipleSelection", popupCaseFolderMultiResult: true, relationsPopup: true, popupSelectedCaseFolders: $("#targetCaseFolder").val(), selectedFolder: $("#Id").val(), id: "<%=Model.Item != null ? Model.Item.Parent.Id.ToString() : string.Empty%>" });
        }

        function changeForContentRelation() {
            $('div#PopupCaseFolderMultipleSelection div#relationTypesGroupDiv').show();
            $('#relationTypeGroup').val($('#relationTypesGroup option:first').val());
            $("#popupContent #Ubicacion #smartBrowser li a, #popupContent #folderListContent #Subcarpetaslistado div a").filter(":visible")
                .each(function (i, e) {
                    e.href = e.href.replace("Browser/CaseFolderExplore", "Browser/Explore");
                });
        }

        $(document).ready(function() {

            $('#form').on('keyup keypress', function(e) {
                var keyCode = e.keyCode || e.which;
                if (keyCode === 13) { 
                    e.preventDefault();
                    return false;
                }
            });

            function filterTable() {
                //split the current value of searchInput
                var data = $("#searchInput")[0].value.split(" ");
                var dataAnd = $("#searchInput")[0].value.split("+");
                var andOr = $("#searchInput")[0].value.indexOf("+");
                var or = $("#searchInput")[0].value.indexOf(" ");
                //create a jquery object of the rows
                var jo = $("table[isDataBody='true'] > tbody > tr");
                if (this.value == "") {
                    jo.show();
                    return;
                }
                //hide all the rows
                jo.hide();
                //Recusively filter the jquery object to get results.
                jo.filter(function(i, v) {
                    var $t = $(this);
                    var flag = true;

                    if (andOr > -1 && or > -1) {
                        var andValue = $("#searchInput")[0].value.substring(0, $("#searchInput")[0].value.indexOf(" "));
                        var orValue = $("#searchInput")[0].value.substring(andValue.length, $("#searchInput")[0].value.length);
                        var arrayAndValue = andValue.trim().split("+");
                        var arrayOrValue = orValue.trim().split(" ");
                        for (var c = 0; c < arrayAndValue.length; ++c) {
                            if ($t.text().toLowerCase().indexOf(arrayAndValue[c].toLowerCase()) == -1) {
                                flag = false;
                            }                            
                        }
                        if (flag) return flag;
                        for (var c = 0; c < arrayOrValue.length; ++c) {
                            if ($t.text().toLowerCase().indexOf(arrayOrValue[c].toLowerCase()) > -1) {
                                return true;
                            }
                        }                        
                        return flag;
                    }

                    if (andOr > -1) {
                        for (var c = 0; c < dataAnd.length; ++c) {
                            if ($t.text().toLowerCase().indexOf(dataAnd[c].toLowerCase()) == -1) {
                                flag = false;
                            }
                        }
                        return flag;
                    }
                    if (or > -1 || (!(andOr > -1) && !(or > -1))) {                        
                       for (var d = 0; d < data.length; ++d) {
                           if ($t.text().toLowerCase().indexOf(data[d].toLowerCase()) > -1) {
                               return true;
                            }
                                //return $(this).text().toLowerCase().indexOf(this.value.toLowerCase()) > -1;
                                /*if ($t.is(":contains('" + data[d] + "')")) {
                        return true;
                    }*/
                        }                        
                          return false;
                    }                    
                })
                    //show the rows that match.
                    .show();
            }

            $("#searchInput").keyup(function(e) {
                var key = e.which;
                var filterIsEmpty = $("#searchInput").val() != null && $("#searchInput").val() == "";
                if (key == 13 || filterIsEmpty) filterTable();
            }).focus(function() {
                this.value = "";
                $(this).css({
                    "color": "black"
                });
                $(this).unbind('focus');
            }).css({
                "color": "#C0C0C0"
            });
        });

    </script>
    
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    
    
    <div id="tabBasicData" class="tab-content">
    
    <%using (Html.BeginForm("MultipleDelete", "CaseFolderRelations", FormMethod.Post, new { id = "form", name = "form" }))
     {%>  
          <%= Html.Hidden("caseFolderId", Model.Item.Id) %>
          <%= Html.Hidden("Id", Model.Item.Id) %>
          <%= Html.Hidden("targetCaseFolder")%>
          <%= Html.Hidden("bidirectional")%>
        <%= Html.Hidden("relationTypeGroup")%>
          <%= Html.Hidden("destinationFolder", "")%>
          <%= Html.Hidden("currentFolder", Model.Item.Id)%>
        <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
          <%= Html.Hidden("ids_check", Model.Item.Id)%>
          <%= Html.Hidden("Code", Model.Item.Code)%>
          <%= Html.Hidden("actionToRedirect", Url.Action("List","CaseFolderRelations",new {Id= Model.Item.Id})) %>
          <%= Html.AntiForgeryToken() %>
          <%= Html.ValidationMessage("targetDocument")%>
            
          <%var AuthService = ServiceLocator.Current.GetInstance<IAuthorizationService>(); %>
          
          <div id="ListContent">
          <div class="listadoentabs">     
                <div class="Caccioneslistado">
                    
                       
                    <%if (AuthService.CheckStaticAccess("Edit", HttpContext.Current.User, Model.Item))
                      { %>
                        <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.GridItems.Count(), "Caccionesmultiples")%>
                    <%} %>
                    
                    <div class="Caccionesindependientes">
                        <% if (!Model.Item.IsClosed && AuthService.CheckStaticAccess("Edit", HttpContext.Current.User, Model.Item))
                           { %>
                            <%= Html.Button("newRelation", Html.Resource("Core, NewF") + " " + Html.Resource("Document, relation").ToLower(), HtmlButtonType.Button, string.Format("SelectCaseFolder('{0}')", Url.Action("Save", "CaseFolderRelations"))) %>
                        <% } %>
                    </div>
                </div> 
                <strong>&nbsp; &nbsp; Filtrar:</strong> <%=Html.TextBox("searchInput")%> <br/>
                <%
                    
                    Html.Grid(Model.GridItems.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                        .Columns(column =>
                                     {
                                         column.For(p => Html.CheckThis(p.CaseFolder.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));                                         
                                         column.For(p => Html.EditViewLink(p.CaseFolder.Name, "Show", "Edit", "CaseFolders", new { Id = p.CaseFolder.Id })).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Encode(false).Named(Html.OrderbyLink<ContentRelation>(Html.Resource("Core, Name"), x => x.Position.ToString()));
                                         column.For(
                                             p =>
                                             p.RelationType != null ?
                                                Html.Image(Url.Content("~/Content/Images/"+p.RelationType.Icon),Html.Resource("Document, "+p.RelationType.Name)):
                                             p.IsBidirecctional
                                                 ? Html.Image(Url.Content("~/Content/Images/bidirectionallink.png"),Html.Resource("Document, Bidirectional"))
                                                 : Html.Image(Url.Content("~/Content/Images/unidirectionallink.png"),Html.Resource("Document, Unidirectional")))
                                                 .HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Attributes(Style => "text-align: center").Encode(false).Named(Html.Resource("Document, RelationType"));
                                         
                                         column.For(p => p.CaseFolder.Code).Named(Html.OrderbyLink<ContentRelation>(Html.Resource("Core, Code"), x => x.Target.Code));
                                         
                                         column.For(p => p.CaseFolder.EntityType.Name.SingleString + " [" + p.CaseFolder.EntityType.Code + "]").Named(Html.OrderbyLink<CaseFolder>(Html.Resource("Document, CaseFolderType"), x => x.EntityType.Name.SingleString));
                                         column.For(p => p.CaseFolder.Author).Encode(false).Named(Html.OrderbyLink<CaseFolder>(Html.Resource("Document, Author"), x => x.Author));
                                         if (DocumentSettings.Current.HasDocumentWorkflow)
                                         {
                                             column.For(p => Html.Resource("Workflow, " + p.CaseFolder.WorkflowState).SanitizeWorkflow()).Named(Html.OrderbyLink<CaseFolder>(Html.Resource("Core, State"), x => x.WorkflowState)).CellCondition(p => !string.IsNullOrEmpty(p.CaseFolder.WorkflowState));
                                         }

                                         column.For(p => Html.ParseDate(p.CaseFolder.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                                     })
                                     .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Document, Relations").ToLower())))
                                     .Attributes(isDataBody => "true")
                                     .Render();
           %>
                <div class="Caccioneslistado">
                      
                    <%if (AuthService.CheckStaticAccess("Edit", HttpContext.Current.User, Model.Item))
                      { %>
                        <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.GridItems.Count(), "Caccionesmultiples")%>
                    <%} %>

                    <div class="Caccionesindependientes">
                        <% if (!Model.Item.IsClosed && AuthService.CheckStaticAccess("Edit", HttpContext.Current.User, Model.Item))
                           { %>
                                <%= Html.Button("newRelation",
                                  Html.Resource("Core, NewF") + " " + Html.Resource("Document, relation").ToLower(),
                                  HtmlButtonType.Button, string.Format("SelectCaseFolder('{0}')", Url.Action("Save", "CaseFolderRelations"))) %>
                        <% } %>
                    </div>
                </div> 
                <% if (Model.Items.Count() > 0)
                   { %>                
                    <%=Html.ExtendedPager(Model.GridItems.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Relations"), false, false)%>  
                <% } %>
            </div>
        </div>
    <%}%>
    </div> <!-- tab-content -->
    <!--Añadir botones de accion igual que en la vista de Datos Básicos. Tiquet #4816.-->
    <%  var AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
        var actions = new List<ListAction>();
        var caseFolder = Model.Item;

        if (AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "CaseFolder_Edit" }))
        {
            if (!caseFolder.IsClosed)
            {
                if (AuthorizationService.CheckStaticAccess("Edit", HttpContext.Current.User, caseFolder))
                {
                    actions.Add(new ListAction("Edit", Html.Resource("Core, Edit"), new { Id = caseFolder.Code, Controller = "CaseFolders", area = "Document" }));
                }

                if (AuthorizationService.CheckStaticAccess("Delete", HttpContext.Current.User, caseFolder))
                {
                    actions.Add(new ListAction("Delete", Html.Resource("Core, Delete"),
                                               Html.Resource("Core, AlertDelete"), new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
                }

                if (caseFolder.IsArchived)
                {
                    actions.Add(new ListAction("Unarchive", Html.Resource("Document, Unarchive"),
                                               new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
                }

                // TODO :: implementar entrada de configuración de cerrar carpetas
                if (AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "CaseFolder_Close" }))
                {
                    actions.Add(new ListAction("CloseCaseFolder", Html.Resource("Document, CloseCaseFolder"),
                                               new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
                }
            }
            else
            {
                if (!caseFolder.IsArchived &&
                    AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "CaseFolder_Archive" }))
                {
                    actions.Add(new ListAction("Archive", Html.Resource("Document, Archive"),
                                               Html.Resource("Document, AlertArchiveFolder"),
                                               new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
                }
                else
                {
                    if (caseFolder.IsArchived)
                    {
                        actions.Add(new ListAction("Unarchive", Html.Resource("Document, Unarchive"),
                                                   new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
                    }
                }
            }

            if (caseFolder.IsClosed && !caseFolder.IsRecord && (caseFolder.Author == HttpContext.Current.User.Identity.Name || AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "CaseFolder_AvoidClousure" })))
            {
                actions.Add(new ListAction("OpenCaseFolder", Html.Resource("Document, AvoidClousure"), new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
            }
        }
        if (AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "FiscalClosure_FiscalClosure" }))
        {
            if (!caseFolder.IsRecord)
            {
                actions.Add(new ListAction("ConvertToRecord", (caseFolder.IsClosed) ? Html.Resource("Document, CreateIndex") : Html.Resource("Document, CreateIndexWithClousure"), new { Id = caseFolder.Id, Controller = "Folders", area = "Document" }));
            }
            else
            {
                actions.Add(new ListAction("AvoidRecord", Html.Resource("Document, AvoidIndex"),
                                           new { Id = caseFolder.Id, Controller = "Folders", area = "Document" }));
            }
        }
        if (!((CaseFolderType)caseFolder.EntityType).IsStorageType && (caseFolder.Documents.Count > 0 || caseFolder.CaseFolderHolders.Count > 0))
        {
            actions.Add(new ListAction("ViewAndEditListDocuments", Html.Resource("Document, ViewAndEditListDocuments"), new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
        }
        if (caseFolder != null && caseFolder.Parent != null && typeof(CaseFolder).IsAssignableFrom(caseFolder.Parent.GetType()))
        {
            Model.CancelAction = new ListAction("CaseFolderExplore", Html.Resource("Core, BackTo", Html.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = caseFolder.Parent != null ? caseFolder.Parent.Id : Guid.Empty });
        }
        else
        {
            Model.CancelAction = new ListAction("Explore", Html.Resource("Core, BackTo", Html.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = caseFolder.Parent != null ? caseFolder.Parent.Id : Guid.Empty });
        }

        Model.ButtonActions = actions;

        Html.RenderPartial("ViewActions", Model); %>
    <!--Fin añadir botones de accion igual que en la vista de Datos Básicos. Tiquet #4816.-->

    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>  
    <div id="PopupCaseFolderMultipleSelection" title="Seleccione los expedientes a relacionar"></div>
    <div id="PopupLink" title="<%= Html.Resource("Document, LinkToCaseFolder") %>"></div>
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions, Model.Item.Id.ToString())%>
</asp:Content>
