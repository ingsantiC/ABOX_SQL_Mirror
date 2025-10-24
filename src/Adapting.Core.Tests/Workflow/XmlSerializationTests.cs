namespace Adapting.Core.Tests.Workflow
{
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Xml;
    using System.Xml.Serialization;
    using Core.Workflow;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public class XmlSerializationTests
    {
        [Test]
        public void SerializeComplexStructure()
        {
            var config = new XmlStateMachineConfiguration();

            // States

            var roles = new List<RolePermissions>()
                            {
                                new RolePermissions()
                                    {EntityCode = "SUP", Permissions = new List<string>() {"View", "Edit"}},
                                new RolePermissions()
                                    {EntityCode = "ADM", Permissions = new List<string>() {"View"}}
                            };

            var state1 = new StateInfo()
                             {
                                 StateName = "Pending",
                                 IsInitial = true,
                             };

            var state2 = new StateInfo()
                             {
                                 StateName = "Published",
                                 RolesPermissions = roles
                             };

            var state3 = new StateInfo()
                             {
                                 StateName = "Archived",
                             };

            var state4 = new StateInfo()
                             {
                                 StateName = "Record",
                             };

            config.States = new List<StateInfo>(new[] {state1, state2, state3, state4});

            // Actions

            var params1 = new WorkflowActionParam()
                              {Name = "message", Value = "Ejecutada acción 1 de la transición Publicar."};

            var params2 = new WorkflowActionParam
                              {Name = "message2", Value = "Ejecutada acción 2 de la transición Publicar."};


            var action1 = new WorkflowAction() { Name = "ShowMessage", WorkflowParams = new List<WorkflowActionParam>() { params1 } };
            
            var action2 = new WorkflowAction() { Name = "ShowMessage2", WorkflowParams = new List<WorkflowActionParam>() { params2 } };

            var transition1 = new TransitionInfo()
                                  {
                                      TransitionName = "Publish",
                                      InitialStateName = "Pending",
                                      FinalStateName = "Archived",
                                      EntityRoles = new List<EntityRole>() { 
                                          new EntityRole() { Code = "SUP", Entity = "role"}, 
                                          new EntityRole() { Code = "ADM", Entity = "role"}, 
                                          new EntityRole() { Code = "PART", Entity = "role"}},
                                      Actions = new List<WorkflowAction>() { action1, action2 }
                                  };

            config.Transitions = new List<TransitionInfo>(new[] { transition1 });

            // Serialización
            var result = SerializeToFile(config, "serialization.xml");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void DeserializationTest()
        {
            var file = new FileStream("TestItems\\workflow.xml", FileMode.Open, FileAccess.Read, FileShare.Read);

            var reader = XmlReader.Create(file);

            var serializer = new XmlSerializer(typeof(XmlStateMachineConfiguration));

            var result = serializer.Deserialize(reader) as XmlStateMachineConfiguration;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.States.Count, Is.EqualTo(4));
            Assert.That(result.Transitions.Count, Is.EqualTo(3));
            Assert.That(result.Transitions[0].Guard.WorkflowGuardParams.Count, Is.EqualTo(1));
        }

        [Test]
        public void DeserializationTest_RolesHaveEntityAttribute_True()
        {
            var file = new FileStream("TestItems\\workflowTest.xml", FileMode.Open, FileAccess.Read, FileShare.Read);

            var reader = XmlReader.Create(file);

            var serializer = new XmlSerializer(typeof(XmlStateMachineConfiguration));

            var result = serializer.Deserialize(reader) as XmlStateMachineConfiguration;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.States.Count, Is.EqualTo(8));
            Assert.That(result.Transitions.Count, Is.EqualTo(6));

            foreach (var transition in result.Transitions)
            {
                if (transition.TransitionName == "Archive")
                {
                    Assert.IsTrue(transition.EntityRoles.Count == 5);
                    Assert.IsTrue(transition.EntityRoles[3].Entity == "user");
                    Assert.IsTrue(transition.EntityRoles[3].Code == "psoler");
                    Assert.IsTrue(transition.EntityRoles[4].Entity == "organization");
                    Assert.IsTrue(transition.EntityRoles[4].Code == "org1");
                }
            }
            
            //Assert.That(result.Transitions[0].Guard.WorkflowGuardParams.Count, Is.EqualTo(1));
        }

        private static string SerializeToFile<T>(T target, string fileName)
        {
            var serializer = new XmlSerializer(typeof(T));

            var sb = new StringBuilder();
            var file = new FileStream(fileName, FileMode.Create);

            var writerToString = XmlWriter.Create(sb);
            var writerToFile = XmlWriter.Create(file, new XmlWriterSettings() { Indent = true });

            serializer.Serialize(writerToString, target);
            serializer.Serialize(writerToFile, target);

            file.Close();

            return sb.ToString();
        }
    }
}