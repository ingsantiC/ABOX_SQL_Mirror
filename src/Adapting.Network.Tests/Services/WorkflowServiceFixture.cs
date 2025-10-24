namespace Adapting.Network.Tests.Services
{
    using System;
    using System.Linq;
    using System.Security.Principal;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Core.Interfaces;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Tasks;
    using Adapting.Core.TestHelpers;
    using Adapting.Core.TestHelpers.Services;
    using Adapting.Core.Workflow;
    using Adapting.Core.Workflow.Actions;
    using Adapting.Core.Workflow.Guards;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Data;
    using Common.Interfaces;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Collections.Generic;
    using Workflow;

    [TestFixture]
    public class WorkflowServiceFixture : ComplexTestBase
    {
        private WorkflowService workflowService;

        protected MockRepository Mocks { get; set; }

        protected IRepositoryService RepositoryService { get; set; }

        private IRepository<WorkflowLog> WorkflowLogRepository { get; set; }

        private IRepository<Workflow> WorkflowRepository { get; set; }

        private IRepository<ContentPermission> ContentPermissionRepository { get; set; }

        private IRepository<Role> RoleRepository { get; set; }

        private IRepository<Task> TaskRepository { get; set; }

        private IRepository<EntityTypeBase> EntityTypeRepository { get; set; }

        private IPrincipal Principal;

        private ItemWorkflable Item;

        private IPersistentUtil PersistentUtil;

        private IAuthorizationService authorizationService;

        private IUserService UserService { get; set; }

        [SetUp]
        public void Init()
        {
            this.Mocks = new MockRepository();

            WorkflowLogRepository = Mocks.DynamicMock<IRepository<WorkflowLog>>();

            WorkflowRepository = Mocks.DynamicMock<IRepository<Workflow>>();

            ContentPermissionRepository = Mocks.StrictMock<IRepository<ContentPermission>>();

            RoleRepository = Mocks.StrictMock<IRepository<Role>>();

            TaskRepository = Mocks.StrictMock<IRepository<Task>>();

            EntityTypeRepository = Mocks.StrictMock<IRepository<EntityTypeBase>>();

            RepositoryService = new TestRepositoryService();

            PersistentUtil = Mocks.DynamicMock<IPersistentUtil>();

            authorizationService = Mocks.DynamicMock<IAuthorizationService>();

            UserService = Mocks.DynamicMock<IUserService>();

            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(this.RepositoryService));

            Container.Kernel.Register(Component.For<IRepository<WorkflowLog>>().Instance(this.WorkflowLogRepository));

            Container.Kernel.Register(Component.For<IRepository<Workflow>>().Instance(this.WorkflowRepository));

            Container.Kernel.Register(Component.For<IRepository<ContentPermission>>().Instance(this.ContentPermissionRepository));

            Container.Kernel.Register(Component.For<IRepository<Role>>().Instance(this.RoleRepository));

            Container.Kernel.Register(Component.For<IRepository<Task>>().Instance(this.TaskRepository));

            Container.Kernel.Register(Component.For<IPersistentUtil>().Instance(PersistentUtil));

            Container.Kernel.Register(Component.For(typeof(IWorkflowGuard)).ImplementedBy(typeof(TestTrueGuard)).Named("TestTrueGuard"));

            Container.Kernel.Register(Component.For(typeof(IWorkflowGuard)).ImplementedBy(typeof(TestFalseGuard)).Named("TestFalseGuard"));

            Container.Kernel.Register(Component.For(typeof(IWorkflowGuard)).ImplementedBy(typeof(ShowMessageAction)).Named("ShowMessageAction"));
            Container.Kernel.Register(Component.For(typeof(IWorkflowGuard)).ImplementedBy(typeof(ShowMessageAction)).Named("ShowMessage2Action"));

            Container.Kernel.Register(Component.For<IAuthorizationService>().Instance(authorizationService));

            Container.Kernel.Register(Component.For<IUserService>().Instance(UserService));

            workflowService = new WorkflowService(RepositoryService, WorkflowLogRepository, WorkflowRepository,
                                                  ContentPermissionRepository, RoleRepository, TaskRepository,
                                                  EntityTypeRepository);

            workflowService.PersistentUtil = PersistentUtil;
            workflowService.UserService = UserService;
            workflowService.AuthorizationService = authorizationService;


            var workflowFile = new File { Name = "workflow", Path = "workflowTest.xml", MimeType = "text/xml" };

            var entityType = new UserType
            {
                Workflow = new Workflow { WorkflowFile = workflowFile, IsAvailable = true }
            };

            Item = new ItemWorkflable
            {
                WorkflowState = "Pending",
                Name = "Albarán 3252",
                EntityType = entityType
            };

            Principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });
        }


        [Test]
        public void CanGetWorkflowByName()
        {
            var xml1 = new File { MimeType = "text/xml" };
            var xml2 = new File { MimeType = "text/xml" };

            var workflow1 = new Workflow { Name = new CultureString("es-ES", "workflow1"), WorkflowFile = xml1 };
            var workflow2 = new Workflow { Name = new CultureString("es-ES", "workflow2"), WorkflowFile = xml2 };

            var workflows = new List<Workflow> { workflow1, workflow2 };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowRepository.FindAll()).Return(workflows.AsQueryable());
            }

            using (Mocks.Playback())
            {
                Assert.IsNotNull(workflowService.GetWorkflow(new CultureString("es-ES", "workflow1")));

                Assert.AreEqual("workflow1", workflowService.GetWorkflow(new CultureString("es-ES", "workflow1")).Name.SingleString);

                Assert.IsNull(workflowService.GetWorkflow(new CultureString("es-ES", "workflow3")));
            }
        }

        [Test]
        public void CanGetAllStatesFixture()
        {

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var workflow = Item.EntityType.Workflow;

                var result = workflowService.GetAllStates(workflow);

                Assert.That(result != null);
                Assert.That(result.Count > 0);

                result = workflowService.GetAllStates(null);
                Assert.That(result.Count == 0);

                workflow.WorkflowFile = new File();
                result = workflowService.GetAllStates(workflow);
                Assert.That(result.Count == 0);
            }
        }

        [Test]
        public void ExecuteWorkflow_WithValidContext_Ok()
        {
            // Este test utiliza el workflow definido en "workflowTest.xml"
            var workflowLog = new WorkflowLog();

            // var context = new WorkflowContextBase() { User = Principal };
            using (Mocks.Record())
            {
                Expect.Call(() => PersistentUtil.Inicialize(Item.EntityType)).IgnoreArguments();
                Expect.Call(ContentPermissionRepository.FindAll()).IgnoreArguments().Return(new List<ContentPermission>().AsQueryable());
                Expect.Call(UserService.GetRoleEntity(null, null, false)).IgnoreArguments().Return(new Role());
                Expect.Call(TaskRepository.FindAll()).IgnoreArguments().Return(new List<Task>().AsQueryable()).Repeat.Twice();
                Expect.Call(() => authorizationService.DeletePermissionCache(new File())).IgnoreArguments();                
                Expect.Call(WorkflowLogRepository.SaveOrUpdate(workflowLog)).Return(workflowLog).IgnoreArguments().Repeat.Twice();
            }

            using (Mocks.Playback())
            {                
                var context = new WorkflowContextBase("Pending", "Approve")
                                  {
                                      User = Principal
                                  };

                var result = workflowService.ExecuteWorkflow(Item, context); // Requiere rol: REG

                Assert.IsTrue(result.IsSuccess);
                Assert.AreEqual("Approved", Item.WorkflowState);

                context.InitialState = "Approved";
                context.Transition = "Archive";

                result = workflowService.ExecuteWorkflow(Item, context); // Requiere rol: ADM, PART o SUP

                Assert.IsTrue(result.IsSuccess);
                Assert.AreEqual("Archived", Item.WorkflowState);
            }
        }

        /// <summary>
        /// Comprobamos que un item en estado Pendiente no puede pasar a Rechazado porque 
        /// se necesita el rol ADM y el usuario actual solo tiene los roles SUP y PART
        /// </summary>
        [Test]
        public void HaveNoPermissionToExecuteWorkflow()
        {
            var user = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Registered });

            var context = new WorkflowContextBase("Pending", "Reject") { User = user };

            Item.WorkflowState = "Pending";

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = workflowService.ExecuteWorkflow(Item, context); //Requiere role: ADM

                Assert.IsFalse(result.IsSuccess);

                Assert.AreNotEqual("Rejected", Item.WorkflowState);

                Assert.AreEqual("Pending", Item.WorkflowState);
            }
        }

        /// <summary>
        /// Valida que se pueden asignar los nuevos permisos al contenido estático tras el cambio de estado
        /// </summary>
        [Test]
        public void SetWorkflowPermissions_R1ViewEditDelete_R2View()
        {
            // Este test borrara un permiso que tenia asociado el staticContent e insertará 4 
            // nuevos definidos por el workflow (vendrán del xml)
            var role1 = new Role { Code = "R1", Name = "role1" };
            var role2 = new Role { Code = "R2", Name = "role2" };


            // Para el test utilizamos un File como staticContent para asingar permisos
            var staticContent = new File { Code = "1234" };
            var rolePermissions1 = new RolePermissions { Entity = "role", EntityCode = role1.Code, Permissions = new List<string> { ContentPermissionType.Edit.ToString(), ContentPermissionType.View.ToString(), ContentPermissionType.Delete.ToString() } };
            var rolePermissions2 = new RolePermissions { Entity = "role", EntityCode = role2.Code, Permissions = new List<string> { ContentPermissionType.View.ToString() } };
            var stateInfo = new StateInfo { StateId = 1, StateName = "Approved", RolesPermissions = new List<RolePermissions> { rolePermissions1, rolePermissions2 } };
            
            using (Mocks.Record())
            {
                // Borramos caché
                Expect.Call(() => authorizationService.DeletePermissionCache(new File())).IgnoreArguments();

                // Role1
                Expect.Call(UserService.GetRoleEntity("role", role1.Code, true)).Return(role1);

                // Borramos si tenía permisos antiguos
                Expect.Call(ContentPermissionRepository.FindAll()).IgnoreArguments().Return(new List<ContentPermission>().AsQueryable());

                Expect.Call(() => authorizationService.SetStaticPermission(true, true, true, staticContent, role1)).IgnoreArguments();
              
                // Role2
                Expect.Call(UserService.GetRoleEntity("role", role2.Code, true)).Return(role2);

                // Borramos si tenía permisos antiguos
                Expect.Call(ContentPermissionRepository.FindAll()).IgnoreArguments().Return(new List<ContentPermission>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                workflowService.SetWorkflowPermissions(staticContent, stateInfo);
            }
        }

        [Test]
        public void SetWorkflowPermissions_R1CanNotDelete_Ok()
        {
            var role1 = new Role { Code = "R1", Name = "role1" };
            
            // Para el test utilizamos un File como staticContent para asingar permisos
            var staticContent = new File { Code = "1234" };
            var rolePermissions1 = new RolePermissions { EntityCode = role1.Code, Permissions = new List<string> { "-Delete" } };            
            var stateInfo = new StateInfo { StateId = 1, StateName = "Approved", RolesPermissions = new List<RolePermissions> { rolePermissions1 } };

            using (Mocks.Record())
            {
                // Borramos caché
                Expect.Call(() => authorizationService.DeletePermissionCache(new File())).IgnoreArguments();

                // Role1
                Expect.Call(UserService.GetRoleEntity(null, null, false)).IgnoreArguments().Return(role1);

                // Borramos si tenía permisos antiguos
                Expect.Call(ContentPermissionRepository.FindAll()).IgnoreArguments().Return(new List<ContentPermission>().AsQueryable());

                Expect.Call(() => authorizationService.SetStaticPermission(true, true, false, staticContent, role1)).IgnoreArguments();               
            }

            using (Mocks.Playback())
            {
                workflowService.SetWorkflowPermissions(staticContent, stateInfo);
            }
        }

        [Test]
        public void SetWorkflowPermissions_R1Access_R1View()
        {
            var role1 = new Role { Code = "R1", Name = "role1" };            

            // Para el test utilizamos un File como staticContent para asignar permisos
            var staticContent = new File { Code = "1234" };
            
            var rolePermissions1 = new RolePermissions { EntityCode = role1.Code, Permissions = new List<string> { ContentPermissionLevel.Access.ToString() } };
            
            var stateInfo = new StateInfo { StateId = 1, StateName = "Approved", RolesPermissions = new List<RolePermissions> { rolePermissions1 } };

            using (Mocks.Record())
            {
                // Borramos caché
                Expect.Call(() => authorizationService.DeletePermissionCache(new File())).IgnoreArguments();

                // Role1
                Expect.Call(UserService.GetRoleEntity(null, null, false)).IgnoreArguments().Return(role1);

                // Borramos si tenía permisos antiguos
                Expect.Call(ContentPermissionRepository.FindAll()).IgnoreArguments().Return(new List<ContentPermission>().AsQueryable());

                Expect.Call(() => authorizationService.SetStaticPermission(true, false, false, staticContent, role1)).IgnoreArguments();
            }

            using (Mocks.Playback())
            {
                workflowService.SetWorkflowPermissions(staticContent, stateInfo);
            }
        }

        [Test]
        public void SetWorkflowPermissions_R1Modify_R1ViewAndEdit()
        {
            var role1 = new Role { Code = "R1", Name = "role1" };

            // Para el test utilizamos un File como staticContent para asingar permisos
            var staticContent = new File { Code = "1234" };
            var rolePermissions1 = new RolePermissions { EntityCode = role1.Code, Permissions = new List<string> { ContentPermissionLevel.Modify.ToString() } };

            var stateInfo = new StateInfo { StateId = 1, StateName = "Approved", RolesPermissions = new List<RolePermissions> { rolePermissions1 } };

            using (Mocks.Record())
            {
                // Borramos caché
                Expect.Call(() => authorizationService.DeletePermissionCache(new File())).IgnoreArguments();

                // Role1
                Expect.Call(UserService.GetRoleEntity(null, null, false)).IgnoreArguments().Return(role1);

                // Borramos si tenía permisos antiguos
                Expect.Call(ContentPermissionRepository.FindAll()).IgnoreArguments().Return(new List<ContentPermission>().AsQueryable());

                Expect.Call(() => authorizationService.SetStaticPermission(true, true, false, staticContent, role1));
              
            }

            using (Mocks.Playback())
            {
                workflowService.SetWorkflowPermissions(staticContent, stateInfo);
            }
        }

        [Test]
        public void SetWorkflowPermissions_R1Total_R1ViewAndEditAndDelete()
        {
            var role1 = new Role { Code = "R1", Name = "role1" };

            // Para el test utilizamos un File como staticContent para asingar permisos
            var staticContent = new File { Code = "1234" };
            var rolePermissions1 = new RolePermissions { EntityCode = role1.Code, Permissions = new List<string> { ContentPermissionLevel.Total.ToString() } };

            var stateInfo = new StateInfo { StateId = 1, StateName = "Approved", RolesPermissions = new List<RolePermissions> { rolePermissions1 } };

            using (Mocks.Record())
            {
                // Borramos caché
                Expect.Call(() => authorizationService.DeletePermissionCache(new File())).IgnoreArguments();

                // Role1
                Expect.Call(UserService.GetRoleEntity(null, null, false)).IgnoreArguments().Return(role1);

                // Borramos si tenía permisos antiguos
                Expect.Call(ContentPermissionRepository.FindAll()).IgnoreArguments().Return(new List<ContentPermission>().AsQueryable());

                Expect.Call(() => authorizationService.SetStaticPermission(true, true, true, staticContent, role1));
            }

            using (Mocks.Playback())
            {
                workflowService.SetWorkflowPermissions(staticContent, stateInfo);
            }
        }

        [Test]
        public void SetWorkflowPermissions_R1None_R1NotViewAndNotEditAndNotDelete()
        {
            var role1 = new Role { Code = "R1", Name = "role1" };

            // Para el test utilizamos un File como staticContent para asingar permisos
            var staticContent = new File { Code = "1234" };
            var rolePermissions1 = new RolePermissions { EntityCode = role1.Code, Permissions = new List<string> { ContentPermissionLevel.None.ToString() } };

            var stateInfo = new StateInfo { StateId = 1, StateName = "Approved", RolesPermissions = new List<RolePermissions> { rolePermissions1 } };

            using (Mocks.Record())
            {
                // Borramos caché
                Expect.Call(() => authorizationService.DeletePermissionCache(new File())).IgnoreArguments();

                // Role1
                Expect.Call(UserService.GetRoleEntity(null, null, false)).IgnoreArguments().Return(role1);

                // Borramos si tenía permisos antiguos
                Expect.Call(ContentPermissionRepository.FindAll()).IgnoreArguments().Return(new List<ContentPermission>().AsQueryable());

                Expect.Call(() => authorizationService.SetStaticPermission(false, false, false, staticContent, role1));
            }

            using (Mocks.Playback())
            {
                workflowService.SetWorkflowPermissions(staticContent, stateInfo);
            }
        }

        [Test]
        public void XmlValidationContentIsTrue()
        {
            var role = new Role { Code = "01234" };
            using (Mocks.Record())
            {
                Expect.Call(UserService.GetRoleEntity("role", string.Empty, false)).IgnoreArguments().Return(role).Repeat.Any();
            }

            using (Mocks.Playback())
            {
                var result = workflowService.ValidateXmlContent("TestItems/workflowTest.xml");

                Assert.IsTrue(result.IsSuccess);
                Assert.IsNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void GetTransitionWithCheckedGuard_UnexistingTransition_Null()
        {
            var workflow = new Workflow { WorkflowFile = new File { Path = "workflowTest.xml" } };

            var entityType = new UserType { Workflow = workflow };

            var item = new ItemWorkflable { EntityType = entityType };

            TransitionInfo transition;

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                transition = workflowService.GetTransitionWithCheckedGuard("ApproveNew", item, new WorkflowContextBase("Pending", "Approve"));
            }

            Assert.IsNull(transition);
        }

        [Test]
        public void GetTransitionWithCheckedGuard_TransitionWithoutGuard_Transition()
        {
            var workflow = new Workflow { WorkflowFile = new File { Path = "workflowTest.xml" } };

            var entityType = new UserType { Workflow = workflow };

            var item = new ItemWorkflable { EntityType = entityType };

            TransitionInfo transition;

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                transition = workflowService.GetTransitionWithCheckedGuard("Approve", item, new WorkflowContextBase("Pending", "Approve"));
            }

            Assert.IsNotNull(transition);
        }

        [Test]
        public void GetTransitionWithCheckedGuard_TransitionGuardFail_TransitionFailed()
        {
            var workflow = new Workflow { WorkflowFile = new File { Path = "workflowTest.xml" } };

            var entityType = new UserType { Workflow = workflow };

            var item = new ItemWorkflable { EntityType = entityType };

            TransitionInfo transition;

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                transition = workflowService.GetTransitionWithCheckedGuard("TransitionGuardFails", item, new WorkflowContextBase("Pending", "Approve"));
            }

            Assert.IsNotNull(transition);

            Assert.IsTrue(transition.GuardFails);
        }

        [Test]
        public void GetTransitionWithCheckedGuard_TransitionGuardPass_Transition()
        {
            var workflow = new Workflow { WorkflowFile = new File { Path = "workflowTest.xml" } };

            var entityType = new UserType { Workflow = workflow };

            var item = new ItemWorkflable { EntityType = entityType };

            TransitionInfo transition;

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                transition = workflowService.GetTransitionWithCheckedGuard("TransitionGuardPass", item, new WorkflowContextBase("Pending", "Approve"));
            }

            Assert.IsNotNull(transition);

            Assert.IsFalse(transition.GuardFails);
        }

        [Test]
        public void CheckSelfArchiveAssociatedTasks_OnChangeState_ArchiveTasks()
        {
            var task1 = new Task() { Name = new CultureString("es-ES", "Task 1"), IsArchived = false, SelfArchivedState = TaskSelfArchive.OnChangeState};

            var tasks = new List<Task>() { task1 };

            var content = new ItemWorkflable();

            using (Mocks.Record())
            {
                Expect.Call(TaskRepository.SaveOrUpdate(task1)).IgnoreArguments().Return(task1);
            }

            using (Mocks.Playback())
            {
                workflowService.ArchiveAssociatedTasks(content, tasks);
            }

            Assert.IsTrue(task1.IsArchived);
        }

        [Test]
        public void CheckSelfArchiveAssociatedTasks_Never_DontArchiveTasks()
        {
            var task1 = new Task() { Name = new CultureString("Task 1"), IsArchived = false, SelfArchivedState = TaskSelfArchive.Never};

            var tasks = new List<Task>() { task1 };

            var content = new ItemWorkflable();

            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                workflowService.ArchiveAssociatedTasks(content, tasks);
            }

            Assert.IsFalse(task1.IsArchived);
        }

        [Test]
        public void CheckSelfArchiveAssociatedTasks_IsNull_ArchiveTasks()
        {
            var task1 = new Task() { Name = new CultureString("es-ES", "Task 1"), IsArchived = false };

            var tasks = new List<Task>() { task1 };

            var content = new ItemWorkflable();

            using (Mocks.Record())
            {                
                Expect.Call(TaskRepository.SaveOrUpdate(task1)).IgnoreArguments().Return(task1);
            }

            using (Mocks.Playback())
            {
                workflowService.ArchiveAssociatedTasks(content, tasks);
            }

            Assert.IsTrue(task1.IsArchived);
        }

        [Test]
        public void CheckSelfArchiveAssociatedTasks_OnSpecificStateButIsNotThisState_DontArchiveTasks()
        {
            var task1 = new Task() { Name = new CultureString("es-ES", "Task 1"), IsArchived = false, SelfArchivedState = "Revised" };

            var tasks = new List<Task>() { task1 };

            var content = new ItemWorkflable() { WorkflowState = "Pending" };

            using (Mocks.Record())
            {
                             
            }

            using (Mocks.Playback())
            {
                workflowService.ArchiveAssociatedTasks(content, tasks);
            }

            Assert.IsFalse(task1.IsArchived);
        }

        [Test]
        public void CheckSelfArchiveAssociatedTasks_OnSpecificStateAndIsThisState_ArchiveTasks()
        {
            var task1 = new Task() { Name = new CultureString("es-ES", "Task 1"), IsArchived = false, SelfArchivedState = "Revised" };

            var tasks = new List<Task>() { task1 };

            var content = new ItemWorkflable() { WorkflowState = "Revised" };

            using (Mocks.Record())
            {
                Expect.Call(TaskRepository.SaveOrUpdate(task1)).IgnoreArguments().Return(task1);
            }

            using (Mocks.Playback())
            {
                workflowService.ArchiveAssociatedTasks(content, tasks);
            }

            Assert.IsTrue(task1.IsArchived);
        }

        [Test]
        public void CheckSelfArchiveAssociatedTasks_OnSpecificStateWithMultipleArchiveStatesAndThereIsThisState_ArchiveTasks()
        {
            var task1 = new Task() { Name = new CultureString("es-ES", "Task 1"), IsArchived = false, SelfArchivedState = "Revised, Published, Archived" };

            var tasks = new List<Task>() { task1 };

            var content = new ItemWorkflable() { WorkflowState = "Published" };

            using (Mocks.Record())
            {
                Expect.Call(TaskRepository.SaveOrUpdate(task1)).IgnoreArguments().Return(task1);
            }

            using (Mocks.Playback())
            {
                workflowService.ArchiveAssociatedTasks(content, tasks);
            }

            Assert.IsTrue(task1.IsArchived);
        }

        [Test]
        public void CheckSelfArchiveAssociatedTasks_OnSpecificStateWithMultipleArchiveStatesAndThereIsNotThisState_ArchiveTasks()
        {
            var task1 = new Task() { Name = new CultureString("es-ES", "Task 1"), IsArchived = false, SelfArchivedState = "Revised, Published, Archived" };

            var tasks = new List<Task>() { task1 };

            var content = new ItemWorkflable() { WorkflowState = "Pending" };

            using (Mocks.Record())
            {
                             
            }

            using (Mocks.Playback())
            {
                workflowService.ArchiveAssociatedTasks(content, tasks);
            }

            Assert.IsFalse(task1.IsArchived);
        }
    }

    /// <summary>
    /// Representa un elemento al que se le puede asociar un workflow
    /// </summary>
    public class ItemWorkflable : IWorkflableContent
    {
        public string WorkflowState { get; set; }

        public DateTime WorkflowStateDate { get; set; }

        public EntityTypeBase EntityType { get; set; }

        public string Reference { get; set; }

        public bool HasCachedAcl { get; set; }

        public string Code { get; set; }    

        public DateTime DateCreated { get; set; }        

        public DateTime DateModified { get; set; }


        public Guid Id
        {
            get
            {
                return Guid.NewGuid();
            }
        }

        public string Name { get; set; }
        
    }
}
