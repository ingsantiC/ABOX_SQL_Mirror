<%@ Import Namespace="Adapting.Network.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<SearchFormViewModel>" %>

<%= Model.GetQueryString(Html) %>