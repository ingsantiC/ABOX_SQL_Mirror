<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Archivo.Models.PendingDocumentFilter>" %>
  <%= Html.AddScript(Url.Content("~/Content/JavaScript/PopupLib.js"))%>
  
   <script type="text/javascript">


       $(document).ready(function () {
           var selectText = '<%=Html.Resource("Core, SelectEntity", Html.Resource("Workflow, WorkflowState"))%>'

           $("#workflowState").empty();
           $("#workflowState").append("<option value=''>" + selectText + "</option>");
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
        
   </script>

    <%= Html.Hidden("pageSize", Model.PageSize) %>
    <table id="filterTable" <% if(!Model.ShowFullFilter){%> class="grid dosfields"<%} else {%> class="grid"<%} %>>
        <tbody>
            <tr>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Core, Name")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("filterString") %>
                </td>
            </tr>
            
            <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none" <%} %>>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Document, DocumentType")%></label>
                </td>
                <td class="tcolumna2">
                    <%--<%=Html.DropDownList("DocumentType", new SelectList(Model.AllDocumentTypes, "Id", "Name.SingleString", Model.DocumentType!=null ? Model.DocumentType.Id.ToString():""),Html.Resource(Html.Resource("Core, SelectEntity",Html.Resource("Document, DocumentType"))))%>--%>                
                    <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "../Document/DocumentTypes"), "Selección de Tipo", Model.DocumentType, "250", "300")%>
                </td>
                <td class="tcolumna1">
                    <label for="state">
                        <%= Html.Resource("Document, AnnexState")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("state",new SelectList(Model.States,"key","value",Model.DocumentState),"Seleccione estado")%>
                </td>
               
                <%= Html.Hidden("isRecord", false) %>
            </tr>
            
            <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none" <%} %>>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Core, DateCreated")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.Resource("Core, for") %> <%= Html.DatePicker("minimumCreationDate", Model.MinimumCreationDate) %> - 
                    <%= Html.Resource("Core, to") %> <%= Html.DatePicker("maximumCreationDate", Model.MaximumCreationDate) %>
                </td>
                <td class="tcolumna1">
                <label for="organization"><%= Html.Resource("Archivo, EntidadProductora")%></label>
                </td>
                <td class="tcolumna2">
                      <%=Html.ModalPopupWithUniqueResult<Organization, Guid>("hOrganizations",
                                                                               Url.Action("ShowPopupOrganizations",
                                                                                          "Organizations",
                                                                                  new { area = "Network", SingleResult = true, labelName = "hOrganizations" }), "",
                                                                               Model.EntidadProductora, "900", "600"
                                                                               )%>  
                </td>             
                           
            </tr>

            
            <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none" <%} %>>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Core, DateModified")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.Resource("Core, for") %> <%= Html.DatePicker("minimumModificationDate", Model.MinimumModificationDate) %> - 
                    <%= Html.Resource("Core, to") %> <%= Html.DatePicker("maximumModificationDate", Model.MaximumModificationDate) %>
                </td>
            </tr>

               <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none" <%} %>>
                <td class="tcolumna1">
                    <label for="state"><%= Html.Resource("Document, ViewArchived")%></label>
                </td>
                <td class="tcolumna2">
                     <%= Html.CheckBox("ViewArchived", Model.Archivados != null ? Model.Archivados.Value : false)%>
                </td>            
         

                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Archivo, IsArchived")%></label>
                </td>
                <td class="tcolumna2">                 
                      <%= Html.DropDownList("archive", new SelectList(Model.Archived, "key", "value", "all"))%>
                </td>  
            
            </tr>            
          

            <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none" <%} %>>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Workflow, DocumentWorkflow")%></label>
                </td>
                <td class="tcolumna2" colspan="3">
                    <%=Html.DropDownList("workflow", new SelectList(Model.AllWorkflows, "Id", "Name.SingleString", Model.Workflow != null ? Model.Workflow.Id.ToString() : ""), Html.Resource(Html.Resource("Core, SelectEntity", Html.Resource("Workflow, DocumentWorkflow"))))%>
                    <span id="FilterWorkflowStates">, el estado es igual a
                        <%=Html.DropDownList("workflowState", new SelectList(Model.AllTraslatedStates, "Value.StateName", "Key",Model.State!=null?Model.State.StateName:""),Html.Resource(Html.Resource("Core, SelectEntity", Html.Resource("Workflow, WorkflowState"))))%>
                    </span>
                </td>
            </tr>
           
        </tbody>

       
    </table>
   