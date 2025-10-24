<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %> 
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Web.Extensions" %> 
<%@ Import Namespace="Adapting.Core.Metadata" %> 
<%@ Import Namespace="Adapting.Network.Web.Helpers" %> 
<%@ Import Namespace="Adapting.Core.Web.Metadata" %> 

<script type="text/javascript">
    $(document).ready(function () {        
    });
</script>

<div>

  <table class="grid">

          <tr id="trDefaultValue" >
              <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue") %></td>
              <td class="tcolumna2">
                  <span id="OrganizationDataBaseLinkFieldDefaultValueSpan" >              
                      <%= Html.TextBox("OrganizationDataBaseLinkDefaultValue", Model.Id != 0 && !string.IsNullOrEmpty(Model.Item.DefaultValue) ? Model.Item.DefaultValue : "")%>
                      <%= Html.ValidationMessage("OrganizationDataBaseLinkDefaultValue")%>
                  </span>          
              </td>
          </tr>

          <tr id="tr2" >
              <td class="tcolumna1"><%=Html.Resource("Core, organizationType")%></td>
              <td class="tcolumna2">
                  <span id="Span1" >
                      <%=Html.TreeDropDownList<EntityTypeBase>(OrganizationDataBaseLinkField.RootOrganizationTypes, x => x.Code, x => x.Name, "OrganizationDataBaseLinkMinValue", Model.Item.MinValue, Html.Resource("Core, AllOrganizationTypes"))%>                                    
                      <%= Html.ValidationMessage("OrganizationDataBaseLinkMinValue")%>
                  </span>          
              </td>
          </tr>

          <tr id="tr3" >
              <td class="tcolumna1"><%=Html.Resource("Core, ParentOrganization")%></td>
              <td class="tcolumna2">
                  <span id="Span2" >  
                  
                      <!--%= OrganizationDataBaseLinkHelper.OrganizationField(Html, Model.Id != 0 && !string.IsNullOrEmpty(Model.Item.MaxValue) ? Model.Item.MaxValue : "")%--> 
                              
                      <%=Html.ModalPopup<Organization, Guid>("OrganizationDataBaseLinkMaxValue", Url.Action("ShowPopupOrganizations", "Organizations", new { area = "Network", singleResult = true, labelName="OrganizationDataBaseLinkMaxValue" }),
                        Html.Resource("Core, organizations"), new List<Organization> { OrganizationDataBaseLinkHelper.GetSelectedParentOrganization(Model.Item.MaxValue) })%>

                      <!--%= Html.TextBox("OrganizationDataBaseLinkMaxValue", Model.Id != 0 && !string.IsNullOrEmpty(Model.Item.MaxValue) ? Model.Item.MaxValue : "")%-->
                      <%= Html.ValidationMessage("OrganizationDataBaseLinkMaxValue")%>
                  </span>          
              </td>
          </tr>

  </table>

</div>