namespace Adapting.Network.Models
{
    using System.Collections.Generic;
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Threading;
    using System.Web.Mvc;
    using Common.Culture;
    using Common.Lucene;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Search;
    using Microsoft.Practices.ServiceLocation;

    public class CriteriaModel
    {
        public IDictionary<OperatorSearchType, string> Operators { get; set; }
        public IDictionary<string, string> Values { get; set; }
        public IDictionary<string, string> AuxiliarValues { get; set; }
        public Field SelectedField { get; set; }
        public string EntityName { get; set; }
        public Type Entity { get; set; }
        public Type Property { get; set; }
        public string criteria { get; set; }
        public string CriteriaName { get; set; }
        public string ModuleName { get; set; }
        public string PropertyName { get; set; }
        public string SelectedOperator { get; set; }
        public string SelectedValue { get; set; }
        public string drwMetadata { get; set; }
        public string drwSpecificMetadata { get; set; }
        public string drwTypesSpecificMetadata { get; set; }
        public bool IsSpecialCriteria
        {
            get
            {
                return
                    this.PropertyName == "WorkflowState" || this.PropertyName == "EntityType" ||
                    this.PropertyName == "Metadata" || this.PropertyName == "Organizations" || this.PropertyName == "SpecificMetadata" || this.PropertyName == "Roles" || this.PropertyName=="UserGroups";
            }
        }
        public void Update(Controller controller)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var fullPropertyName = string.Empty;

            if (this.PropertyName.EndsWith("Type"))
            {
                fullPropertyName = this.PropertyName;
                this.PropertyName = "EntityType";

            }

