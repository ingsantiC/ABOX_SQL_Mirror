<%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<ServiceFilter>" %>
<script type="text/javascript">
    // Filtros
    $(document).ready(function () {


        $('#showFilters').live("click", function () {
            var filterType = $("#searchIn").val();

            $('.trServiceAdvancedFilter').show();

            $('#showFilters').hide();
            $('#hideFilters').show();
            $('#filterTable').removeClass();
            $('#filterTable').addClass("grid");
        });

        $('#hideFilters').live("click", function () {
            $('.trServiceAdvancedFilter').hide();
            $('#showFilters').show();
            $('#hideFilters').hide();
            $('#filterTable').removeClass();
            $('#filterTable').addClass("grid dosfields");
        });

    });
</script>
<fieldset id="Filtroscampos1">
    <legend>
        <%= Html.Resource("Core, Filters")%></legend>
    <%= Html.Hidden("pageSize") %>
    <table id="filterTable" <% if(Model.ShowFullFilter){%> class="grid" <%} else{%> class="grid dosfields"
        <%}%>>
        <tr>
            <td class="tcolumna1">
                <label for="filterString">
                    <%= Html.Resource("Core, Name")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterString")%>
            </td>
            <td class="tcolumna1">
                <label for="code">
                    <%= Html.Resource("Core, Code")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("code")%>
            </td>
            <td class="tcolumna1">
                <label>
                    <%= Html.Resource("Core, State")%></label>
            </td>
            <td class="tcolumna2">
                <%--<%= Html.DropDownList("state", new SelectList(Model.States, "key", "value", Model.ServiceState), "Todos")%>--%>
                <%=Html.DropDownList("state", new SelectList(Model.States, "Value.StateName", "Key", Model.ServiceState != null ? Model.ServiceState : ""), Html.Resource(Html.Resource("Core, SelectEntity", Html.Resource("Workflow, WorkflowState"))))%>
            </td>
        </tr>
        <tr class="trServiceAdvancedFilter" <%if(!Model.ShowFullFilter){%> style="display: none"
            <%}%>>
             <td class="tcolumna1">
                <label>
                    <%= Html.Resource("Archivo, ServiceType")%></label>
            </td>
            <td class="tcolumna2">
                <%--<%= Html.DropDownList("ServiceType", new SelectList(Model.AllServiceTypes, Model.ServiceType), "Todos")%>--%>
                <%=Html.DropDownList("ServiceType", new SelectList(Model.ServicesTypes, "Value", "Key", Model.ServiceType != null ? Model.ServiceType : ""), Html.Resource(Html.Resource("Core, SelectEntity", Html.Resource("Archivo, ServiceType"))))%>
            </td>
            <td class="tcolumna1">
                <label>
                    <%= Html.Resource("Archivo, ShowServiceClosed")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.CheckBox("ShowServiceClosed", Model.ShowClosed)%>
            </td>
            <td class="tcolumna1">
                <label>
                    <%= Html.Resource("Archivo, DevolucionIncompleta")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.CheckBox("DevolucionIncompleta", Model.DevolucionIncompleta)%>
            </td>
             <td class="tcolumna1">
            <label>
                <%= Html.Resource("Archivo, DevueltosCompletos")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.CheckBox("DevueltosCompletos", Model.DevueltosCompletos)%>
            </td>
            
            
        </tr>
        <%--<tr class="trServiceAdvancedFilter" <%if(!Model.ShowFullFilter){%> style="display: none"
            <%}%>>
           
            <td class="tcolumna1">
                <label>
                    <%= Html.Resource("Archivo, DevueltosCompletos")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.CheckBox("DevueltosCompletos", Model.DevueltosCompletos)%>
            </td>
        </tr>--%>
    </table>
    <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
    <%if (Model.IsActive)
      {%>
    <%=Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button,"resetFilter();location.href='Services/ResetFilter'")%>
    <%}%>
    <a href="javascript:;" id="showFilters" class="vermas" <% if(Model.ShowFullFilter){%>
        style="display: none" <%}%>>Más filtros</a> <a href="javascript:;" id="hideFilters"
            class="vermenos" <% if(!Model.ShowFullFilter){%> style="display: none" <%}%>>Ocultar
            filtros</a>
</fieldset>
