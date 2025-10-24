<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.GenerateModel>" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"))%>
    <script type="text/javascript">

        var columnvalue = '';
        $(document).ready(function () {
           $(".tcolumna1").css("width", "150px");
            columnvalue ='<%=Model.SelectClass%>';
            if (columnvalue != "") {
                $("#ClassList option[value='" + columnvalue + "']").attr("selected", true);
            }

            if ($("#IsDownloads").val() == "True") {
                $("#GenerateCode").css("display", "none");
                $("#GenerateCode").hide();
                $("#ReportCode").toggle();
                $("#AdvancedImport").show();
                $("#Import").show();

            }
            
            $("#GenerateCode").click(function (e) {
                $("#message > span").remove();
                if ($("#metaValueOrg").val() == "" && $("#Lotsize").val() == "" && $("#ClassList").val() == "" && $("#IdImport").val() == "") {
                    $(".field-validation-error").remove();
                    $("#GenerateCode").append("<span class= 'field-validation-error'> Los campos no pueden estar vacios </span>");

                    return false;
                }
            });

            $("#ClassList").change(function () {
                $("#class").val($("#ClassList").val())
            });

            $("#ReportCode").click(function () {
                $.ajax({
                    url: AppConfig.baseUrl + 'Document/Generate/DownloadsCode',
                    type: 'post',
                    data: "ImportId=" + encodeURIComponent("<%=Model.ImportId %>"),
                    success: function (data) {
                        var csv = new Blob([new Uint8Array([0xEF, 0xBB, 0xBF]), data], {
                            type: "text/csv;charset=utf8"
                        });
                        var a = document.createElement('a');
                        var url = window.URL.createObjectURL(csv);
                        a.href = url;
                        a.download = '<%=Model.ImportId%>';
                        document.body.append(a);
                        a.click();
                        a.remove();
                        window.URL.revokeObjectURL(csv);
                        $("#GenerateCode").toggle();
                        $("#ReportCode").css("display", "none");
                    }
                });


            });


            // autcompletado de los metadatos de organizaciones
            

            

        });

        window.onload = function () {
            // Esperar 5 segundos antes de ejecutar la función
            setTimeout(miFuncion(columnvalue), 5000);
        };
        

        function miFuncion(numcol) {
            var intNum = parseInt(numcol);
            if (isNaN(intNum)) {
                var selectElement = document.getElementById("ClassList");
                selectElement.value = selectElement.options[0].value;
                $("#class").attr("value", "")
            }
            else {
                var selectElement = document.getElementById("ClassList");
                selectElement.value = selectElement.options[intNum].value;
            }
        }

    </script>
<%
     using (Html.BeginForm("GenerateCode", "Generate", FormMethod.Post, new { Id = "formGenerate", name = "form", enctype = "multipart/form-data" }))
     {

    %>
    <fieldset>
    <legend ><%=Html.Resource("Generador de codigo") %></legend>
        <div>
            <%=Html.Hidden("IsDownloads", Model.IsNotDowloads)%>
            <table class="grid">
                <tr>    
                    <td class="tcolumna1"><%=Html.Resource("Document, Dependency")%></td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("OrgValue", Model.Dependencia , new { style = "width:82px" })%>
                        
                       
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1"><%=Html.Resource("Document, IdImport")%></td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("IdImport", null , new { style = "width:82px" })%>
                        <%= Html.ValidationMessage("IdImport") %>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1"><%=Html.Resource("Document, NumCode")%></td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("Lotsize", null , new { style = "width:82px" })%>
                        <%= Html.ValidationMessage("Lotsize") %>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1"><%=Html.Resource("Document, Class")%></td>
                    <td class="tcolumna2">
                          <% var ListOptions=GenerateController.ClassList(); %>
                        <%=Html.DropDownList("ClassList", ListOptions, "Seleccionar",new { @class="form-control"})%>
                        <%= Html.Hidden("class") %>
                        <%= Html.ValidationMessage("class") %>
                    </td>
                </tr>
            </table>
    </fieldset>
    <div id="message">

        <%=Html.SubmitButton("GenerateCode", Html.Resource("Generar codigo"))%> &nbsp;
    </div>
    
    <a id="ReportCode" style="text-decoration: none;display:none"> <img id="reportImg" src="/Content/Images/exportcsv.png" alt="Reporte" />Reporte</a>
    <br />
    <br />
    <br />
<% } %> 
</asp:Content>