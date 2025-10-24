<%@ Import Namespace="Adapting.Network.Web.Models" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/Home.Master" Inherits="System.Web.Mvc.ViewPage<HomeViewModel>" %>
<%@ Import Namespace="Adapting.Core.Tasks" %>
<%@ Import Namespace="Adapting.Document" %>

<asp:Content ID="Content3" ContentPlaceHolderID="HeadHome" runat="server">
    <div id="Crastrodemigas">
        <%= Html.Resource("Core, DocumentModule") %>
        »
        <%= Html.Resource("Core, Init") %></div>
    <h1><%=Html.Resource("Document, HeaderHome") %></h1>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="IntroHome" runat="server">
    <h2>
        <%= Html.Resource("Document, DocumentName") %></h2>
    <p>
        <%= Html.Resource("Document, DocumentDefinition")%></p>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Browser", "").ToString(), "Explore", "Browser", new { area = "Document"}).ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>",Html.Resource("Document, Browser")), "Explore", "Browser").ToString())%>
                <%//=Html.HelpTooltip("BrowserHelp",0)%><br />
                <%= Html.Resource("Document, BrowserDefinition") %>
            </p>
        </div>
    </div>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Folders", "").ToString(), "Explore", "Browser").ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>", Html.Resource("Document, Folders")), "Explore", "Browser").ToString())%>
                <%//=Html.HelpTooltip("FolderHelp", 0)%><br />
                <%= Html.Resource("Document, FolderDefinition")%>
            </p>
            <ul>
                <li>
                    <%=Html.ActionLink(Html.Resource("Core, NewF"),"New","Folders") %></li>
                <li>
                    <%=Html.ActionLink(Html.Resource("Document, Browser"),"Explore","Browser") %></li>
            </ul>
        </div>
    </div>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Documents", "").ToString(), "Explore", "Browser").ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>", Html.Resource("Document, Documents")), "Explore", "Browser").ToString())%>
                <%//=Html.HelpTooltip("DocumentHelp", 0)%><br />
                <%= Html.Resource("Document, DocumentDefinition")%>
                <br />
                <br />
                <%= Html.Resource("Document, DocumentTypeDefinition")%>
            </p>
            <ul>
                <li><%=Html.ActionLink(Html.Resource("Core, New"),"New","DocumentTypes") %></li>
                <li><%=Html.ActionLink(Html.Resource("Core, List"),"List","DocumentTypes") %></li>
            </ul>
        </div>
    </div>
    
    <%if (DocumentSettings.Current.HasCaseFolders)
      { %>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=
              HttpUtility.HtmlDecode(
                  Html.ActionLink(Html.EntityLogo("CaseFolders", "").ToString(), "Explore", "Browser").ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%=
              HttpUtility.HtmlDecode(
                  Html.ActionLink(string.Format("<strong>{0}</strong>", Html.Resource("Document, CaseFolders")),
                                  "Explore", "Browser").ToString())%>
                <% //= Html.HelpTooltip("CaseFolderHelp", 0)%><br />
                <%=Html.Resource("Document, CaseFolderDefinition")%>
                <br /><br />
                <%=Html.Resource("Document, CaseFolderTypeDefinition")%>
                <ul>
                    <li>
                        <%=Html.ActionLink(Html.Resource("Core, New"), "New", "CaseFolderTypes")%></li>
                    <li>
                        <%=Html.ActionLink(Html.Resource("Core, List"), "List", "CaseFolderTypes")%></li>
                </ul>
            </p>
        </div>
    </div>
    <% } %>
    
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Schemas", "").ToString(), "List", "Schemas", new { area="Network", entity = "documents" }, new { }).ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>", Html.Resource("Core, Metadatas")), "List", "Schemas", new { area = "Network" }, null).ToString())%>
                <%//=Html.HelpTooltip("SchemasHelp", 0)%><br />
                <%= Html.Resource("Core, MetadatasDefinition")%>
            </p>
            <ul>
                <li>
                    <%=Html.ActionLink(Html.Resource("Document, Documents"), "List", "Schemas", new{area="Network", entity="Document"}, null) %></li>
                <li>
                    <%=Html.ActionLink(Html.Resource("Document, CaseFolders"), "List", "Schemas", new{area="Network", entity="CaseFolder"}, null) %></li>
            </ul>
        </div>
    </div>    
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Keywords", "").ToString(), "List", "Keywords").ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>", Html.Resource("Document, Dictionary")), "List", "Keywords").ToString())%>
                <%//=Html.HelpTooltip("KeywordsHelp", 0)%><br />
                <%= Html.Resource("Document, KeywordsDefinition")%>
            </p>
            <ul>
                <li>
                    <%=Html.ActionLink(Html.Resource("Core, New"), "New", "Keywords")%></li>
                <li>
                    <%=Html.ActionLink(Html.Resource("Core, List"), "List", "Keywords")%></li>
            </ul>
        </div>
    </div>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Forms", "").ToString(), "List", "Forms").ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>", Html.Resource("Document, Forms")), "List", "Forms").ToString())%>
                <%//=Html.HelpTooltip("FormHelp", 0)%><br />
                <%= Html.Resource("Document, FormDefinition")%>
            </p>
            <ul>
                <li>
                    <%=Html.ActionLink(Html.Resource("Core, New"),"New","Forms") %></li>
                <li>
                    <%=Html.ActionLink(Html.Resource("Core, List"),"List","Forms") %></li>
            </ul>
        </div>
    </div>       
</asp:Content>
<asp:Content ContentPlaceHolderID="Searcher" runat="server">
    <% using (Html.BeginForm("Search", "Search",new{area="Network"}, FormMethod.Get, new { Id = "form", Name = "form" }))
       { %>
           <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module="Document", entity="Document" });%>
    <% } %>

    <script type="text/javascript">
        var defaultText = '<%= Html.Resource("Core, Search")+"..." %>';
        $('#query').focus(function() { if ($(this).val() == defaultText) $(this).val(''); });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%
        Html.RenderAction("LastEventsLog", "EventLog",
                          new {area = "Network", title = Html.Resource("Core, LastActions"), module = "Document"}); %>
    <br />
    <%
        Html.RenderAction("MyLastEventsLog", "EventLog",
                          new
                              {
                                  area = "Network",
                                  title = Html.Resource("Core, LastActions"),
                                  module = "Document",
                                  username = this.ViewContext.HttpContext.User.Identity.Name
                              }); %>
    <br />
    <%// Html.RenderAction<EventLogController>(x => x.ProductStatistics(Html.Resource("Document, AccessIndicators"), "document")); %>
    <% Html.RenderAction<DocumentStatsController>(x => x.HomeStats()); %>
    <br />
    
    <% if (Adapting.Document.DocumentSettings.Current.HasTasks)
       {%>
    <div class="vermasacciones">
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "Tasks", new { area = "Network", state = TaskState.Pending }, new { Class = "vermas" })%>
    </div>    
    <% Html.RenderAction("MyTasks", "Tasks", new { area = "Network" }); %>
    <%} %>
</asp:Content>
