<%@ Import Namespace="Adapting.Network.Web.Controllers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>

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
            <div id="Econtenido">r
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
                            <% using (Html.BeginForm("ValidateTOTP", "Login", FormMethod.Post, new { id = "form", name = "form" }))
                               { %>
                            <%= Html.Hidden("username", Model.UserName) %>
                            <%= Html.Hidden("passwordStep1", Model.Password) %>
                            <table  style="text-align: center">
                                <tr>
                                    <th colspan="1" style="padding-right: 0; padding-bottom: 30px">
                                        <%=Html.Resource("Core, TwoFactorAuthentication")%>
                                    </th>
                                </tr>
                               
                                <tr>
                                    <td >
                                        <label for="username"  style="font-weight: bold">
                                            <%=Html.Resource("Core, RequireVerificationCode") %>                                         
                                        </label>
                                    </td>                                   
                                </tr>
                                <tr>

                                     <td >
                                        <%=Html.Password("verificationCode")%>
                                        <%= Html.ValidationMessage("verificationCode") %>                                      
               
                                    </td>

                                </tr>
                                
                                <tr>                                    
                                   
                                    <td>
                                        <%= Html.SubmitButton("submit", Html.Resource("Core, Verify"), new { style = "margin-right: 0" }) %>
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
