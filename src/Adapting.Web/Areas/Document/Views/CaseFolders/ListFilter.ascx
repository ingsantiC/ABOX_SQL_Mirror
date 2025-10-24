<%@ Import Namespace="System.Reflection" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<CaseFolderFilter>" %>
<%@ Import Namespace="Adapting.Core.Contents" %>


   <script type="text/javascript">
       function LoadWorkflowStates(workflowId, stateSelected) {           
           var url = '<%=Url.Action("GetWorkflowStates","Browser") %>';

           $.ajax({
               url: url,
               type: 'post',
               dataType: "json",
               data: 'area=Document&idWorkflow=' + workflowId,
               success: function (data) {

                   var selectText = '<%=Html.Resource("Core, SelectEntity", Html.Resource("Workflow, WorkflowState"))%>';

                   if (data.length !== 0) {
                       $("#workflowState").empty();
                       $("#FilterWorkflowStates").attr("style", "visibility: visible");
                       //$("#workflowState").append("<option value=''>" + selectText + "</option>");
                       var states = stateSelected.split(',');
                       $.each(data,
                           function(i, val) {

                               if (states.includes(val.Id)) {
                                   $("#workflowState").append("<option selected='selected' value='" +
                                       val.Id +
                                       "'>" +
                                       val.Name +
                                       "</option>");
                               } else {
                                   $("#workflowState")
                                       .append("<option value='" + val.Id + "'>" + val.Name + "</option>");
                               }
                           });
                   } else {
                       $("#workflowState").empty();
                       $("#FilterWorkflowStates").attr("style", "visibility: hidden");
                   }
               }
           });
       }

       LoadWorkflowStates('<%= Model.Workflow != null ? Model.Workflow.Id.ToString() : "" %>', '<%= Model.CaseFolderState ?? string.Empty %>');
       
       $(document).ready(function () {
           $("#workflow").change(function () {               
               LoadWorkflowStates($("#workflow").val(), "");
           });
           
           //Esto xq cuando viene código en vez de guid no lo estaba seleccionando
           document.getElementById("workflow").value = "<%=Model.Workflow != null ? Model.Workflow.Id.ToString() : ""%>";

           $('#typeFilterOperator').on('change', function () {
               if (this.value == "Equal") {
                   //$("#hCaseFolderTypeId").val($("#caseFolderTypeFilter").val());
                   $("#CaseFolderTypeContain").val("");
                   $("#treeType").show();
                   $("#textType").hide();
               }
               else
               {
                   $("#hCaseFolderTypeId").val("");
                   var strNone = '<%=Html.Resource("Core, None") %>';
                   $("#txthCaseFolderTypeId").text(strNone);
                   $("#hCaseFolderTypeId").val("");
                   $("#caseFolderTypeFilter").val("");

                   $("#treeType").hide();
                   $("#textType").show();
               }
           });
           
           $('#caseFolderTypeFilter').change(function() {
                $("#CaseFolderTypeContain").val(this.value);
           });

           var filterOperator = $("#typeFilterOperator").val();
           if (filterOperator == "Equal") {
               $("#CaseFolderTypeContain").val("");
           }
           else
           {
               $("#hCaseFolderTypeId").val("");
           }

           $("#ClearEntityTypeCriteria").click(function () {
               var strNone = '<%=Html.Resource("Core, None") %>';
               $("#txthCaseFolderTypeId").text(strNone);
               $("#hCaseFolderTypeId").val("");
               $("#caseFolderTypeFilter").val("");
               return false;
           });
           $("#ClearFolderParent").click(function () {
               var strNone = '<%=Html.Resource("Core, None") %>';
               $("#txthFolderId").text(strNone);
               $("#hFolderId").val("");
               return false;
           });

            $("#modificationDate").css("padding-top", "22px");
            
           var selectTrd = "<%=Model.TrdVersionId%>";
           $("#listTrd option[value='" + selectTrd + "']").attr("selected", true);
           
       });
        
   </script>
   <style>
       td.tcolumna2 {            
            vertical-align: top;
        }
   </style>
  
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Document.Services" %>
<%@ Import Namespace="Castle.Core.Internal" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%= Html.Hidden("pageSize", Model.PageSize) %>

