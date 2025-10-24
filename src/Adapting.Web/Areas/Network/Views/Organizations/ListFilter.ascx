<%@ Import Namespace="Adapting.Network.Models.Membership" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<OrganizationsFilter>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<script type="text/javascript">
    $(document).ready(function () {
        //Esto xq cuando viene código en vez de guid no lo selecciona
        <% if (Model.OrganizationType != null)
           {%>
                document.getElementById("organizationType").value = "<%= Model.OrganizationType.Id.ToString()%>";
          <%}%>
    });

</script>


<%= Html.Hidden("pageSize", Model.PageSize) %>
<table id="filterTable" <% if(!Model.ShowFullFilter){%> class="grid dosfields" <%}else{%>
    class="grid" <%}%>>
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for="">
                    <%=Html.Resource("Core, Name") %>/<%= Html.Resource("Core, Code")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterString") %>
            </td>
            <td class="tcolumna1"><label for="state"><%= Html.Resource("Core, State")%></label></td>
            <td class="tcolumna2"><%= Html.DropDownList("state", Model.States) %></td>
            <% if (GlobalSettings.Current.HasOrganizationTypes)
               { %>
            <td class="tcolumna1">
                <label for="organizationType">
                    <%=Html.Resource("Core, OrganizationType")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.Hidden("defaultOrganizationType", Model.DefaultOrganizationType) %>
            <%
                   var attributes = new Dictionary<string, object>();
                   if(Model.DefaultOrganizationType)
                   {
                       attributes.Add("disabled", "disabled");
                       attributes.Add("class", "Except");
                   }
                    %>
                <%= Html.DropDownList("organizationType", new SelectList(Model.OrganizationTypes, "Id", "Name.SingleString", Model.OrganizationType != null? Model.OrganizationType.Id.ToString() : ""), Html.Resource("Core, Alltypes"), attributes)%>
            </td>
            <%} %>
        </tr>
        <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none"
            <%} %>>

            
            <% if(GlobalSettings.Current.HasOrganizationGroups)
               {%>
            <td class="tcolumna1">
                <label for="organizationGroup">
                    <%= Html.Resource("Core, OrganizationGroup") %>
                </label>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("organizationGroup",
                                                         new SelectList(Model.OrganizationGroups, "Id", "Name",
                                                                        Model.OrganizationGroup == null
                                                                            ? ""
                                                                            : Model.OrganizationGroup.Id.ToString()),
                                                         Html.Resource("Core, AllGroups")) %>
            </td><% } %>

                   <%--if (!Model.HideParentOrganization)
                   {--%>
            <%--   
            <td class="tcolumna1">
                <label for="organization">
                    <%=Html.Resource("Core, ParentOrganization")%></label>
            </td>
            <td class="tcolumna2">
              <%--  <%=Html.TreeDropDownList(Model.Organizations, x => x.Id, x => x.Name, "parentId",
                                                               Model.Parent == null ? "" : Model.Parent.Id.ToString(),
                                                               Html.Resource("Core, AllOrganizations"))%>--%>
                                                               <%-- Html.ModalPopup<Organization, Guid>("parentId", Url.Action("ShowPopupOrganizations", "Organizations", new { area = "Network", singleResult = true, labelName="parentId" }),
                    Html.Resource("Core, organizations"), Model.Parent!=null?new List<Organization>{ Model.Parent }:new List<Organization>())
            </td>--%>

            <%--
                   }--%>
        </tr>
    </tbody>
</table>

