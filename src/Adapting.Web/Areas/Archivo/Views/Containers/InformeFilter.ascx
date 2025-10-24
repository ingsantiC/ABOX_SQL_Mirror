<%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<InformeFilter>" %>

<fieldset id="Filtroscampos1">
    <legend><%= Html.Resource("Core, Filters")%></legend>
    <%= Html.Hidden("pageSize") %>
    <table id="filterTable" class="grid dosfields">
        <tr>
            <td class="tcolumna1">
                    <label for="state">
                        <%= Html.Resource("Archivo, Warehouse")%></label>
                </td>
                <td class="tcolumna2">
                     <%=Html.DropDownList("bodega", new SelectList(Model.Bodegas, "Value", "Key", Model.Bodega ?? ""), Html.Resource(Html.Resource("Core, SelectEntity", Html.Resource("Archivo, Warehouse"))))%>
            </td>          
        </tr>

        <tr>
               
                <td class="tcolumna1">
                    <label for="">
                       <%= Html.Resource("Core, DateCreated")%></label>
                </td>
                <td class="tcolumna2">
                    entre <%= Html.DateTimePicker("fechaInicial", Model.FechaInicial)%>  y <%= Html.DateTimePicker("fechaFinal", Model.FechaFinal)%>
                </td>     
            </tr>

    </table>
    

    <%= Html.SubmitButton("Apply", Html.Resource("Core, Search"))%>
    
   <%if (Model.IsActive)
    {%>
        <%=Html.Button("Remove", Html.Resource("Archivo, ResetSearch"), HtmlButtonType.Button, "resetFilter();")%>
    <%}%>
    
</fieldset>