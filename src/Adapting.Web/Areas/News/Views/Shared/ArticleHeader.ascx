<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.News.Domain.Article>" %>

<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.News" %>



<div id="Datosdocumento">
    <div id="imagendocumento">
         <% if (Model.Image != null)
            {%>
         <%=Html.Image(Model.Image.Id, NewsModule.ArticleImagesRepository)
                                      .Titled(Model.Code)
                                      .MaxDimensions(200).Render()%>
                        <%
            }%>
    </div>
    <div id="datodocumento1">
        <%= Model.Title != null ? Model.Title.ToString(Thread.CurrentThread.CurrentCulture.Name) : ""%>
        <%if (Model.IsArchived)
          { %>
        <%= Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("News, ArchivedNews"))%>
        <%} %>
    </div>
    <div id="datodocumento2">
        <%= Model.Code%>           
    </div>
    <div id="datodocumento3">
        <ul>           
            <% if (NewsSettings.Current.HasArticleWorkflow && !string.IsNullOrEmpty(Model.WorkflowState))
               { %>
            <li><strong>
                <%= Html.Resource("Workflow, " + Model.WorkflowState).SanitizeWorkflow() %></strong>
                <%= Html.ParseDate(Model.WorkflowStateDate.ToLocalTime())%></li>
                <%= Html.Hidden("workflowTooltipText", Model.WorkflowName)%>
                <%= Html.Hidden("workflowGroupTag", Html.Resource("Document, WorkflowBoxTitle"))%>
            <%} %>
        </ul>
    </div>
</div>

