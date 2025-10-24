<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Network.Web.Models.Membership" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<UserFormViewModel>" %>

<asp:content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<script type="text/javascript">

    function ChangeUserType() {

        if (confirm('<%=Html.Resource("Messages, AreYouSureChangeUserType") %>')) {
            $("#form").submit();
        }
    }  
</script>
    <div id="Previsualizar">
        <a href="#" class="vermas">
            <%=Html.Resource("Core,Preview") %></a>
    </div>
    <%
        using (Html.BeginForm("ChangeUserType", "Users", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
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
            <% if (GlobalSettings.Current.HasUserTypes)
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, CurrentUserType") %>
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.UserType.Name.SingleString %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, ChangeUserTypeTo") %>
                </td>
                <td class="tcolumna2">
                    <% if (Model.Item.UserType != null)
                       { %>
                    <%= Html.DropDownList("userType",
                                                   new SelectList(Model.UserTypes, "Id", "Name.SingleString", Model.Item.UserType == null ? "" : Model.Item.UserType.Id.ToString()), "Tipo genérico",
                                                null)%>
                    <%= Html.ValidationMessage("userType")%>
                    <% }%>
                </td>
            </tr>
            <% }
               else
               { %>
            <%= Html.Hidden("userType", Model.UserTypes.ToList()[0].Id) %>
            <% } %>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("accept",Html.Resource("Core, Accept")) %>
        <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
        <%= Html.Hidden("selectedTab", Model.SelectedTab)%>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveButton", Html.Resource("Core, ChangeUserType"), HtmlButtonType.Button, "javaScript:ChangeUserType();")%>
        <%= Html.ActionLink(Html.Resource("Core, Cancel"),"Show","Users",new{Id=Model.Item.Id},null)%>
    </div>
    <%} %>
</asp:content>
