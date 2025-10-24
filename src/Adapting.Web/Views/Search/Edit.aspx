<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<SearchFormViewModel>" %>

<asp:Content ContentPlaceHolderID="MainContent" ID="EditSearchContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"))%>
     <%= Html.AddScript(Url.Content("~/Content/Javascript/PopupLib.js"))%>
     <%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.common.search.listutils.js"))%>
    <%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.extensions.fields.contactDataBaseLink.js")) %>
    <%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.extensions.fields.contactDataBaseLinkDefinitionAutocomplete.js")) %>

    <script type="text/javascript">
        $(document).ready(function () {

            $("#entity").change(function () {
                var module = $("#actualModule").val();

                window.location.href = AppConfig.baseUrl + "Search/AdvancedSearch?entity=" + $(this).val() + "&module=" + module;
            });

            $("#modifyCriterias").click(function() {
                $("#Busquedaavanzada").show();
                $(this).hide();
                $("#SaveSearchButton").hide();
                $("#EditSearchButton").hide();
                return false;
            });

            $(".updateInput").change(function () {
                $("#update").val("true");
                $("#form").submit();
            });

           
            if (document.getElementById("entity").value == "basecontact") {
                $("#selectBaseContacts").removeAttr("Hidden");
            }
            
        });

        function NewSearchEntries() {
            $("#SearchEntriesForm").submit();
        }

        function NewSearch() {
            var url = '<%=Url.Action("New","SavedSearches",new{area="Network"}) %>';
            $("#form").attr("action", url);
            $("#form").submit();
        }

        function EditSearch(id) {
           var url = '<%=Url.Action("Edit","SavedSearches") %>';
           window.location.href = url + "/" + id;
        }
    </script>
   
    <%
        using (Html.BeginForm("AdvancedSearch", "Search", FormMethod.Post, new { Id = "form" }))
        {%>
    <%= Html.Hidden("actualModule", Model.Module == null ? "Network" : Model.Module.Name)%>
    <%=Html.Hidden("update","false")%>
    <div>
        <%if (Model.SavedSearch != null){%>
        <table style="margin-left: 0px;">
        <tr>
            <td><h2><%= string.Format("{0} ({1})",Model.SavedSearch.Name,Model.SavedSearch.Code) %></h2></td>
        </tr>
        <tr>
            <td><strong><%=Html.Resource("Core, Category") %>:</strong> <%= Model.SavedSearch.SavedSearchCategory != null 
                ? Model.SavedSearch.SavedSearchCategory.Name.SingleString : "" %></td>
        </tr>
    </table>
        <% } %>
    </div>
    <div id="Busquedaavanzada" style="display: <%=(Model.Query != null && !Model.UpdateForm && ViewData.ModelState.IsValid && (Model.SavedSearch == null || Model.hideEditSearch))?"none;":"block;" %>">
        <p>
            <%=Html.Resource("Core, Search")%>
            <%=Html.DropDownList("entity", new SelectList(Model.entities, "Key", "Value", Model.EntityName))%>
            <select id="selectBaseContacts" name="selectBaseContacts" Hidden>
                <option value="EspContact"> <%=Html.Resource("Core, EspContact")%> </option>
                <option value="EstateContact"> <%=Html.Resource("Core, EstateContact")%> </option>
                <option value="BusinessContact"> <%=Html.Resource("Core, BusinessContact")%> </option>
                <option value="UserContact"> <%=Html.Resource("Core, UserContact")%> </option>
            </select>
            <%=Html.Resource("Core, ThatHave")%>
            <%=Html.DropDownList("operator", new SelectList(Model.Operators, "Key", "Value", Model.Operator))%>
            <%=Html.Resource("Core, FollowingCriterias")%>:
                        <%=Html.Resource("Core, CountLuceneOrAbox")%>
            <%= Html.CheckBox("CountLuceneOrAbox", Model.CountLuceneOrAbox) %>
        </p>

        <%Html.RenderPartial("CriteriaTable", Model); %>
       
       <input type="submit" value="Buscar" id="Buscar" name="Buscar" />
        <%
            if (Model.SavedSearch == null || !Model.CanEditSavedSearch)
            {%>
                <% if (Model.CanCreateSavedSearch)
                    {%>
                        <%=Html.Button("NewSearchButton", Html.Resource("Core, NewSearch"), HtmlButtonType.Button, "javaScript:NewSearch()", new { Id = "NewSearchButton" })%>
                  <%} %>
        <%}
            else
            {%>
        <%=Html.Button("EditSearchButton", Html.Resource("Core, EditSearch"), HtmlButtonType.Button, string.Format("javaScript:window.location.href = '{0}';",Url.Action("Edit","SavedSearches",new{Id=Model.SavedSearch.Id},null)), new { Id = "FormEditSearchButton" })%>
        <% }  %>      
        
    </div>
    <%} %>
    <%
        if (Model.ResultModel != null)
        {%>
    
    <div id="Criteriosbusqueda">
        <%= Html.Resource("Core, SearchedFor") %>:
        <%= Model.GetQueryString(Html) %>
        <%
            if (Model.SavedSearch == null || !Model.CanEditSavedSearch)
            {%>
                <%if (Model.CanCreateSavedSearch) {%> 
                    <%=Html.Button("NewSearchButton", Html.Resource("Core, SaveSearch"), HtmlButtonType.Button, "javaScript:NewSearch()", new { Id = "SaveSearchButton" })%>
            <%} %> 
        <%= Html.ActionLink(Html.Resource("Core, ModifySearch"), "AdvancedSearch", "Search", new { }, new { Class = "vermas",Id="modifyCriterias" })%>
        <%}
            else
            {%>
        <%--<%=Html.Button("EditSearchButton", Html.Resource("Core, EditSearch"), HtmlButtonType.Button, string.Format("javaScript:window.location.href = '{0}';",Url.Action("Edit","SavedSearches",new{Id=Model.SavedSearch.Id},null)), new { Id = "EditSearchButton" })%>--%>
        <% }
        %>
        
    </div>
    <%
        Html.RenderPartial(Model.ResultModel.ResultViewName, Model.ResultModel);%>
    <% }
        
    %>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
