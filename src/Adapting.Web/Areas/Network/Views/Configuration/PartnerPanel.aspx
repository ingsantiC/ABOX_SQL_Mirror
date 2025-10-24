<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.ConfigurationViewModel>" %>

<asp:Content ID="ContentUserHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),                       
                        Url.Content("~/Content/Javascript/EditFunctions.js"),                        
                        Url.Content("~/Content/Javascript/TabFunctions.js")
                        ) %>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#SubmitButton").on("click", function (e) {
                var Network_CaseFolderVolumeSize = $("#Network_CaseFolderVolumeSize").val();
                try {
                    if (!isNaN(Network_CaseFolderVolumeSize) && Network_CaseFolderVolumeSize % 1 === 0) {
                        if (Network_CaseFolderVolumeSize > 500) {
                            alert(`Ha superado el limite permitido en Tamaño de volúmenes en expediente: 500`);
                            return false;
                        } else if (Network_CaseFolderVolumeSize <= 0) {
                            alert(`Solo numeros mayores en Tamaño de volúmenes en expediente a 0`);
                            return false;
                        } else if (Network_CaseFolderVolumeSize == null){
                            alert(`Solo numeros permitidos en Tamaño de volúmenes en expediente (p.ej. 2500`);
                            return false;
                        }
                    } else {
                        alert(`Solo numeros permitidos en Tamaño de volúmenes en expediente (p.ej. 2500`);
                        return false;
                    }
                }catch(error){
                    alert(`Solo numeros permitidos en Tamaño de volúmenes en expediente (p.ej. 2500`);
                    return false;
                }

            })
        });
    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<%
    using (Html.BeginForm("PartnerPanel", "Configuration", new { area = "Network" }, FormMethod.Post))
    {
        %>
        <div class="tabs">
            <ul>
            <li id="liSystem"><a id="atabSystem" class="selected" onclick="ShowTab('tabSystem');return false;" href="#tabSystem">core</a></li>
            <li id="liDocument"><a id="atabDocument" onclick="ShowTab('tabDocument');return false;" href="#tabDocument">document</a></li>
            <% if (Model.ConfigurationSections.ContainsKey("workflow") && Model.ConfigurationSections["workflow"].Count > 0)
               { %>
            <li id="liWorkflow"><a id="atabWorkflow" onclick="ShowTab('tabWorkflow');return false;" href="#tabWorkflow">workflow</a></li>
            <%} %>
            <% if (Model.ConfigurationSections.ContainsKey("cms") && Model.ConfigurationSections["cms"].Count > 0)
            { %>
            <li id="liCMS"><a id="atabCMS" onclick="ShowTab('tabCMS');return false;" href="#tabCMS">webmanager</a></li>            
            <%} %>            
            </ul> 
        </div>
        <div id="tabSystem" class="tab-content visible_tabcontent">
            <% Html.RenderPartial("Entries", Model.ConfigurationSections["network"]); %>
        </div>
        <div id="tabDocument" class="tab-content hidden_tabcontent">
            <% Html.RenderPartial("Entries", Model.ConfigurationSections["document"]); %>
        </div>    
        <%if (Model.ConfigurationSections.ContainsKey("workflow") && Model.ConfigurationSections["workflow"].Count > 0)
          { %>
        <div id="tabWorkflow" class="tab-content hidden_tabcontent">
            <% Html.RenderPartial("Entries", Model.ConfigurationSections["workflow"]); %>
        </div>  
        <%} %>    
        <%if (Model.ConfigurationSections.ContainsKey("cms") && Model.ConfigurationSections["cms"].Count > 0)
          { %>  
        <div id="tabCMS" class="tab-content hidden_tabcontent">
            <% Html.RenderPartial("Entries", Model.ConfigurationSections["cms"]); %>
        </div>        
        <%} %>    
        <%if (Model.ConfigurationSections.ContainsKey("mailservice") && Model.ConfigurationSections["mailservice"].Count > 0)
          { %>  
        <div id="tabMail" class="tab-content hidden_tabcontent">
            <% Html.RenderPartial("Entries", Model.ConfigurationSections["mailservice"]); %>
        </div>        
        <%} %>      
            
        <br />
        <%= Html.AntiForgeryToken() %>
        <%= Html.SubmitButton("SubmitButton", Html.Resource("Core, SaveConfig"))%>
        <%
    }%>
</asp:Content>