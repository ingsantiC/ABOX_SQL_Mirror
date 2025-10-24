<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>


<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<ContainerListViewModel>" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">

            <%=Html.AddScript(Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
            Url.Content("~/Content/JavaScript/ListFunctions.js"),
            Url.Content("~/Content/JavaScript/ContainersFunctions.js"),
            Url.Content("~/Content/JavaScript/PopupSelectContainerLib.js"),
            Url.Content("~/Content/JavaScript/TabFunctions.js"),
            Url.Content("~/Content/JavaScript/BrowserContainerLib.js"),
            Url.Content("~/Content/JavaScript/CheckAllBrowser.js"))%>
    <script type="text/javascript">

        $(document).ready(function () {

            var externalGuids = $('#externalGuids').val();

            if (externalGuids != "") {

                $('#Cmenu1>div[class=Cacciones]:has([id=Cacciones-acciones])').find('a[rel*="external"]').each(function () {
                    $(this).unbind("click").click(function (event) {
                        event.preventDefault();
                        var href = $(this).attr('href');
                        exportResults(href);
                    });
                });

            }
        });

        function exportResults(href) {

            var externalGuids = $('#externalGuids').val();
            var preFormat = href.split("?")[1].split("=")[1];
            var format = preFormat.split("%2F")[0] + '/' + preFormat.split("%2F")[1];

            var url = '<%=Url.Action("List", "Containers")%>';

            $('body').append('<form id="tempFormHelper" method="post" target="_blank" action="' + url + '">' +
                    '<input id="externalIds" type="hidden" name="externalIds" value="' + externalGuids + '"></input>' +
                    '<input id="format" type="hidden" name="format" value="' + format + '"></input>' +
                    '</form>');

            $('#tempFormHelper').submit();
            $('#tempFormHelper').remove();
        }

    </script>

</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<%=Html.Hidden("externalGuids", Html.GetExternalGuids(Model.ExternalGuids))%>
    <form name="searchForm" action="<%= Url.Action("Search", "Search", new {area="Network"}) %>" method="get">    
       <%-- <div id="Busqueda">
            <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Archivo", module = "Container", entity = "Container" });%>        
        </div>   --%> 
    </form>
    
 <%--    <%using (Html.BeginForm("List", "Containers", FormMethod.Get))
    {%>          
          <%=Html.RendercontainerFilter((ContainerFilter)Model.Filter, Model.BaseUrl, false) %>
    <%}%>--%>
    
     <%using (Html.BeginForm("List", "Containers", FormMethod.Post, new { id = "form", name = "form" }))
      {%>

    <div id="ListContent">
    <div class="Caccioneslistado">
                           <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.PagedItems.TotalItems, "Caccionesmultiples")%>
                      
                               
                       
                            <div class="Subcarpetasaccionesindependientes">
                                <%=Html.Button("newContainer",
                                   Html.Resource("Core, New") + " " + Html.Resource("Archivo, container").ToLower(),
                                   HtmlButtonType.Button,
                                   string.Format("location.href=\"{0}\"", Url.Action("New_Step1",
                                                                                     "Containers",
                                                                                     new {hContainerId = Model.RootContainer.FirstOrDefault().Id})))%>

                                <%=Html.Button("newContainer", Html.Resource("Archivo, AltaMasiva"),
                                   HtmlButtonType.Button,
                                   string.Format("location.href=\"{0}\"", Url.Action("NewMultipleAddContainer",
                                                                                     "Containers",
                                                                                     new {hContainerId = Model.RootContainer.FirstOrDefault().Id})))%>
                             </div>
                        </div>

                       
                    <%=Html.Hidden("destinationContainer")%> 
                <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Archivo, containers"), true, Model.Filter.IsActive, "container")%>
    <%
        
        
        Html.Grid(Model.PagedItems).Columns(column =>
                             {
                                 column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll("ListContent")).DoNotEncode().HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                                 column.For(p => Html.ShowImageByEntity(p.EntityType.Id.ToString(), Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage, FileRepository.ImageTypeRepository, Adapting.Archivo.Domain.ContainerType.DefaultSmallFilledContainerImageSource, string.Empty, string.Empty)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));

                                 column.For(p => p.IsClosed ? Html.Image("~/Content/Images/closed.gif") : Html.Image("~/Content/Images/empty.png")).HeaderAttributes(new Hash(style => "width:3%")).Encode(false).Named("");
            
                                 column.For(p => Html.SubcontainerInformationLink(p, "")).Named(Html.OrderbyLink<Container>(Html.Resource("Core, Title"), x => HttpUtility.HtmlDecode(x.Title.ToString()))).DoNotEncode();
                               ////  column.For(p => Html.ActionLink(HttpUtility.HtmlDecode(p.Title.ToString()), "Explore", "Container", new { Id = p.Code  })).Encode(false).Named(Html.OrderbyLink<Container>(Html.Resource("Core, Title"), x => HttpUtility.HtmlDecode(x.Title.ToString())));
                                 column.For(p => Html.GetCode(p)).Named(Html.OrderbyLink<Container>(Html.Resource("Core, Code"), x => HttpUtility.HtmlDecode(x.Code)));
                                 column.For(p => p.EntityType).Named(Html.Resource("Core, EntityType"));
                               //  //column.For(p => (p.Folder.EntityType.Entity.Equals("Folder")) ? Html.Image("~/Content/Images/folder.gif") : Html.Image("~/Content/Images/file.gif")).HeaderAttributes(new Hash(style => "width:3%")).Encode(false).Named("");
                               //  //column.For(p => Html.EditViewLink(HttpUtility.HtmlDecode(p.Folder.Name), "Show", "Edit", (p.Folder as CaseFolder != null) ? "../Document/CaseFolders" : "../Document/Folders", new { Id = p.Folder.Code })).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Archivo, FolderCaseFolder"), x => HttpUtility.HtmlDecode(x.Folder.Name)));
                               //  column.For(p => p.Organization.Name).Named(Html.Resource("Archivo, EntidadProductora"));
                               //  //column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.Resource("Core, state"));
                                 column.For(p => p.DateCreated.ToLocalTime()).Named(Html.Resource("Core, dateCreated"));
                                 
                             })
                   
                    .Empty("Sin contenido")
                    .Render();
                
                 
                   
    
%> 
                   <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Archivo, containers"), false, Model.Filter.IsActive, "container")%>        
           </div>
    <%}%>                           
                
    <div id="PopupContainerSelection" title="Seleccione un contenedor"></div>
    <div id="PopupContainerCopySelection" title="Seleccione un contenedor"></div>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="DocumentActionsContent"
    runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
