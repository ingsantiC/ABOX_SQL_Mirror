<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<CompressDocumentViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<style>
    #imagendocumento>a>img, #imagendocumento>img {
        width: 2.8rem;
    }
    #Datosdocumento {
    /*    padding: 0 0 3em 0;*/
        width: 100%;
    }
    #imagendocumento {
        margin-left: 1em;
    }
    .valuesTrd {
        display: flex;
        margin-top: .5em;
    }
    .valuesTrdItem {
        margin-right: .5em;
    }
    .valuesTrdItem > label {
        font-weight: bold;
    }
</style>
<div id="Datosdocumento">
    <!-- Draw Document Main File Image Link -->
    <%=Html.Hidden("idCompress", Model.ItemFolder.Id) %>
    <div id="imagendocumento">
        <% var entityDiscriminator = Model.ItemFolder.FolderTypeCompressed != null ?
                                    Model.ItemFolder.FolderTypeCompressed.Entity :
                                    Model.ItemFolder.TrdId != Guid.Empty ? Model.ItemFolder.Trd.EntityTypeRef.Entity : "CaseFolder"; %>

        <%if (entityDiscriminator.Contains("casefolder") || entityDiscriminator.Contains("CasefolderType"))
            {
        %>
            <%=Html.Image("~/Content/Images/mycasefolders_logo.png") %>
        <%} else { %>
            <%=Html.Image("~/Content/Images/emptyfolder.png") %>
        <%} %>

    </div>
    <div id="datodocumento1">
        <% if (Model.ItemFolder.AboxId != Guid.Empty)
            {%>
                <%=Html.ActionLink(Html.Encode(Model.ItemFolder.Name != null ? Model.ItemFolder.Name : ""), "Show","CaseFolders", new { Id = Model.ItemFolder.AboxId, area = "Document" }, new { })%>
            <%}
            else
            {%>
                <%=Html.Encode(Model.ItemFolder.Name != null ? Model.ItemFolder.Name : "")%>
            <%}%>
         
                
    </div>
    <div id="datodocumento2">
        <%= Model.ItemFolder.Code %>
    </div>
    <div id="datocasefolder3" style="display: flex; flex-direction: column;">
	<ul>
		<li>
			<%=Model.ItemFolder.FolderTypeCompressed != null ? Model.ItemFolder.FolderTypeCompressed.Name : 
                    Model.ItemFolder.TrdId != Guid.Empty ? Model.ItemFolder.Trd.Name : "" %>
		</li>
        <li>
            <% if (Model.ServiceId != Guid.Empty) {%>
                <% if (Model.StateService == "Solicitado") { %>
                    <b><%=Html.Resource("Core, Requested") %>:</b> <%=Html.ActionLink(Html.Resource("Core, GotoEntity", new object[] { Html.Resource("Core, Service") }),"Show","Services", new { Id=Model.ServiceId, area="Archivo" }, new { }) %>
                <%} %>

                <% if (Model.StateService == "Realizado") { %>
                    <b><%=Html.Resource("Core, Borrowed") %>:</b> <%=Html.ActionLink(Html.Resource("Core, GotoEntity", new object[] { Html.Resource("Core, Service") }),"Show","Services", new { Id=Model.ServiceId, area="Archivo" }, new { }) %>
                <%} %>
            <%} %>
        </li>
	</ul>
    <%= Model.GetValueTrd(Model.ItemFolder, Html) %>
    <div id="container_popup"></div>
</div>
</div>

<script>
    $(document).ready(function () {
        $("#editValueTrd").click(function (e) {
            e.preventDefault();

            $("#container_popup").append('<div id="popup_valuetrd" title="<%=Html.Resource("Core, Edit") %>"></div>');

            $("#popup_valuetrd").dialog({
                bgiframe: true,
                modal: true,
                open: function () { openPopupDialog_trd(); },
                autoOpen: false,
                height: 400,
                width: 400,
                close: function () { deletePopup_trd(this); },
                buttons: {
                    "<%=Html.Resource("Core, Cancel")%>": function () {
                        $(this).dialog('close');
                    },
                    "<%=Html.Resource("Core, Save")%>": function () {

                        let dataJson = "{ ";
                        $.each($(".input_trd"), function (index, item) {
                            let val = item.value == "NULL" || item.value === "" ? null : item.value;

                            if (index == 0)
                                dataJson += `"${item.name}": ${val != null ? val.toLowerCase() : val}`;
                            else
                                dataJson += `, "${item.name}": ${val != null ? val.toLowerCase() : val}`;
                        });

                        dataJson += ', "e": null, "f":null, "isFolder": true, "id": "' + $("#idCompress").val()+'"';
                        dataJson += " }";

                        let sendData = JSON.parse(dataJson);

                        $.ajax({
                            url: '<%=Url.Content("~/Document/Compress/SaveValuesTrd") %>',
                            dataType: 'json',
                            type: 'POST',
                            data: sendData,
                            timeout: 300000,
                            async: false,
                            success: function (value) {
                                if (value) {
                                    alert(value.message);

                                    if (value.state)
                                        location.reload();
                                }
                            },
                            error: function (error) {
                                console.log(error);
                                alert("Ha ocurrido un error ");
                            }
                        });

                        $(this).dialog('close');
                    }
                }
            });

            $("#popup_valuetrd").dialog("open");
        });

        $('.input_trd').live('change', function () {
            if (this.name != "ag" && this.name != "ac") {
                this.value = this.checked;
            }
        });

    });

    function deletePopup_trd(popup) {
        $(popup).dialog("destroy");
        $(popup).remove();
    }

    function openPopupDialog_trd() {

        let htmlResult = "<table class=\"grid\" id=\"grid1\" style=\"display: block; margin-top: 2em;\">";

        $.each($(".valuesTrdItem > label"), function (index, item) {

            let title = item.title;
            let code = $(item).attr("code");
            let val = $(item).attr("val");

            htmlResult += "<tr>";
            htmlResult += "<td class='tcolumna1'>" + title + ":</span>";

            htmlResult += "<td class='tcolumna2'>";

            if (code === "AG" || code === "AC") {
                htmlResult += "<input type='number' name='" + code.toLowerCase() + "' class='input_trd' value='" + val + "'>";
            }
            else {
                htmlResult += `<input type='checkbox' name='${code.toLowerCase()}' class='input_trd' value='${val}' ${val == "True" ? "checked" : "" }>`;
            }

            htmlResult += "</td>";

            htmlResult += "</tr>";
        });

        htmlResult += "</table>";

        $("#popup_valuetrd").html("<div style='display:flex;'>" + htmlResult + "</div>");
    }
</script>
