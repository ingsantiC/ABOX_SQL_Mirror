namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Linq;
    using Common.Culture;
    using Common.Data;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Tasks;
    using System.Collections.Generic;

    [Category("NHibernate")]
    [TestFixture]
    public class TasksRepositoryFixture : CoreRepositoryFixtureBase
    {
        public IRepository<Task> TaskRepository { get; set; }
        public IRepository<StaticContent> StaticContentRepository { get; set; }
        public IRepository<Role> RoleRepository { get; set; }
        public IRepository<TaskCategory> CategoryRepository { get; set; }

        protected override void Setup()
        {            

            this.TaskRepository = ServiceLocator.Current.GetInstance<IRepository<Task>>();
            this.StaticContentRepository = ServiceLocator.Current.GetInstance<IRepository<StaticContent>>();
            this.RoleRepository = ServiceLocator.Current.GetInstance<IRepository<Role>>();
            this.CategoryRepository = ServiceLocator.Current.GetInstance<IRepository<TaskCategory>>();
        }

        [Test]
        public void CanGetUpdateAndDeleteTasks()
        {
            var tasks = TaskRepository.FindAll();
            var numTasks = tasks.Count();
            Assert.Greater(numTasks, 0);

            var task1 = TaskRepository.FindOne(x => x.Name == new CultureString("es-ES", "Task1"));
            task1.Name = new CultureString("es-ES", "Task1 modified");
            TaskRepository.Update(task1);

            var modifiedTask = TaskRepository.Get(task1.Id);
            Assert.AreEqual("Task1 modified", modifiedTask.Name.SingleString);

            Assert.AreEqual(1, modifiedTask.Roles.Count());

            TaskRepository.Delete(modifiedTask);
            Assert.Greater(numTasks, TaskRepository.FindAll().Count());
        }

        [Test]
        public void CanGetUpdateAndDeleteCategories()
        {
            var categories = CategoryRepository.FindAll();
            var numCategories = categories.Count();
            Assert.Greater(numCategories, 0);

            var category1 = CategoryRepository.FindOne(x => x.Name == new CultureString("es-ES", "category1"));
            category1.Name = new CultureString("es-ES", "category1 modified");
            CategoryRepository.Update(category1);

            var categoryTask = CategoryRepository.Get(category1.Id);
            Assert.AreEqual("category1 modified", categoryTask.Name.SingleString);

            CategoryRepository.Delete(categoryTask);
            Assert.Greater(numCategories, CategoryRepository.FindAll().Count());
        }

        [Test]
        public void CategoryHasTasks_IsTrue()
        {
            var category = CategoryRepository.FindOne(x => x.Code == "cat1");

            Assert.IsNotNull(category);

            Assert.Greater(category.Tasks.Count(), 1);
        }

        protected override void CreateTestData()
        {
            var staticContent1 = new File {Code = "01", Name = "file1", MimeType = MimeHelper.DefaultMimeType, RepositoryName = "Temp"};
            StaticContentRepository.SaveOrUpdate(staticContent1);
            FlushAndEvict(staticContent1);

            var role1 = new Role { Code = "r1", Name = "role1"};
            RoleRepository.SaveOrUpdate(role1);
            FlushAndEvict(role1);
            var role2 = new Role { Code = "r2", Name = "role2"};
            RoleRepository.SaveOrUpdate(role2);
            FlushAndEvict(role2);

            var category1 = new TaskCategory
                                {
                                    Code = "cat1",
                                    Name = new CultureString("es-ES", "category1"),
                                    Description = new CultureString("es-ES", "aldkfj")
                                                                    
                                };
            CategoryRepository.SaveOrUpdate(category1);
            FlushAndEvict(category1);

            var task1 = new Task
                            {
                                DateCreated = DateTime.Now,
                                DateModified = DateTime.Now,                                
                                Priority = TaskPriority.Normal,
                                SourceCode = staticContent1.Code,
                                Roles = new List<Role> { role1 },
                                SourceId = staticContent1.Id,
                                SourceController = "Documents",
                                SourceName = "documento 1",
                                Name = new CultureString("es-ES", "Task1"),
                                Description = new CultureString("es-ES", "test task"),
                                Category = category1,
                                Progress = "0 %"
                            };

            TaskRepository.SaveOrUpdate(task1);
            FlushAndEvict(task1);

            var task2 = new Task
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,                
                Priority = TaskPriority.High,
                SourceCode = staticContent1.Code,                
                Roles = new List<Role> { role1, role2 },
                SourceId = staticContent1.Id,
                SourceName = "documento 1",
                SourceController = "Documents",
                Name = new CultureString("es-ES", "Task2"),
                Description = new CultureString("es-ES", "test task"),     
                Category = category1,
                Progress = "0 %"
            };
            TaskRepository.SaveOrUpdate(task2);
            FlushAndEvict(task2);

            
        }
    }
}
