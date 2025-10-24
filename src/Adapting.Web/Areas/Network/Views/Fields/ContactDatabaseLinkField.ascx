<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %> 
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Web.Extensions" %> 
<%@ Import Namespace="Adapting.Core.Metadata" %> 
<%@ Import Namespace="Adapting.Network.Web.Helpers" %> 
<%@ Import Namespace="Adapting.Core.Web.Metadata" %> 
<%@ Import Namespace="Adapting.Common.Util" %> 

<script type="text/javascript" src="<%= Url.Content("~/Content/Javascript/adapting.extensions.fields.contactDataBaseLinkDefinitionAutocomplete.js") %>"></script>
<script type="text/javascript">
    $(document).ready(function () {  
      
        var types = '<%= Model.Item.MinValue %>';       
        if (types) {           
            $("#ContactDataBaseLinkMinValue").val(types);
        } 

        var allowCreationOrEdit = '<%= Model.Item.MaxValue %>';       
        if (allowCreationOrEdit) {           
            $("#ContactDataBaseLinkMaxValue").val(allowCreationOrEdit);
        } 
        
    });

    var defaultValueAutocomplete = adapting.extensions.fields.contactDataBaseLinkDefinitionAutocomplete; 
    var url = AppConfig.baseUrl + "BaseContact/GetBaseContacts";
    $("#contactLinkDefaultValue").live("input", function () {
        if ($("#contactLinkDefaultValue").val() == "") {
            $("#ContactDataBaseLinkDefaultValue").val(""); 
        } else {
            defaultValueAutocomplete.onReady(url, $("#ContactDataBaseLinkMinValue").val());  
        }
    });

    //Combo tipo de contacto
    $(function () {
            var contactTypes = '<%= Model.ContactTypes %>';
            if (contactTypes) {
                var arrayTypes = JSON.parse(contactTypes).contactTypes;

                $("#ContactDataBaseLinkMinValue").ejDropDownList({
                    dataSource: arrayTypes,
                    fields: { text: "name", value: "code" },
                    showCheckbox: true,
                    width: "300px",
                    change: "Check",
                    watermarkText: "Seleccione...",
                    multiSelectMode: "delimiter",
                    cssClass: ""
                });              
            }            

    });   

    //Permitir creación/Edición
    $(function () {           

            var creationOrEditElements = [{ code: "allowCreate", name: "<%= Html.Resource("Core, AllowCreateContacts") %>", },               
                                          { code: "allowEdit", name: "<%=Html.Resource("Core, AllowEditContacts") %>" }];

        $("#ContactDataBaseLinkMaxValue").ejDropDownList({
                    dataSource: creationOrEditElements,
                    fields: { text: "name", value: "code" },
                    showCheckbox: true,
                    width: "300px",
                    change: "Check",
                    watermarkText: "Seleccione...",
                    multiSelectMode: "delimiter",
                    cssClass: ""
                });                                                        

        });         

</script>

<div>

  <table class="grid"> 

        <tr id="tr1" >
              <td class="tcolumna1"><%=Html.Resource("Core, contactType")%></td>
              <td class="tcolumna2">
                  <span id="Span1" >                                                                  
                         <input type="text" id="ContactDataBaseLinkMinValue" />
                          <%= Html.ValidationMessage("ContactDataBaseLinkMinValue") %>                                                                                                        
                  </span>       
              </td>
          </tr> 

          <tr id="trDefaultValue" >
                  <td class="tcolumna1"><%=Html.Resource("Core, DefaultValue") %></td>
                  <td class="tcolumna2">
                      <span id="ContactDataBaseLinkDefaultValueSpan" >              
                          <%= Html.TextBox("contactLinkDefaultValue", Model.Id != 0 && !string.IsNullOrEmpty(Model.Item.DefaultValue) ? Model.Item.StringValue(Html, Model.Item.DefaultValue, null) : "", new { style= "width: 280px" })%>
                          <%= Html.Hidden(string.Format("ContactDataBaseLinkDefaultValue", !string.IsNullOrEmpty(Model.Item.DefaultValue) ? Model.Item.DefaultValue : ""))%>                      
                          <%= Html.ValidationMessage("ContactDataBaseLinkDefaultValue")%>
                      </span>          
                  </td>
            </tr>
      
          <tr id="tr2" >
                  <td class="tcolumna1"><%=Html.Resource("Core, AllowCreationOrEdit")%></td>
                  <td class="tcolumna2">
                      <span id="Span2" >                                                                  
                             <input type="text" id="ContactDataBaseLinkMaxValue" />
                              <%= Html.ValidationMessage("ContactDataBaseLinkMaxValue") %>                                                                                                        
                      </span>       
                  </td>
           </tr>           
      
  </table>

</div>