<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.News.Controllers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.News.Domain" %>
<%@ Import Namespace="Adapting.News" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<asp:Content ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "SwfUploadFunctions.js", "EditFunctions.js", "PopupLib.js", "ListFunctions.js", "ListElementsFunctions.js", "jquery.tooltip.min.js", "TabFunctions.js", "GalleryFunctions.js", "DownloadsFunctions.js" }).Join().Compress().Render()%>
   
    <script src="<%= Url.Content("~/Content/swfupload/js/handlers.js") %>" type="text/javascript"></script>
    <script src="<%= Url.Content("~/Content/swfupload/js/swfupload.js") %>" type="text/javascript"></script>

     <script type="text/javascript">
         function Send() {
             document.getElementById("hasEvent").value = 'true';
             var url = '<%=Url.Action("New","Events",new {itemId=Model.Item.Id}) %>';
             $("#actionToRedirect").val(url);
             $("#form").submit();
         }

         function SaveAndPreview() {
             $("#Preview").val(true);
         }

         $(document).ready(function () {

             $("#localizationtabs").tabs();

         });
    </script>
</asp:Content>

<asp:Content ID="ContentEditNewsHeader" ContentPlaceHolderID="LocationWrapper" runat="server">
    <% Html.RenderPartial("News", "ArticleHeader", Model.Item); %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("Save", "Articles", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {%>
    
    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("Preview",false) %>   
    <%= Html.Hidden("SiteViewUrl", Model.SiteViewUrl)   %>
    <%=Html.Hidden("selectedhtmlAreaTab")%>
    
    <%= Html.EntityTabs(Model.Item.EntityType, Model.Item, true, "BasicData", "Metadata", "SeoData")%>
    <% if (!Model.IsNew())
       { %>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%} %>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <% if (NewsSettings.Current.HasArticleTypes)
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "ArticleType", Html.Resource("News, ArticleType"))%>
                </td>
                <td class="tcolumna2">
                    <% if (Model.Item.EntityType == null)
                       { %>
                    <%= Html.DropDownList("articleType",
                                                                                      new SelectList(Model.ArticleTypes, "Id", "Name.SingleString", Model.Item.EntityType == null ? "" : Model.Item.EntityType.Id.ToString()), Html.Resource("Core, SelectEntity", Html.Resource("Core, Type").ToLower()),
                                                        new { onchange = string.Format("ChangeType(this.id,'{0}');", Url.Action("SelectArticleType")) })%>
                    <%= Html.ValidationMessage("articleType")%>
                    <% }
                       else
                       { %>
                    <%= Html.ShowImage(Model.Item.EntityType.Image, FileRepository.ImageTypeRepository, Model.Item.EntityType.Name.SingleString, new Guid(ArticleType.DefaultArticleTypeImageId)) %>
                    <%= Model.Item.EntityType.Name.SingleString %>
                    <%= Html.Hidden("articleType", Model.Item.EntityType.Id)%>
                    <% } %>
                </td>
            </tr>
            <% }
               else
               { %>
            <%= Html.Hidden("articleType", Model.ArticleTypes[0].Id)%>
            <% } %>
            <% if (Model.Item.EntityType != null)
               {%>
            <% if (!Model.IsNew())
               { %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Alias", Html.Resource("News, Alias"))%>:
                </td>
                <td class="tcolumna2">
                    <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "Articles", new { oldCode = Model.Item.Code ?? "" }),new {size=70})%>
                    <%=Html.ValidationMessage("code")%>
                </td>
            </tr>
            <% }
               else
               { %>
            <%=Html.Hidden("code", "ProvisionalCodeArticle")%>
            <%  }%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Categories, "Name", Html.Resource("News, Category"))%>
                    *
                </td>
                <td class="tcolumna2">
                    <%=Html.DropDownList("category",new SelectList(Model.Categories,"Id","Name",Model.Item.Category !=null? Model.Item.Category.Id.ToString(): string.Empty),"Seleccione una categoría") %>
                    <br />
                    <%=Html.ValidationMessage("category")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Title", Html.Resource("Core, Name"))%>:
                </td>
                <td class="tcolumna2">
                    <%
                   Html.RenderAction("CreateLocalizationPopup", "Dialogs",
                                     new
                                         {
                                             area = "Network",
                                             labelName = "title",
                                             value = Model.Item.Title ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                                             cultures = Model.Cultures,
                                             hideOtherCultures = false
                                         });%>
                    <br />
                    <%=Html.ValidationMessage("title")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Summary", Html.Resource("News, Subtitle"))%>:
                </td>
                <td class="tcolumna2">
                    <%
                   Html.RenderAction("CreateLocalizationPopup", "Dialogs",
                                     new
                                         {
                                             area = "Network",
                                             labelName = "summary",
                                             value = Model.Item.Summary ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                                             cultures = Model.Cultures,
                                             hideOtherCultures = false
                                         });%>
                    <br />
                    <%=Html.ValidationMessage("summary")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Image", Html.Resource("Core, Image"))%>
                </td>
                <td class="tcolumna2">
                    <% if (Model.Item.Image != null)
                       {%>
                    <%=Html.ShowImageWithDeleteLink(Model.Item.Image.Id, NewsModule.ArticleImagesRepository,
                                                           "Articles", "DeleteArticleImage", Model.Item.Id.ToString(),
                                                           " " + Html.Resource("Core, DeletePhoto"), Model.Item.Code,
                                                           "News",
                                                           string.Empty)%>
                    <%}%>
                    <input type="file" id="image" name="image" value="<%=Model.Item.Image%>" />
                    (Máx. 300 kb)
                    <%=Html.ValidationMessage("image")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "PublishDate", Html.Resource("News, Publishdate"))%>:
                </td>
                <td class="tcolumna2">
                    <%=Html.DateTimePicker("publishDate",
                                              Model.Item.PublishDate == DateTime.MinValue
                                                  ? DateTime.Now.ToLocalTime()
                                                  : Model.Item.PublishDate.Value, new {size = "18"})%>
                    <%=Html.ValidationMessage("publishDate")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "ExpirationDate", Html.Resource("News, Expirationdate"))%>:
                </td>
                <td class="tcolumna2">
                    <%=Html.DateTimePicker("expirationDate",
                                              Model.Item.ExpirationDate == DateTime.MinValue
                                                  ? DateTime.Now.ToLocalTime()
                                                  : Model.Item.ExpirationDate.Value, new {size = "18"})%>
                    <%=Html.ValidationMessage("expirationDate")%>
                </td>
            </tr>
            <% if (NewsSettings.Current.HasArticleWorkflow && Model.IsNew() && Model.InitialStates.Count() > 0)
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, State") %>:
                </td>
                <td>
                    <% if (Model.InitialStates.Count() == 1)
                       {%>
                    <%= Model.InitialStates.ToList()[0].Text %>
                    <%= Html.Hidden("state", Model.InitialStates.ToList()[0].Value)%>
                    <%}
                       else
                       {%>
                    <%=Html.DropDownList("state", Model.InitialStates)%>
                    <%}%>
                </td>
            </tr>
            <%} %>
            <tr>
                <td colspan="2" class="tcolumna2">
                   <strong> <%=Html.Label(Model.Item, "Body", Html.Resource("News, ArticleBody"))%>
                    :</strong>
                </td></tr>
               <tr> <td colspan="2" class="tcolumna2">
                    <%=Html.LocalizedContent("body", Model.Item.Body, GlobalSettings.Current.AvailableCultures,true, true)%>
                    <%=Html.ValidationMessage("body")%>
                </td>
            </tr>
            <%}%>
        </table>
    </div>
    <% // Mostramos los campos variables %>
    <%= Html.DrawEntityFields(Model.Item, true)%>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
         <% if (Model.Item.EntityType != null)
               {%>
        
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List")))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%= Html.ActionLink<ArticlesController>(x => x.List(null),"Cancelar") %>
        
        <br/>
        <br/>
        
        
            <%= Html.Resource("Core, SaveAndPreview") %>
            <%=Html.DropDownList("siteView", new SelectList(Model.SiteViews, "Id", "Name", Model.SiteView))%>
            <%=Html.Button("saveAndViewButton", Html.Resource("Core, Accept"), HtmlButtonType.Submit, "javaScript:SaveAndPreview();", new { id = "saveAndViewButton", Class = "saveAndViewButton" })%>
        
        <%}%>
        
         <%if (Model.Preview && ViewData.ModelState.IsValid)
         {%>
            <script type="text/javascript">
                $(document).ready(function () {
                    window.open($("#SiteViewUrl").val());
                });
            </script>
         <%}%>

    </div>
    <%= Html.Hidden("hasEvent", false) %>
    <%} %>

    <div id="PopupGallery" title="Seleccione una imagen">
    </div>

    <div id="PopupDowloads" title="Seleccione un fichero">
    </div>

</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
