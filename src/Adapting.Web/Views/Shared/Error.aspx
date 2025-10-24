<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Controllers" %>
<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<System.Web.Mvc.HandleErrorInfo>" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title><%= Model.Exception.Message %> :: Error :: abox</title>
    <link href="<%= this.ResolveUrl("~/Content/Css/common.css") %>" rel="stylesheet" type="text/css" />
    <%= Html.Theming().ThemeCSS() %>
    <script type="text/javascript" src="<%= Url.Content("~/Content/Javascript/jquery-1.6.1.min.js") %>"></script>
    <script type="text/javascript" src="<%= Url.Content("~/Content/Javascript/jquery-ui-1.8.20.custom.min.js") %>"></script>    
</head>
<body>
    <div id="envoltorio">
        <div id="encabezado">
            <div id="Econtenido">
              <div id="Elogo">
                <%= Html.ImageActionLink<HomeController>(x => x.Index(), "~/Content/Images/logo.png", "Abox") %>
              </div>
            </div>	  
        </div>
        <div id="cuerpo">
            <div id="Cmenu">&nbsp;</div>
            <div id="Ccontenido">
                <div id="Cencabezadocontenido">
                    <%= Html.MessageBox(TempData) %>
                    <div id="Crastrodemigas">&nbsp;</div>
                    <h1><%= Model.Exception.Message %></h1>
                </div>
                <div id="Ccontenidocontenido3columnas">
                    <div id="Ctextocontenido">
                        <p>&nbsp;</p>
                        <p><strong>
                            Si desea notificar de este problema, por favor copie todos los datos que aparecen
                            a continuación en la notificación que nos envíe.
                        </strong></p>
                        <p><strong>Excepción:</strong><%= Model.Exception.GetType().FullName %></p>
                        <p><strong>Fecha:</strong> <%= DateTime.Now.ToString() %></p>
                        <p><strong>Url:</strong> <%= Context.Request.Url %></p>
                        <p><strong>Datos MVC:</strong> <%= Model.ControllerName %>-><%= Model.ActionName %></p>
						<p><strong>Descripción:</strong> <%= Model.Exception.GetType().FullName %>: <%= Model.Exception.Message %></p>
						<p><strong>Función:</strong> <%= Model.Exception.TargetSite %></p>
						<p><strong>Origen:</strong> <%= Model.Exception.Source %>.dll</p>
						<p><strong>Información de versión .NET:</strong> <%= Environment.Version %> </p>
						<p><strong>Información de versión abox:</strong> <%= Html.ShowVersion() %></p>
						<p><strong>Detalles:</strong>
                        <pre id="code">
[<%= Model.Exception.GetType().FullName %>: <%= Model.Exception.Message %>]
<%= Model.Exception.StackTrace %>
                        </pre>
						</>

                    </div>
                </div>
            </div>
        </div>
        <div id="pie">
            <span id="footerVersion"><%= Html.ShowVersion() %></span>        
            Adapting Lab &copy; Copyright 2009
        </div>
    </div>
    <script type="text/javascript">
        $(document).ready(function() { $(".Cmessage").hide().fadeIn(); });
    </script>
</body>
</html>