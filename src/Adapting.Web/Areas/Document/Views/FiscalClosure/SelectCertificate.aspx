<%@ Import Namespace="Adapting.Document.Models.FiscalClosure" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<FiscalClosureModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">

    <script type="text/javascript">
        function Back() {
            var url = '<%=Url.Action("FiscalClosure","FiscalClosure",new{area="Document"}) %>';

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
        using (Html.BeginForm("SelectCertificate", ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post, new { id = "form" }))
        {%>
    <%=Html.Hidden("folders",Model.SelectFoldersString) %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabSelectFolders">1.
                <%=Html.Resource("Document, SelectFolders")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectCertificate" class="selected">2.
                <%=Html.Resource("Document, SelectCertificate")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectConfirm">3.
                <%=Html.Resource("Document, Confirm")%></a> </li>
        </ul>
    </div>
    <div id="tabSelectFolders" class="tab-content">
        <table class="grid">
            <tbody>
                <tr>
                    <td class="tcolumna1">
                        <label for="cartificate">
                            <%=Html.Resource("Document, Certificate") %>
                            *</label>
                    </td>
                    <td class="tcolumna2">
                        <%=Html.DropDownList("certificate", new SelectList(Model.AllCertificates,"Value","Key"), Html.Resource("Core, SelectEntity",Html.Resource("Document, Certificate")))%>
                        <%=Html.ValidationMessage("certificate")%>
                        <%=Html.ValidationMessage("CloseCondition")%>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1">
                        <label for="privateKey">
                            <%=Html.Resource("Core, PrivateKey") %></label>
                    </td>
                    <td class="tcolumna2">
                        <%=Html.Password("privateKey") %>
                        <%=Html.ValidationMessage("privateKey")%>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1">
                        <label for="a">
                            <%=Html.Resource("Core, Description") %></label>
                    </td>
                    <td class="tcolumna2">
                        <%= Html.TextBox("name", Model.Name, new{size=90}) %>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Document, SelectedFolders") %>
                    </td>
                    <td class="tcolumna2">
                        <div style="min-height: 50px; min-width: 100px;">
                            <%
                                if (Model.SelectedFolders != null)
                                {
                                    foreach (var folder in Model.SelectedFolders)
                                    {%>
                            <span id="target-<%=folder.Id%>">
                                <%=folder.Title.SingleString%></span> ,
                            <%
                                }
                                }%>
                        </div>
                        <%=Html.ValidationMessage("SelectedFolders")%>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <%=Html.SubmitButton("ContinueButton",Html.Resource("Core, Continue")) %>
    <%=Html.Button("BackButton",Html.Resource("Core, Back"),HtmlButtonType.Button,"javascript:history.back(1);") %>
    <%=Html.ActionLink(Html.Resource("Core, Cancel"),"Explore","Browser",new{area="Document"}, null) %>
    <%} %>
</asp:Content>
