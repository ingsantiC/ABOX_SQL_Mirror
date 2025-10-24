<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Web.Models.Tasks.TaskFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Web.Models.Tasks" %>

<asp:Content ContentPlaceHolderID="ContentBody" ID="BodyContent" runat="server">
    <br />
    La tarea <b><%= Model.Item.Name.SingleString%></b> <%=Html.Resource("Document, PassedWorkflow")%>  <b> <%=Html.Resource("Core, Pending")%> </b>  a <b> <%=Html.Resource("Core,"+Model.NextState)%> </b> <%=Html.Resource("Document, QuestionWorkflow")%>
    <br />
    <br />
           <b> <%=Html.Resource("Core, MandatoryObservation")%> </b>
    <br />
    <br />

     <% using (Html.BeginForm("AddObservation", "Tasks", FormMethod.Post, new { id = "form", name = "form" }))
    {%>
        
        <%= Html.Hidden("id", Model.Item.Id) %>
        <%= Html.Hidden("redirect", Model.ActionToRedirect) %>

        <%= Html.TextArea("observation", string.Empty, 3, 80, null) %>
        <br />
    <%}%>

    <script type="text/javascript">
        
        $("#submit").click(function () {
            if ($("#observation").val().length < 1) {
                alert("Debe ser una observacion correcta");
                return false;
            }
            else if ($("#observation").val()[0] == " " && $("#observation").val().length == 1) {

                alert("Debe ser una observacion correcta");
                return false;
            }
        })

    </script>
</asp:Content>