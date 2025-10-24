<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<LegalAdviceViewModel>" %>
<%@ Import Namespace="Adapting.Network.Models.Dialogs"%>

<%= Html.S("LegalAdviceText", "Core", Model.PartnerLink, Model.Client, Model.ContactInfo, Model.Year) %>

