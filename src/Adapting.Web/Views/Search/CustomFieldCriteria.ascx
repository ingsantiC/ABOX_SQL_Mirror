<%@ Import Namespace="Adapting.Core.Web.Metadata"%>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<CriteriaModel>" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>

    
            <%=Html.DropDownList("operator_" + Model.criteria, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator ?? ""))%>
        
            <%
                if (Model.SelectedField != null)
                {

                    switch (Model.SelectedField.Type)
                    {
                        case FieldType.String:
                        case FieldType.Decimal:
                        case FieldType.Int:
                        case FieldType.Email:
                        case FieldType.Memo:
                        case FieldType.Url:
            %>
            <%=Html.TextBox("value_"+Model.criteria,Model.SelectedValue) %>
            <%
                break;
            case FieldType.Date:%>
            <%= Html.DatePicker("value_"+Model.criteria,DateTime.Now.ToShortDateString()) %>
            <%break;
            case FieldType.List:
              var listField = (ListField)Model.SelectedField;
            %>
            <%=Html.DropDownList("value_" + Model.criteria, new SelectList(listField.ListElements, "Id",
                                                                                    "Value.SingleString"), "Seleccione un valor...")%>
            <%break;
            case FieldType.MasterList:
              var masterlistField = (MasterListField)Model.SelectedField;%>
            <%=Html.DropDownList("value_"+Model.criteria,new SelectList(masterlistField.MasterList.ListElements.OrderBy(
                                                                      x => x.Value.SingleString), "Reference",
                                                                                        "Value.SingleString"), "Seleccione un valor...")%>
            <%break;

        }


    }
            %>
            <span>(<a href="#" onclick="javascript:DeleteCriteria('<%=Model.criteria %>');return false"><%=Html.Resource("Core, Delete") %></a>)</span>