<table id="filterTable" <% if(!Model.ShowFullFilter){%> class="grid dosfields"<%} else {%> class="grid"<%} %>>
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for=""><%=Html.Resource("Core, Name") %>/<%= Html.Resource("Core, Code")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterString") %>
            </td>
			<td class="tcolumna1 trAdvancedFilter" <% if(! (Model.ShowFullFilter)){%> style="display: none" <%} %>>
                <label for="state"><%= Html.Resource("Document, Completed")%></label>
            </td>
            <td class="tcolumna2 trAdvancedFilter" <% if(! (Model.ShowFullFilter)){%> style="display: none" <%} %>>                
                <%= Html.RadioButton("isCompleted", "true", Model.IsCompleted) %> <%= Html.Resource("Core, Yes") %>
                <%= Html.RadioButton("isCompleted", "false", Model.IsCompleted)%> <%= Html.Resource("Core, No") %>                
                <%= Html.RadioButton("isCompleted", string.Empty, Model.IsCompleted)%> <%= Html.Resource("Core, All") %>
            </td>
            <td class="tcolumna1">
                     <label for=""><%= Html.Resource("Document, CaseFolderType")%></label>
                </td>
                <td class="tcolumna2" style="display: flex">
                     
                    <% List<SelectListItem> operatorsList = new List<SelectListItem>(); %>
             
                    <%=Html.Hidden("CaseFolderTypeContain") %>
                    <%
                       if (!Model.CaseFolderTypeContain.IsNullOrEmpty())
                       {
                            var operatorsItems = new[]
                            {
                               new SelectListItem {Value = "Contains", Text = Html.Resource("Core, ContainsSimple"), Selected = true},
                               new SelectListItem {Value = "Equal", Text = Html.Resource("Core, Equal")}
                            };
                            operatorsList = operatorsItems.ToList();                    
                            %>
                            <%=Html.DropDownList("typeFilterOperator", operatorsList) %>
                            <%--=Html.TextBox("caseFolderTypeFilter", Model.CaseFolderTypeContain)--%>
                            
                            <span id="treeType" style="padding-top: 3px" hidden="">
                                <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hCaseFolderTypeId", Url.Action("ShowPopupCaseFolderTypeSelection", "CaseFolderTypes", new { Area = "Document", hasExcludedCaseFolderTypes = false }), Html.Resource("Core, SelectType"), null, "740", "500")%>
                                &nbsp;
                                <%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Show", "CaseFolders", new { }, new { id = "ClearEntityTypeCriteria" })%>
                            </span>
                       
                            <span id="textType">
                                <%=Html.TextBox("caseFolderTypeFilter", Model.CaseFolderTypeContain)%>
                            </span> 
                     
                     <%}
                       else
                       {    
                            var operatorsItems = new[]
                            {
                            new SelectListItem {Value = "Contains", Text = Html.Resource("Core, ContainsSimple")},
                            new SelectListItem {Value = "Equal", Text = Html.Resource("Core, Equal"), Selected = true}
                            };
                            operatorsList = operatorsItems.ToList();                    
                            %>
                            <%=Html.DropDownList("typeFilterOperator", operatorsList) %>
                        
                            <span id="treeType" style="padding-top: 3px">
                                <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hCaseFolderTypeId", Url.Action("ShowPopupCaseFolderTypeSelection", "CaseFolderTypes", new { Area = "Document", hasExcludedCaseFolderTypes = false }), Html.Resource("Core, SelectType"), Model.CaseFolderType, "740", "500")%>
                                &nbsp;
                                <%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Show", "CaseFolders", new { }, new { id = "ClearEntityTypeCriteria" })%>
                            </span>
                   
                            <span id="textType" hidden="">
                                <%=Html.TextBox("caseFolderTypeFilter", Model.CaseFolderTypeString)%>
                            </span> 
                     <%}%>
                    
                    <%--=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hCaseFolderTypeId", Url.Action("ShowPopupCaseFolderTypeSelection", "CaseFolderTypes"), Html.Resource("Core, SelectType"), Model.CaseFolderType, "740", "500")--%>
                </td> 
                <td class="tcolumna2" style="display: flex">
                        <td class="tcolumna1"><label for="ListTrd"><%= Html.Resource("Core, VersionTrd")%></label></td>
                        <td class="tcolumna2"> <% var ListOptionsTrd=CaseFoldersController.TrdVersionlist(); %>
                        <%=Html.DropDownList("listTrd", ListOptionsTrd,new { @class="form-control"})%>
                </td> 

        </tr>  
        

        <tr class="trAdvancedFilter" <% if(! (Model.ShowFullFilter)){%> style="display: none" <%} %>>
              
            <td style="display:none" class="tcolumna1">
                    <label for="state"><%= Html.Resource("Document, ParentFolder")%></label>
            </td>
            <td style="display:none" class="tcolumna2">
                <%--borrar en la version 2.8 <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelection", "Folders", new { id = Model.Parent != null ? Model.Parent.Id : Guid.Empty, newMode = false }), Html.Resource("Document, SelectParentFolder"), Model.Parent, "250", "400")%> --%>
                <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                new { id = Model.Parent == null ? Guid.Empty : Model.Parent.Id, newMode = false, popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId" }),
                                                                Html.Resource("Document, SelectParentFolder"), Model.Parent, "900", "400")%>
                <br /><%= Html.CheckBox("includeSubFolders", Model.IncludeSubfolders) %> <%= Html.Resource("Document, IncludeSubfolders") %>
                 &nbsp;
                 <%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Show", "CaseFolders", new { }, new { id = "ClearFolderParent" })%>
            </td>
			<td class="tcolumna1">
                <label for="state">
                    <%= Html.Resource("Document, Closed")%></label>
            </td>
            <td class="tcolumna2">                
                <%= Html.RadioButton("isClosed", "true", Model.IsClosed) %> <%= Html.Resource("Core, Yes") %>
                <%= Html.RadioButton("isClosed", "false", Model.IsClosed)%> <%= Html.Resource("Core, No") %>                
                <%= Html.RadioButton("isClosed", string.Empty, Model.IsClosed)%> <%= Html.Resource("Core, All") %>
            </td>			
            <td class="tcolumna1">
                <label for="state"><%= Html.Resource("Document, Author")%></label>
            </td>
            <td class="tcolumna2">                
                <%= Html.TextBox("author")%>
            </td> 
                           
        </tr>   
                    
        <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none" <%} %>>
            <td class="tcolumna1">
                <label for="dateCreated"><%= Html.Resource("Core, DateCreated")%></label>
            </td>
            <td class="tcolumna2">    
                <%= Html.Resource("Core, for")%>
                <%= Html.DateTimePicker("minimumCreationDate", Model.MinimumCreationDate) %> - 
                <%= Html.Resource("Core, to")%>
                <%= Html.DateTimePicker("maximumCreationDate", Model.MaximumCreationDate) %>
            </td>
			<td class="tcolumna1">
                <label for="state"><%= Html.Resource("Document, Archived")%></label>
            </td>
            <td class="tcolumna2">                
                <%= Html.RadioButton("isArchived", "true", Model.IsArchived) %> <%= Html.Resource("Core, Yes") %>
                <%= Html.RadioButton("isArchived", "false", Model.IsArchived) %> <%= Html.Resource("Core, No") %>                
                <%= Html.RadioButton("isArchived", string.Empty, Model.IsArchived) %> <%= Html.Resource("Core, All") %>
            </td> 
         </tr>
        
         <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none" <%} %>>
              <td class="tcolumna1" >
                <label for="DateModified"><%= Html.Resource("Core, DateModified")%></label>
            </td>
            <td class="tcolumna2" id="modificationDate">    
                <%= Html.Resource("Core, for")%>
                <%= Html.DateTimePicker("minimumModificationDate", Model.MinimumModificationDate) %> - 
                <%= Html.Resource("Core, to")%>
                <%= Html.DateTimePicker("maximumModificationDate", Model.MaximumModificationDate) %>
            </td>

            <td class="tcolumna1" style="vertical-align: middle">
                <label for="">
                    <%= Html.Resource("Document, StateOfWorkflow")%></label>
            </td>
            <td class="tcolumna2" colspan="4">
                <%=Html.DropDownList("workflow", new SelectList(Model.AllWorkflows, "Id", "Name.SingleString"), Html.Resource(Html.Resource("Core, SelectEntity", Html.Resource("Workflow, DocumentWorkflow"))))%>
                <span id="FilterWorkflowStates" style="visibility: hidden">, <%= Html.Resource("Workflow, StateIsEqualTo") %>
                    <%=Html.DropDownList("workflowState", new MultiSelectList(Model.AllTraslatedStates, "Value.StateName", "Key", Model.CaseFolderState ?? string.Empty), Html.Resource(Html.Resource("Core, SelectEntity", Html.Resource("Workflow, WorkflowState"))), new {multiple = "multiple"})%>
                </span>
            </td>
             <% if(GlobalSettings.Current.UseRecycleBin)
                {%>
                    <td class="tcolumna1">
                        <label for="removed">
                            <%= Html.Resource("Core, ReclyceBinMoved")%>
                        </label>
                    </td>
                    <td class="tcolumna2">
                         <%= Html.CheckBox("includeRemoved", Model.IncludeRemoved) %>
                    </td>
             <% } %>
        </tr>
    </tbody>
</table>