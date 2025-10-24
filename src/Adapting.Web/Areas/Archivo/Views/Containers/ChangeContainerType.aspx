<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Archivo.Models"%>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<ContainerFormViewModel>" %>


<asp:Content ContentPlaceHolderID="MainContent" ID="BodyContent" runat="server">

 <%=Html.AddScript(Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
          Url.Content("~/Content/JavaScript/PopupLib.js"))%>

            <script type="text/javascript">

                function ChangeCaseFolderType() {
                    if (confirm('<%=(new MvcHtmlString(Html.Resource("Archivo, AreYouSureChangeContainerType")))%>')){
                        $("#form").submit();
                    }
                }
                function ChangeCombo(Guid, Url,containerId) {

                    $.ajax({
                        url: Url,
                        type: 'post',
                        dataType: 'json',
                        data: 'containerId=' + containerId + '&entityType=' + Guid,
                        success: function (data) {
                            console.log(data);
                            if (data) {
                                $('.Organization').show();
                                $('.Almacen').show();

                            }
                            else {
                                $('.Organization').hide();
                                $('.Almacen').hide();
                            }

                        }


                    }
                );
                    }
                    $(document).ready(function () {
                        $('#ContainerType').trigger('onchange');
                       



                    });
                
                </script> 
    
      
   <div id="Previsualizar">
        <a href="#" class="vermas"><%=Html.Resource("Core, Preview")%></a>
    </div>
    <% using (Html.BeginForm("ChangeContainerType", "Containers", FormMethod.Post, new { id = "form", name = "form" }))
       {%>
    <%=Html.HiddenFor(x => x.Id)%>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core, BasicData")%></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                   <%=Html.Resource("Archivo, CurrentContainerType")%>
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.EntityType.Name.SingleString%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, NewContainerType")%>
                </td>
            
                <td class="tcolumna2">                                                
                  <%=Html.DropDownList("ContainerType", new SelectList(Model.AllContainerTypes, "Id", "Name.SingleString",(Model.EntityType!=null)?Model.EntityType.Id.ToString():""),new { onchange = string.Format("ChangeCombo($(this).val(),'{0}','{1}');", Url.Action("AllowDocuments", "Containers"),Model.Item.Id) })%>
                                       
                    <%=Html.ValidationMessage("containerType")%>
                </td>


                </tr>  
                
                    <tr class="Organization">
                    <td class="tcolumna1">
                    <%=Html.Resource("Core, Organization")%>
                    </td>       
                   <td class="tcolumna2">          
                                <%=Html.ModalPopupWithUniqueResult<Organization, Guid>("hOrganizations",
                                                                           Url.Action("ShowPopupOrganizations",
                                                                                      "Organizations",
                                                                              new { area = "Network", SingleResult = true, labelName = "hOrganizations" }), "",
                                                                           Model.Item.Organizations, "900", "600"
                                                                           )%>  
                                                                           <%=Html.ValidationMessage("hOrganizations")%>
                                                                            </td>
                                                                            
                                                                            </tr>   
                                                                             
                    <tr class="Almacen"> 
                    <td class="tcolumna1">
                    <%=Html.Resource("Archivo, Almacen")%>
                    </td>  
                   
                       
                   <td class="tcolumna2">          
                                 <%=Html.DropDownList("almacen", new SelectList(Model.AllAlmacenes, "key", "value"))%>
                                  <%=Html.ValidationMessage("almacen")%>
                
                                                                            </td>                                  
                     
                 
            </tr>
                  
                
           
    
   
        </table>
    </div>
    
    <div id="Caccionesficha">
        <%=Html.AntiForgeryToken()%>
        <%=Html.Hidden("accept", Html.Resource("Core, Accept"))%>
        <%=Html.Hidden("cancel", Html.Resource("Core, Cancel"))%>
        <%=Html.Hidden("selectedTab", Model.SelectedTab)%>
        <%=Html.Hidden("actionToRedirect", "")%>
        <%=Html.Button("saveButton", Html.Resource("Document, ChangeCaseFolderType"),
                                         HtmlButtonType.Button, "javaScript:ChangeCaseFolderType();")%>
        <%=Html.ActionLink(Html.Resource("Core, Cancel"), "Show", "Containers",
                                             new {Id = Model.Item.Id}, null)%>
    </div>
    <% } %>
</asp:Content>
