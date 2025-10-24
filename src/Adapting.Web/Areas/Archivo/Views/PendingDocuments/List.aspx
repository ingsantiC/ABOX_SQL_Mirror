<%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.PendingDocumentListViewModel>" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">


    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"), Url.Content("~/Content/Javascript/BrowserContainerLib.js"))%>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<script type="text/javascript">

    $(document).ready(function () {
        $("#PopuphContainerId").dialog({
            bgiframe: true,
            modal: true,
            open: LoadContainerSelector,
            autoOpen: false,
            height: 500,
            width: 800,
            beforeClose: function (event, ui) {
                $("#popuploader").dialog({
                    height: 180,
                    modal: true,
                    open: function () {
                        $("#Loader").show();
                    }
                });
                $("#popuploader").parent().find(".ui-dialog-titlebar.ui-widget-header").hide();
                $("#popuploader").dialog("open");


            },
            buttons: {
                Cancel: function () {
                    $(this).dialog('close');
                },
                Ok: function () {
                    var obj = $("#popupbrowsercontainer .row");
                    var id;
                    var ids = "";
                    jQuery.each(obj, function (i, val) {
                        id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                        ids += id + ",";
                    });


                    $('#form').submit();
                }
            }

        });

    });
    function SelectContainer(action) {

        var obj = $('input[name=ids_check]:checked');
        if (obj.length > 0) {

            $("#form").attr("action", action);
            $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
            $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
            $('#PopuphContainerId').dialog("open");
        }
        else {
            alert("Disculpe, debe seleccionar algún elemento de la lista");
        }        

    }

    function LoadContainerSelector() {
        $("#PopuphContainerId").load(AppConfig.baseUrl + "Archivo/Containers/ShowPopupContainerSelection/" + $("#hContainerId").val() + "?newMode=True&archiveMode=True&SelectedId=" + $("#hContainerId").val());
    }
  
    </script>

    <form name="searchForm" action="<%= Url.Action("Search", "Search", new {area="Network"}) %>" method="get">    
        <div id="Busqueda">
            <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Document", entity = "Document" });%>        
        </div>    
    </form>
    
     <%using (Html.BeginForm("List", "PendingDocuments", FormMethod.Get))
    {%>          
          <div id="Filtros">
            <fieldset id="Filtroscampos1"> 
                <% Html.RenderPartial("ListFilter", Model.Filter); %>
                <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
                
                <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>
                <%if (Model.Filter.IsActive)
                 {  
                      %>
                    <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='PendingDocuments/ResetFilter?pageSize={0}'", Model.ListInfo.PageSize))%>
                <%} %>
               <a href="javascript:;" id="showFilters" class="vermas" <% if(((PendingDocumentFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, MoreFilters") %></a>
               <a href="javascript:;" id="hideFilters" class="vermenos" <% if(!((PendingDocumentFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, HideFilters") %></a>

            </fieldset>
          </div>
    <%}%>
    
    
    <%using (Html.BeginForm("MultipleDelete", "Documents", FormMethod.Post, new { id = "form", name = "form" }))
      {%>
        <%= Html.Hidden("showAll", Model.ShowAll)%>
        <%= Html.Hidden("hContainerId", Model.RootContainer != null ? Model.RootContainer.Id : Guid.Empty)%>
    <div id="ListContent">
        <div class="Caccioneslistado">
          
            <div class="Caccionesindependientes">
                 <% var filter = (PendingDocumentFilter)Model.Filter; %>
                 <%= Html.Button("Archive", Html.Resource("Archivo, Archive"), HtmlButtonType.Button,
                                    string.Format("SelectContainer('{0}')", Url.Action("Archive", "Containers",
                                    new { model = new ContainerListViewModel(),
                                          workflow = (filter.Workflow != null) ? 
                                          filter.Workflow.Id :Guid.Empty, almacen = (filter.State != null) ?
                                          filter.State.StateName : "" })))%>
             
                <%=Html.Button("newContainer",
                                           Html.Resource("Core, New") + " " + Html.Resource("Archivo, container").ToLower(),
                                                     HtmlButtonType.Button, string.Format("location.href=\"{0}\"",
                                                            Url.Action("New_Step1", "Containers", new { hContainerId = Model.RootContainer.Id })))%>
            </div>
        </div>
        <div id="popuploader">
         <div style="display: none; width: 100%; text-align: center;" id="Loader">               
                 <img id="loading" src="<%= this.ResolveUrl("~/Content/Images/ajax-loader1.gif") %>" alt="loading" />               
           </div>
        </div>
      <%=Html.ExtendedPager(Model.Items.AsPagination(Model.DocumentPageInfo.Page), Html.Resource("Document, Documents"), true, false, "document")%>
     
      <%Html.Grid(Model.Items.AsPagination(Model.DocumentPageInfo.Page, Model.DocumentPageInfo.PageSize))
                .Columns(column =>
                {
                   
                    column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).DoNotEncode().HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                    column.For(p => Model.GetContainer(p)!=null ? Html.ImageActionLink("Archivo/Containers/Show/"+Model.GetContainer(p).Code,
                                                                  "~/Content/Images/caja_cerrada.png", Model.GetContainer(p).SignaturaTopografica) 
                                                                  : Html.Image("~/Content/Images/empty.png ")).HeaderAttributes(new Hash(style => "width:3%")).Encode(false).Named("");
                   
                    column.For(p => Html.FileImageActionLink(p.MainFile, "../../Document/Documents/GetFile", "File", 
                                                            new { id = p.Id, repository = DocumentModule.DocumentRepository })).HeaderAttributes(new Hash(Class => "tcolumnapeq", 
                                                                scope => "col")).Encode(false).Named("");

                    column.For(p => Html.EditViewLink(HttpUtility.HtmlDecode(p.Title.ToString()),
                                                    "Show", "Edit", "../Document/Documents", 
                                                    new { Id = p.Code, version = p.VersionLabel })).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Core, Title"),
                                                    x => HttpUtility.HtmlDecode(x.Title.ToString())));
                    
                    column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                    column.For(p => (p.IsArchived) ? Html.Image("~/Content/Images/archive.png ")
                                                               : Html.Image("~/Content/Images/empty.png ")).HeaderAttributes(new Hash(style => "width:3%")).Encode(false).Named("");
                    column.For(p => p.EntityType).Named(Html.Resource("Core, EntityType"));
                    
                    column.For(p => (p.Folder.EntityType.Entity.Equals("Folder"))? Html.Image("~/Content/Images/folder.gif")
                                                            : Html.Image("~/Content/Images/file.gif")).HeaderAttributes(new Hash(style => "width:3%")).Encode(false).Named("");
                    column.For(p => Html.EditViewLink(HttpUtility.HtmlDecode(p.Folder.Name),
                                                "Show", "Edit", "../Document/Folders", 
                                                new { Id = p.Folder.Code })).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Archivo, FolderCaseFolder"),
                                                x => HttpUtility.HtmlDecode(x.Folder.Name)));
                    
                    column.For(p => Model.OrganizationName(p)).Named(Html.Resource("Archivo, EntidadProductora"));
                    column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.Resource("Core, state"));
                    column.For(p => p.DateModified).Named(Html.Resource("Core, date"));
                                 
                 })

                   .Empty(Html.Resource("Document, NoEntityFound", "Documentos"))
                    .Render();
       %>

        
         <%=Html.ExtendedPager(Model.Items.AsPagination(Model.DocumentPageInfo.Page), Html.Resource("Document, Documents"), false, false, "document")%>
         

        <div class="Caccioneslistado">
          
            <div class="Caccionesindependientes">
             <%= Html.Button("Archive", Html.Resource("Archivo, Archive"), HtmlButtonType.Button, string.Format("SelectContainer('{0}')", Url.Action("Archive", "Containers", new { model = new ContainerListViewModel(), workflow = (filter.Workflow != null) ? filter.Workflow.Id :Guid.Empty, almacen = (filter.State != null) ? filter.State.StateName : "" })))%>
             
              <%=Html.Button("newContainer",
                                           Html.Resource("Core, New") + " " + Html.Resource("Archivo, container").ToLower(),
                                                     HtmlButtonType.Button, string.Format("location.href=\"{0}\"",
                                                                                Url.Action("New_Step1", "Containers", new { hContainerId = Model.RootContainer.Id })))%>
              </div>
            </div>
        </div>     
          <div id="PopuphContainerId" title="Seleccione contenedor destino"></div>
    <%}%>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="DocumentActionsContent"
    runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>