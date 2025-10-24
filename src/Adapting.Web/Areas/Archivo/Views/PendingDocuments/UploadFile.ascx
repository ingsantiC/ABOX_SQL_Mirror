<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.UploadFileFormViewModel>" %>

        <table class="grid" id="uploadFileTable">
            <caption><%= Html.Resource("Document, FileUpload") %></caption>
            <tr>
                <td width="70%">
                    <br/>
<%--                    <input id="mainFile" type="file" size="70" name="mainFile" />--%>
                    <% Html.RenderPartial("SwfUploader", Model); %> <br />
                    <%= Html.Resource("Core, ChangeFileName") %>:<br/>                    
                    
                    <%//= Html.TextBox("fileName", Model.FileName, new { size = "80" })%>                    
                    <input type="text" name="fileName" id="fileName" value="<%= Model!=null ? Model.FileName : string.Empty %>" size="70" maxlength="250"/>
                    <%=Html.HelpTooltip("InvalidFilenameCharacters", 0)%> <br />
                    <%=Html.ValidationMessage("fileName")%>
                    
                </td>
                <td width="30%">
                    <b><%= Html.Resource("Document, MaxFileSize") %>:</b>
                    <br/>
                    <%= Model!=null ? Model.MaxFileSize.ParseFileSize() : string.Empty %>
                    <br/><br/>
                    <b><%= Html.Resource("Document, SupportedExtensions")%>:</b><br/>
                    <%= Model.SupportedExtensions %>
                </td>
            </tr>
        </table>
        
        <script type="text/javascript">
            $('#mainFile').change(function() {
                
                // Rellena por defecto el nombre a mostrar a partir del nombre del fichero sin la extensión
                $("#fileName").val($("#mainFile").val().slice($("#mainFile").val().lastIndexOf("\\") + 1, $("#mainFile").val().lastIndexOf(".")));                
                
                // Asignamos el foco por si se quiere editar
                $("#fileName").focus().select();
            });
        </script>