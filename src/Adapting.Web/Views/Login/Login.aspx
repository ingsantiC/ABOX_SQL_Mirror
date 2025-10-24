<%@ Import Namespace="Adapting.Network.Web.Controllers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.LoginViewModel>" %>

<%@ Import Namespace="Adapting.Network.Controllers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Microsoft.Web.Mvc.Html" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
   
    <% var IscaptchaEnable = ConfigurationManager.AppSettings["activRecaptcha"]; %>
    <% var SitetKey = ConfigurationManager.AppSettings["SitetKey"]; %>
      
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title><%= Html.Resource("Core, Login") %> <%= Html.MetaTitle(Model) %> :: abox</title>
    <%=Html.MetaTags(Model) %>
    <link rel="shortcut icon" href="<%= Html.Theming().Image("favicon.ico") %>" />
    <%= Html.Include().Css(new[] { "common.css" }).Render() %>
    <%= Html.Theming().ThemeCSS() %>
    <%= Html.Include().Scripts(new[] { "jquery-1.7.0.min.js" }).Render() %>
    <%= Html.Include().Scripts(new[] { "jquery-ui-1.8.20.custom.min.js" }).Render()%>
    
    <% if (IscaptchaEnable == "true" ){ %>
         <script src="https://www.google.com/recaptcha/api.js?render=<%=SitetKey%>" type="text/javascript"></script>
    <%} %>
    
    <script type="text/javascript" src="<%=Url.Content("~/Content/Javascript/jquery-print/jQuery.print.js")%>"></script>
    <script type="text/javascript">
        if (top != self) {
            window.location.href = "https://www.google.com.co";
        }

        var webpagecode = "";
        $(document).ready(function () {
            var eulaischecked = false;
            $("#dialog").dialog({
                autoOpen: false,
                height: 500,
                width: 500,
                create: function(e, ui) {
                    var pane = $(this).dialog("widget").find(".ui-dialog-buttonpane");
                    $("<label><input type='checkbox' id='accept-service-agreement-checkbox' />" + " <%=Html.Resource("Core, EulaAccept")%>" + "</label>").prependTo(pane);

                    // The dialog titlebar is the button container.
                    var $titlebar = $(this).dialog("widget").find(".ui-dialog-titlebar");

                    // Iterate over the "iconButtons" array, which defaults to
                    // and empty array, in which case, nothing happens.
                    
                    /*$.each(this.options.iconButtons, function (i, v) {*/
                    $.each($(this).dialog("option").iconButtons, function (i, v) {
                        // Finds the last button added. This is actually the
                        // left-most button.
                        var $button = $("<button/>").text(this.text),
                            right = $titlebar.find("[role='button']:last")
                                             .css("right");

                        // Creates the button widget, adding it to the titlebar.
                        $button = $button.button({ icons: { primary: this.icon }, text: false })
                            .addClass("ui-dialog-titlebar-close")
                            .css("right", (parseInt(right) + 22) + "px")
                            .click(this.click);
                        $button.find('.' + this.icon.trim()).css("margin", "-8px 0px 0px -8px");
                        $button.appendTo($titlebar);
                        
                        //$('#dialog > .' + this.icon.trim()).html("-8px 0px 0px -8px");
                        //alert($('#dialog > .' + this.icon.trim()).parent().attr("class"));
                    });

                },
                buttons: {
                    "<%=Html.Resource("Core, Continue")%>": function() {
                        if ($('#accept-service-agreement-checkbox').is(':checked')) {
                            eulaischecked = true;
                            $("#submit").click();
                        } else {
                            alert("<%=Html.Resource("Messages, MustAcceptEula")%>");
                        }
                    },
                    "<%=Html.Resource("Core, Cancel")%>": function () {
                        $(this).dialog("close");
                    }
                },
                open: function (event, ui) {
                    $(".ui-icon-closethick").parent().hide();
                    var url = "<%=Url.Action("RenderPage","WebPages", new { id = "_webcodepage_", type= "Simple", area = "News"})%>";
                    url = url.replace("_webcodepage_", webpagecode);
                    $("#eulacontent").load(url);
                },
                iconButtons: [
                            {
                                text: "<%=Html.Resource("Core, Print")%>",
                                icon: "	ui-icon-print",
                                click: function (e) {
                                    $("#dialog").print({
                                        //Use Global styles
                                        globalStyles: false,
                                        //Add link with attrbute media=print
                                        mediaPrint: true
                                    });
                                }
                            }
                ]
            });


            $("#loginForm").submit(function (event) {
                
                if (eulaischecked) {
                    return;
                }
                event.preventDefault();


                if ('<%=IscaptchaEnable%>' == "true"){
                    grecaptcha.ready(function () {
                        grecaptcha.execute('<%=SitetKey%>', { action: 'submit' })
                     
                            .then(function (token) {
                                AjaxRequest(token);

                            }).catch(function (error) {
                                console.log(error)
                                alert("<%=Html.Resource("Messages, CaptchaError")%>");
                             });
                    });

                } else {
                    AjaxRequest();
                }
 
            });

            function AjaxRequest(token) {
                $("#ajax-indicator").show();
                $.ajax({
                    type: "POST",
                     url: '<%=Url.Action("CheckEulaJson","Login")%>',
                     data: "{username: '" + $('#UserName').val() + "', password: '" + $('#password').val() + "', token: '" + token + "'}",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                    success: function (response) {
                        $("#ajax-indicator").hide()
                         eulaischecked = response.eulaconfirmed;
                         webpagecode = response.webpagecode;
                         if (response.eulaconfirmed) {
                             $("#submit").click();
                         } else if (!response.eulaconfirmed) {
                             $.ajax({
                                 type: "POST",
                                 url: '<%=Url.Action("ResultAuth","Login")%>',
                                 data: "{username: '" + $('#UserName').val() + "', password: '" + $('#password').val() + "', token: '" + token + "'}",
                                 contentType: "application/json; charset=utf-8",
                                 dataType: "html",
                                 success: function (data) { $('body').html(data); },
                                 error: function (e) {
                                     console.log(e);
                                 }
                             })

                         } else {
                             $("#dialog").dialog("open");
                         }
                     }, error: function (e) {
                         console.log(e);
                     }
                 });
            }
        });




    </script>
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
            </div>
            <div id="cuerpo" class="login">
                <div id="dialog" title="<%=Html.Resource("Core, TermsAndConditions")%>">
                    <div id="eulacontent"></div>
                    <br/><br/>
                </div>
                <div id="Ccontenido">
                    <div id="Cencabezadocontenido" class="login">
                        <%= Html.MessageBox(TempData) %>
                        <div id="Ccontenidocontenido2columnas">
                            <div id="Ctextocontenido">
                                <%= Html.LoginBox(Url, true, "LoginPage", string.Empty) %>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="pie" class="pie-login">
                <span id="footerVersion">&copy;&nbsp;<%= DateTime.Now.Year %> abox <%= Html.ShowVersion() %></span> 
                <span><a href="http://www.adapting.com">Powered by Adapting</a><a href="http://www.adapting.com"><%=Html.Image(Html.Theming().Image("Ppowered.png"),"Powered by Adapting")%></a><a class="botton-recapt"  href="https://www.google.com/recaptcha/admin"><%=Html.Image(Html.Theming().Image("adminGoogle.png"),"Admin Recaptcha")%></a></span>              
            </div>
        </div>
        <script type="text/javascript">
            $(document).ready(function () { $(".Cmessage").hide().fadeIn(); });
        </script>
    </div>
    <div style="display: none;" id="ajax-indicator">
        <span>Cargando...</span>
    </div>
</body>
</html>