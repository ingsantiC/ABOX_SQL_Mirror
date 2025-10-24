<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.News.Models.EventViewModel>" %>

<%=Html.AddScript("~/Content/Javascript/jquery-ui-1.8.20.custom.min.js", "~/Content/Javascript/ui.datepicker-es.js", "~/Content/Javascript/CalendarExtensions.js")%>
<div id="CalendarBox">
<%
    using (Html.BeginForm("ListDayEvents", "Events", FormMethod.Post, new { name = "EventsCalendarForm", id = "EventsCalendarForm" }))
    {%>
        <input type="hidden" name="eventDaySelected" id="eventDaySelected" /> 
        <%=Html.RenderEventsCalendar("EventsCalendar") %>    
   
    <%} %>
</div>