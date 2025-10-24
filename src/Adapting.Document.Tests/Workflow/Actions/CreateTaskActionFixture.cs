using System.Security.Principal;

namespace Adapting.Document.Tests.Workflow.Actions
{
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Culture;
    using Common.Windsor;
    using Core.Membership;
    using Core.Tasks;
    using Core.Web.Settings;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Document.Workflow;
    using Document.Domain;
    using Document.Workflow.Actions;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using System.Collections.Generic;
    using Rhino.Mocks;

    [TestFixture]
    public class CreateTaskActionFixture
    {
        private IWindsorContainer Container;

        protected MockRepository Mocks { get; private set; }

        public IUserService UserService { get; set; }

        public ITaskService TaskService { get; set; }

        private IGlobalSettings GlobalSettings { get; set; }

        [SetUp]
        public void Init()
        {
            Container = new WindsorContainer(new XmlInterpreter());

            Mocks = new MockRepository();

            GlobalSettings = Mocks.StrictMock<IGlobalSettings>();

            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(GlobalSettings));

            UserService = Mocks.StrictMock<IUserService>();
            Container.Kernel.Register(Component.For<IUserService>().Instance(UserService));

            TaskService = Mocks.StrictMock<ITaskService>();
            Container.Kernel.Register(Component.For<ITaskService>().Instance(TaskService));

            // Registramos en el contenedor todos los métodos que implementen IWorkflowAction           
            Container.Register(Component.For(typeof (IWorkflowAction)).ImplementedBy(typeof (CreateTaskAction)).Named("CreateTaskAction"));

