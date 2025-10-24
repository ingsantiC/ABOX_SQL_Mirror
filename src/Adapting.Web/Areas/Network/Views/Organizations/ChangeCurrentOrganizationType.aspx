<%@ Import Namespace="Adapting.Core.Web.Settings" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.OrganizationFormViewModel>" %>

<asp:content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<script type="text/javascript">

    function ChangeCurrentOrganizationType() {

        if (confirm('<%=Html.Resource("Messages, AreYouSureChangeEntity", new object[] { Html.Resource("Core, OrganizationType").ToLower() }) %>')) {
            $("#form").submit();
        }
    }  
</script>
    <div id="Previsualizar">
        <a href="#" class="vermas">
            <%=Html.Resource("Core,Preview") %></a>
    </div>
    <%
        using (Html.BeginForm("ChangeCurrentOrganizationType", "Organizations", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
    %>
    <%= Html.HiddenFor(x => x.Id)%>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <% if (GlobalSettings.Current.HasOrganizationTypes)
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, CurrentOrganizationType") %>
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.OrganizationType.Name.SingleString %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, ChangeEntityTo",new object[]{Html.Resource("Core, OrganizationType").ToLower(),""}) %>
                </td>
                <td class="tcolumna2">
                    <% if (Model.Item.OrganizationType!= null)
                       { %>
                    <%= Html.DropDownList("organizationType",
                                           new SelectList(Model.OrganizationTypes, "Id", "Name.SingleString",Model.Item.OrganizationType.Id.ToString()), Html.Resource("Core, SelectEntity", Html.Resource("Core, Type").ToLower()),
                                                null)%>
                    <%= Html.ValidationMessage("organizationType")%>
                    <% }%>
                </td>
            </tr>
            <% }
               else
               { %>
            <%= Html.Hidden("organizationType", Model.OrganizationTypes.ToList()[0].Id) %>
            <% } %>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("accept",Html.Resource("Core, Accept")) %>
        <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
        <%= Html.Hidden("selectedTab", Model.SelectedTab)%>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveButton", Html.Resource("Core, ChangeEntity", new object[] { Html.Resource("Core, OrganizationType").ToLower() }),
                                HtmlButtonType.Button, "javaScript:ChangeCurrentOrganizationType();")%>
        <%= Html.ActionLink(Html.Resource("Core, Cancel"),"Show","Organizations",new{Id=Model.Item.Id},null)%>
    </div>
    <%} %>
</asp:content>
