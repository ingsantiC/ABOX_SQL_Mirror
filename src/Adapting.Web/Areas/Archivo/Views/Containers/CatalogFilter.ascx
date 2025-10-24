<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Archivo.Models.CatalogFilter>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<fieldset id="Filtroscampos1">
  <%= Html.AddScript(Url.Content("~/Content/JavaScript/PopupLib.js"))%>
    
    <script type="text/javascript">
        $(document).ready(function () {

            $("#workflow").change(function () {

                var url = '<%=Url.Action("GetWorkflowStates","../Document/Browser") %>';
                $.ajax({
                    url: url,
                    type: 'post',
                    dataType: "json",
                    data: 'area=Document&idWorkflow=' + $(this).val(),
                    success: function (data) {

                        var selectText = '<%=Html.Resource("Core, SelectEntity", Html.Resource("Workflow, WorkflowState"))%>'

                        $("#workflowState").empty();
                        $("#workflowState").append("<option value=''>" + selectText + "</option>");
                        $.each(data, function (i, val) {
                            $("#workflowState").append("<option value='" + val.Id + "'>" + val.Name + "</option>");
                        });
                    }
                });

            });

        });

        // Filtros
        $(document).ready(function () {


            $('#showFilters').live("click", function () {
                var filterType = $("#searchIn").val();
                if (filterType == "documents") {
                    $('.trDocumentAdvancedFilter').show();
                }
                if (filterType == "containers") {
                    $('.trContainerAdvancedFilter').show();
                }
                $('#showFilters').hide();
                $('#hideFilters').show();
                $('#filterTable').removeClass();
                $('#filterTable').addClass("grid");
            });

            $('#hideFilters').live("click", function () {
                $('.trDocumentAdvancedFilter').hide();
                $('.trContainerAdvancedFilter').hide();
                $('#showFilters').show();
                $('#hideFilters').hide();
                $('#filterTable').removeClass();
                $('#filterTable').addClass("grid dosfields");
            });

            $('#searchIn').live("change", function () {
                if ($('#filterTable').attr("class") == "grid") {
                    if ($(this).val() == "documents") {
                        $('.trDocumentAdvancedFilter').show();
                        $('.trContainerAdvancedFilter').hide();
                    }

                    if ($(this).val() == "containers") {
                        $('.trContainerAdvancedFilter').show();
                        $('.trDocumentAdvancedFilter').hide();
                    }
                }
            }
            );
        });
    </script>
   
    <legend><%= Html.Resource("Core, Filters")%></legend>
    <%= Html.Hidden("pageSize") %>
    <table id="filterTable" <% if(Model.DocumentFilter.ShowFullFilter || Model.ContainerFilter.ShowFullFilter){%>
        class="grid" <%} else{%> class="grid dosfields" <%}%>>
        <tbody>
            <tr>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Core, Name")%> /<%= Html.Resource("Core, Code")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("filterString") %>
                </td>
                <td class="tcolumna1">
                    <label for="">
                       en <%--<%= Html.Resource("Document, SearchIn")%>--%></label>
                </td>
                <td class="tcolumna2">
                    <%=Html.DropDownList("searchIn", Model.Entities)%>
                </td>
            </tr>
            <tr class="trContainerAdvancedFilter" 
            <%if(!(Model.ContainerFilter.ShowFullFilter && Model.SearchIn=="containers")){%> style="display: none" <%}%>>
            
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Archivo, ContainerType")%></label>
                </td>
                <td class="tcolumna2">
                    <%=Html.DropDownList("ContainerType", new SelectList(Model.ContainerFilter.AllContainerTypes, "Id", "Name.SingleString", Model.ContainerFilter.ContainerType!=null?Model.ContainerFilter.ContainerType.Id.ToString():""),Html.Resource(Html.Resource("Core, SelectEntity",Html.Resource("Archivo, ContainerType"))))%>
                </td>
                <% if (HttpContext.Current.User.IsInRole(Role.Admin) || HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner))
                   { %>
                 <td class="tcolumna1">
                    <label for="state"><%= Html.Resource("Archivo, NoContainerClosed")%></label>
                </td>
                <td class="tcolumna2">
                     <%= Html.CheckBox("NoContainerClosed", Model.ContainerFilter.IsArchived != null ? Model.ContainerFilter.IsArchived.Value : false)%>
                </td>
                <%} %>
            </tr>
            <tr class="trDocumentAdvancedFilter" <% if(!(Model.DocumentFilter.ShowFullFilter && Model.SearchIn=="documents")){%> style="display: none"
                <%} %>>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Document, DocumentType")%></label>
                </td>
                <td class="tcolumna2">
                    <%--<%=Html.DropDownList("DocumentType", new SelectList(Model.DocumentFilter.AllDocumentTypes, "Id", "Name.SingleString", Model.DocumentFilter.DocumentType!=null?Model.DocumentFilter.DocumentType.Id.ToString():""),Html.Resource(Html.Resource("Core, SelectEntity",Html.Resource("Document, DocumentType"))))%>--%>                    
                    <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "../Document/DocumentTypes"), "Selección de Tipo", Model.DocumentFilter.DocumentType)%>
                </td>
                <td class="tcolumna1">
                    <label for="state">
                        <%= Html.Resource("Document, AnnexState")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("state",Model.States)%>
                </td>

            </tr>
             
            <% if (HttpContext.Current.User.IsInRole(Role.Admin) || HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner))
               { %>
            <tr class="trDocumentAdvancedFilter" <% if(!(Model.DocumentFilter.ShowFullFilter && Model.SearchIn=="documents")){%> style="display: none"
                <%} %>>
                <td class="tcolumna1">
                    <label for="state"><%= Html.Resource("Document, ViewArchived")%></label>
                </td>
                <td class="tcolumna2">
                     <%= Html.CheckBox("archived", Model.IsArchived != null ? Model.IsArchived.Value : false)%>
                </td>            
            </tr>
            <%} %>
 
            
             <tr class="trDocumentAdvancedFilter" <% if(!(Model.DocumentFilter.ShowFullFilter && Model.SearchIn=="documents")){%> style="display: none"
                <%} %>>
                <td class="tcolumna1">
                    <label for="">
                       <%= Html.Resource("Core, DateCreated")%></label>
                </td>
                <td class="tcolumna2">
                    entre <%= Html.DatePicker("minimumCreationDate", Model.DocumentFilter.MinimumCreationDate)%>
                    y <%= Html.DatePicker("maximumCreationDate", Model.DocumentFilter.MaximumCreationDate)%>
                </td>
                <td class="tcolumna1">
                    <label for="state">
                        <%= Html.Resource("Document, Author")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("author", Model.DocumentFilter.Author)%>
                </td>               
            </tr>
            
            <tr class="trDocumentAdvancedFilter" <% if(!(Model.DocumentFilter.ShowFullFilter && Model.SearchIn=="documents")){%> style="display: none"
                <%} %>>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Workflow, DocumentWorkflow")%></label>
                </td>
                <td class="tcolumna2" colspan="3">
                    <%=Html.DropDownList("workflow", new SelectList(Model.DocumentFilter.AllWorkflows, "Id", "Name.SingleString", Model.DocumentFilter.Workflow != null ? Model.DocumentFilter.Workflow.Id.ToString() : ""), Html.Resource(Html.Resource("Core, SelectEntity", Html.Resource("Workflow, DocumentWorkflow"))))%>
                    <span id="FilterWorkflowStates">, el estado es igual a
                        <%=Html.DropDownList("workflowState", new SelectList(Model.DocumentFilter.AllTraslatedStates, "Value.StateName", "Key",Model.DocumentFilter.State!=null?Model.DocumentFilter.State.StateName:""),Html.Resource(Html.Resource("Core, SelectEntity", Html.Resource("Core, State").ToLower())))%>
                    </span>
                </td>
            </tr>
        </tbody>
    </table>
    <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
    
    <%if (Model.IsActive)
    {%>
        <%=Html.Button("Remove", Html.Resource("Core, ResetFilter"),HtmlButtonType.Button, "resetFilter();")%>
    <%}%>
    
    <a href="javascript:;" id="showFilters" class="vermas" <% if(Model.ContainerFilter.ShowFullFilter || Model.DocumentFilter.ShowFullFilter){%> style="display: none" <%}%>>Más filtros</a> 
    <a href="javascript:;" id="hideFilters" class="vermenos" <% if(!Model.ContainerFilter.ShowFullFilter && !Model.DocumentFilter.ShowFullFilter){%> style="display: none" <%}%>>Ocultar filtros</a>
</fieldset>
