<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Document.Metadata" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<div>
    <table class="grid">        
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Document, DocumentType") %>
            </td>
            <td  class="tcolumna2">
                <%=Html.TreeDropDownList<EntityTypeBase>(DocumentField.RootDocumentTypes, x => x.Id, x => x.Name, "DocumentMaxValue", Model.Item.MaxValue, Html.Resource("Document, AllTypes"))%>
            </td>
        </tr>
        <tr id="trDefaultValue">
            <td class="tcolumna1">
                <%=Html.Resource("Core, DefaultValue") %>
            </td>
            <td class="tcolumna2">
                <span id="DocumentDefaultValueSpan">                   
                    <%=DocumentField.DefaultValuePopup(Html, Url, Model.Item.DefaultValue, Model.Item.MaxValue)%>
                    <%=Html.ValidationMessage("DocumentDefaultValue")%>
                </span>
            </td>
            
        </tr>
    </table>
</div>
