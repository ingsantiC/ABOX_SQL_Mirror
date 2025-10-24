<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.UploadFileFormViewModel>" %>

        <table>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, MainAnnex") %>
                    <%=Html.HelpTooltip("UploadFile", 0,true,"help1",Html.Resource("Helps, UploadFileHelp",Html.Resource("Document, MaxFileSize"),Model!=null ? Model.MaxFileSize.ParseFileSize() : string.Empty,Html.Resource("Document, SupportedExtensions"),
                                    Model.SupportedExtensions.Length > 50 ? Model.SupportedExtensions.Length > 100 ? Model.SupportedExtensions.Length > 150 ? Model.SupportedExtensions.Insert(51," ").Insert(101," ").Insert(151," ") : Model.SupportedExtensions.Insert(51," ").Insert(101," ") : Model.SupportedExtensions.Insert(51," ") : Model.SupportedExtensions ))%>
                </td>
                <td class="tcolumna2"><% Html.RenderPartial("DragAndDropUploader", Model); %></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, ChangeFileName") %> <%=Html.HelpTooltip("InvalidFilenameCharacters", 0)%></td>
                <td class="tcolumna2"><input type="text" name="fileName" id="fileName" value="<%= Model!=null ? Model.FileName : string.Empty %>" size="70" maxlength="250"/>                     
                    <%=Html.ValidationMessage("fileName")%>
                </td>
            </tr>
            <tr>
                <td colspan="1" class="tcolumna1">
                    <strong><a href="#" id="alternar-secundaryAnnexes-ej5"><%= Html.Resource("Core, AddEntity", Html.Resource("Document, AnnexesSecondary")) %></a></strong>
                </td>
            </tr>
            <tr id="SecundaryAnnexes" style="display:none">
                <td class="tcolumna1"><%= Html.Resource("Document, AnnexesSecondary") %>
                    <%=Html.HelpTooltip("UploadFileAnnexs", 0,true,"help2",Html.Resource("Helps, UploadFileHelp",Html.Resource("Document, MaxFileSize"),Model!=null ? Model.MaxFileSize.ParseFileSize() : string.Empty,Html.Resource("Document, SupportedExtensions"),
                                    Model.SupportedExtensions.Length > 50 ? Model.SupportedExtensions.Length > 100 ? Model.SupportedExtensions.Length > 150 ? Model.SupportedExtensions.Insert(51," ").Insert(101," ").Insert(151," ") : Model.SupportedExtensions.Insert(51," ").Insert(101," ") : Model.SupportedExtensions.Insert(51," ") : Model.SupportedExtensions ))%>
                </td>
                <td class="tcolumna2">
                    <% Html.RenderPartial("DragAndDropUploaderAnnexSecundary", Model); %>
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
            $(document).ready(function () {
                $('#alternar-secundaryAnnexes-ej5').toggle(
                // Primer click
                function (e) {
                    $('#SecundaryAnnexes').show();
                    $(this).text('<%= Html.Resource("Core, HideField") %>');
                    e.preventDefault();
                }, // Separamos las dos funciones con una coma

                // Segundo click
                function (e) {
                    $('#SecundaryAnnexes').hide();
                    $(this).text('<%= Html.Resource("Core, AddEntity", Html.Resource("Document, AnnexesSecondary")) %>');
                    e.preventDefault();
                }                
            );
            });
        </script>