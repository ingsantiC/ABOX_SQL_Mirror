<%@ Import Namespace="Adapting.Network.Web.Models.Dialogs"%>


<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<LocalizationPopupViewModel>" %>

<span id="Localization<%= Model.LabelName %>">
    <%= Html.Hidden(string.Format("{0}-DefaultLanguage",Model.LabelName), Model.DefaultLanguage.Name, new { Class = "LocalizationValue" })%>
    <%= Html.Hidden(string.Format("{0}-LabelName",Model.LabelName), Model.LabelName, new { Class = "LocalizationValue" })%>
    
    
    <%=Html.TextBox(string.Format("{0}-{1}", Model.UserCulture.Name, Model.LabelName), Model.Value == null? string.Empty : Model.Value.ToString(Model.UserCulture.Name), new {size = "120%", Class = "LocalizationValue"})%>
    <% if (Model.Cultures.Count > 1 && !Model.HideOtherCultures)
     {%>
     
     <%//= Model.UserCulture == Model.DefaultLanguage ? Html.Resource("Core, DefaultLanguage") : string.Empty %> 
        <%           
         foreach (var culture in Model.Cultures)
         {
             if (culture.Name != Model.UserCulture.Name)
             {%>
                   <%=Html.Hidden(string.Format("{0}-{1}", culture.Name, Model.LabelName),
                                                    Model.Value == null || !Model.Value.Translations.ContainsKey(culture.Name)
                                                   ? string.Empty
                                                   : Model.Value.Translations[culture.Name],
                                               new {Class = "LocalizationValue"})%>
            <%
             }
         }
           %>
     

    (<a href="" onclick="openDialogPopupLocalization('<%= Model.LabelName %>');return false;"><%=Html.Resource("Core, MoreLanguages")%></a>)
<% } %>
</span>

<div id="popuplocalization<%= Model.LabelName %>" title="<%=Html.Resource("Core, MoreLanguages") %>"></div>

<script type="text/javascript">
    buildLocalizationPopup('<%= Model.LabelName %>');
</script>