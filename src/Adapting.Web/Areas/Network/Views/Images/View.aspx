<%@ Page Title="" Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.ImageViewModel>" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Full image</title>
</head>
<body>
    <img src="<%=BaseUrlHelper.GetBaseUrl(HttpContext.Current) %>File/GetFile/<%= Model.ImageId %>?repository=<%= Model.Repository %>" alt="<%=Html.Resource("Core, RealSizeImage") %>" />
</body>
</html>
