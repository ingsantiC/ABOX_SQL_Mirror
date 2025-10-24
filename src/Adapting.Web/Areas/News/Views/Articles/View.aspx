<%@ Import Namespace="Adapting.News" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.News.Domain" %>
<%@ Import Namespace="Adapting.Core.Contents" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleFormViewModel>" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper"
    runat="server">
    <% Html.RenderPartial("News", "ArticleHeader", Model.Item); %>
</asp:Content>
<asp:Content ID="ContentViewArticle" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.Include().Scripts(new[] { "jquery.validate.js", "workflow-tooltip.js", "TabFunctions.js","CommentsFunctions.js" }).Join().Compress().Render()%>

    <%=Html.EntityTabs(Model.Item.EntityType, Model.Item, false, "BasicData", "Metadata", "SeoData")%>
    <%
        if (!Model.IsNew())
        {%>
    <%=Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%= Html.Hidden("id", Model.Id) %>
    <%
        }%>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("News, ArticleType")%>:
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImage(Model.Item.EntityType.Image, FileRepository.ImageTypeRepository, Model.Item.EntityType.Name.SingleString, new Guid(ArticleType.DefaultArticleTypeImageId)) %>
                    <%=Model.Item.EntityType.Name.SingleString%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("News, Alias")%>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Code%> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("News, Category")%>
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Category.Title.SingleString%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("News, Title")%>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Title.SingleString%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("News, Subtitle")%>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Summary.SingleString%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Image")%>:
                </td>
                <td class="tcolumna2">
                    <%if (Model.Item.Image != null)
                        {%>
                            <%=Html.Image(Model.Item.Image.Id, NewsModule.ArticleImagesRepository)
                                          .Titled(Model.Item.Code)
                                          .MaxDimensions(200).Render()%>
                    <%}%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("News, Publishdate") %>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.PublishDate== null ? string.Empty : Model.Item.PublishDate.Value.ToLocalTime().ToShortDateString()%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("News, Expirationdate")%>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.ExpirationDate == null ? string.Empty : Model.Item.ExpirationDate.Value.ToLocalTime().ToShortDateString()%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Body", Html.Resource("News, ArticleBody"))%>:
                </td>
                <td class="tcolumna2">
                    <%= HttpUtility.HtmlDecode(Model.Item.Body.SingleString) %>
                </td>
            </tr>
        </table>
        <%=Html.CustomFeaturedFields(Model.Item.EntityType, Model.Item, false)%>
    </div>
    <% // Mostramos los campos variables %>
    <%= Html.DrawEntityFields(Model.Item, false)%>
    <% Html.RenderPartial("ViewActions", Model); %>
    
    <% if (GlobalSettings.Current.HasUserComments)
       {%>
        <br />
        <% if(Model.Item != null) { %>
            <%=Html.DrawCommentList(Url, User, Model.Item)%>
        <% } %>
    <% } %>
   
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
