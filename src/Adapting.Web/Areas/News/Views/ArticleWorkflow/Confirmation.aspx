<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Models.Workflow.WorkflowConfirmationModel>" %>
<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
	<title><%= Model.TransitionName %></title>
	   <%= Html.AddScript(Url.Content("~/Content/Javascript/TabFunctions.js"))%>
	<script type="text/javascript">
	    $(document).ready(function () {
	        $("#localizationtabs").tabs();
	    });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <br />
    El documento <b><%= Model.ItemName %></b> pasará de <b><%= Html.Resource("Workflow, " + Model.CurrentState).SanitizeWorkflow() %></b> a <b><%= Html.Resource("Workflow, " + Model.NextState).SanitizeWorkflow() %></b>. ¿Desea continuar?
    <br />
        
   <% using (Html.BeginForm("ExecuteWorkflow", "ArticleWorkflow", FormMethod.Post, new { id = "form", name = "form" }))
  {%>     
      <%= Html.Hidden("itemId", Model.ItemId) %>
      <%= Html.Hidden("transition", Model.TransitionName) %>   
      <%= Html.Hidden("urlReferer", Model.UrlReferer) %>
      <%= Html.Hidden("state", Model.CurrentState) %>
      
      <br />            
      
      <p>Si lo desea, puede agregar un <b>comentario</b> al cambio de estado:<br />
     
      <%= Html.TextArea("comments", string.Empty, 3, 80, null) %></p> 
      
      <br />       
      
      <%= Html.SubmitButton("submit", Html.Resource("Core, Continue")) %>
      <%= Html.ActionLink("Cancelar", "Show", "Articles", new { Id = Model.ItemCode }, null)%>
  <%} %>
    
    

</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="OtherActionsContent" runat="server">
</asp:Content>
