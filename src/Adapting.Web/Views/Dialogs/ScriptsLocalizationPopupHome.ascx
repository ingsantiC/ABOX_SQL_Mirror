<%@ Import Namespace="Adapting.Network.Web.Models.Dialogs"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<LocalizationPopupViewModel>" %>

<span id="Localization<%= Model.LabelName %>">
    <%= Html.Hidden(string.Format("{0}-DefaultLanguage",Model.LabelName), Model.DefaultLanguage.Name, new { Class = "LocalizationValue" })%>
    <%= Html.Hidden(string.Format("{0}-LabelName",Model.LabelName), Model.LabelName, new { Class = "LocalizationValue" })%>
    
    
    <%=Html.TextBox(string.Format("{0}-{1}", Model.DefaultLanguage.Name, Model.LabelName),Model.Value == null? string.Empty: Model.Value.ToString(Model.DefaultLanguage.Name),new {size = "25%", Class = "LocalizationValue"})%>
    <% if (Model.Cultures.Count > 1 && !Model.HideOtherCultures)
     {%>
     <br /><b><%= Model.DefaultLanguage.DisplayName %>:</b> <%=Html.Resource("Core, DefaultLanguage") %>
        <%
         foreach (var culture in Model.Cultures)
         {
             if (culture.Name != Model.DefaultLanguage.Name)
             {%>
                   <%=Html.Hidden(string.Format("{0}-{1}", culture.Name, Model.LabelName),
                                               Model.Value == null
                                                   ? string.Empty
                                                   : Model.Value.ToString(culture.Name),
                                               new {Class = "LocalizationValue"})%>
            <%
             }
         }
           %>
     

    (<a href="" onclick="openDialogPopupLocalization('<%= Model.LabelName %>');return false;"><%=Html.Resource("Core, MoreLanguages")%></a>)
<% } %>
</span>

<div id="popuplocalization<%= Model.LabelName %>" title="<%=Html.Resource("Core, MoreLanguages") %>">"></div>

<script type="text/javascript">
    $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
    $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    buildLocalizationPopup('<%= Model.LabelName %>');
</script>