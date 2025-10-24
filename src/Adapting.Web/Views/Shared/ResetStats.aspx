<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Portal.StatsResetViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<asp:Content ID="Content2" ContentPlaceHolderID="Head" runat="server">
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <% using (Html.BeginForm("DeleteStats", ViewContext.RouteData.GetRequiredString("controller"), new { id = Model.User != null ? Model.User.Id.ToString() : string.Empty}, FormMethod.Post, new { id = "form" }))
       { %>
        <table class="grid">
            <tbody>
                <tr>
                    <td class="tcolumna1">
                        <label for="filterString">
                            <%=Html.Resource("Core, StartDate")%>: </label>
                    </td>
                    <td class="tcolumna2">
                        <%= Html.DateTimePicker("startDate",Model.StartDate, new { size = "8" })%>
                        <%= Html.ValidationMessage("startDate")%>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1">
                        <label for="filterString">
                            <%=Html.Resource("Core, EndDate") %>: </label>
                    </td>
                    <td class="tcolumna2">
                        <%= Html.DateTimePicker("endDate",Model.EndDate, new { size = "8" })%>
                        <%= Html.Resource("Core, ResetWarning")%>
                        <%= Html.ValidationMessage("endDate")%>
                    </td>
                </tr>
            </tbody>
        </table>

        <br/>
        
        <%= Html.SubmitButton("resetStats",Html.Resource("Core, ResetStats")) %>

        <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", ViewContext.RouteData.GetRequiredString("controller"), new { id = Model.User != null ? Model.User.Id.ToString() : string.Empty }, string.Empty)%>
    <%}%>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
