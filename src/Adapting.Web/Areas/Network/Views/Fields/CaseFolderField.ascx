<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Document.Metadata" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>


<div>
    <table class="grid">        
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Document, CaseFolderType") %>
            </td>
            <td  class="tcolumna2">
                <%=Html.TreeDropDownList<EntityTypeBase>(CaseFolderField.RootCaseFolderTypes, x => x.Id, x => x.Name, "CaseFolderMaxValue", Model.Item.MaxValue, Html.Resource("Document, AllTypes"))%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Document, ParentFolder") %>
            </td>
            <td  class="tcolumna2">
                <span id="CaseFolderMinValueSpan">
                    <%=FolderField.DefaultValuePopup(Html, Url, Model.Item.MinValue, "CaseFolderMinValue")%>
                    <%=Html.ValidationMessage("CaseFolderMinValue")%>
                </span>
            </td>
        </tr>
        <tr id="trDefaultValue">
            <td class="tcolumna1">
                <%=Html.Resource("Core, DefaultValue") %>
            </td>
            <td class="tcolumna2">
                <span id="CaseFolderDefaultValueSpan">                   
                    <%=CaseFolderField.DefaultValuePopup(Html, Url, Model.Item.DefaultValue, Model.Item.MaxValue)%>
                    <%=Html.ValidationMessage("CaseFolderDefaultValue")%>
                </span>
            </td>
            
        </tr>
    </table>    
</div>
