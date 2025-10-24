<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/Site.Master" Inherits="System.Web.Mvc.ViewPage<DocumentStatsViewModel>" %>

<%@ Import Namespace="Microsoft.Practices.ServiceLocation" %>

<%@ Import Namespace="Adapting.Document.Services" %>

<%@ Import Namespace="Adapting.Document.Domain" %>

<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<asp:Content ID="BrowserHeader" ContentPlaceHolderID="MasterHead" runat="server">
    <%=Html.AddScript(Url.Content("~/Content/Javascript/TabFunctions.js"),
            Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
            Url.Content("~/Content/JavaScript/ListFunctions.js"),
            Url.Content("~/Content/JavaScript/PopupSelectFolderLib.js"),
            Url.Content("~/Content/JavaScript/BrowserFolderLib.js"))%>
</asp:Content>

<asp:Content ID="BrowserContent" ContentPlaceHolderID="ContentWrapper" runat="server">
     
    <div id="Ccontenidocontenido2columnas">
         <% var documentService = ServiceLocator.Current.GetInstance<IDocumentService>(); %>
        <div id="Cexplorador">
            <h2><%=Html.Resource("Document, Browser") %></h2>
                <%= Html.RenderFolderTree("browser", "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, documentService.FindAllRootFolders().ToList(), c => ("<a href='" + Url.Action("Explore", "Browser", new { area = "Document", Id = c.Code }) + "'>" + c.Name + "</a>"), new List<Folder>(), f => f.GetType() == typeof(CaseFolder))%>
        </div>

        <div id="Ctextocontenido" class="explorador">
                          
            <div id="Ubicacion">
                <%=Html.SmartBrowser("smartBrowser", documentService.GetFolder(Folder.RootCode), false)%>
            </div>
            <h2>
               <%=Model.Item.Title.SingleString %></h2>
            <div id="Filtros">
                <fieldset id="Filtroscampos1">
                    <table class="grid">
                        <tbody>
                            <tr>
                                <td class="tcolumna1">
                                    Fecha
                                </td>
                                <td class="tcolumna2">
                                    <span id="dvValue_DateCreated">
                                        <%= Html.DatePicker("from") %>                                        
                                        Hasta
                                        <%= Html.DatePicker("to") %>
                                    </span>
                                </td>
                            </tr>
                            <tr>
                                <td class="tcolumna1">
                                    <label for="">
                                        Tipo documental</label>
                                </td>
                                <td class="tcolumna2">
                                    <!-- style="width:23%" -->
                                    <select name="cTipoDocumento" onchange="this.form.submit()">
                                        <option value="0">Seleccione tipo</option>
                                        <option value="">······································································································</option>
                                        <option value="1">&nbsp;Genérico</option>
                                        <option value="2">&nbsp;&nbsp;&nbsp;Carta correo normal</option>
                                        <option value="3">&nbsp;&nbsp;&nbsp;Circular</option>
                                        <option value="4">&nbsp;&nbsp;&nbsp;Circular CSC</option>
                                        <option value="5">&nbsp;&nbsp;&nbsp;Certificado general</option>
                                        <option value="6">&nbsp;&nbsp;&nbsp;Certificado necesidad de tarjeta</option>
                                        <option value="7">&nbsp;&nbsp;&nbsp;Certificado moralidad mercantil</option>
                                        <option value="8">&nbsp;&nbsp;&nbsp;Certificado incripción censal</option>
                                        <option value="9">&nbsp;&nbsp;&nbsp;Certificado asistencia a cursos</option>
                                        <option value="10">&nbsp;&nbsp;&nbsp;Información comercial</option>
                                        <option value="11">&nbsp;&nbsp;&nbsp;Información comercial-EUR</option>
                                        <option value="12">&nbsp;&nbsp;&nbsp;Información comercial-IND</option>
                                        <option value="13">&nbsp;&nbsp;&nbsp;Información comercial-CEX</option>
                                        <option value="14">&nbsp;&nbsp;&nbsp;Contacto comercial boletín</option>
                                        <option value="15">&nbsp;&nbsp;&nbsp;Nota de prensa</option>
                                        <option value="16">&nbsp;&nbsp;&nbsp;Informes</option>
                                        <option value="17">&nbsp;&nbsp;&nbsp;Informe Consejo de Comisión</option>
                                        <option value="18">&nbsp;&nbsp;&nbsp;Solicitud voto por correo</option>
                                        <option value="19">&nbsp;&nbsp;&nbsp;Informe s. social paradero y bienes</option>
                                        <option value="20">&nbsp;&nbsp;&nbsp;Encuesta</option>
                                        <option value="21">&nbsp;&nbsp;&nbsp;Convocatoria</option>
                                        <option value="22">&nbsp;&nbsp;&nbsp;Convocatoria Comité Ejecutivo</option>
                                        <option value="23">&nbsp;&nbsp;&nbsp;Convocatoria Pleno</option>
                                        <option value="24">&nbsp;&nbsp;&nbsp;Convocatoria Presidente</option>
                                        <option value="25">&nbsp;&nbsp;&nbsp;Convocatoria Secretario General</option>
                                        <option value="26">&nbsp;&nbsp;&nbsp;Pagos y facturas</option>
                                        <option value="27">&nbsp;&nbsp;&nbsp;Pagos información comercial</option>
                                        <option value="28">&nbsp;&nbsp;&nbsp;Oferta de servicios</option>
                                        <option value="">······································································································</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td class="tcolumna1">
                                    <label for="">
                                        Tipo estadística</label>
                                </td>
                                <td class="tcolumna2">
                                    <select name="TipoEstadistica" onchange="this.form.submit();">
                                        <option value="2">Consultas ficha</option>
                                        <option value="3" selected>Consultas fich. adjuntos</option>
                                        <option value="5">Envíos y notificaciones</option>
                                        <option value="7">Impresiones y descargas</option>
                                    </select>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <input name="Aplicar filtro" id="Submit1" type="submit" value="Aplicar filtro" />
                    <button type="button" onclick="resetFilter();location.href='List'" name="Remove">
                        Anular filtro</button></fieldset>
            </div>
            <br />
            <form>
            <input name="Aplicar filtro" id="Aplicarfiltro" type="submit" value="Calcular estadísticas" /><input
                name="Aplicar filtro" id="Aplicarfiltro" type="submit" value="Generar excel estadísticas" /></form>
            <br />
            <%
                Html.RenderAction("HomeStats", "DocumentStats"); %>
        </div>
    </div>
</asp:Content>
