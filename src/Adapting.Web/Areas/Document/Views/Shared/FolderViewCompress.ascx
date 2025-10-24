<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Core.Contents"%>
<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<CompressDocumentViewModel>" %>

<style>
    .container-relations {
        margin: 0;
        display: inline-block;
        width: 100%
    }
    .doc-relation {
        margin-bottom: 8px;
    }
    .icon-mimeType {
        margin: 0;
        float: left;
    }
    .relation-nameAndCode {
        margin: 0;
        display: block;
    }
    .relation-folder {
        margin-top: 2px;
        display:flex;
    }
    .icon-folder {
        margin-right: 3px;
    }
    .name-code {
        margin: 0;
    }
    .img-icon>img {
        width: 30px;
    }
    .containerData {
        display: grid;
    }
    #grid1 {
        width: 100%;
        float: left;
        clear: none;
        display: block;
        margin-left: 1rem;
    }
</style>

<div class="containerData">
    <%=Html.Hidden("IdFolder", Model.ItemFolder.Id) %>
    <div class="pricipalData">
        <table class="grid" id="grid1" display: block; margin-left: 1rem;">
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Code")%>:</td>
                <td class="tcolumna2"><%=Model.ItemFolder.Code%> <%=Html.IdentificationInformationExpander("additionalIdentificationInformation", Model.ItemFolder.AboxId)%></td>

            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, CaseFolderType")%>:</td>

                <td style="padding-bottom: .5rem;" >
                    <% if (Model.ExistFolderType && Model.ItemFolder.FolderTypeCompressed != null)
                        {
                            if (Model.FolderTypeActive != null)
                            {
                                Html.ShowImageLink(Model.FolderTypeActive.Image, FileRepository.ImageTypeRepository,
                                                 Model.FolderTypeActive.Name.SingleString,
                                                 new Guid(DocumentType.DefaultDocTypeImageId), "width='16'",
                                                 Url.Action("Show", "CaseFolderTypes",
                                                            new { area = "Document", id = Model.FolderTypeActive.Id }, null));
                                if (Model.FolderTypeActive.IsLocked)
                                {
                                    Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, BlockedDocumentType"));
                                }
                            }
                            Response.Write(Html.ActionLink( Model.ItemFolder.FolderTypeCompressed.Code+" - "+ Model.ItemFolder.FolderTypeCompressed.Name, "Show", "CaseFolderTypes", new { area = "Document", id = Model.ItemFolder.FolderTypeCompressed.AboxId }, null)); %>
                            <div style="display: inline-block" moredetails="Document/Documents/GetMinDocumentTypeInfo">
                                <%=Html.Image("~/Content/Images/help.png",new {Id = Model.ItemFolder.FolderTypeCompressed.AboxId})%>
                            </div>
                      <%}
                       else if (Model.ItemFolder.FolderTypeCompressed != null)
                       {
                           Response.Write(Model.ItemFolder.FolderTypeCompressed.Name); %>
                           <div style="display: inline-block" moredetails="Document/Compress/GetMinDocumentTypeCompressedInfo">
                                <%=Html.Image("~/Content/Images/help.png",new {Id = Model.ItemFolder.FolderTypeCompressed.Id})%>
                           </div>
                    <%}
                        else if (Model.ItemFolder.TrdId != Guid.Empty)
                        {
                            Response.Write(Model.ItemFolder.Trd.Name); %>
                           <div style="display: inline-block" moredetails="Document/Compress/GetMinTrdInfo">
                                <%=Html.Image("~/Content/Images/help.png",new {Id = Model.ItemFolder.Trd.Id})%>
                           </div>
                      <%}
                    %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, Author")%>:</td>
                <td class="tcolumna2">
                    <%= Model.ItemFolder.Author %>          
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%
                        if (Model.ItemFolder.ParentCompressed != null)
                        {
                            if(Model.ItemFolder.ParentCompressed.FolderTypeCompressed != null) {
                                if (Model.ItemFolder.ParentCompressed.FolderTypeCompressed.Entity.ToLower() == "casefolder")
                                {%>
                                <%=Html.Resource("Document, CaseFolder")%>:
                                <%
                                }
                                else
                                {%>
                                <%=Html.Resource("Document, ParentFolder")%>:
                                <%
                                }
                            }
                            else if (Model.ItemFolder.ParentCompressed.TrdId != Guid.Empty)
                            {
                                if (Model.ItemFolder.ParentCompressed.Trd.EntityTypeRef != null && Model.ItemFolder.ParentCompressed.Trd.EntityTypeRef.Entity.ToLower() == "casefoldertype")
                                {%>
                                    <%=Html.Resource("Document, CaseFolder")%>:
                                <%}
                                else
                                {%>
                                    <%=Html.Resource("Document, ParentFolder")%>:
                                <%
                                }
                            }
                        }
                    %>
                </td>
                <td style="padding-bottom: .5rem;" moredetails="true">

                    <% if (Model.ExistFolder && Model.ItemFolder != null && Model.ItemFolder.ParentCompressed != null)
                        {
                            if (Model.FolderActive != null)
                            {
                                if (string.Equals(Model.FolderActive.EntityDiscriminator, "casefolder", StringComparison.OrdinalIgnoreCase))
                                {                        
                        %>
                                <%=Html.DrawFolderInheritance((Model.FolderActive.Parent != null) ? Model.FolderActive.Parent : null, "Browser")%>
                <%=Html.SubfolderInformationImage(Model.FolderActive.Parent, true, Model.FolderActive.Parent is CaseFolder) %>
                    <%
                        
                                }

                                if (string.Equals(Model.FolderActive.EntityDiscriminator, "folder", StringComparison.OrdinalIgnoreCase))
                                {
                                    Response.Write(Html.ActionLink(Model.ItemFolder.ParentCompressed.Name, "Explore", "Browser", new { Id = Model.ItemFolder.ParentCompressed.AboxId, area = "Document" }, null));
                                }
                            }
                            else
                            {
                                var entityDiscriminator = Model.ItemFolder.ParentCompressed.FolderTypeCompressed != null ?
                                    Model.ItemFolder.ParentCompressed.FolderTypeCompressed.Entity :
                                    Model.ItemFolder.ParentCompressed.TrdId != Guid.Empty ? Model.ItemFolder.ParentCompressed.Trd.EntityTypeRef.Entity : "CaseFolder";

                                if (entityDiscriminator.Contains("casefolder") || entityDiscriminator.Contains("CasefolderType"))
                                {
                                    Response.Write(Html.ActionLink(Model.ItemFolder.ParentCompressed.Name, "Contents", "CaseFolders", new { Id = Model.ItemFolder.ParentCompressed.AboxId, area = "Document" }, null));
                                }
                                else
                                {
                                    Response.Write(Html.ActionLink(Model.ItemFolder.ParentCompressed.Name, "Explore", "Browser", new { Id = Model.ItemFolder.ParentCompressed.AboxId, area = "Document" }, null));
                                }
                            }
                        }
                        else
                        {
                            if(Model.ItemFolder.ParentCompressed!=null)
                            {
                                Response.Write(Model.ItemFolder.ParentCompressed.Name); %>
                                <div style="display: inline-block" moredetails = "Document/Compress/GetMinFolderCompressedInfo">
                                    <%=Html.Image(Url.Content("~/Content/Images/help.png"), new { Id = Model.ItemFolder.ParentCompressed.Id })%>
                                </div>
                            <%
                            }
                        }
                    %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, DateCreated") %>:</td>
                <td class="tcolumna2"><%= Model.ItemFolder.DateCreated.ToLocalTime()  %> </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, DateModified") %>:</td>
                <td class="tcolumna2"><%= Model.ItemFolder.DateModified.ToLocalTime() %> </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, OfficialDateDocument") %>:</td>              
                <td class="tcolumna2"><%= Model.ItemFolder.OfficialDate.HasValue ? Model.ItemFolder.OfficialDate.Value.ToLocalTime().ToString() : string.Empty %></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Description") %>:</td>
                <td class="tcolumna2"><%= HttpUtility.HtmlDecode(Model.ItemFolder.Description)%></td>
            </tr>
           <% if (Model.ItemFolder.DataSourceCompress != null)
               {%>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Source") %>:</td>
                <td class="tcolumna2"><%= Model.ItemFolder.DataSourceCompress.Name %></td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Container") %>:</td>
                <td class="tcolumna2" style="display:flex;"><%=Model.CreateHmltPopup(Html, Url, Model.ContainerId) %> <div id="container_popup"></div></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, LevelRisk") %>:</td>
                <td class="tcolumna2"  ><%=Model.levelRisk  %></td>

            </tr>
        </table>
    </div>
</div>
        
<script>
    $(document).ready(function () {
        $("#autocompleteContainer").focus(function () {
            $("#SelectContainer").val("");
            $("#autocompleteContainer").val("");
        });

        GetContainerName();
    });

    function openDialogPopup_Container(url) {
        $("#container_popup").append('<div id="popup_containers" title="<%=Html.Resource("Core, SelectEntityPermissions", new object[] { Html.Resource("Core, Container") }) %>"></div>');

        $("#popup_containers").dialog({
            bgiframe: true,
            modal: true,
            open: function () { openPopupDialog_container(url); },
            autoOpen: false,
            height: 400,
            width: 400,
            close: function () { deletePopup_container(this); },
            buttons: {
                    "<%=Html.Resource("Core, Cancel")%>": function () {
                        $(this).dialog('close');
                    },
                    "<%=Html.Resource("Core, Save")%>": function () {

                        //let sendData = JSON.parse(dataJson);
                        let folderId = $('#IdFolder').val();
                        let containerId = $('#SelectContainer').val();

                        if (folderId && containerId) {
                            $.ajax({
                                url: '<%=Url.Content("~/Archivo/Containers/AssignFolderCompressedToContainer") %>',
                                dataType: 'json',
                                type: 'POST',
                                data: { folderCompressedId: folderId, codeContainer: containerId },
                                timeout: 300000,
                                async: false,
                                success: function (value) {
                                    if (value) {
                                        alert("<%=Html.Resource("Core, SavedData")%>");
                                        location.reload();
                                    }
                                    else {
                                        alert("Ha ocurrido un error ");
                                    }
                                },
                                error: function (error) {
                                    alert("Ha ocurrido un error ");
                                }
                            });

                            $(this).dialog('close');
                        }
                        else {
                            alert("<%=Html.Resource("Core, SelectEntity", new object[] { Html.Resource("Core, Container") }) %>");
                        }
                    }
                }
            });

        $("#popup_containers").dialog("open");
    }

    function GetContainerName() {
        let element = $("#urlContainer");
        if (element) {
            $.ajax({
                url: '<%=Url.Content("~/Archivo/Containers/GetContainer") %>',
                dataType: 'json',
                type: 'POST',
                data: { id: '<%=Model.ContainerId%>' },
                timeout: 300000,
                async: false,
                success: function (value) {
                    if (value && value != 'null') {
                        let json = JSON.parse(value);
                        $("#urlContainer").html(json.Name)
                    }
                },
                error: function (error) {
                    console.log(error);
                }
            });
        }
    }

    function deletePopup_container(popup) {
        $(popup).dialog("destroy");
        $(popup).remove();
    }

    function openPopupDialog_container(url) {

        let htmlResult = "<div style='width: 100%;'>";
        //autocompleteContainer
        htmlResult += `<input type='text' id='autocompleteContainer' style='width: 95%;'><input type='hidden' id='SelectContainer'>`;
        htmlResult += "</div>";

        $("#popup_containers").html("<div style='display:flex;'>" + htmlResult + "</div>");

        createAutocompleteContainerFun("autocompleteContainer", "", url);
    }

    function createAutocompleteContainerFun(selector, search, url) {

        var input = $("#" + selector);
        if (input.length !== 0) {
            input.autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: url,
                        type: "post",
                        dataType: "json",

                        data: {
                            search: $("#" + selector).val()
                        },

                        success: function (data) {
                            if (data !== "") {
                                response($.map(data, function (item) {

                                    return {
                                        label: item.value + " [" + item.code + "]",
                                        value: item.value + " [" + item.code + "]",
                                        val: item.code
                                    };
                                }));
                            }
                        }
                    });
                },
                select: function (event, ui) {
                    $("#SelectContainer").val(ui.item.val)
                        .trigger('change');
                    $(".ui-autocomplete").hide();
                }, minLength: 3,
                close: function (event, ui) {
                    if ($(this).val() === "") {
                        $("#SelectContainer").val("")
                            .trigger('change');
                    }
                }
            }).focus(function (event, ui) {
                if ($(this).val() === "") {
                    $(this).autocomplete("search");
                }
            });
        }
    }
</script>