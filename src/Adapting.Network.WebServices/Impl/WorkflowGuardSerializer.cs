namespace Adapting.Network.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;
    using Core.Workflow;
    using Core.Workflow.Guards;

    [Serializable]
    [XmlRoot("workflowGuards")]
    public class WorkflowGuardSerializerList
    {
        [XmlElement("guard")]
        public List<WorkflowGuardSerializer> WorkflowGuards { get; set; }

        public static WorkflowGuardSerializerList BuildFromWorkflowGuardList(IEnumerable<IWorkflowGuard> workflowGuards)
        {
            var list = new WorkflowGuardSerializerList
            {
                WorkflowGuards = new List<WorkflowGuardSerializer>()
            };

            foreach (var workflowGuard in workflowGuards)
            {
                var name = workflowGuard.GetType().Name;

                // Nos saltamos unas guardas que utilizamos para tests
                if (name == "TestTrueGuard" || name == "TestFalseGuard") continue;

                // Quitamos la palabra Guard del final...
                if (name.EndsWith("Guard"))
                {
                    name = name.Remove(workflowGuard.GetType().Name.Length - 5);
                }

                var getDisplayNameMethod = workflowGuard.GetType().GetMethod("GetDisplayName");

                var displayNameValue = getDisplayNameMethod.Invoke(workflowGuard, null);

                var getDescriptionMethod = workflowGuard.GetType().GetMethod("GetDescription");

                var descriptionValue = getDescriptionMethod.Invoke(workflowGuard, null);

                var getArgumentsMethod = workflowGuard.GetType().GetMethod("GetArgumentsInfo");

                var argumentsList = getArgumentsMethod.Invoke(workflowGuard, null);

                var guard = new Guard()
                                 {
                                     Name = name,
                                     DisplayName = displayNameValue.ToString(),
                                     Description = descriptionValue.ToString(),
                                     Arguments = argumentsList as IList<WorkflowArgumentInfo>
                                 };

                list.WorkflowGuards.Add(WorkflowGuardSerializer.BuildFromWorkflowGuard(guard));
               
            }

            return list.WorkflowGuards.Count == 0 ? null : list;
        }
    }

    public class Guard
    {
        public string Name { get; set; }

        public string DisplayName { get; set; }

        public string Description { get; set; }

        public IList<WorkflowArgumentInfo> Arguments { get; set; }
    }

    [Serializable]
    public class WorkflowGuardSerializer
    {
        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("displayName")]
        public string DisplayName { get; set; }

        [XmlElement("description")]
        public string Description { get; set; }

        [XmlArray("arguments")]
        [XmlArrayItem("argument")]
        public List<WorkflowGuardArgumentSerializer> Arguments { get; set; }

        public static WorkflowGuardSerializer BuildFromWorkflowGuard(Guard workflowGuard)
        {
            if (workflowGuard == null)
            {
                return null;
            }

            var arguments = (from argument in workflowGuard.Arguments where argument != null select WorkflowGuardArgumentSerializer.BuildFromWorkflowGuardArgumentSerializer(argument)).ToList();

            return new WorkflowGuardSerializer()
            {
                Name = workflowGuard.Name,
                DisplayName = workflowGuard.DisplayName,
                Description = workflowGuard.Description,
                Arguments = arguments
            };
        }
    }

    [Serializable]
    public class WorkflowGuardArgumentSerializer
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

        public static WorkflowGuardArgumentSerializer BuildFromWorkflowGuardArgumentSerializer(WorkflowArgumentInfo argumentInfo)
        {
            if (argumentInfo == null)
            {
                return null;
            }

            return new WorkflowGuardArgumentSerializer()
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
