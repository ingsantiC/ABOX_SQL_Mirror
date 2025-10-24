<%@ Import Namespace="Adapting.Core.Web.Models.Search" %>
<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<SearchFormViewModel>" %>

<script type="text/javascript">
    $(document).ready(function () {
        if ($('#tr-FileName').length) {
            $("#tr-FileName").children().appendTo('#fieldToMoveCriterias');
        }
        if ($('#tr-FileExtension').length) {
            $("#tr-FileExtension").children().appendTo('#fieldToMoveCriterias');
        }
        if ($('#tr-AnnexesFileNames').length) {
            $("#tr-AnnexesFileNames").children().appendTo('#fieldToMoveCriterias2');
        }
    });
</script>

<table class="grid" id="tblcriterions">
    <tbody>
        <%
            var criterias =
                Model.Criterias.Except(
                    Model.Criterias.Where(x => x.Name == "SpecificMetadata" || x.GetType() == typeof (FileCriteriaModel)));
            foreach (var criteria in criterias)
            {
                if (criteria != null)
                {%>
                     <%Html.RenderPartial(criteria.ViewName, criteria); %>
                <%}%>
          <%} %>
    </tbody>
</table>

<div id="BusquedaAvanzadaFiltros">
    <%
        if (Model.SpecificMetadataCriteria != null)
        {%>
    <fieldset id="FiltrosMetadata">
        
        <table width="100%" class="grid">
            <tbody>
                <tr>
                    <td>
                        <%Html.RenderPartial(Model.SpecificMetadataCriteria.ViewName, Model.SpecificMetadataCriteria); %>
                    </td>
                    <td class="tcolumnafiltro">
                        <div class="vermasacciones">
                            <a class="vermas" style="display: none;" href="#">Añadir metadato</a></div>
                    </td>
                </tr>
            </tbody>
        </table>
    </fieldset>
    <%} %>
    <%
        if (Model.FileCriteria != null)
        {%>
    <fieldset id="FieldsetAnnex">
        
        <table width="100%" class="grid">
            <tbody>
                <tr id="fieldToMoveCriterias">
                </tr>
                <tr>
                    <td>
                        <%Html.RenderPartial(Model.FileCriteria.ViewName, Model.FileCriteria); %>
                    </td>
                </tr>
                <tr id="fieldToMoveCriterias2">
                </tr>
            </tbody>
        </table>
    </fieldset>
    <%} %>
</div>
