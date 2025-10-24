<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page ContentType="text/xml" Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleListViewModel>" %><?xml version="1.0" encoding="utf-8"?>
<rss version="2.0" xmlns:atom="http://www.w3.org/2005/Atom" xmlns:cf="http://www.microsoft.com/schemas/rss/core/2005" xmlns:dc="http://purl.org/dc/elements/1.1/" xmlns:slash="http://purl.org/rss/1.0/modules/slash/" xmlns:wfw="http://wellformedweb.org/CommentAPI/">
  <channel xmlns:cfi="http://www.microsoft.com/schemas/rss/core/2005/internal" cfi:lastdownloaderror="None">
        <title>abox RSS</title>
        <link>http://www.adapting.com/</link>
        <description><%=Html.Resource("News, latesnews","abox") %></description>
        <lastBuildDate><%=DateTime.Now.ToUniversalTime() %></lastBuildDate>
        <language>es</language>
        <image>
            <title>abox RSS</title>
            <url><%= Url.Content("~/Content/Images/logo.png") %></url>
            <link><%= Url.Action("Index", "Home") %></link>
            <description>abox</description>
        </image>

        <%
            foreach (var item in Model.Items)
            {%>
                <item>
                    <title xmlns:cf="http://www.microsoft.com/schemas/rss/core/2005" cf:type="text"><%=item.Title %></title>
                    <link><%=Url.Content(String.Format("~/Articles/Show/{0}",item.Id)) %></link>
                    <pubDate><%=item.PublishDate.Value.ToUniversalTime().ToString("R") %></pubDate>
                    <description xmlns:cf="http://www.microsoft.com/schemas/rss/core/2005" cf:type="html"><%=item.Summary %></description>
                </item>
          <%} %>
  </channel>
</rss>