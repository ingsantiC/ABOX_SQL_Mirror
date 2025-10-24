<%@ Import Namespace="System.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.ImportCompressViewModel>" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
<script type="text/javascript" src='<%= Url.Content("~/signalr/hubs") %>'></script>
<script type="text/javascript">

    const TOKEN = '<%=Model.Token%>';
    $(document).ready(function () {

        $("#import-form").submit(function (event) { event.preventDefault(); });

        $("#validate").click(function (e) {
            e.preventDefault();
            var importForm = $("#import-form")[0];
            $("#resultMessages").empty();
            if (importForm.checkValidity()) {
                formSubmit(this, importForm, "VALIDATING", AppConfig.baseUrl + 'Document/Compress/ValidateReactivation');
            } else {
                importForm.reportValidity();
            }
            
        });
        
        $("#reactivate").click(function (e) {
            e.preventDefault();

            // Clonar el formulario
            var importForm = $("#import-form")[0].cloneNode(true);
            $(importForm).find(':input').prop('disabled', false);

            $("#resultMessages").empty();
            if (importForm.checkValidity()) {
                formSubmit(this, importForm, "IMPORTING", AppConfig.baseUrl + 'Document/Compress/ExecuteReactivation');
            } else {
                importForm.reportValidity();
            }

        });
    });

    function formSubmit(_button, imporForm, modo, url) {
        
        var button = $(_button);
        _button.disabled = true;

        var formData = new FormData(imporForm);
        $.ajax({
            url: url,
            dataType: 'json',
            type: 'POST',
            data: formData,
            async: false,
            cache: false,
            contentType: false,
            processData: false,
            success: function (response) {
                
                if (!response.IsSuccess) {
                    _button.disabled = false;
                    alert(response.Message);
                }
                else {
                    if (modo == "VALIDATING") {
                        button.val('Validando...');
                    } else {
                        button.val('Reactivando...');
                    }
                }
                
            },
            error: function (err) {
                console.error(err)
                alert("Ocurrio un error, recargue la pagina y vuelva a intentarlo.");
            },
            complete: function (data) {
                
            }
        });

    }


</script>
</asp:Content>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("", "", FormMethod.Post, new { Id = "import-form", name = "import-form", enctype = "multipart/form-data" }))
        {

%>
    <div>
     <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <table id="filterTable" class="grid">
                <tbody>
                        <%=Html.Hidden("tokenClient", Model.Token) %>                                                                       
                     <tr>
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, XmlFile") %>:
                        </td>
                        <td class="tcolumna2">
                            <input id="xmlFile" type="file" size="70" name="xmlFile" accept=".xml" />
                            <%= Html.ValidationMessage("xmlFile") %>
                        </td>
                    </tr>
                    <tr class="ajaxFields">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, ElementsByBatch") %>:
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextBox("batchSize", 10, new{type="number", size="5", min="10"}) %>
                        </td>
                    </tr>
                    <tr class="ajaxFields">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, FileName") %> (Data/Import/):
                        </td>
                        <td class="tcolumna2">
                            <input id="xmlPath" type="text" size="70" name="xmlPath" />
                        </td>
                    </tr>
                </tbody>
            </table>
             <%=Html.SubmitButton("validate", Html.Resource("Core, Validate"))%> &nbsp;
            <%= Html.SubmitButton("reactivate", Html.Resource("Core, reactivate"), new{disabled="true", hidden="true"}) %>            
            
          </fieldset>
        </div>        
    </div>
    <% } %>
    <br /><br />
        <ul id="resultMessages">
        
        </ul>

<script type="text/javascript">

    var proxy = $.connection.hubSerializer;
    proxy.client.CustomerNotification = function (tokenClient, modo, notificationBody) {

        if (tokenClient != TOKEN) {
            return;
        }

        if (notificationBody.Message.trim() != "") {
            $("#resultMessages").append(notificationBody.Message);
        }

        const buttonValidate = $('#validate');
        const buttonReactivate = $('#reactivate');

        switch (modo) {
            case "VALIDATING":

                if (notificationBody.IsExecutionFinished) {
                    buttonValidate.val('Validar');
                    buttonValidate.prop('disabled', false)
                }

                if (notificationBody.IsExecutionFinished && notificationBody.IsSuccess) {
                    $('#import-form :input:not(:submit)').prop('disabled', true);
                    buttonValidate.prop('disabled', true)
                    buttonReactivate.prop('disabled', false);
                    buttonReactivate.prop('hidden', false);
                }

                if (!notificationBody.IsExecutionFinished) {
                    $.ajax({
                        url: AppConfig.baseUrl + 'Document/Compress/ConfirmActivity?tokenClient=' + TOKEN,
                        type: 'POST',
                        success: function (response) {
                        },
                        error: function (err) {
                            console.error("Error en ConfirmActivity:", err)
                        }
                    });
                }

                break;
            case "IMPORTING":

                if (notificationBody.IsExecutionFinished) {
                    buttonReactivate.val('Reactivar');
                }

                if (!notificationBody.IsExecutionFinished) {
                    $.ajax({
                        url: AppConfig.baseUrl + 'Document/Compress/ConfirmActivity?tokenClient=' + TOKEN,
                        type: 'POST',
                        success: function (response) {
                        },
                        error: function (err) {
                            console.error("Error en ConfirmActivity:", err)
                        }
                    });
                }

                break;
        }

        

    };

    $.connection.hub.start().done(function () {
        
    }).fail(function () {
        alert("No se pudo establecer la conexión con el servidor, por favor reintentelo mas tarde");
    });

</script>

</asp:Content>
