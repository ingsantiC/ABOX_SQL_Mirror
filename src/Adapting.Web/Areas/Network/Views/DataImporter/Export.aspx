<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.ExportModel>" %>
<%@ Import Namespace="System.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<asp:Content ContentPlaceHolderID="Head" ID="headerContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>

    <script type="text/javascript">

        function DownloadFile(selected) {

            var url = '<%=Url.Action("AdvancedExport","DataImporter", new{area="network"}) %>';

            $("#selected").val(selected);
           
             var exportUrl = '<%=Url.Action("MultipleExport","DataImporter", new{area="network"}) %>';
           
            $("#form").attr("action", exportUrl);
            var method = $("#form").attr("method");
            $("#form").attr("method", "post");

            $("#form").submit();

            $("#form").attr("action", url);
            $("#form").attr("method", method);
            
        }
        
        
        $(document).ready(function () {


            //Al momento de cargar 

            if ($("#entity").val() == "actionmenuentry") {

                $('.siteWebs').prop('hidden', false);


                if ($("#siteWebType").val() != "") {

                    $('.siteWebsModule').prop('hidden', false);
                    $('#siteWebModule').remove();

                    let idSite = $("#siteWebType").val();
                    $.ajax({
                        type: "POST",
                        url: AppConfig.baseUrl + "Core/DataImporter/SiteWebChildren",
                        data: "siteWeb=" + idSite.toString(),
                        dataType: "json",
                        cache: false,
                        completed: $("#ajaxLoader").hide(),
                        success: function (result) {
                            $("#siteWebChildren").append(result);
                            debugger
                            let value =  "<%=Model.SiteWebModule%>"
                            $("#siteWebModule option[value='" + value + "']").attr("selected", true);
                        },
                        error: function (error) {
                            alert("Disculpe, ha ocurrido un error interno");
                        }
                    });
                }
     
                
            }


            var ajaxEntities = JSON.parse('<%= Json.Encode(Model.StaticContentsEntities)%>');

            function isStaticContent() {
                return $.inArray($("#entity").val(), ajaxEntities) != -1;
            }

            $('.ajaxFields').prop('hidden', !isStaticContent());

            if ($("#entity").val() == "organization") {

                $('.organizationTypeFields').prop('hidden', false);
            }
            if ($("#entity").val() == "evaluator") {

                $('.evaluator').prop('hidden', false);
                $('.Date').prop('hidden', true);
            }
            

            $("#entity").change(function () {
                if ($("#entity").val() != " ") {

                    $("#entity").removeClass("input-validation-error");
                    $("span.field-validation-error").remove();

                }
                var isSc = isStaticContent();

                if (!isSc) {
                    $("#codeEntitytype").val("");
                    $("#nameOrCode").val("");
                }
                
                $('.ajaxFields').prop('hidden', !isSc);

                if ($("#entity").val() == "organization") {

                    $('.organizationTypeFields').prop('hidden', false);
                }
                else
                {
                    $('.organizationTypeFields').prop('hidden', true);
                }
                if ($("#entity").val() == "evaluator") {

                    $('.evaluator').prop('hidden', false);
                    $('.Date').prop('hidden', true);
                }
                else {
                    $('.evaluator').prop('hidden', true);
                    $('.Date').prop('hidden', false);
                }

                if ($("#entity").val() == "actionmenuentry") {

                    $('.siteWebs').prop('hidden', false);
                }
                else
                {
                    $('.siteWebs').prop('hidden', true);
                }

            });


            $("#siteWebType").change(function () {
                debugger
                if ($("#siteWebType").val() != "") {

                    $('.siteWebsModule').prop('hidden', false);
                    $('#siteWebModule').remove();
                }
                else
                {
                    $('.siteWebsModule').prop('hidden', true);
                    $('#siteWebModule').remove();
                }

                let idSite = $("#siteWebType").val();
                $.ajax({
                    type: "POST",
                    url: AppConfig.baseUrl + "Core/DataImporter/SiteWebChildren",
                    data: "siteWeb=" + idSite.toString(),
                    dataType: "json",
                    cache: false,
                    completed: $("#ajaxLoader").hide(),
                    success: function (result) {
                        $("#siteWebChildren").append(result);
                    },
                    error: function (error) {
                        alert("Disculpe, ha ocurrido un error interno");
                    }
                });

            });

           

            const validEntities = ["organization", "folder", "casefoldertype", "documenttype", "aclcacheentry"];
            if (validEntities.includes($("#entity").val())) {

                $('.trdVersioLabel').prop('hidden', false);
            }
            var selectTrd = "<%=Model.TrdVersionId%>";
            $("#listTrd option[value='" + selectTrd + "']").attr("selected", true);

            var selectEvaluator = "<%=Model.Evaluator%>";
            $("#Evaluator option").attr("selected", false);
            $("#Evaluator option[value='" + selectEvaluator + "']").attr("selected", true);
            $("#entity").change(function () {
                debugger

                if ($("#entity").val() != " ") {

                    $("#entity").removeClass("input-validation-error");
                    $("span.field-validation-error").remove();

                }
                console.log($("#entity").val());
                var isSc = isStaticContent();

                if (!isSc) {
                    $("#codeEntitytype").val("");
                    $("#nameOrCode").val("");
                }

                $('.ajaxFields').prop('hidden', !isSc);

                const validEntities = ["organization", "folder", "casefoldertype", "documenttype", "aclcacheentry"];

               
                if (validEntities.includes($("#entity").val())) {
                    $('.trdVersioLabel').prop('hidden', false);
                }
                else {
                    $('.trdVersioLabel').prop('hidden', true);
                }

            });

            

        });
        
    
    </script>

