<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleTypeFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.News" %>
<%@ Import Namespace="Adapting.News.Domain" %>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="tabgrande selected"><%=Html.Resource("Core, BasicData")%></a></li></ul>
    </div>    
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    
    <div id="tabBasicData" class="tab-content">    
        <table class="grid">
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Code") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Code %></td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width:100px"><%= Html.Resource("Core, Name") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Name.SingleString %></td>
            </tr>
             <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner)) {%>
             <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, protected") %>:</td>
                <td class="tcolumna2"><%= Model.Item.IsProtected ? Html.Resource("Core, yes") : Html.Resource("Core, no") %></td>
             </tr>
            <% } %>
             <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, state")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.IsLocked ? Html.Resource("Document, Locked") : Html.Resource("Document, Unlocked") %>
                </td>
            </tr> 
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, Icon")%>:
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImage(Model.Item.Image, FileRepository.ImageTypeRepository, Model.Item.Name.SingleString, new Guid(ArticleType.DefaultArticleTypeImageId)) %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("News, Template")%>:</td>
                <td class="tcolumna2"><%=(Model.Item.Template == null ? string.Format("{0} ({1})",Html.Resource("Core, Inherit"),Model.ShowTemplate) : Model.Item.Template.Name)%> </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("News, Template")%>&nbsp;<%=Html.Resource("Core, ListSummary")%>:</td>
                <td class="tcolumna2"><%=(Model.Item.ListSummaryTemplate == null ? string.Format("{0} ({1})",Html.Resource("Core, Inherit"),Model.ShowListSummaryTemplate) : Model.Item.ListSummaryTemplate.Name)%> </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("News, Template")%>&nbsp;<%=Html.Resource("Core, MailingSummary")%>:</td>
                <td class="tcolumna2"><%=(Model.Item.MailingSummaryTemplate == null ? string.Format("{0} ({1})",Html.Resource("Core, Inherit"),Model.ShowMailingSummaryTemplate) : Model.Item.MailingSummaryTemplate.Name)%> </td>
            </tr>
            <% if (NewsSettings.Current.HasArticleWorkflow){ %>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Workflow") %>:</td>
                <td class="tcolumna2">
                     <% if (Model.Item.AssociatedWorkflow != null && Model.Item.AssociatedWorkflow.WorkflowFile != null)
                        { %>
                            <%=Html.ActionLink(Model.Item.AssociatedWorkflow.WorkflowFile.Name, "Show", "Workflow", new { area = "Network", Id = Model.Item.AssociatedWorkflow.Id }, new { })%>
                     <% } else { %>
                            <%= Html.Resource("Workflow, NoWorkflow")%>
                     <% } %>
                 </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Description") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Description %></td>
            </tr>
        </table>
    </div>
    <br />
    
    <% Html.RenderPartial("ViewActions", Model); %>
    
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
