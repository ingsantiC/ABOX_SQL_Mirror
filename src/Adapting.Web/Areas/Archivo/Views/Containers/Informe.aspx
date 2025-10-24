<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<ContainerListViewModel>" %>

<%@ Import Namespace="Adapting.Core.Membership" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
    <script type="text/javascript">


        function resetFilter() {
            window.location.href = '<%=Url.Action("ResetFilterInforme", "Containers", new{ searchIn = "containers", actionToReturn = "Informe"}) %>';
            return false;
        }
    </script>
    <%using (Html.BeginForm("Informe", "Containers", FormMethod.Get))
      {%>
    <div id="Filtros">
        <%Html.RenderPartial("InformeFilter", Model.InformeFilter);%>
    </div>
    <%
      }%>
    <div id="ListContent">
        <table class="grid">
            <thead>
                <tr>
                    <%if (Model.ItemsInforme.Count > 0)
                      { %>
                    <th class="tcolumnapeq" scope="col">
                    </th>
                    <th>
                        <a href="/Archivo/Containers/Informe?OrderBy=Name,false">
                            <%=Html.Resource("Core, Name") %></a>
                    </th>
                    <th>
                        <%=Html.Resource("Archivo, BoxArchived")%>
                    </th>
                    <th>
                        <%=Html.Resource("Archivo, FoldersArchived")%>
                    </th>
                    <th>
                        <%=Html.Resource("Archivo, DocumentosAlmacenados")%>
                    </th>
                    <th>
                        <%=Html.Resource("Archivo, FoliosAlmacenados")%>
                    </th>
                    <th>
                        <%=Html.Resource("Archivo, PorcentajeOcupacionDocs")%>
                    </th>
                    <% }
                      else
                      { %>
                    <th>
                    </th>
                    <% } %>
                </tr>
            </thead>
            <tbody>
                <%if (Model.ItemsInforme.Count > 0)
                  { %>
                <% foreach (EstructuraInforme estructuraInforme in Model.ItemsInforme)
                   {
                       int pad = 8 * (estructuraInforme.Nivel + 1);
                       var docsCapEnCajas = estructuraInforme.NCajas * Model.Cantidad;
                       var docsCapEnFolders = estructuraInforme.NFolders * Model.CantidadDocs;
                       double porcentajeDocs = docsCapEnCajas != 0 || docsCapEnFolders != 0 ? (estructuraInforme.NFolios * 100f) / (docsCapEnCajas + docsCapEnFolders) : 0;%>
                <tr class="gridrow" style="background-color: rgb(<%=208 + pad%>,<%=208 + pad%>,<%=208 + pad%>)">
                    <td>
                        <%=Html.ShowImageByEntity(estructuraInforme.Container.Id.ToString(),
                                             Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage,
                                             FileRepository.ImageTypeRepository,
                                             Adapting.Archivo.Domain.ContainerType.
                                                 DefaultSmallFilledContainerImageSource, string.Empty, string.Empty)%>
                    </td>
                    <td style="padding-left: <%=pad%>px;">
                        >
                        <%=Html.EditViewLink(estructuraInforme.Container.Name, "Show", "Edit", "Containers",
                                        new { Id = estructuraInforme.Container.Code })%>
                    </td>
                    <td>
                        <%=estructuraInforme.NCajas%>
                    </td>
                    <td>
                        <%=estructuraInforme.NFolders%>
                    </td>
                    <td>
                        <%=estructuraInforme.NDocs%>
                    </td>
                    <td>
                        <%=estructuraInforme.NFolios%>
                    </td>
                    <td>
                        <%=porcentajeDocs%>
                    </td>
                </tr>
                <% } %>
                <% }
                  else
                  { %>
                <tr>
                    <td>
                        <span class="tdempty">No hay contenedores</span>
                    </td>
                </tr>
                <% } %>
            </tbody>
        </table>
        <%--<%=Html.ExtendedPager(Model.ItemsInforme.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Archivo, Containers"), true, Model.InformeFilter.IsActive)%>   --%>
        <%
    //Html.Grid(Model.ItemsInforme.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
    //Html.Grid(Model.ItemsInforme)
    //  .Columns(column =>
    //           {
    //               column.For(p => Html.ShowImageByEntity(p.Container.Id.ToString(), Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage, FileRepository.ImageTypeRepository, Adapting.Archivo.Domain.ContainerType.DefaultSmallFilledContainerImageSource, string.Empty, string.Empty)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
    //               column.For(p => Html.EditViewLink(p.Container.Name, "Show", "Edit", "Containers", new { Id = p.Container.Code })).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name"));
    //               column.For(p => p.NCajas + "").Named(Html.Resource("Archivo, BoxArchived"));
    //               column.For(p => p.NFolders + "").Named(Html.Resource("Archivo, FoldersArchived"));
    //               column.For(p => p.NDocs + "").Named(Html.Resource("Archivo, FoliosAlmacenados"));
    //               column.For(p => p.PorcentajeOcupacionCaja + "").Named(Html.Resource("Archivo, PorcentajeOcupacionCaja"));
    //               column.For(p => p.PorcentajeOcupacionDocs + "").Named(Html.Resource("Archivo, PorcentajeOcupacionDocs"));
    //           })
    //  .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Archivo, ContainerType").ToLower())))
    //  .Render();
        %>
        <%--<%=Html.ExtendedPager(Model.ItemsInforme.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Archivo, Container"), false, Model.InformeFilter.IsActive)%>--%>
    </div>
</asp:Content>
