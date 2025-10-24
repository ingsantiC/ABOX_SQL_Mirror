<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<DocumentFormViewModel>" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<h2>
    <%= Html.Resource("Core, NewEntity", Html.Resource("Document, Document"))%>
</h2>
<%= Html.Hidden("hasNotLinkedDocumentTypes", true)%>
<table id="uploadFileTable" cellspacing="7">
    <tbody>
        <tr>
            <td>
                <span><%=Html.Resource("Core, Type")%>: </span>
                <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "DocumentTypes", new { id = Model.Item.EntityType.Id, newMode = Model.IsNew(), hasNotLinkedDocumentTypes = true, modeType = Model.Item.Mode}), Html.Resource("Core, SelectType"), Model.Item.EntityType, "720", "500")%>
                <%=Html.ValidationMessage("hDocumentTypeId")%>
            </td>
        </tr>        
        <tr>
            <td>
                <span><%=Html.Resource("Core, Code")%>: </span>
                <%= Model.Item.Code %>
                <%=Html.Hidden("code", Model.Item.Code) %>
            </td>
        </tr>
        <tr>
            <td>
                <%=Html.Resource("Document, Title")%>:
                
                <% Html.RenderAction("CreateLocalizationPopupHome", "Dialogs",
                                      new
                                          {
                                              area = "Network",
                                              labelName = "title",
                                              value = new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                                              cultures = Model.Cultures,
                                              hideOtherCultures = true
                                          }); %>
            </td>
        </tr>
        <tr id="versionTr" style="<%=Html.ShowVersionRow(Model)%>">
                    <td>
                        <%=Html.Resource("Document, Version")%>
                        <%=Html.HelpTooltip("WrongVersion", 0) %>
                    <%=Html.TextBox("versionTextBox", Html.GetVersion(Model))%>
                    </td>
                </tr>
        <tr>
            <td>
                <span><%=Html.Resource("Core, File")%>:</span>
                <br />
                <% Html.RenderPartial("SwfUploader", Model.UploadFileForm); %>
            </td>
        </tr>
        <tr>
            <td>
                <div style="text-align: center">
                    <%= Html.AntiForgeryToken() %>
                    <%= Html.Hidden("quickNew", true) %>
                    <%= Html.Hidden("actionToRedirectQuickNew", Model.ActionToRedirect)%>
                    <%= Html.Hidden("fileName", string.Empty)%>
                    <%= Html.Hidden("author", this.ViewContext.HttpContext.User.Identity.Name)%>                    
                    <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Button, string.Format("javaScript:SubmitFormWithSwfUpload(\'{0}\',this,\'{1}\',\'{2}\');", string.Empty, MessageType.Info, Html.Resource("Core, WaitUploadingFile")))%>                     
                </div>
            </td>
        </tr>
    </tbody>
</table>
<%--<%= Html.CustomFields(Model.Item.EntityType, Model.Item, true)%>--%>

<script type='text/javascript'>

    $('#form').submit(function () {
        var id = $('#hDocumentTypeId').val();
        var Url = '<%=Url.Action("Explore", "Browser", new { Id = "param-id" })%>';
        Url = Url.replace("param-id", id);
        $('#actionToRedirectQuickNew').val(Url);
    });
</script>