<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.FileImporterViewModel>" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">   
</asp:Content>

<asp:Content ID="ContentImportation" ContentPlaceHolderID="MainContent" runat="server">
<p>Desde aquí podrá adjuntar ficheros a documentos ya existentes. Para ello, siga las siguientes instrucciones:</p>
<ul>
<li>A priori, nombre los ficheros a importar como Código Documento, o bien como Código Documento#Código Fichero</li> 
<li>Seleccione la acción a realizar sobre aquellos ficheros que ya existían y vuelven a ser importados</li> 
<li>Busque los ficheros a importar</li> 
<li>Pulse "Importar"</li> 
</ul>
  <br />

 
   <table id="" class="grid">
<caption>Importar anexos</caption>
        <tbody>
            <tr class="gridrow">
                <td>Avisar usuarios con acceso a los documentos que van a ser modificados</td>
                <td><input name="" type="checkbox" value="" checked /></td></tr>
            <tr class="gridrow">
                <td>Acción a realizar sobre los ficheros ya existentes</td>

                <td><input type="Radio" class="iradio1" name="repetidos" value="0" checked>&nbsp;Omitir&nbsp;&nbsp;&nbsp;<input type="Radio" class="iradio1" name="repetidos" value="1">&nbsp;Añadir&nbsp;&nbsp;&nbsp;<input type="Radio" class="iradio1" name="repetidos" value="2">&nbsp;Reemplazar</td>
            </tr>          
            <tr class="gridrow">
                <td colspan="2"><%= Html.Image("~/Content/Images/importer.gif")%></td>
            </tr> 
   </tbody>
    </table><br />
<br />

    
    
    <!-- Fin #tabBasicData -->
    



<div id="Caccionesficha">
    <INPUT TYPE="BUTTON" NAME="SELECT" VALUE="Buscar Archivos">			
	<INPUT TYPE="BUTTON" NAME="SELECTFOLDER" VALUE="Buscar Carpetas">			
	<INPUT TYPE="BUTTON" NAME="REMOVE" VALUE="Borrar">			
	<INPUT TYPE="BUTTON" NAME="REMOVEALL" VALUE="Borrar Todos">					
	<INPUT TYPE="BUTTON" NAME="UPLOAD" VALUE="Importar">    
</div>

</asp:Content>