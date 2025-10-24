<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Models.Search" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<SpecificMetadataCriteriaModel>" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>

<table class="grid" id="Table1">
    
    <tbody>
        
       <%
            foreach (var pair in Model.MetadataCriterias)
            {%>
        <tr id="tr-<%=pair.Order %>-<%=Model.Name %>">
            <td class="tcolumna1">
                <%
                    if (pair.Order == 0)
                {%>
                 <%=Html.Resource(Model.Label) %>   
               <% } %>
                
            </td>
            <td class="tcolumna2">
                
                <%=Html.DropDownList(string.Format("drw_{1}_{0}", Model.Name, pair.Order), new SelectList(Model.Schemas, "Id", "Name.SingleString", ""), Html.Resource("AboxReport, SelectASchema"), new { Class = "updateInput" })%>

                <%
                    if (pair.SelectedSchema != null)
                    {%>
                <%
                    if (pair.AllFields != null && pair.AllFields.Count > 0)
                    {%>
                <span id="Span1">,
                    <%=Html.Resource("Core, Valueof").ToLower() %>
                    <%=Html.DropDownList(string.Format("dvValue_{1}_{0}", Model.Name, pair.Order), new SelectList(pair.AllFields, "Id", "Name.SingleString", pair.SelectedField != null ? pair.SelectedField.Id.ToString() : ""), Html.Resource("Core, SelectEntity", Html.Resource("Core, Field")), new { Class = "updateInput" })%>
                    <%=Html.Resource("Core, Is").ToLower() %>
                </span>
                <%
                    if (pair.SelectedField != null)
                    {
                        if (pair.operators != null && pair.operators.Count > 0)
                        {%>
                 <%=Html.DropDownList("operator_" + pair.Order + "_" + Model.Name, new SelectList(pair.operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", pair.SelectedOperator), new { Class = "updateInput" })%>
                <%}%>
                <span id="dvValue_SpecificMetadata">
                    <%=pair.SelectedField.DrawSearchHtml(Html,pair.SelectedField,pair,Model.Name) %>
                    
                </span>
                <%} %>
                <% }
                    else
                    {%>
                <span id="Span2"><b>
                    <%=Html.Resource("Core, NotSearchableMetadata")%></b> </span>
                <% } %>
                <% } %>
                <%if (pair.Order!=0)
{%>
                (<a onclick="javaScript:DeleteMetadata('<%=pair.Order%>')" href="#" ><%=Html.Resource("Core, Delete")%></a>)
                <%
}%>
                <%if (pair.Order==0)
{%>
                <%=Html.HelpTooltip("SpecificMetadataSearchHelp", 0)%>
                <%
}%>
            </td>
            <%
                if (pair.Order==0)
                {%>
            <td class="tcolumnafiltro">
                <div class="vermasacciones">
                        <a id="addMetadata" href="#" class="vermas"><%=Html.Resource("Core, AddMetadata") %></a>
                </div>
            </td>                    
               <% } %>
        </tr>                
         <% } %>
    </tbody>
</table>
<%=Html.Hidden("metadataCount",Model.MetadataCriterias.Count)%>
<%=Html.Hidden("selectedMetadataToDelete")%>
<script type="text/javascript">
    $(document).ready(function() {
        $("#deleteSpecificCriteria").click(function() {
            $("#drw<%=Model.Name%>").val("");
            $("#update").val("true");
            $("#form").submit();
        });

        $("#addMetadata").click(function() {

            var count = $("#metadataCount").val();
            
            intCount = parseInt(count) + 1;

            $("#metadataCount").val(intCount);

            $("#update").val("true");
            $("#form").submit();
        });
    });

    function DeleteMetadata(index) {

        //$("#selectedMetadataToDelete").val(index);

        //$("#update").val("true");
        //$("#form").submit();
        var obj = $("#tr-" + index + "-SpecificMetadata");
        if (obj.length == 1) {
            obj.remove();
        }
    }
</script>

