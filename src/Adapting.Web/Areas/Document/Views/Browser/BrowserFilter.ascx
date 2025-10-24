<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<BrowserFilter>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<fieldset id="Filtroscampos1">
  <%= Html.AddScript(Url.Content("~/Content/JavaScript/PopupLib.js"))%>
    
    <script type="text/javascript">
        $(document).ready(function () {

            $("#workflow").change(function () {

                var url = '<%=Url.Action("GetWorkflowStates","Browser") %>';
                $.ajax({
                    url: url,
                    type: 'post',
                    dataType: "json",
                    data: 'area=Document&statesWithStateName=true&idWorkflow=' + $(this).val(),
                    success: function (data) {

                        var selectText = '<%=Html.Resource("Core, SelectEntity", Html.Resource("Workflow, WorkflowState"))%>';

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
            //seleccionar el "searchIn" segun el contenido de el folder por defecto sera documents
            if ($("#showSubFoldersList").val().toLowerCase() == "true" && $("#showDocumentList").val().toLowerCase() == "true") {
                $("#searchIn option[value='documents']").attr("selected", "selected");
            } else
            {
                if ($("#showSubFoldersList").val().toLowerCase() == "true") {
                    $("#searchIn option[value='folders']").attr("selected", "selected");
                }
                if ($("#showDocumentList").val().toLowerCase() == "true") {
                    $("#searchIn option[value='documents']").attr("selected", "selected");
                }
            }
        
            $('#showFilters').live("click", function() {
                var filterType = $("#searchIn").val();
                if (filterType == "documents") {
                    $('.trDocumentAdvancedFilter').show();
                }
                if (filterType == "folders") {
                    $('.trFolderAdvancedFilter').show();
                }
                $('#showFilters').hide();
                $('#hideFilters').show();
                $('#filterTable').removeClass();
                $('#filterTable').addClass("grid");
            });

            $('#hideFilters').live("click", function() {
                $('.trDocumentAdvancedFilter').hide();
                $('.trFolderAdvancedFilter').hide();
                $('#showFilters').show();
                $('#hideFilters').hide();
                $('#filterTable').removeClass();
                $('#filterTable').addClass("grid dosfields");
            });

            $('#searchIn').live("change", function () {
                if ($('#filterTable').attr("class") == "grid") {
                    if ($(this).val() == "documents") {
                        $('.trDocumentAdvancedFilter').show();
                        $('.trFolderAdvancedFilter').hide();
                    }

                    if ($(this).val() == "folders") {
                        $('.trFolderAdvancedFilter').show();
                        $('.trDocumentAdvancedFilter').hide();
                    }
                }
            }
            );
            //Esto xq cuando viene código en vez de guid no lo selecciona
            document.getElementById("workflow").value = "<%= Model.DocumentFilter.Workflow != null ? Model.DocumentFilter.Workflow.Id.ToString() : ""%>";
        });
    </script>
    
    <%= Html.Hidden("pageSize") %>
    <table id="filterTable" <% if(Model.DocumentFilter.ShowFullFilter || Model.FolderFilter.ShowFullFilter){%>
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
            <tr class="trFolderAdvancedFilter" <% if(! (Model.FolderFilter.ShowFullFilter && Model.SearchIn=="folders")){%> style="display: none" <%} %>>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Document, CaseFolderType")%></label>
                </td>
                <td class="tcolumna2">
                    <%--<%=Html.DropDownList("CaseFolderType", new SelectList(Model.CaseFolderFilter.AllCaseFolderTypes, "Id", "Name.SingleString", Model.CaseFolderFilter.CaseFolderType!=null?Model.CaseFolderFilter.CaseFolderType.Id.ToString():""),Html.Resource(Html.Resource("Core, SelectEntity",Html.Resource("Document, CaseFolderType"))))%>--%>
                    <%= Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hCaseFolderTypeId", Url.Action("ShowPopupCaseFolderTypeSelection", "CaseFolderTypes"), Html.Resource("Core, SelectType"), Model.FolderFilter.CaseFolderType, "740", "500") %>
                </td>
                <% if (HttpContext.Current.User.IsInRole(Role.Admin) || HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner) || Model.CanViewArchived)
                   { %>
                 <td class="tcolumna1">
                    <label for="state"><%= Html.Resource("Document, ViewArchived")%></label>
                </td>
                <td class="tcolumna2">
                     <%= Html.CheckBox("folderArchived", Model.FolderFilter.IsArchived != null ? Model.FolderFilter.IsArchived.Value : false)%>
                </td>
                <%} %>
            </tr>
            <tr class="trDocumentAdvancedFilter" <% if(!(Model.DocumentFilter.ShowFullFilter&& Model.SearchIn=="documents")){%> style="display: none"
                <%} %>>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Document, DocumentType")%></label>
                </td>
                <td class="tcolumna2">
                    <%--<%=Html.DropDownList("DocumentType", new SelectList(Model.DocumentFilter.AllDocumentTypes, "Id", "Name.SingleString", Model.DocumentFilter.DocumentType!=null?Model.DocumentFilter.DocumentType.Id.ToString():""),Html.Resource(Html.Resource("Core, SelectEntity",Html.Resource("Document, DocumentType"))))%>--%>                    
                    <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "DocumentTypes"), Html.Resource("Core, SelectType"), Model.DocumentFilter.DocumentType, "730", "500")%>
                </td>
                <td class="tcolumna1">
                    <label for="state">
                        <%= Html.Resource("Document, AnnexState")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("state",Model.States)%>
                </td>

            </tr>
             
            <% if (HttpContext.Current.User.IsInRole(Role.Admin) || HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner) || Model.CanViewArchived)
               { %>
            <tr class="trDocumentAdvancedFilter" <% if(!(Model.DocumentFilter.ShowFullFilter && Model.SearchIn=="documents")){%> style="display: none" <%} %>>
                <td class="tcolumna1">
                    <label for="state"><%= Html.Resource("Document, ViewArchived")%></label>
                </td>
                <td class="tcolumna2">
                     <%= Html.CheckBox("archived", Model.IsArchived != null ? Model.IsArchived.Value : false)%>
                </td>            
            </tr>
            <%} %>
 
            
             <tr class="trAdvancedFilter" <% if(!Model.DocumentFilter.ShowFullFilter){%> style="display: none" <%} %>>
                <td class="tcolumna1">
                    <label for="">
                       <%= Html.Resource("Core, DateCreated")%></label>
                </td>
                <td class="tcolumna2">
                    entre <%= Html.DateTimePicker("minimumCreationDate", Model.DocumentFilter.MinimumCreationDate)%>
                    y <%= Html.DateTimePicker("maximumCreationDate", Model.DocumentFilter.MaximumCreationDate)%>
                </td>
                <td class="tcolumna1">
                    <label for="state">
                        <%= Html.Resource("Document, Author")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("author", Model.DocumentFilter.Author)%>
                </td>               
            </tr>
            
            <tr class="trDocumentAdvancedFilter" <% if(!(Model.DocumentFilter.ShowFullFilter&& Model.SearchIn=="documents")){%> style="display: none" <%} %>>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Workflow, DocumentWorkflow")%></label>
                </td>
                <td class="tcolumna2" colspan="3">
                    <%=Html.DropDownList("workflow", new SelectList(Model.DocumentFilter.AllWorkflows, "Id", "Name.SingleString"), Html.Resource(Html.Resource("Core, SelectEntity", Html.Resource("Workflow, DocumentWorkflow"))))%>
                    <span id="FilterWorkflowStates">, el estado es igual a
                        <%=Html.DropDownList("workflowState", new SelectList(Model.DocumentFilter.AllTraslatedStates, "Value.StateName", "Key",Model.DocumentFilter.State!=null?Model.DocumentFilter.State.StateName:""),Html.Resource(Html.Resource("Core, SelectEntity", Html.Resource("Core, State").ToLower())),new {style="max-width:200px" })%>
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
    
    <a href="javascript:;" id="showFilters" class="vermas" <% if(Model.CaseFolderFilter.ShowFullFilter || Model.DocumentFilter.ShowFullFilter){%> style="display: none" <%}%>>Más filtros</a> 
    <a href="javascript:;" id="hideFilters" class="vermenos" <% if(!Model.CaseFolderFilter.ShowFullFilter && !Model.DocumentFilter.ShowFullFilter){%> style="display: none" <%}%>>Ocultar filtros</a>
</fieldset>
