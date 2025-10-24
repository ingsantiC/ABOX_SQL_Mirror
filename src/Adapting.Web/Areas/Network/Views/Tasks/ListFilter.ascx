<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.Tasks.TaskFilter>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Core.Web.Models.Tasks" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Network.Controllers" %>

<%=Html.AddScript(Url.Content("~/Content/Javascript/jquery.autocomplete.min.js"),
       Url.Content("~/Content/javascript/adapting.organization.filter.js"),
       Url.Content("~/Content/javascript/adapting.common.js"),
       Url.Content("~/Content/javascript/jquery-ui-1.8.20.custom.min.js"))%>

<script type="text/javascript">
    $(document).ready(function () {

       

        $('#Popupkeywords').bind('dialogopen', function (event, ui) {
            $("#Popupkeywords").dialog('option', 'width', 450)
            $('#Popupkeywords').dialog('option', 'position', 'center');
        });

        $("#ClearKeywordCriteria").click(function () {

            var strNone = '<%=Html.Resource("Core, None") %>';

            $("#txtkeywords").text(strNone);
            $("#keywords").val("");

            return false;
        });
   
      <%--  var columnvalue =  <%=Model.Keywords%>;
        console.log(columnvalue);

         $("#NumbersColumns option[value='" + columnvalue + "']").attr("selected", true);
        console.log(typeof (cantidad));--%>


        var organizationfilter = adapting.organization.filter;
        var url = AppConfig.baseUrl + "Users/GetOrganizationsFilter"; 
        $("#organizationFilter").live("input", function () {
            
            if ($("#organizationFilter").val() == "") {
                $("#organization").val("");
            } else {
                organizationfilter.onReady(url);
            }
        });

        $("#selectedRoleType").live("click", function () {
            if ($(this).val() == "UserRole") {
                $("#roleSelect").hide();
                $("#organizationSelect").hide();
                $("#userSelect").show();
                $("#showIncludeUsers").hide();

                $("#role").val(null);
                $("#organization").val(null);
            }

            if ($(this).val() == "OrganizationRole") {
                $("#roleSelect").hide();
                $("#organizationSelect").show();
                $("#userSelect").hide();
                $("#showIncludeUsers").show();

                $("#role").val(null);
                $("#hUsers").val(null);
            }

            if ($(this).val() == "Role") {
                $("#roleSelect").show();
                $("#organizationSelect").hide();
                $("#userSelect").hide();
                $("#showIncludeUsers").show();

                $("#organization").val(null);
                $("#hUsers").val(null);
            }
        });
        
        //Esto xq cuando viene código en vez de guid no lo estaba seleccionando
        document.getElementById("category").value = "<%=Model.CurrentCategory == null ? "" : Model.CurrentCategory.Id.ToString()%>";
        <%--document.getElementById("keyword").value = "<%=Model.CurrentKeyword == null ? "" : Model.CurrentKeyword.Id.ToString()%>";--%>

        //Validación desde la vista para reducir casos de error por busqueda de nombre cortos #4850
        /*var limitFilterString = 4;
        $("button[name='ApplyFilter']").click(function () {
            if ($("#filterString").val().length > 0 && $("#filterString").val().length < limitFilterString+1) {
                $("#filterString").addClass("input-validation-error");
                if ($("#filterString").siblings("span").length == 0) {
                    $("#filterString").after("<span class='field-validation-error'>La búqueda debe tener mas de "+limitFilterString+" caracteres.</span>");
                }                
                return false;
            } else {
                $("#filterString").removeClass("input-validation-error");
                $("#filterString").siblings("span").remove();
            }
        });*/
    });

</script>

<style>
    #KeywordsList,#txtkeywords,#ClearKeywordCriteria{
        margin-top:10px;
    }
</style>

