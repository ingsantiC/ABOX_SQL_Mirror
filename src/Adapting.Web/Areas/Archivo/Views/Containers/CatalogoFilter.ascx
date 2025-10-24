<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Archivo.Models.ContainerFilter>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<fieldset id="Filtroscampos1">
  <%= Html.AddScript(Url.Content("~/Content/JavaScript/PopupLib.js"))%>
    
    <script type="text/javascript">
        // Filtros
        $(document).ready(function () {


            $('#showFilters').live("click", function () {
                var filterType = $("#searchIn").val();
                
                if (filterType == "containers") {
                    $('.trFolderAdvancedFilter').show();
                }
                $('#showContainers').hide();
                $('#hideContainers').show();
                $('#containersTable').removeClass();
                $('#containersTable').addClass("grid");
            });

            $('#hideContainers').live("click", function () {
                $('.trContainerAdvancedFilter').hide();
                $('#showContainers').show();
                $('#hideContainers').hide();
                $('#containerTable').removeClass();
                $('#containerTable').addClass("grid dosfields");
            });

            $('#searchIn').live("change", function () {
                if ($('#filterTable').attr("class") == "grid") {
                   if ($(this).val() == "folders") {
                       $('.trContainerAdvancedFilter').show();
                    }
                }
            }
            );
        });
    </script>

    <legend><%= Html.Resource("Core, Filters")%></legend>
    <%= Html.Hidden("pageSize") %>
    
    <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
    
    <%if (Model.IsActive)
    {%>
        <%=Html.Button("Remove", Html.Resource("Core, ResetFilter"),HtmlButtonType.Button, "resetFilter();")%>
    <%}%>
    
   </fieldset>
