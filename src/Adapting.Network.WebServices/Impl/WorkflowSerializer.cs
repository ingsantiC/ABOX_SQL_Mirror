using Adapting.Core.Metadata;

namespace Adapting.Network.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;
    using Core.Workflow;
    using Core.Workflow.Actions;

    [Serializable]
    [XmlRoot("workflows")]
    public class WorkflowSerializerList
    {
        [XmlElement("workflow")]
        public List<WorkflowSerializer> Workflows { get; set; }

        public static WorkflowSerializerList BuildFromWorkflowList(IList<Workflow> workflows)
        {
            var list = new WorkflowSerializerList
            {
                Workflows = new List<WorkflowSerializer>()
            };

            foreach (var workflow in workflows)
            {
                if (workflow != null)
                {
                    list.Workflows.Add(WorkflowSerializer.BuildFromWorkflow(workflow));
                }
            }

            return list.Workflows.Count == 0 ? null : list;
        }
    }

    [Serializable]
    public class WorkflowSerializer
    {
        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("code")]
        public string Code { get; set; }

        [XmlElement("type")]
        public string Type { get; set; }

        [XmlArray("entities")]
        [XmlArrayItem("entity")]
        public List<EntitySerializer> Entities { get; set; }

        public static WorkflowSerializer BuildFromWorkflow(Workflow workflow)
        {
            if (workflow == null)
            {
                return null;
            }

            var entities = (from entity in workflow.EntityTypes where entity != null select EntitySerializer.BuildFromEntity(entity)).ToList();

            return new WorkflowSerializer()
            {
                Name = workflow.Name.SingleString,
                Code = workflow.Code,
                Type = workflow.EntityName,
                Entities = entities
            };
        }
    }

    [Serializable]
    public class EntitySerializer
    {
        [XmlElement("code")]
        public string Code { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }

        public static EntitySerializer BuildFromEntity(EntityTypeBase entity)
        {
            if (entity == null)
            {
                return null;
            }

            return new EntitySerializer()
            {
                Code = entity.Code,
                Name = entity.Name.SingleString
            };
        }
    }
}