            switch (this.PropertyName)
            {
                case "UserGroups":
                    this.Values = new Dictionary<string, string>();

                    this.Operators = new Dictionary<OperatorSearchType, string>()
                                              {
                                                  {OperatorSearchType.Equal, controller.Resource("Core, Equal").ToLower()},
                                                  {OperatorSearchType.NotEqual, controller.Resource("Core, Different").ToLower()}
                                              };

                    this.criteria = PropertyName;

                    this.CriteriaName = controller.Resource(string.Format("{0}, {1}", "Core", this.criteria));

                    foreach (var userGroup in userService.FindAllUserGroups().OrderBy(x => x.Name))
                    {
                        this.Values.Add(userGroup.Id.ToString(), userGroup.Name);
                    }


                    break;
                case "Roles":

                    this.Values = new Dictionary<string, string>();

                    this.Operators = new Dictionary<OperatorSearchType, string>()
                                              {
                                                  {OperatorSearchType.Equal, controller.Resource("Core, Equal").ToLower()},
                                                  {OperatorSearchType.NotEqual, controller.Resource("Core, Different").ToLower()}
                                              };

                    this.criteria = PropertyName;

                    this.CriteriaName = controller.Resource(string.Format("{0}, {1}", "Core", this.criteria));

                    foreach (var organization in userService.FindAllRoles().OrderBy(x => x.Name))
                    {
                        this.Values.Add(organization.Id.ToString(), organization.Name);
                    }


                    break;
                case "SpecificMetadata":
                    this.Values = new Dictionary<string, string>();

                    this.Operators = new Dictionary<OperatorSearchType, string>()
                                              {
                                                  {
                                                      OperatorSearchType.Contains,
                                                      controller.Resource("Core, Contains", controller.Resource("Core, Words")).
                                                      ToLower()
                                                  },
                                                  {OperatorSearchType.Equal, controller.Resource("Core, Equal").ToLower()},
                                                  {OperatorSearchType.NotEqual, controller.Resource("Core, Different").ToLower()}
                                              };

                    this.criteria = "SpecificMetadata";

                    this.CriteriaName = controller.Resource(string.Format("{0}, {1}", "Core", this.criteria));

                    foreach (var typeBase in customFieldService.FindEntityTypesByEntityName(this.EntityName).OrderBy(x => x.Name))
                    {
                        this.Values.Add(typeBase.Id.ToString(), typeBase.Name.ToString(Thread.CurrentThread.CurrentCulture.Name));
                    }

                    if (!string.IsNullOrEmpty(this.drwTypesSpecificMetadata))
                    {
                        var selectedType = customFieldService.GetEntityType(new Guid(this.drwTypesSpecificMetadata));

                        foreach (var schema in selectedType.Schemas)
                        {
                            foreach (var field in schema.Fields.Where(x=>x.Searchable))
                            {
                                if (this.AuxiliarValues == null)
                                {
                                    this.AuxiliarValues = new Dictionary<string, string>();
                                }

                                this.AuxiliarValues.Add(field.Id.ToString(), field.Name.ToString(Thread.CurrentThread.CurrentCulture.Name));
                            }
                        }
                    }

                    break;
                case "WorkflowState":

                    this.Values = new Dictionary<string, string>();

                    this.Operators = new Dictionary<OperatorSearchType, string>()
                                              {
                                                  {OperatorSearchType.Equal, controller.Resource("Core, Equal").ToLower()},
                                                  {OperatorSearchType.NotEqual, controller.Resource("Core, Different").ToLower()}
                                              };

                    this.criteria = PropertyName;

                    this.CriteriaName = controller.Resource(string.Format("{0}, {1}", "Core", this.criteria));

                    foreach (var typeBase in customFieldService.FindEntityTypesByEntityName(this.EntityName).OrderBy(x => x.Name))
                    {
                        if (typeBase.Workflow != null)
                        {
                            this.Values.Add(typeBase.Workflow.Id.ToString(), typeBase.Name.ToString(Thread.CurrentThread.CurrentCulture.Name));
                        }
                    }
                    break;
                case "Metadata":

                    this.Values = new Dictionary<string, string>();

                    this.Operators = new Dictionary<OperatorSearchType, string>()
                                              {
                                                  {
                                                      OperatorSearchType.Contains,
                                                      controller.Resource("Core, Contains", controller.Resource("Core, Words")).
                                                      ToLower()
                                                      },
                                                  {OperatorSearchType.Equal, controller.Resource("Core, Equal").ToLower()},
                                                  {OperatorSearchType.NotEqual, controller.Resource("Core, Different").ToLower()},
                                                  {OperatorSearchType.Prefix, controller.Resource("Core, Prefix").ToLower()}
                                              };

                    this.criteria = PropertyName;

                    this.CriteriaName = controller.Resource(string.Format("{0}, {1}", "Core", this.criteria));

                    var fieldsList = new List<Field>();

                    var schemas = customFieldService.FindSchemasByEntityName(this.EntityName);

                    foreach (var schema in schemas)
                    {
                        var fields = schema.Fields.Where(x => x.Searchable);

                        foreach (var field in fields)
                        {
                            fieldsList.Add(field);
                        }
                    }

                    foreach (var field in fieldsList)
                    {

                        this.Values.Add(field.Id.ToString(), field.Name.ToString(CultureInfo.CurrentCulture.Name));
                    }

                    this.Property = this.Values.FirstOrDefault().GetType();
                    break;

                case "Organizations":

                    this.Values = new Dictionary<string, string>();

                    this.Operators = new Dictionary<OperatorSearchType, string>()
                                              {
                                                  {OperatorSearchType.Equal, controller.Resource("Core, Equal").ToLower()},
                                                  {OperatorSearchType.NotEqual, controller.Resource("Core, Different").ToLower()}
                                              };

                    this.criteria = PropertyName;

                    this.CriteriaName = controller.Resource(string.Format("{0}, {1}", "Core", this.criteria));

                    foreach (var organization in userService.FindAllOrganizations().OrderBy(x => x.Name))
                    {
                        this.Values.Add(organization.Id.ToString(), organization.Name);
                    }
                    break;

                case "EntityType":

                    this.Values = new Dictionary<string, string>();

                    this.Operators = new Dictionary<OperatorSearchType, string>()
                                              {
                                                  {OperatorSearchType.Equal, controller.Resource("Core, Equal").ToLower()},
                                                  {OperatorSearchType.NotEqual, controller.Resource("Core, Different").ToLower()}
                                              };

                    this.criteria = fullPropertyName;

                    this.CriteriaName = controller.Resource(string.Format("{0}, {1}", "Core", this.criteria));

                    foreach (var typeBase in customFieldService.FindEntityTypesByEntityName(this.EntityName).OrderBy(x => x.Name))
                    {
                        this.Values.Add(typeBase.Code, typeBase.Name.ToString(Thread.CurrentThread.CurrentCulture.Name));
                    }
                    break;

                default:

                    if (this.Property != null)
                    {
                        this.criteria = this.PropertyName;

                        if (this.Property == typeof(DateTime))
                        {
                            this.Operators = new Dictionary<OperatorSearchType, string>() { { OperatorSearchType.Range, controller.Resource("Core, For") } };
                        }
                        else if (this.Property == typeof(string))
                        {

                            this.Operators = new Dictionary<OperatorSearchType, string>()
                                                  {
                                                      {
                                                          OperatorSearchType.Contains,
                                                          controller.Resource("Core, Contains", controller.Resource("Core, Words")).
                                                          ToLower()
                                                          },
                                                      {OperatorSearchType.Equal, controller.Resource("Core, Equal").ToLower()},
                                                      {OperatorSearchType.NotEqual, controller.Resource("Core, Different").ToLower()},
                                                      {OperatorSearchType.Prefix, controller.Resource("Core, Prefix").ToLower()}
                                                  };
                        }
                        else
                        {
                            if (this.Property == typeof(CultureString))
                            {
                                this.criteria = string.Format("{0}_{1}", this.PropertyName,
                                                               Thread.CurrentThread.CurrentCulture.Name.ToLower());
                                this.Operators = new Dictionary<OperatorSearchType, string>()
                                                      {
                                                          {
                                                              OperatorSearchType.Contains,
                                                              controller.Resource("Core, Contains", controller.Resource("Core, Words")).
                                                              ToLower()
                                                              },
                                                          {OperatorSearchType.Equal, controller.Resource("Core, Equal").ToLower()},
                                                          {OperatorSearchType.NotEqual, controller.Resource("Core, Different").ToLower()},
                                                          {OperatorSearchType.Prefix, controller.Resource("Core, Prefix").ToLower()}
                                                      };
                            }
                        }
                    }

                    this.CriteriaName = controller.Resource(string.Format("{0}, {1}", "Core", this.PropertyName));

                    if (this.CriteriaName == string.Format("{0}, {1}", "Core", this.PropertyName))
                    {
                        this.CriteriaName = controller.Resource(string.Format("{0}, {1}", this.ModuleName, this.PropertyName));
                    }
                    break;
            }
        }
    }
}
