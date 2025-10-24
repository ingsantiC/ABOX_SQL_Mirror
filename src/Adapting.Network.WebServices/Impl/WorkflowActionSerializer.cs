namespace Adapting.Network.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;
    using Core.Workflow;
    using Core.Workflow.Actions;

    [Serializable]
    [XmlRoot("workflowActions")]
    public class WorkflowActionSerializerList
    {
        [XmlElement("action")]
        public List<WorkflowActionSerializer> WorkflowActions { get; set; }

        public static WorkflowActionSerializerList BuildFromWorkflowActionList(IEnumerable<IWorkflowAction> workflowActions)
        {
            var list = new WorkflowActionSerializerList
            {
                WorkflowActions = new List<WorkflowActionSerializer>()
            };

            foreach (var workflowAction in workflowActions)
            {
                var name = workflowAction.GetType().Name;

                // Quitamos la palabra Action del final...
                if (name.EndsWith("Action"))
                {
                    name = name.Remove(workflowAction.GetType().Name.Length - 6);
                }

                var getDisplayNameMethod = workflowAction.GetType().GetMethod("GetDisplayName");

                var displayNameValue = getDisplayNameMethod.Invoke(workflowAction, null);

                var getDescriptionMethod = workflowAction.GetType().GetMethod("GetDescription");

                var descriptionValue = getDescriptionMethod.Invoke(workflowAction, null);

                var getArgumentsMethod = workflowAction.GetType().GetMethod("GetArgumentsInfo");

                var argumentsList = getArgumentsMethod.Invoke(workflowAction, null);

                var action = new Action()
                                 {
                                     Name = name,
                                     DisplayName = displayNameValue.ToString(),
                                     Description = descriptionValue.ToString(),
                                     Arguments = argumentsList as IList<WorkflowArgumentInfo>
                                 };

                list.WorkflowActions.Add(WorkflowActionSerializer.BuildFromWorkflowAction(action));
               
            }

            return list.WorkflowActions.Count == 0 ? null : list;
        }
    }

    public class Action
    {
        public string Name { get; set; }

        public string DisplayName { get; set; }

        public string Description { get; set; }

        public IList<WorkflowArgumentInfo> Arguments { get; set; }
    }

    [Serializable]
    public class WorkflowActionSerializer
    {
        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("displayName")]
        public string DisplayName { get; set; }

        [XmlElement("description")]
        public string Description { get; set; }

        [XmlArray("arguments")]
        [XmlArrayItem("argument")]
        public List<WorkflowActionArgumentSerializer> Arguments { get; set; }

        public static WorkflowActionSerializer BuildFromWorkflowAction(Action workflowAction)
        {
            if (workflowAction == null)
            {
                return null;
            }

            var arguments = (from argument in workflowAction.Arguments where argument != null select WorkflowActionArgumentSerializer.BuildFromWorkflowActionArgumentSerializer(argument)).ToList();

            return new WorkflowActionSerializer()
            {
                Name = workflowAction.Name,
                DisplayName = workflowAction.DisplayName,
                Description = workflowAction.Description,
                Arguments = arguments
            };
        }
    }

    [Serializable]
    public class WorkflowActionArgumentSerializer
    {
        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("displayName")]
        public string DisplayName { get; set; }

        [XmlElement("description")]
        public string Description { get; set; }

        [XmlElement("minOccurs")]
        public int MinOccurs { get; set; }

        [XmlElement("maxOccurs")]
        public int MaxOccurs { get; set; }

        [XmlElement("fieldType")]
        public string FieldType { get; set; }

        [XmlElement("acceptKeywords")]
        public bool AcceptKeywords { get; set; }

        [XmlElement("fieldListValues")]
        public string FieldListValues { get; set; }

        public static WorkflowActionArgumentSerializer BuildFromWorkflowActionArgumentSerializer(WorkflowArgumentInfo argumentInfo)
        {
            if (argumentInfo == null)
            {
                return null;
            }

            return new WorkflowActionArgumentSerializer()
            {
                Name = argumentInfo.Name,
                DisplayName = argumentInfo.DisplayName,
                Description = argumentInfo.Description,
                MinOccurs = argumentInfo.MinOccurs,
                MaxOccurs = argumentInfo.MaxOccurs,
                FieldType = argumentInfo.FieldType,
                AcceptKeywords = argumentInfo.AcceptKeywords
            };
        }
    }
}
