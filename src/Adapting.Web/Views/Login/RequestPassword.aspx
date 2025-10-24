<%@ Import Namespace="Adapting.Network.Web.Controllers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.LoginViewModel>" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>
        <%= Html.Resource("Core, PasswordReminder") %>
        :: abox</title>
    <link rel="shortcut icon" href="<%= Html.Theming().Image("favicon.ico") %>" />
    <link href="<%= this.ResolveUrl("~/Content/Css/common.css") %>" rel="stylesheet"
        type="text/css" />
    <%= Html.Include().Css(new[] { "common.css" }).Render() %>
    <%= Html.Theming().ThemeCSS() %>
    <%= Html.Include().Scripts(new[] { "jquery-1.6.1.min.js" }).Render() %>
    <%= Html.Include().Scripts(new[] { "jquery-ui-1.8.20.custom.min.js" }).Render()%>
</head>
<body>
    <div id="envoltorio">
        <div id="encabezado">
            <div id="Econtenido">
                <div id="Elogo">
                    <%=Html.SiteViewLogo(Url) %>
                </div>
            </div>
        </div>
        <div id="cuerpo" class="login">
            <div id="Ccontenido">
                <div id="Cencabezadocontenido" class="login_requestpassword">
                    <%= Html.MessageBox(TempData) %>
                    <div id="Ccontenidocontenido3columnas">
                        <div id="Ctextocontenido">
                            <% using (Html.BeginForm("SendPassword", "Login", FormMethod.Post, new { id = "form", name = "form" }))
                               { %>

                            <%= Html.AntiForgeryToken() %>

                            <table>
                                <tr>
                                    <th colspan="2">
                                        <%=Html.Resource("Core, RequestNewPassword")%>
                                    </th>
                                </tr>
                                <tr>
                                    <td>
                                        <label for="username">
                                            <%=Html.Resource("Core, User") %>
                                            /
                                            <%=Html.Resource("Core, Email") %></label>
                                    </td>
                                    <td>
                                        <%=Html.TextBox("UserName")%><%= Html.ValidationMessage("UserName") %>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        <%= Html.SubmitButton("submit", Html.Resource("Core, Request")) %>
                                    </td>
                                </tr>
                            </table>
                            <% } %>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="pie" class="pie_requestpassword">
            <span id="footerVersion">&copy;&nbsp;<%= DateTime.Now.Year %>
                abox <%= Html.ShowVersion() %></span> <span><a href="http://www.adapting.com">Powered
                    by Adapting</a><a href="http://www.adapting.com"><%=Html.Image(Html.Theming().Image("Ppowered.png"),"Powered by Adapting")%></a>
                </span>
        </div>
    </div>
    <script type="text/javascript">
        $(document).ready(function () { $(".Cmessage").hide().fadeIn(); });
    </script>
</body>
</html>
