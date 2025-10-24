<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentFormViewModel>" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
        <script type="text/javascript" src="<%=Url.Content("~/Content/Javascript/dropzone_4_2.js")%>"></script>  
        <script type="text/javascript">

            $(document).ready(function () {
                var base = AppConfig.baseUrl;
                $('#downLink').find('img').attr('src', base + 'Content/Images/downloadv.png')
            });

            $('#downLink').click(function () {

                var templateId = $('#template').val();
                $.ajax({
                    url: AppConfig.baseUrl + "Core/Templates/ValidateIfExistFile",
                    data: "templateId=" + templateId,
                    type: "post",
                    success: function (data) {
                        console.log(data.exist);
                        if (data.exist) {
                            window.location.href = AppConfig.baseUrl + "Core/Templates/GetFile?templateId=" + templateId;
                        }else {
                            alert("No se encontró el fichero de la plantilla seleccionada.");
                        }
                    }
                });
            });
        </script>
        <br/>

        <%= Html.Hidden("dynamicFileTempId")%>
        <table id="uploadFileTable" style="margin: 0; border: 0; padding: 0px 0px 0px; width: 98%;"> 
            <tr>
                <td class="tcolumna1"><%= Html.Label(Html.Resource("Core, Template"))%>:</td>
                <td class="tcolumna2"><%=Html.DropDownList("template", TemplateHelper.GetDocumentTypeTemplates(((DocumentType)Model.Item.EntityType).FormTemplates.OrderByDescending(x => x.IsDefault).ThenBy(x => x.Name).ToList()),"Seleccionar Plantilla")%>
                   <%
                       if (Model.DynamicTemplateIsActive)
                       {%>
                          <a id="downLink" style="cursor: pointer; margin-left: 5px"><img title="Descargar plantilla"></a>
                     <%}
                   %>
                </td>
            </tr>

            <% if (Model.DynamicTemplateIsActive)
               {%>
                <tr>
                    <td class="tcolumna1">
                        <%= Html.Resource("Document, DynamicTemplate") %>:
                                                
                    </td>
                    <td class="tcolumna2">
                        <input type="file" id="dynamicTemplateUpload" name="dinamicTemplateUpload" />
                        <%=Html.HelpTooltip("DynamicTemplateHelp", 0) %>
                    </td>     
                </tr>
            <% }%>
            <tr>
                <td class="tcolumna1"><%= Html.CheckBox("allowMoveAnnex",false)%>   </td>

               <td class="tcolumna2"><%= Html.Label(Html.Resource("Document, allowMoveAnnex"),new {style= "font-weight:bold;" })%>   </td>
              
            </tr>
        </table>

</asp:Content>