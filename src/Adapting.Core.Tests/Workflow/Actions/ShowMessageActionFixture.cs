namespace Adapting.Core.Tests.Workflow.Actions
{
    using System.Collections.Generic;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using NUnit.Framework;

    [TestFixture]
    public class ShowMessageActionFixture
    {
        [Test]
        public void Validate_ShowMessageAction_True()
        {
            var action = new ShowMessageAction();

            var workflowActionParam = new WorkflowActionParam()
                                          {
                                              Name = "message",
                                              Value = "Esto es un mensaje de prueba"
                                          };

            var workflowAction = new WorkflowAction()
                                     {
                                         Name = "ShowMessage",
                                         WorkflowParams = new List<WorkflowActionParam>() {workflowActionParam}
                                     };

            var result = action.Validate(workflowAction);

            Assert.IsTrue(result.IsSuccess);
            Assert.IsNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_WrongActionParamName_False()
        {
            var action = new ShowMessageAction();

            var workflowActionParam = new WorkflowActionParam()
            {
                Name = "messages",
                Value = "Esto es un mensaje de prueba"
            };

            var workflowAction = new WorkflowAction()
            {
                Name = "ShowMessage",
                WorkflowParams = new List<WorkflowActionParam>() { workflowActionParam }
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_WorkflowActionParamsIsNullOrEmpty_False()
        {
            var action = new ShowMessageAction();

            var workflowAction = new WorkflowAction()
            {
                Name = "ShowMessage",
                WorkflowParams = null
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);

            workflowAction.WorkflowParams = new List<WorkflowActionParam>();

            result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_MessageIsEmpty_False()
        {
            var action = new ShowMessageAction();

            var workflowActionParam = new WorkflowActionParam()
            {
                Name = "messages",
                Value = string.Empty
            };

            var workflowAction = new WorkflowAction()
            {
                Name = "ShowMessage",
                WorkflowParams = new List<WorkflowActionParam>() { workflowActionParam }
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }
    }
}
