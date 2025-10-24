<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.ContentsCollectorModel>" %>
<div id="contentCollector-container">

    <div style="" id="contentCollector--1">
        <span class="contentCollector-close"><a href="<%=Url.Action("Clear","ContentsCollector",new{Area="Network",targetUrl=Model.TargetUrl}) %>" title="Dismiss this selection" onclick="javaScript:if (!confirm('<%=Html.Resource("Core, ClearContentsCollectorAlert") %>'))return false;">×</a></span>
        <span class="contentCollector-done"><a href="<%=Url.Action("Summary","ContentsCollector",new{Area = "Network", targetUrl=Model.TargetUrl})%>"
            title="Confirm this selection">Finalizar</a></span> <span class="contentCollector-text">
                <%= Html.Resource("Core, ContentsCollectorText", Model.ContentsCollector.GetContents().Count) %>
            </span>
    </div>
</div>
