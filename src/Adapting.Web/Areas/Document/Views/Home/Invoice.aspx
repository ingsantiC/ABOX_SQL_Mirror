<%@ Import Namespace="Adapting.Network.Web.Models" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/Home.Master" Inherits="System.Web.Mvc.ViewPage<HomeViewModel>" %>

<asp:Content ID="Content3" ContentPlaceHolderID="HeadHome" runat="server">
    <div id="Crastrodemigas">
        <%= Html.Resource("Document, Invoices") %>
        »
        <%= Html.Resource("Core, Init") %></div>
    <h1><%=Html.Resource("Document, InvoiceHeaderHome")%></h1>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="IntroHome" runat="server">
    <h2><%= Html.Resource("Document, Invoices") %></h2>
    
    <p><%= Html.Resource("Document, InvoiceDefinition")%></p>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">            
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Browser", "").ToString(), "Explore", "Browser", new { area = "Document"}).ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>",Html.Resource("Document, Browser")), "Explore", "Browser").ToString())%>
                <%//= Html.HelpTooltip("BrowserHelp",0)%><br />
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
            <%=HttpUtility.HtmlDecode(Html.ActionLink(Html.EntityLogo("Invoices", "").ToString(), "Explore", "Browser").ToString())%>
        </div>
        <div class="datosseccion">
            <p>
                <%= HttpUtility.HtmlDecode(Html.ActionLink(string.Format("<strong>{0}</strong>", Html.Resource("Document, Invoices")), "Explore", "Browser").ToString())%>
                <%//=Html.HelpTooltip("DocumentHelp", 0)%><br />
                <%= Html.Resource("Document, InvoiceDefinition")%>
                <br /><br />
                <%= Html.Resource("Document, InvoiceTypeDefinition")%>
            </p>
            <ul>
                <li>
                    <%=Html.ActionLink(Html.Resource("Core, New"),"New","DocumentTypes") %></li>
                <li>
                    <%=Html.ActionLink(Html.Resource("Core, List"),"List","DocumentTypes") %></li>
            </ul>
        </div>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="Searcher" runat="server">
    <% using (Html.BeginForm("Search", "Search",new{area="Network"}, FormMethod.Get, new { Id = "form", Name = "form" }))
       { %>
           <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Document", entity = "Document" });%>
    <% } %>

    <script type="text/javascript">
        var defaultText = '<%= Html.Resource("Core, SearchName")+"..." %>';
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
    <%// Html.RenderAction<TasksController>(x => x.MyTasks(new ListInfo() { Page = 1, PageSize = 3 })); %>
</asp:Content>
