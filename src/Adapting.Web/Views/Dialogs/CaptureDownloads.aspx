<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage" %>
<%@ Import Namespace="Adapting.Common.Util" %>

<h2>Kit de herramientas de escritorio para la captura de documentos</h2>

<br /><br />
    
        <%= Html.ImageActionLink(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("test.docx")), "Word To Abox", "Download", "Downloads", "Word To Abox", new { area = "Network", path = "Tools/Capture/Office/Word/setup.exe" }, null)%>&nbsp;               
        <%= Html.ActionLink("Word To Abox", "Download", "Downloads", new { area = "Network", path = "Tools/Capture/Office/Word/setup.exe" }, null)%>&nbsp;
        (Prerequisito: Microsoft Word 2007 / 2010)
        <br /><br />

        <%= Html.ImageActionLink(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("test.xlsx")), "Excel To Abox", "Download", "Downloads", "Excel To Abox", new { area = "Network", path = "Tools/Capture/Office/Excel/setup.exe" }, null)%>&nbsp;
        <%= Html.ActionLink("Excel To Abox", "Download", "Downloads", new { area = "Network", path = "Tools/Capture/Office/Excel/setup.exe" }, null)%>&nbsp;
        (Prerequisito: Microsoft Excel 2007 / 2010)
        <br /><br />
    
        <%= Html.ImageActionLink(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("test.msg")), "Outlook To Abox 2007", "Download", "Downloads", "Outlook To Abox 2007", new { area = "Network", path = "Tools/Capture/Office/Outlook/2007/setup.exe" }, null)%>&nbsp;
        <%= Html.ActionLink("Outlook To Abox 2007", "Download", "Downloads", new { area = "Network", path = "Tools/Capture/Office/Outlook/2007/setup.exe" }, null)%>&nbsp;        
        <br /><br />
    
        <%= Html.ImageActionLink(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("test.msg")), "Outlook To Abox 2010", "Download", "Downloads", "Outlook To Abox 2010", new { area = "Network", path = "Tools/Capture/Office/Outlook/2010/setup.exe" }, null)%>&nbsp;
        <%= Html.ActionLink("Outlook To Abox 2010", "Download", "Downloads", new { area = "Network", path = "Tools/Capture/Office/Outlook/2010/setup.exe" }, null)%>&nbsp;
        <br /><br />

        <%= Html.ImageActionLink(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("test.xyz")), "Send To Abox", "Download", "Downloads", "Send To Abox", new { area = "Network", path = "Tools/Capture/V2.0/SendTo/SendToAbox.exe" }, null)%>&nbsp;    
        <%= Html.ActionLink("Send To Abox", "Download", "Downloads", new { area = "Network", path = "Tools/Capture/V2.0/SendTo/SendToAbox.exe" }, null)%>
        <br /><br />

        <%= Html.ImageActionLink(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("test.pdf")), "Hot Printer Abox", "Download", "Downloads", "Hot Printer Abox", new { area = "Network", path = "Tools/Capture/V2.0/HotPrinter/HotPrinterAbox.exe" }, null)%>&nbsp;
        <%= Html.ActionLink("HotPrinter", "Download", "Downloads", new { area = "Network", path = "Tools/Capture/V2.0/HotPrinter/HotPrinterAbox.exe" }, null)%>

        <br /><br />
        <%= Html.ImageActionLink(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("test.axd")), "Hot Folder Abox", "Download", "Downloads", "Hot Folder Abox", new { area = "Network", path = "Tools/Capture/V2.0/HotFolder/HotFolderAbox.exe" }, null)%>&nbsp;
        <%= Html.ActionLink("HotFolder", "Download", "Downloads", new { area = "Network", path = "Tools/Capture/V2.0/HotFolder/HotFolderAbox.exe" }, null)%>
   

<br /><br /><br /><br />
<p>Descárguese los manuales de usuario de abox-capture y abox-document:</p>
<%= Html.ImageActionLink(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("test.pdf")), "Manual HotOffice 2.0", "Download", "Downloads", "Manual HotOffice 2.0", new { area = "Network", path = "Tools/Capture/V2.0/Manual_HotOffice_2.0.pdf" }, new { rel = "external" })%>&nbsp;
<%= Html.ActionLink("Manual HotOffice 2.0", "Download", "Downloads", new { area = "Network", path = "Tools/Capture/V2.0/Manual_HotOffice_2.0.pdf" }, new { rel = "external" })%>
<br /> <br />
<%= Html.ImageActionLink(MimeHelper.MimeTypeImageSource(MimeHelper.MimeType("test.pdf")), "Manual Abox Document 2.2", "Download", "Downloads", "Manual Abox Document 2.2", new { area = "Network", path = "manuals/Manual_Abox_Document_2.2.pdf" }, new { rel = "external" })%>&nbsp;
<%= Html.ActionLink("Manual Abox Document 2.2", "Download", "Downloads", new { area = "Network", path = "manuals/Manual_Abox_Document_2.2.pdf" }, new { rel = "external" })%>
