<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Mailing.Models.MailingFormViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Mailing" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Mailing.Helpers" %>

<asp:Content ContentPlaceHolderID="Head" ID="HeadMailingViewContent" runat="server">
</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" ID="MailingViewContent" runat="server">
    <%= Html.Include().Scripts(new[] { "ui.tabs.js", "EditFunctions.js", "PopupLib.js", "TabFunctions.js", "ListFunctions.js" }).Join().Compress().Render()%>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected" onclick="ShowTab('tabBasicData');return false;">
                <%=Html.Resource("Core, BasicData")%></a> </li>
            <li><a href="#tabMailList" id="atabMailList" onclick="ShowTab('tabMailList');return false;">
                <%=Html.Resource("Mailing, MailList")%></a> </li>
            <%
                if (Model.Item.IsSended)
                {%>
            <li><a href="#tabMailList" id="atabMailListResult" onclick="ShowTab('tabMailListResult');return false;">
                <%=Html.Resource("Mailing, MailListResult")%></a> </li>
            <%} %>
        </ul>
    </div>
    <div id="tabBasicData" class="tab-content visible_tabcontent">
        <table class="grid">
            <tr>
                <td class="tcolumna1" style="width: 120px">
                    <%= Html.Resource("Core, Name") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Name%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, Code") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Code%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Mailing, SenderName")%>
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.SenderName %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Mailing, SenderEmail")%>
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.SenderEmail %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Mailing, Sent") %>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.IsSended?Html.Resource("Core, Yes"):Html.Resource("Core, No")%>
                </td>
            </tr>
            <%if (Model.Item.IsSended && Model.Item.SendDate.HasValue)
              {%>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Mailing, SendDate") %>:
                </td>
                <td class="tcolumna2">
                    <%=Html.ParseDate(Model.Item.SendDate.Value.ToLocalTime()) %>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%= Html.Resource("Mailing, Subject")%>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Subject%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Message")%>
                </td>
                <td class="tcolumna2">
                    <%=HttpUtility.HtmlDecode(Model.Item.Body)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Mailing, AttachFile")%>
                </td>
                <td class="tcolumna2">
                    <%        
                        if (Model.Item.AttachFile != null)
                        {%>
                    <span id="templateFile">
                        <%=Html.FileImageActionLink(Model.Item.AttachFile, "GetFile", "File", new { id = Model.Item.AttachFile.Id, repository = MailingModule.MailingRepository, area = "Network" })%>
                        <%= Html.ActionLink(Model.Item.AttachFile.Name, "GetFile", "File", new { id = Model.Item.AttachFile.Id, repository = MailingModule.MailingRepository, area = "Network" }, new { })%>
                    </span>
                    <%} %>
                </td>
            </tr>
            <% if (Model.Item.IsSended)
               {%>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Email")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ActionLink(Model.Item.Name, "ShowSentHtml", "Mailings", new { id = Model.Item.Id }, new { area = "Mailing" })%>
                </td>
            </tr>
            <%} %>

            <% if (Model.Item.Errors)
               {%>
                                  <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Mailing, ErrorsReport")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ActionLink(Model.Item.Name, "ShowErrorsReport", "Mailings", new { id = Model.Item.Id }, new { area = "Mailing" })%>
                </td>
            </tr>
               <%} %>
        </table>
    </div>
    <div id="tabMailList" class="tab-content hidden_tabcontent">
        <table class="grid">
            <%if (Model.Item.MailList != null)
              {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Users") %>
                </td>
                <td class="tcolumna2">
                    <%if (Model.Item.MailList.Users != null)
                      {%>
                    <ul>
                        <%
                        
                          foreach (var user in Model.Item.MailList.Users)
                          {%>
                        <li>
                            <%=user.FullName %></li>
                        <%}
                        %>
                    </ul>
                    <%} %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Contacts") %>
                </td>
                <td class="tcolumna2">
                    <%if (Model.Item.MailList.Contacts != null)
                      {%>
                    <ul>
                        <%
                        
                          foreach (var contact in Model.Item.MailList.Contacts)
                          {%>
                        <li>
                            <%=contact.FirstName%>&nbsp;<%=contact.LastName %></li>
                        <%}
                        %>
                    </ul>
                    <%} %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, UserTypes") %>
                </td>
                <td class="tcolumna2">
                    <%if (Model.Item.MailList.UserTypes != null)
                      {%>
                    <ul>
                        <%
                        
                          foreach (var userType in Model.Item.MailList.UserTypes)
                          {%>
                        <li>
                            <%=userType.Name.SingleString %></li>
                        <%}
                        %>
                    </ul>
                    <%} %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Roles") %>
                </td>
                <td class="tcolumna2">
                    <%if (Model.Item.MailList.Roles != null)
                      {%>
                    <ul>
                        <%
                        
                          foreach (var role in Model.Item.MailList.Roles)
                          {%>
                        <li>
                            <%=role.Name %></li>
                        <%}
                        %>
                    </ul>
                    <%} %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Organizations") %>
                </td>
                <td class="tcolumna2">
                    <%if (Model.Item.MailList.Organizations != null)
                      {%>
                    <ul>
                        <%
                        
                          foreach (var organization in Model.Item.MailList.Organizations)
                          {%>
                        <li>
                            <%=organization.Name %></li>
                        <%}
                        %>
                    </ul>
                    <%} %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Mailing, NotRegisteredUsers") %>
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.MailList.NotRegisteredMails!=null?Model.Item.MailList.NotRegisteredMails.ToString():string.Empty%>
                </td>
            </tr>
            <%}
              else
              {%>
            No tiene Listado de correos relacionada
            <%} %>
        </table>
    </div>
    <%if (Model.Item.IsSended)
      {%>
    <div id="tabMailListResult" class="tab-content hidden_tabcontent">
        <div id="Criteriospermisos" style="margin-left: 15px; padding-left: 15px;">
            <%=Html.Resource("Mailing, MailListResultMessage", Url.Action("SelectContents", "ContentsCollector", new { Area = "Network", confirmationAction = "ConfirmContentsCollector", sourceAction = "ShowContents", sourceArea = "Mailing", sourceController = "Mailings", sourceContent = Model.Id, TargetUrl = Url.Action("Explore", "Browser", new { Area = "Document" }) }))%>
        </div>
        <%= Html.Hidden("addressesorderBy", !string.IsNullOrEmpty(Model.AddressesListInfo.SortColumn) ? string.Format("{0},{1}", Model.AddressesListInfo.SortColumn, Model.AddressesListInfo.SortAscending.ToString().ToLower()) : "")%>
        <div id="addressesListContent">
            <div class="listadoentabs">
                <%=Html.ExtendedPager(Model.SentAddresses != null ? Model.SentAddresses.AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize) : new List<SentMailInfo>().AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize), "Address", true, false, "addresses")%>
                <%
          Html.Grid(Model.SentAddresses != null ? Model.SentAddresses.AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize) : new List<SentMailInfo>().AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize))
             .Columns(column =>
                      {
                          column.For(p => p.Address.Address).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Email"), "Address", "addresses"));
                          column.For(p => p.Address.Name).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name", "addresses"));
                          column.For(p => p.Sent ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/error.png", Html.Resource("Core, No"))).Encode(false).Named(Html.OrderbyLink(Html.Resource("Mailing, Sent"), "Sent", "addresses")).HeaderAttributes(new Hash(Class => "tcolumnamed", scope => "col"));

                      })
             .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Users").ToLower())))
             .Render();
                %>
                <%=Html.ExtendedPager(Model.SentAddresses != null && Model.SentAddresses != null ? Model.SentAddresses.AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize) : new List<SentMailInfo>().AsPagination(Model.AddressesListInfo.Page, Model.AddressesListInfo.PageSize), "Address", true, false, "addresses")%>
            </div>
        </div>
    </div>
    <%} %>
    <% Html.RenderPartial("ViewActions", Model); %>
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
