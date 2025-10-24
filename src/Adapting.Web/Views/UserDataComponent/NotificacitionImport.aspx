<%@ Import Namespace="Adapting.Network.Controllers"%>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Page Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<User>" %>

<!--Add-->
    <!--Modulo notificaciones-->
          <%@ Import Namespace="Adapting.Notifications.Implementation.Helpers" %>

<!--EndAdd-->


<!--Add-->
    <!--Modulo notificaciones-->

       <%=Html.ApplyNotifications()%>
<!--EndAdd-->