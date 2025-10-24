<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.OrganizationsHistoryFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="System.Globalization" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models.Portal" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript("~/Content/Javascript/TabFunctions.js")%>
</asp:Content>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">

    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>

    <div id="tabBasicData" class="tab-content">
     <%
        using (Html.BeginForm("Edit", "Users", FormMethod.Get, new { Id = "form", name = "form" }))
        {%>
            <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
            <% if (Model.Events.Count() > 0){ %>
                    <% Html.RenderPartial("StaticContentEventLog", new EventLogListViewModel { Username = "", Title = "", Items = Model.Events }); %>
            <%}
            else
            { %>
                <p> &nbsp;<%= Html.Resource("Document, HistoricEmpty") %></p>
                <%} %>

    <%} %>
    </div>

    <%= Html.CustomFields(Model.Item.OrganizationType, Model.Item.Content, false) %>
    <% Html.RenderPartial("ViewActions", Model); %>
    
    <script type="text/javascript">
        document.getElementById('atabMetadata').setAttribute('onclick', "ShowTab('tabMetadata');return false;");
    </script>

</asp:Content>



<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="Content1" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>

