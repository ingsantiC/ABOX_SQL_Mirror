<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<DocumentAnnexFormViewModel>" %>

<% Html.Grid(Model.AnnexesInServerValues).Columns(column =>
    {
        column.For(p => " ").Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
        column.For(p => Html.Image(Url.Content("~/Content/Images/AnnexInServer.png"))).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
        column.For(p => p.FieldName).Named(Html.Resource("Core, Name")).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagrand"));
        column.For(p => p.Value.DateCreation != new DateTime() ? Html.ParseDate(p.Value.DateCreation.ToLocalTime()) : "").Named(Html.Resource("Core, DateCreated")).Encode(false);
        column.For(p => p.Value.Author).Named(Html.Resource("Document, Author")).Encode(false);
        column.For(p => Regex.Replace(Regex.Match(p.Value.InfoRecord != null ? p.Value.InfoRecord : "", @"size:\'(.+?)\'").Value, @"[size:']","")).Attributes(Style => "text-align: center").Named(Html.Resource("Core, Size")).Encode(false);
        column.For(p => p.Value.Name).Named(Html.Resource("Core, Description")).Encode(false);
        column.For(p => Regex.Replace(Regex.Match(p.Value.InfoRecord != null ? p.Value.InfoRecord : "", @"noDir:\'(.+?)\'").Value,@"[noDir:']","")).Attributes(Style => "text-align: center").Named(Html.Resource("Document, Folders")).Encode(false);
        column.For(p => Regex.Replace(Regex.Match(p.Value.InfoRecord != null ? p.Value.InfoRecord : "", @"noFile:\'(.+?)\'").Value,@"[noFile:']","")).Attributes(Style => "text-align: center").Named(Html.Resource("Document, Documents")).Encode(false);
        column.For(p => p.FieldViewValue).Named("").Encode(false);
    }).Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Document, Annexes").ToLower()))).Render(); %>