            var locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => locator);
        } 

        [Test]
        public void CanCreateTask()
        {
            var entityType = new DocumentType {Workflow = new Workflow {Name = new CultureString("es-ES", "workflow1")}};

            var document = new Document {Code = "DOC1", EntityType = entityType} ;

            var context = new WorkflowContextBase("Pending", "Approve")
                              {
                                  Comments = new CultureString("<string default=\"es\"><value lang=\"es\"></value></string>"),
                                  Content = document,
                                  User = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered })
                              };

            var actionParams = new List<WorkflowActionParam>
                                   {
                                       new WorkflowActionParam {Name = "role", Value = "R1"},
                                       new WorkflowActionParam {Name = "role", Value = "R2"}
                                   };

            var role1 = new Role {Code = "R1", Name = "role1"};
            var role2 = new Role {Code = "R2", Name = "role2"};

            var action = new CreateTaskAction();

            var task = new Task { Description = new CultureString("es-ES", "Task1"), Name = new CultureString("es-ES", "Task1")};

            using(Mocks.Record())
            {
                Expect.Call(GlobalSettings.DaysToExpireTask).Return(30).Repeat.Twice();
                Expect.Call(GlobalSettings.DaysToShowAlarmTask).Return(3).Repeat.Twice();

                Expect.Call(UserService.GetRole("R1")).Return(role1);
                Expect.Call(UserService.GetRole("R2")).Return(role2);

                Expect.Call(TaskService.SaveTask(null)).IgnoreArguments().Return(task);
            }
            using (Mocks.Playback())
            {
                action.Execute(context, actionParams);
            }
        }

        [Test]
        public void Validate_CreateTask_True()
        {
            var action = new CreateTaskAction();

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "Nombre de la tarea"
            };

            var role1Param = new WorkflowActionParam
            {
                Name = "role",
                Value = "__ALL__"
            };

            var priorityParam = new WorkflowActionParam
            {
                Name = "priority",
                Value = "Normal" // valores correctos: Low, Normal, High
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, role1Param, priorityParam }
            };

            var result = action.Validate(workflowAction);

            Assert.IsTrue(result.IsSuccess);
            Assert.IsNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_MissingParams_False()
        {
            var action = new CreateTaskAction();

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam>()
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_MissingTaskNameParam_False()
        {
            var action = new CreateTaskAction();

            var role1Param = new WorkflowActionParam
            {
                Name = "role",
                Value = "__ALL__"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { role1Param }
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_MissingTaskNameValue_False()
        {
            var action = new CreateTaskAction();

            var role1Param = new WorkflowActionParam
            {
                Name = "role",
                Value = "__ALL__"
            };

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = string.Empty
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, role1Param }
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_InvalidParam_False()
        {
            var action = new CreateTaskAction();

            var role1Param = new WorkflowActionParam
            {
                Name = "rol", // Debería llamarse "role"
                Value = "__ALL__"
            };

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "tarea1"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, role1Param }
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_MissingRoleUserAndOrganizationParam_False()
        {
            var action = new CreateTaskAction();

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "tarea1"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam }
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_MissingRoleValue_False()
        {
            var action = new CreateTaskAction();

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "tarea1"
            };

            var roleParam = new WorkflowActionParam
            {
                Name = "role",
                Value = string.Empty
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, roleParam}
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_InvalidRoleValue_False()
        {
            var action = new CreateTaskAction();

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "nombre tarea"
            };

            var roleParam = new WorkflowActionParam
            {
                Name = "role",
                Value = "ALLx"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, roleParam }
            };

            using(Mocks.Record())
            {
                Expect.Call(UserService.GetRole("ALLx")).IgnoreArguments().Return(null);
            }

            using (Mocks.Playback())
            {
                var result = action.Validate(workflowAction);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Validate_InvalidUserValue_False()
        {
            var action = new CreateTaskAction();

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "nombre tarea"
            };

            var userParam = new WorkflowActionParam
            {
                Name = "user",
                Value = "myUsername"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, userParam }
            };

            using (Mocks.Record())
            {
                Expect.Call(UserService.GetUser("myUsername")).IgnoreArguments().Return(null);
            }

            using (Mocks.Playback())
            {
                var result = action.Validate(workflowAction);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Validate_InvalidOrganizationValue_False()
        {
            var action = new CreateTaskAction();

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "nombre tarea"
            };

            var organizationParam = new WorkflowActionParam
            {
                Name = "organization",
                Value = "myOrganization"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, organizationParam }
            };

            using (Mocks.Record())
            {
                Expect.Call(UserService.GetOrganization("myOrganization")).IgnoreArguments().Return(null);
            }

            using (Mocks.Playback())
            {
                var result = action.Validate(workflowAction);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Validate_InvalidCategoryValue_False()
        {
            var action = new CreateTaskAction();

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "nombre tarea"
            };

            var categoryParam = new WorkflowActionParam
            {
                Name = "category",
                Value = "catCode"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, categoryParam }
            };

            using (Mocks.Record())
            {
                Expect.Call(TaskService.GetCategory("catCode")).IgnoreArguments().Return(null);
            }

            using (Mocks.Playback())
            {
                var result = action.Validate(workflowAction);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Validate_InvalidDaysToExpireValue_False()
        {
            var action = new CreateTaskAction();

            var role1Param = new WorkflowActionParam
            {
                Name = "role",
                Value = "__ALL__"
            };

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "nombre tarea"
            };

            var expirationDateParam = new WorkflowActionParam
            {
                Name = "daysToExpire",
                Value = "10,5" // debe ser entero
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, role1Param, expirationDateParam }
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_InvalidAlarmDaysValue_False()
        {
            var action = new CreateTaskAction();

            var role1Param = new WorkflowActionParam
            {
                Name = "role",
                Value = "__ALL__"
            };

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "nombre tarea"
            };

            var alarmDaysParam = new WorkflowActionParam
            {
                Name = "alarmDays",
                Value = "dos" // debe ser entero
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, role1Param, alarmDaysParam }
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        // Si se indica la fecha de alarma es obligatorio poner una fecha de caducidad
        [Test]
        public void Validate_AlarmDaysWithoutExpirationDate_False()
        {
            var action = new CreateTaskAction();

            var role1Param = new WorkflowActionParam
            {
                Name = "role",
                Value = "__ALL__"
            };

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "nombre tarea"
            };

            var alarmDaysParam = new WorkflowActionParam
            {
                Name = "alarmDays",
                Value = "2"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, role1Param, alarmDaysParam }
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_InvalidPriorityValue_False()
        {
            var action = new CreateTaskAction();

            var role1Param = new WorkflowActionParam
            {
                Name = "role",
                Value = "__ALL__"
            };

            var taskNameParam = new WorkflowActionParam
            {
                Name = "taskName",
                Value = "nombre tarea"
            };

            var priorityParam = new WorkflowActionParam
            {
                Name = "priority",
                Value = "poca" // valores correctos: low, normal, high
            };

            var workflowAction = new WorkflowAction
            {
                Name = "CreateTask",
                WorkflowParams = new List<WorkflowActionParam> { taskNameParam, role1Param, priorityParam }
            };

            var result = action.Validate(workflowAction);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }
    }
}
