<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.DropDownCultureModel>" %>
<%@ Import Namespace="System.Threading" %>

<% using (Html.BeginForm("SwitchCulture", "Culture", FormMethod.Post)) { %>
   
   <%= Html.DropDownList("cultureDropDown", new SelectList(Model.Cultures,"key","value", Thread.CurrentThread.CurrentUICulture.Name), "Seleccione un idioma...", new {onchange = "form.submit();"})%>

<%} %>