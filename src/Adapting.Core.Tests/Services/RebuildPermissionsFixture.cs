namespace Adapting.Core.Tests.Services
{
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Data;
    using Core.Contents;
    using Core.Membership;
    using Core.TestHelpers;
    using Data;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Network.Services;
    using System.Linq;
    using Registrars;

    [TestFixture]
    public class RebuildPermissionsFixture : RepositoryFixtureBase
    {
        public StaticContentCategory rootFileCategory, category1, category2, category3, category4;
        
        public Role role1;

        public AuthorizationService AuthorizationService;
        public ContentService ContentService;

        public IRepository<Permission> PermissionRepository;
        public IRepository<ContentPermission> ContentPermissionRepository;
        public IRepository<Role> RoleRepository;
        public IRepository<User> UserRepository;
        public ModuleRepository ModuleRepository;
        public IRepository<AclCacheHierarchy> AclCacheHierarchyRepository;
        public IRepository<AclCacheEntry> AclCacheEntryRepository;
        public IContentRepository<StaticContent> StaticContentRepository;

        public IContentRepository<StaticContentCategory> StaticContentCategoryRepository;

        protected override void Setup()
        {
            base.Setup();
            
            var reg = new StaticContentRegistrar();

            reg.Register();
        }

       [TestFixtureSetUp]
       public void Prueba()
       {
           PermissionRepository = ServiceLocator.Current.GetInstance<IRepository<Permission>>();
           ContentPermissionRepository = ServiceLocator.Current.GetInstance<IRepository<ContentPermission>>();
           RoleRepository = ServiceLocator.Current.GetInstance<IRepository<Role>>();
           UserRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();

           AclCacheHierarchyRepository = ServiceLocator.Current.GetInstance<IRepository<AclCacheHierarchy>>();
           AclCacheEntryRepository = ServiceLocator.Current.GetInstance<IRepository<AclCacheEntry>>();
           StaticContentRepository = ServiceLocator.Current.GetInstance<IContentRepository<StaticContent>>();
           StaticContentCategoryRepository = ServiceLocator.Current.GetInstance<IContentRepository<StaticContentCategory>>();


           AuthorizationService = new AuthorizationService(PermissionRepository, ContentPermissionRepository, RoleRepository, UserRepository, ModuleRepository, AclCacheHierarchyRepository, AclCacheEntryRepository, StaticContentRepository);
           
           ContentService = new ContentService(StaticContentRepository, null, null, null, null, null, null, null, null, null);

           AuthorizationService.ContentService = ContentService;

           Container.Register(Component.For<IAuthorizationService>().Instance(AuthorizationService));
       }

        
        [Test]
        [Ignore("Se ignora porque se lia con las sesiones de hibernate, y el test no pasa")]
        public void SetPermission_ToRoot_View_AssertChildHasPermissions ()
        {
            var cat3 = StaticContentCategoryRepository.FindAll().FirstOrDefault(x => x.Code == "cat-3");
            var rol = RoleRepository.FindAll().FirstOrDefault(x => x.Code == "r1");
       

            AuthorizationService.SetStaticPermission(true, false, false, rootFileCategory, role1);
            
            AuthorizationService.RebuildPermissionCache(rootFileCategory);
            
            var viewPermission = cat3.AclEntries.Where(x => x.ViewPermission && x.Role.Id == rol.Id);

            Assert.AreEqual(viewPermission.Count(), 1);
        }

        [Test]
        public void SetPermission_ToC1_View_AssertChildHasPermissions()
        {
            AuthorizationService.SetStaticPermission(true, true, false, category3, role1);

            AuthorizationService.RebuildPermissionCache(category3);

            ContentService.SaveContent(category3);


            AuthorizationService.SetStaticPermission(true, true, true, category1, role1);

            AuthorizationService.RebuildPermissionCache(category1);

            ContentService.SaveContent(category1);

            var cat3 = StaticContentCategoryRepository.FindAll().FirstOrDefault(x => x.Code == "cat-3");
            var rol = RoleRepository.FindAll().FirstOrDefault(x => x.Code == "r1");

            var viewPermission = cat3.AclEntries.Where(x => x.ViewPermission && x.Role.Id == rol.Id);

            Assert.AreEqual(viewPermission.Count(), 1);
        }

        [Test]
        public void SetPermission_ToC1_WithTwoChildren_ChildOneWithLocalPermissions_ChildTwoWithoutLocalPermissions()
        {
            AuthorizationService.SetStaticPermission(true, true, false, category3, role1);

            AuthorizationService.RebuildPermissionCache(category3);



            AuthorizationService.SetStaticPermission(true, true, true, category1, role1);

            AuthorizationService.RebuildPermissionCache(category1);

            ContentService.SaveContent(category1);

            var cat3 = StaticContentCategoryRepository.FindAll().FirstOrDefault(x => x.Code == "cat-3");
            var cat4 = StaticContentCategoryRepository.FindAll().FirstOrDefault(x => x.Code == "cat-4");
            
            var rol = RoleRepository.FindAll().FirstOrDefault(x => x.Code == "r1");

            var viewPermission = cat3.AclEntries.Where(x => !x.DeletePermission && x.Role.Id == rol.Id);

            var viewPermission2 = cat4.AclEntries.Where(x => x.DeletePermission && x.Role.Id == rol.Id);

            Assert.AreEqual(viewPermission.Count(), 1);

            Assert.AreEqual(viewPermission2.Count(), 1);
        }


        protected override void CreateTestData()
        {
            rootFileCategory = new StaticContentCategory
                                  {
                                      Code="rootCategory",
                                      Title = new CultureString("es-ES", "Categoría raíz"),
                                      Description = new CultureString("es-Es"),
                                      Entity = "FileCategory"
                                  };

            StaticContentCategoryRepository.SaveOrUpdateContent(rootFileCategory,false);
            FlushAndEvict(rootFileCategory);

            category1 = new StaticContentCategory
            {
                Code = "cat-1",
                Title = new CultureString("es-ES", "Categoría 1"),
                Parent = rootFileCategory,
                Description = new CultureString("es-Es"),
                Entity = "FileCategory"
            };

            StaticContentCategoryRepository.SaveOrUpdateContent(category1,false);
            FlushAndEvict(category1);

            category2 = new StaticContentCategory
            {
                Code = "cat-2",
                Title = new CultureString("es-ES", "Categoría 2"),
                Parent = rootFileCategory,
                Description = new CultureString("es-Es"),
                Entity = "FileCategory"
            };

            StaticContentCategoryRepository.SaveOrUpdateContent(category2,false);
            FlushAndEvict(category2);

            category3 = new StaticContentCategory
            {
                Code = "cat-3",
                Title = new CultureString("es-ES", "Categoría 3"),
                Parent = category1,
                Description = new CultureString("es-Es"),
                Entity = "FileCategory"
            };

            StaticContentCategoryRepository.SaveOrUpdateContent(category3,false);
            FlushAndEvict(category3);

            category4 = new StaticContentCategory
            {
                Code = "cat-4",
                Title = new CultureString("es-ES", "Categoría 4"),
                Parent = category1,
                Description = new CultureString("es-Es"),
                Entity = "FileCategory"
            };
            
            StaticContentCategoryRepository.SaveOrUpdateContent(category4, false);
            FlushAndEvict(category4);


            category1.AddChildren(category3);
            category1.AddChildren(category4);
            StaticContentCategoryRepository.SaveOrUpdateContent(category1, false);
            
            


            rootFileCategory.AddChildren(category1);
            rootFileCategory.AddChildren(category2);
            StaticContentCategoryRepository.SaveOrUpdateContent(rootFileCategory, false);

            FlushAndEvict(rootFileCategory);

            role1 = new Role

                        {
                            Code="r1",
                            Name = "Rol 1"
                        };

            RoleRepository.SaveOrUpdate(role1);
            FlushAndEvict(role1);
        }
    }
}