<%= Html.Hidden("pageSize", Model.PageSize) %>
<%= Html.Hidden("showAll", Model.ShowAll) %>
<%= Html.Hidden("supervise", Model.Supervise) %>

    <table id="filterTable" <% if (!Model.ShowFullFilter) {%> class="grid dosfields"<%} else {%> class="grid"<%} %>>
        <tbody>
        <tr>
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Name")%></label></td>
            <td class="tcolumna2"><%= Html.TextBox("filterString") %></td>
            <td class="tcolumna1">
                <label for="state"><%= Html.Resource("Core, State")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("state", new SelectList(Model.States, "key", "value", Model.CurrentState))%>
            </td>
            <td class="tcolumna1"> <label for=""> <%= Html.Resource("Core, DateCreated")%></label></td>
                <td class="tcolumna2">
                    entre <%= Html.DateTimePicker("minimumCreationDate", Model.MinimumCreationDate)%>
                    y <%= Html.DateTimePicker("maximumCreationDate", Model.MaximumCreationDate)%>
             </td>
        </tr> 

        <tr class="trAdvancedFilter" <% if (!Model.ShowFullFilter) {%> style="display:none"<%} %>>             
            <td class="tcolumna1"><label for="roles"><%= Html.Resource("Core, AssignedTo") %></label></td>
            <td class="tcolumna2">
                <%=Html.RadioButton("selectedRoleType", SelectedRoleType.Role, Model.SelectedRoleType == SelectedRoleType.Role) %><%=Html.Resource("Core, Role") %>
                <%=Html.RadioButton("selectedRoleType", SelectedRoleType.UserRole, Model.SelectedRoleType == SelectedRoleType.UserRole)%><%=Html.Resource("Core, User") %>
                
                <% if (GlobalSettings.Current.HasOrganizations)
                    { %>
                        <%=Html.RadioButton("selectedRoleType", SelectedRoleType.OrganizationRole, Model.SelectedRoleType == SelectedRoleType.OrganizationRole)%><%=Html.Resource("Core, Organization")%>
                <% } %>
                &nbsp;&nbsp;
                <span id="roleSelect" style="display: <% if (Model.SelectedRoleType==SelectedRoleType.Role)
                                                         {%> block <% }else
                                                         {%>none<% }%>">
                    <%= Html.DropDownList("role", new SelectList(Model.Roles, "Id", "Name", Model.Role == null ? "" : Model.Role.Id.ToString()), Html.Resource("Core, AllRoles"))%>
                </span>
                <% if (GlobalSettings.Current.HasOrganizations)
                    { %>
                <span id="organizationSelect" style="display: <% if (Model.SelectedRoleType==SelectedRoleType.OrganizationRole)
                                                                 {%> block <% }else
                                                                 {%>none<% }%>">
                    <%= Html.TextBox("organizationFilter", Model.Organization, new { id = "organizationFilter" }) %>
                    <%= Html.Hidden("organization", "") %>
                </span>
                <% } %>

                <span id="userSelect" style="display: <% if (Model.SelectedRoleType==SelectedRoleType.UserRole)
                                                         {%> block <% }else
                                                         {%>none<% }%>">
                     <%=Html.ModalPopupWithUniqueResult<User, Guid>("hUsers", Url.Action("ShowPopupUsers", "Users", new { singleResult = true }),
                                                              Html.Resource("Core, Users"),
                                                              Model.User, "800", "450")%>
                </span>
               <span id="showIncludeUsers"style="display: <% if (Model.SelectedRoleType==SelectedRoleType.Role || Model.SelectedRoleType==SelectedRoleType.OrganizationRole)
                                                         {%> block <% }else
                                                         {%>none<% }%>">
                                                          <%= Html.CheckBox("includeUsers", Model.IncludeUsers) %> <label for="includeUsers"> Buscar en Usuarios</label></span>
                <% var url = HttpContext.Current.Request.Url.ToString();%>
                  <% if (url.ToLower().Contains("supervise=true"))
                      {%> 
                           <span id="SkipCurrentUser"><%= Html.CheckBox("SkipCurrentUser", Model.SkipCurrentUser) %> <label for="SkipCurrentUser"> <%=Html.Resource("Core, SkipCurrentUser") %></label></span>
                      <% } %>
               
            </td>
                  
            <td class="tcolumna1"><label for="sourceFilterString"><%= Html.Resource("Core, FilterTasksBySource")%></label></td>
            <td class="tcolumna2" style="margin:20px 0 0 0"><%= Html.TextBox("sourceFilterString", Model.SourceFilterString , new {style = "margin-top:20px;" }) %></td>

            <td class="tcolumna1"><label for="keyword"><%= Html.Resource("Document, Keywords")%></label></td>
                <td class="tcolumna2"> <% var ListOptions=TasksController.KeywordsList(); %>
                        <%=Html.DropDownList("KeywordsList", ListOptions,new { @class="form-control"})%>
                     <%= Html.ModalPopup<KeywordNetwork, Guid>("keywords", Url.Action("ShowKeywordsPopup", "KeywordsNetwork", new { entityTypeCode = ""}), Html.Resource("Document, Keywords"), Model.Keywords != null ? Model.Keywords : new List<KeywordNetwork>(), DialogTypeResult.Label)%>
                     <%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Show", "Keywords", new { }, new { id = "ClearKeywordCriteria" })%>
                  <%--  <%= Html.Label(Model.Item, "Keywords", Html.Resource("Document, Keywords")) %>
                     <%= Html.ModalPopup<KeywordNetwork, Guid>("keywords", Url.Action("ShowKeywordsPopup", "KeywordsNetwork", new { entityTypeCode = Model.Item.VersionLabel}), Html.Resource("Document, Keywords"), Model.Item.Keywords != null ? Model.Item.Keywords : new List<KeywordNetwork>(), DialogTypeResult.Label)%>
                        <%= Html.ValidationMessage("KeywordsNetwork") %>--%>
                </td>
            
        </tr>



        <tr class="trAdvancedFilter" <% if (!Model.ShowFullFilter) {%> style="display:none"<%} %>>
                    <td class="tcolumna1"><label for="author"><%= Html.Resource("Document, Author")%></label></td>
            <td class="tcolumna2">

            <%=Html.ModalPopupWithUniqueResult<User, Guid>("author", Url.Action("ShowPopupUsers", "Users", new { singleResult = true, labelName = "author" }),
                                                              Html.Resource("Core, Users"),
                                                              Model.Author, "800", "450")%></td>   

             <td class="tcolumna1"><label for="isExpired">Tareas vencidas</label></td>
            <td class="tcolumna2"><%= Html.CheckBox("isExpired", Model.IsExpired) %></td>
            
            
            <td class="tcolumna1"><label for="folderSourceFilterString"><%= Html.Resource("Core, FilterTasksByFolderSource")%></label></td>
            <td class="tcolumna2"><%= Html.TextBox("folderSourceFilterString", Model.FolderSourceFilterString)%></td>            
                                                 
        </tr>

           
            <tr class="trAdvancedFilter" <% if (!Model.ShowFullFilter) {%> style="display:none"<%} %>>
                    <td class="tcolumna1"><label for="supervisor"><%= Html.Resource("Core, SupervisorTo")%></label></td>
            <td class="tcolumna2">

            <%=Html.ModalPopupWithUniqueResult<User, Guid>("supervisor", Url.Action("ShowPopupUsers", "Users", new { singleResult = true, labelName = "supervisor" }),
                                                              Html.Resource("Core, Users"),
                                                              Model.Supervisor, "800", "450")%></td>   

                        
                                                 
        </tr>

             <tr class="trAdvancedFilter" <% if (!Model.ShowFullFilter) {%> style="display:none"<%} %>>
                
                </tr>
             

           <% if (Model.Categories.Count > 0)
           { %>
             <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display:none"<%} %>>
                <td class="tcolumna1"><label for="category"><%= Html.Resource("Core, Category")%></label></td>
                <td class="tcolumna2"><%= Html.DropDownList("category", new SelectList(Model.Categories, "Id", "Name.SingleString"), "Seleccione una categoría...")%></td>
             </tr>
          <%} %> 


       </tbody>
    </table>       
    
    
      

