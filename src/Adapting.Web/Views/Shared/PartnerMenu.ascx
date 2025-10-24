<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl" %>
    <ul>
        <li id="rootmenuEntry-480B72A7-C41A-40E5-AF59-F33065CDCBEB" class="liactivo" >
            <a href="#"><%= Html.Resource("Core, PartnerMenu")%></a><a href="javascript:DisplayMenu('480B72A7-C41A-40E5-AF59-F33065CDCBEB')" class="despliega"></a>
            <ul id="menu480B72A7-C41A-40E5-AF59-F33065CDCBEB" style="display:block;">
               <li><%= Html.ActionLink(Html.Resource("Core, SiteViewsAndMenus"), "List", "SiteViews", new { area = "Network" }, new { })%></li>
               <li><%= Html.ActionLink(Html.Resource("Core, Parametrization"), "PartnerPanel", "Configuration", new { area = "Network" }, new { })%></li>
               <li><%= Html.ActionLink(Html.Resource("Core, Configuration"), "AdminPanel", "Configuration", new { area = "Network" }, new { })%></li>
               <li><%=Html.ActionLink(Html.Resource("Core, RebuildIndexes"), "ConfirmRebuildIndexes", "Tools", new { area = "Network" }, new { })%></li>             
               <li><%=Html.ActionLink(Html.Resource("Core, TempData"), "List", "TempData", new { area = "Network" }, new { })%></li>
               
               <li id="rootmenuEntry-1856B9D1-D813-4D51-AAE9-2C5656AED7D0">
               <%=Html.ActionLink(Html.Resource("Core, Installation"), "LicenseInfo", "License", new { area = "Network" }, new { })%>
               <ul>
                <li class=""><%=Html.ActionLink(Html.Resource("Core, License"), "LicenseInfo", "License", new { area = "Network" }, new { })%></li>
                <li><%=Html.ActionLink(Html.Resource("Core, CheckBasics"), "CheckBasics", "Configuration", new { area = "Network" }, new { })%></li>
                <li><%=Html.ActionLink(Html.Resource("Core, Maintenance"), "Performance", "Tools", new { area = "Network" }, new { })%></li>
                <li><%=Html.ActionLink(Html.Resource("Core, MailTest"), "SendMailTest", "Configuration", new { area = "Network" }, new { })%></li>
               </ul>
               
               
               </li>
            </ul>
        </li>                       
    </ul>  
