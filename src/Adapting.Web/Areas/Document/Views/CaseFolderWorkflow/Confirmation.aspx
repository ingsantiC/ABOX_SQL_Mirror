<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Models.Workflow.WorkflowConfirmationModel>" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
	<title><%= Model.TransitionName %></title>
	   <%= Html.AddScript(Url.Content("~/Content/Javascript/TabFunctions.js"))%>
	<script type="text/javascript">
        $(document).ready(function() {
            $("#localizationtabs").tabs();
            var x_e = document.getElementById("Description").length;
            console.log(x_e);
            if (x_e >= 2) {
                var j = $("#Description option[value='Error']").text();
                if (!j == "") {
                    $("#Description").hide();
                    document.getElementById('Msg_Description').innerHTML = j;
                    $("#Msg_Description").hide();
                }
            } else {
                $("#Description").hide();
            }
        });
        function CargarComentario(val) {
            $('#comments').val(val);
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <br />
    El expediente <b><%= Model.ItemName %></b> <%=Html.Resource("Document, PassedWorkflow")%> <b><%= Html.Resource("Workflow, " + Model.CurrentState).SanitizeWorkflow() %></b> a <b><%= Html.Resource("Workflow, " + Model.NextState).SanitizeWorkflow() %></b>. <%=Html.Resource("Document, QuestionWorkflow")%>
    <br />
        
   <% using (Html.BeginForm("ExecuteWorkflow", "CaseFolderWorkflow", FormMethod.Post, new { id = "form", name = "form" }))
  {%>     
      <%= Html.Hidden("itemId", Model.ItemId) %>
      <%= Html.Hidden("transition", Model.TransitionName) %>   
      <%= Html.Hidden("urlReferer", Model.UrlReferer) %>
      <%= Html.Hidden("state", Model.CurrentState) %>
      <%= Html.Hidden("itemCode", Model.ItemCode) %>
      
      <br />            
      
      <p>Si lo desea, puede agregar un <b>comentario</b> al cambio de estado:
          <img src="<%= Url.Content("~/Content/Images/copy.png") %>" title="<%=Html.Resource("Document, ToCopy")+" "+Html.Resource("Document, Title")%>" onclick="$('#comments').val($('#comments').val()+'<%=Model.ItemName%>')"/>
      <br /></p>
    <% var ListOptions=CaseFolderWorkflowController.ReadDescriptions(); %>
     <%=Html.DropDownList("Description", ListOptions, "Seleccionar",new { @class="form-control", @onchange="CargarComentario(this.value)" })%>
            <span id="Msg_Description" style='color:red;'></span>
    <br />
      <%//= Html.LocalizedContent("comments", null, Model.Cultures)%>         
      <%= Html.TextArea("comments", string.Empty, 3, 80, null) %>
      
      <br />       
      
      <%= Html.SubmitButton("submit", Html.Resource("Core, Continue")) %>
      <!--<%= Html.ActionLink("Cancelar", "Show", "CaseFolders", new { Id = Model.ItemId }, null)%>-->
    <%=Html.Button("Cancelar",Html.Resource("Core,Cancel"),HtmlButtonType.Button,"javascript:history.go(-1)") %>
  <%} %>
    
    

</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="OtherActionsContent" runat="server">
</asp:Content>
