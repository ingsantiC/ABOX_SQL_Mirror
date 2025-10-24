<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Mailing.Models.MailingFilter>" %>
<table class="grid">
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for="TCode">
                    <%= Html.Resource("Mailing, FilterString")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterString", Model.FilterString)%>
            </td>
            <td class="tcolumna1">
                <label for="DateCreated">
                    <%= Html.Resource("Core, StartDate")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DateTimePicker("InitDate", (Model.InitDate != null) ? Model.InitDate.Value.ToLocalTime() : Model.InitDate)%>
            </td>
            <td class="tcolumna1">
                <label for="DateCreated">
                    <%= Html.Resource("Core, EndDate")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DateTimePicker("EndDate", (Model.EndDate != null) ? Model.EndDate.Value.ToLocalTime() : Model.EndDate)%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <label for="Sent">
                    <%= Html.Resource("Mailing, Sent")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("IsSended", new SelectList(Model.SendOptions, "Key", "Value", Model.SendedValue))%>
            </td>
            <td class="tcolumna1">
                <label for="DateCreated">
                    <%= Html.Resource("Mailing, InitSendDate")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DateTimePicker("InitSendDate", Model.InitSendDate)%>
            </td>
            <td class="tcolumna1">
                <label for="DateCreated">
                    <%= Html.Resource("Mailing, EndSendDate")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DateTimePicker("EndSendDate", Model.EndSendDate)%>
            </td>
        </tr>
    </tbody>
</table>
