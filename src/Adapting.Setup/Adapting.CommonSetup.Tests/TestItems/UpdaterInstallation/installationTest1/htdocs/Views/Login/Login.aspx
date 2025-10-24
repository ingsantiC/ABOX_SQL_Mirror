<%@ Import Namespace="Adapting.Network.Web.Controllers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.LoginViewModel>" %>

<%@ Import Namespace="Adapting.Network.Controllers" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    
    <title><%= Html.Resource("Core, Login") %> :: abox</title>
    
    <link rel="shortcut icon" href="<%= Html.Theming().Image("favicon.ico") %>" />
    
    <%= Html.Include().Css(new[] { "common.css" }).Render() %>
    <%= Html.Theming().ThemeCSS() %>
    
    <%= Html.Include().Scripts(new[] { "jquery-1.6.1.min.js" }).Render() %>
    <%= Html.Include().Scripts(new[] { "jquery-ui-1.8.20.custom.min.js" }).Render()%>
</head>
<body>
<div id="contenedor">
<div id="envoltorio">
    <div id="encabezado">
        <div id="Econtenido">
            <div id="Elogo">
                <%=Html.SiteViewLogo(Url) %>
            </div>
        </div>
        <%--<div id="Emenu">  
            <div id="Eselector">&nbsp;</div>
            <div id="Ebusqueda">&nbsp;</div>
            <div id="Efecha"><%=DateTime.Now.ToLongDateString() %>&nbsp;&middot;&nbsp;<%=DateTime.Now.ToShortTimeString() %></div>
            <div id="Eacceso">&nbsp;</div>
        </div>--%>
    </div>
    <div id="cuerpo" class="login">
            <div id="Ccontenido">
                <div id="Cencabezadocontenido">
                    <%= Html.MessageBox(TempData) %>
                    <div id="Ccontenidocontenido3columnas">
                        
                        <div id="Ctextocontenido">                           
                            <% using (Html.BeginForm()) { %>
                                <table>
                                    <tr><th colspan="2"><%=Html.Resource("Core, AddLogin")%></th></tr>
                                    <tr>
                                        <td><label for="username"><%=Html.Resource("Core, User") %></label></td>
                                        <td><%=Html.TextBox("UserName")%><%= Html.ValidationMessage("UserName") %></td>
                                    </tr>
                                    <tr>
                                        <td><label for="password"><%=Html.Resource("Core, Password") %></label></td>
                                        <td><%=Html.Password("password")%><%= Html.ValidationMessage("password") %></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2"><label for="rememberMe"><%= Html.CheckBox("rememberMe") %> <%=Html.Resource("Core, RememberMe") %></label></td>
                                    </tr>
                                    
                                    <tr>
                                        <td>&nbsp;</td>
                                        <td>
                                        <%= Html.SubmitButton("submit", Html.Resource("Core, SignIn")) %>
                                        </td>
                                    </tr>
                                </table>
                            <% } %>
                            <br /><br />
                            <table>                                
                                <tr>                                    
                                    <td><%= Html.ActionLink<LoginController>(x => x.Reminder(), Html.Resource("Core, PasswordReminderQuestion")) %></td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="pie">
            <span id="footerVersion">&copy;&nbsp;<%= DateTime.Now.Year %> abox <%=Html.ShowVersion() %></span> 
            <span>
                <a href="http://www.adapting.com">Powered by Adapting</a><a href="http://www.adapting.com"><%=Html.Image(Html.Theming().Image("Ppowered.png"), "Powered by Adapting")%>  </a>
             </span>
            <%--<span>
            <%= Html.DialogMessage("LegalAdvice", Resources.Core.LegalAdvice, Url.Action("ShowLegalAdvice", "Dialogs"))%>
            </span>--%>
            <%--<span>
            <%= Html.DialogMessage("Contact", Resources.Core.Contact, Url.Action("ShowContactForm", "Dialogs"))%>
            </span>--%>
        </div>
    </div>
    <script type="text/javascript">
        $(document).ready(function() { $(".Cmessage").hide().fadeIn(); });
    </script>
    </div>
</body>
</html>