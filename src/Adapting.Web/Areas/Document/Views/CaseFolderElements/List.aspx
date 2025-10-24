<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>


<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<CaseFolderElementListViewModel>" %>

<asp:Content  ContentPlaceHolderID="Head" ID="CaseFolderElementListHead" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
            Url.Content("~/Content/Javascript/OrderFunctions.js"))%>
    <script type="text/javascript">
        var controller = "CaseFolderElements";
        var area = "Document";
    </script>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" ID="CaseFolderElementListContent" runat="server">

<% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
<% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>     

 <div id="tabStructure" class="tab-content">
 
    <%using (Html.BeginForm("List", "CaseFolderElements", FormMethod.Post, new { id = "form" }))
      { %>
                <div class="listadoentabs">					
                    <h3><%=Html.Resource("Document, ExpectDocuments")%></h3> 
                    <div id="ListContent">
                        <div class="Caccioneslistado">
                            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>                            
                            <div class="Caccionesindependientes">
                              <%=Html.Button("newExpectDocument",
                                                   Html.Resource("Core, New") + " " + Html.Resource("Document, ExpectDocument").ToLower(),
                                                                                                                       HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("New", "CaseFolderElements", new { caseFolderType = Model.RelatedCaseFolderType.Id })))%>
                            </div>
                        </div>
                        
                        <div id="ajaxGrid">
                            <%Html.RenderPartial("Grid", Model); %>
                        </div>

                        
                        <div class="Caccioneslistado">
                            
                                <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                            
                            <div class="Caccionesindependientes">
                                <%=Html.Button("newExpectDocument",
                                                   Html.Resource("Core, New") + " " + Html.Resource("Document, ExpectDocument").ToLower(),
                                                                                                                       HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("New", "CaseFolderElements", new { caseFolderType = Model.RelatedCaseFolderType.Id })))%>
                            </div>
                        </div>    
                    </div>
                </div>  
        <%} %>            

 </div>
 <% Html.RenderPartial("ViewActions", Model); %>

</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>  
</asp:Content>