</asp:Content>
<asp:Content ID="ContentExportation" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("AdvancedExport", "DataImporter", FormMethod.Get, new { Id = "form" }))
        {
            
    %>
    <%=Html.Hidden("selected") %>
    <div>
     <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <table id="filterTable" class="grid">
                <tbody>
                    <tr>
                        <td class="tcolumna1">
                            <label for="filterString">
                                <%=Html.Resource("Core, Entity") %></label>
                        </td>
                        <td class="tcolumna2">
                            <%= Html.DropDownList("entity", new SelectList(Model.Entities, "Key", "Value", Model.Entity != null ? Model.Entity.Name : string.Empty), Html.Resource("Core, SelectEntityF",Html.Resource("Core, Entity")))%>
                            <%= Html.ValidationMessage("entity") %>
                        </td>
                    </tr>
                    <tr class="evaluator" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("GenericXmlCodeGenerator, CodeGenerators") %>:
                        </td>
                        <td class="tcolumna2">
                             <% var ListOptionsE= Model.LoadCodeGenerator(); %>
                        <%=Html.DropDownList("Evaluator", ListOptionsE, "Seleccionar", new { @class="form-control"})%> 
                        </td>
                    </tr>
                     <tr class="organizationTypeFields" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, OrganizationType") %>:
                        </td>
                        <td class="tcolumna2">
                             <% var ListOptions= Model.LoadOrganizationType(); %>
                        <%=Html.DropDownList("organizationType", ListOptions, "Seleccionar", new { @class="form-control"})%> 
                        </td>
                    </tr>
                    <tr class="trdVersioLabel" hidden="true">
                          <td class="tcolumna1"><label for="ListTrd"><%= Html.Resource("Core, VersionTrd")%></label></td>
                              <td class="tcolumna2"> <% var ListOptionsTrd=CaseFoldersController.TrdVersionlist(); %>
                              <%=Html.DropDownList("listTrd", ListOptionsTrd,new { @class="form-control"})%>
                         </td>
                    </tr>
                    <tr class="siteWebs" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, SiteViews") %>:
                        </td>
                        <td class="tcolumna2">
                             <% var ListSiteWebs= Model.LoadSiteWeb(); %>
                        <%=Html.DropDownList("siteWebType", ListSiteWebs, "Seleccionar", new { @class="form-control"})%> 
                        </td>
                    </tr>

                    <tr class="siteWebsModule" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, Module") %>:
                        </td>
                        <td class="tcolumna2" id="siteWebChildren">

                        </td>
                    </tr>

                    <tr class="Date">
                        <td class="tcolumna1">
                            <%=Html.Resource("Core, DateCreated")%>
                        </td>
                        <td class="tcolumna2">
                            <%= Html.DateTimePicker("InitDate",Model.InitDate != null ?((DateTime)Model.InitDate):Model.InitDate)%>
                            <%=Html.Resource("Core, To") %>
                            <%= Html.DateTimePicker("EndDate", Model.EndDate != null ? ((DateTime)Model.EndDate):Model.EndDate)%>
                        </td>
                    </tr>
                    <tr class="ajaxFields" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, NameOrCode") %>:
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextBox("nameOrCode", Model.NameOrCode) %>
                        </td>
                    </tr>
                    <tr class="ajaxFields" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, CodeEntityType") %>:
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextBox("codeEntitytype", Model.CodeEntitytype) %>
                        </td>
                    </tr>
                    <tr class="ajaxFields" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, ParentCode") %>:
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextBox("parentCode") %>
                        </td>
                    </tr>
                </tbody>
            </table>
            <%=Html.SubmitButton("SearchButton", Html.Resource("Core, Search"))%>
          </fieldset>
        </div>
        <%
            if (Model.Entity != null)
            { 
                if (Model.Entity.Name == "Evaluator" && Model.Entity.FullName.Contains("Sql"))
                { %>
                     <%Html.RenderPartial(string.Format("{0}SqlList", Model.Entity.Name), Model); %>
                <% } 
                else 
                {%> 
                    <%Html.RenderPartial(string.Format("{0}List", Model.Entity.Name), Model); %>
             <% } %>
         <% } %>
        
      

    </div>
    <%} %>
</asp:Content>
