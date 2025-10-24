<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.TrdVersionsFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ScriptSetup" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#FormatSelected').val("csv");
            var url = window.location.href; 
            // Expresión regular para extraer el GUID
            var regex = /([0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})/;
            var match = url.match(regex);
            if (match) {
                var guid = match[0];
                $("#id").val(guid)
            }


            $('#Entitys').change(function () {
                var selectedValue = $(this).val(); 
                
                $('#EntitySelected').val(selectedValue);

                switch (selectedValue.toLowerCase()) {
                    case 'document':
                        $('.Documenthide').show();
                        $('.CaseFolderhide').hide();
                        break;
                    case 'casefolder':
                        $('.Documenthide').show();
                        $('.CaseFolderhide').show();
                        break;
                    case 'folder':
                        $('.Documenthide').hide();
                        $('.CaseFolderhide').show();
                        break;
                    default:
                        $('.Documenthide').hide();
                        $('.CaseFolderhide').hide();
                        break;
    
                }

            });

            $('#listTrdVersion').change(function () {
                var selectedValue = $(this).val();

                $('#TrdVersionSelected').val(selectedValue);

            });


            $('#Formats').change(function () {
                var selectedValue = $(this).val();
                $('#FormatSelected').val(selectedValue);
            });
            
       });

        function ValidateReport(form) {
            if ($("#EntitySelected").val() == "" || $("#FormatSelected").val() == "" || $("#TrdVersionSelected").val() == "") {
                $('.field-validation-error').detach();
                $('button:contains("Aceptar")').parent().append("<span class= 'field-validation-error'> Al menos uno de los campos (Formato, entidad o version de trd) no debe estar vacio </span>")
                return false;
            }


            $("#formReport").submit();
         
          /*  $("#PopupReport").dialog("close");*/
    
        };

       
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <br/><br/>
    
    <% using (Html.BeginForm("ReportToByDates", "TrdVersions", FormMethod.Post, new {id = "formReport", name = "formReport"}))
       { %>
        <table class="grid" style="margin-bottom: 10px">

             <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, Format") %>
                </td>
                <td class="tcolumna2">
                    <select id="Formats" class="form-control">
                        <option value="csv">CSV</option>
                        <option value="xml">XML</option>
                    </select>
                     <%= Html.Hidden("FormatSelected") %>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, Entity") %>
                </td>
                <td class="tcolumna2">
                    <select id="Entitys" class="form-control">
                        <option value="">Seleccionar</option>
                        <option value="Document">Documentos</option>
                        <option value="CaseFolder">Expedientes</option>
                        <option value="Folder">Folders</option>
                    </select>
                     <%= Html.Hidden("EntitySelected") %>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1" style="vertical-align: middle">
                    <% = Html.Resource("Core, For") %>
                </td>
                <td class="tcolumna2">
                       <%=Html.DateTimePicker("reportFromDate")%>
                        <%=Html.Resource("Core, To") %>
                        <%=Html.DateTimePicker("reportToDate")%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1"><label for="ListTrd"><%= Html.Resource("Core, VersionTrd")%></label></td>
                        <td class="tcolumna2"> <% var ListOptionsTrd=CaseFoldersController.TrdVersionlist(); %>
                 <%=Html.DropDownList("listTrdVersion", ListOptionsTrd,new { @class="form-control"})%> 
                 <%= Html.Hidden("TrdVersionSelected") %>
                        </td>
            </tr>

        </table>
        <%= Html.Hidden("id") %>
    <% } %>
</asp:Content>
