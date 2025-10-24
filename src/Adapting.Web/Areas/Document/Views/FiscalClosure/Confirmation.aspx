<%@ Import Namespace="System.Security.Cryptography.X509Certificates"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models.FiscalClosure" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<FiscalClosureModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">

    <script type="text/javascript">
        function Back() {
            var url = '<%=Url.Action("SelectFolders", "FiscalClosure", new { area = "Document" })%>';

            $("#form").attr("action", url);
            $("#form").submit();
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.AddScript(Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
            Url.Content("~/Content/JavaScript/ListFunctions.js"),
                                Url.Content("~/Content/Javascript/PopupLib.js"))%>
    <%
        using (Html.BeginForm("Confirm", ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post, new { id = "form" }))
        {%>
    <%=Html.Hidden("folders",Model.SelectFoldersString) %>
    <%=Html.Hidden("certificate",Model.Certificate!=null?Model.Certificate.SerialNumber:string.Empty) %>
    <%=Html.Hidden("privateKey", Model.PrivateKey) %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabSelectFolders">1.
                <%=Html.Resource("Document, SelectFolders")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectCertificate">2.
                <%=Html.Resource("Document, SelectCertificate")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectConfirm" class="selected">3.
                <%=Html.Resource("Document, Confirm")%></a> </li>
        </ul>
    </div>
    <div id="tabSelectFolders" class="tab-content">
        <table class="grid">
            <tr>
                <td>
                    <h3>
                        <%=Html.Resource("Document, ClosureInformation")%></h3>
                    <table align="left">
                        <tr>
                            <td class="tcolumna1">
                                <%=Html.Resource("Document, CloseDate") %>
                            </td>
                            <td class="tcolumna2">
                                <%= DateTime.Now.ToLongDateString() %>
                            </td>
                        </tr>
                        <tr>
                            <td class="tcolumna1">
                                <%=Html.Resource("Document, Certificate") %>
                            </td>
                            <td class="tcolumna2">
                                <%= Model.Certificate != null ? Model.Certificate.GetNameInfo(X509NameType.SimpleName, false) + " (" + Model.Certificate.SubjectName.Name + ")" : Html.Resource("Core, NotSelected") %>
                                <%=Html.ValidationMessage("CloseCondition")%>
                            </td>
                        </tr>
                        <tr>
                            <td class="tcolumna1">
                                <%=Html.Resource("Core, Description") %>
                            </td>
                            <td class="tcolumna2">
                                <%=Html.Hidden("description", Model.Name) %>
                                <%=Model.Name %>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <table class="grid">
            <tr>
                <td>
                    <h3>
                        <%=Html.Resource("Document, SelectedFolders")%></h3>
                    <%=Html.ValidationMessage("SelectedFolders")%>
                    <% if (Model.HasCaseFolders) { // TODO :: Si alguien sabe una forma más sencilla... 
                        Html.Grid(Model.SelectedFolders)
                            .Columns(column =>
                             {
                                 column.For(p => p.Title.SingleString).Encode(false).Named(Html.Resource("Core, Name"));
                                 column.For(p => p.Code).Encode(false).Named(Html.Resource("Core, Code"));
                                 column.For(p => p.Documents.Count()).Encode(false).Named(Html.Resource("Document, NumDocs"));
                                 column.For(p => p.CaseFolders.Count()).Encode(false).Named(Html.Resource("Document, NumCaseFolders"));
                                 column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(
                                     Html.Resource("Core, DateModified"));
                             })
                            .Empty(Html.Resource("Documents, NoFoldersSelectedForFiscalClosure").ToLower())
                            .Render();
                    } else {
                        Html.Grid(Model.SelectedFolders)
                            .Columns(column =>
                            {
                                column.For(p => p.Title.SingleString).Encode(false).Named(Html.Resource("Core, Name"));
                                column.For(p => p.Code).Encode(false).Named(Html.Resource("Core, Code"));
                                column.For(p => p.Documents.Count).Encode(false).Named(Html.Resource("Document, NumDocs"));
                                column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(
                                     Html.Resource("Core, DateModified"));
                            })
                            .Empty(Html.Resource("Documents, NoFoldersSelectedForFiscalClosure").ToLower())
                            .Render();
                    }
                    %>
                </td>
            </tr>
        </table>
    </div>
    <%=Html.SubmitButton("ConfirmButton",Html.Resource("Core, Continue"))%>
    <%=Html.Button("BackButton",Html.Resource("Core, Back"),HtmlButtonType.Button,"javascript:Back();") %>
    <%=Html.ActionLink(Html.Resource("Core, Cancel"),"Explore","Browser",new{area="Document"}, null) %>
    <%} %>
</asp:Content>
