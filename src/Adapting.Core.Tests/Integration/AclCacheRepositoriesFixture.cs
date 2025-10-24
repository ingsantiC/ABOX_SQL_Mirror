namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using Common.Culture;
    using Common.Data;
    using Common.Data.NH;
    using Core.Contents;
    using Core.Membership;
    using Data;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using MvcContrib.Pagination;

    public class AclCacheRepositoriesFixture : CoreRepositoryFixtureBase
    {
        /// <summary>
        /// Casos de tests que se van a implementar
        /// 
        /// 1. Comprobar que el repositorio de entradas de AclCache existe reliza las acciones CRUD básicas
        /// 2. Buscar los Ficheros a los que tiene permiso "View" el rol "Test" -> El resultado tiene que ser una consulta a la 
        ///    base de datos similar a la siguiente: Select * From FileContents INNER JOIN AclCacheEntries Where  FileContents.contentId =  AclCacheEntries.contentId
        /// Datos de prueba:
        ///     1. Roles: rall, rreg, rtest
        ///     1. File1 -> permisos rall -> + ver
        ///        |- File2 : rall -> -ver, rtest >+ver +editar -delete
        ///           |-File 3 : rall -> -ver, rtest >>+ver +editar -delete
        ///           |-File 4 : rall -> -ver, rtest >-ver -editar -delete
        ///     2. FileCategory1 : rall> -ver, rtest>+ver
        ///         |-FileCategory 2 : rtest > +ver
        ///         |-FileCategoty 3 : rtest > +ver
        /// 
        /// </summary>

        private File file1, file2, file3, file4;
        private StaticContentCategory fileCategory1, fileCategory2, fileCategory3;
        private Role rall, rreg, rtest;
        private IRepository<StaticContentCategory> staticContentCategoryRepository;
        private IContentRepository<File> fileRepository;
        private IRepository<Role> roleRepository;
        private IRepository<StaticContent> contentsRepository;
        protected override void Setup()
        {
            this.fileRepository = ServiceLocator.Current.GetInstance<IContentRepository<File>>();
            staticContentCategoryRepository = ServiceLocator.Current.GetInstance<IRepository<StaticContentCategory>>();
            roleRepository = ServiceLocator.Current.GetInstance<IRepository<Role>>();
            this.contentsRepository = ServiceLocator.Current.GetInstance<IRepository<StaticContent>>();
        }

        /// <summary>
        /// select cast(count(* ) as INT) as col_0_0_
        //from   abox_trunk.dbo.FileContents file0_
        //       inner join abox_trunk.dbo.StaticContents file0_1_
        //         on file0_.contentId = file0_1_.Id
        //where  exists (select aclentries1_.Id
        //               from   abox_trunk.dbo.AclCacheEntries aclentries1_
        //               where  file0_.contentId = aclentries1_.contentId
        //                      and aclentries1_.RoleId = 'b0e730c7-9284-4e67-86e0-9f1e01576b1d' /* @p0 */
        //                      and aclentries1_.Allow = 1)
        /// </summary>
        [Test]
        public void CheckPermissionsForTest_View_ReturnsTwoFiles()
        {
            var allFiles = this.fileRepository.FindAll();
            var roles = new List<Role>{rtest};
            var xx = from f in allFiles 
                     where f.AclEntries.Any(x => roles.Contains(x.Role) && x.ViewPermission)
                     select f;

            Assert.IsNotAssignableFrom<IQueryable<File>>(xx);
            Assert.AreEqual(2, xx.Count());
        }
        

        [Test]
        public void CreateAndDeleteAclEntryFixture()
        {
            var f1 = this.fileRepository.Get(file1.Id);

            f1.AclEntries.Clear();
            this.fileRepository.SaveOrUpdate(f1);

            Assert.AreEqual(0, f1.AclEntries.Count);

        }

        
        protected override void CreateTestData()
        {
            rall = new Role { Code = "rall", Name = "rall", Hidden = false };
            rreg = new Role { Code = "rreg", Name = "rreg", Hidden = false };
            rtest = new Role { Code = "rtest", Name = "rtest", Hidden = false };

            this.roleRepository.SaveOrUpdate(rall);
            this.FlushAndEvict(rall);
            this.roleRepository.SaveOrUpdate(rreg);
            this.FlushAndEvict(rreg);
            this.roleRepository.SaveOrUpdate(rtest);
            this.FlushAndEvict(rtest);

            file1 = CreateFile("sc1", "File1", "Description 1");
            this.fileRepository.SaveOrUpdate(file1);

            this.FlushAndEvict(file1);

            file2 = CreateFile("sc2", "File2", "Description 2");
            file1.AddChildren(file2);

            this.fileRepository.SaveOrUpdate(file2);
            this.FlushAndEvict(file2);

            file3 = CreateFile("sc3", "File3", "Description 3");
            file2.AddChildren(file3);

            this.fileRepository.SaveOrUpdate(file3);
            this.FlushAndEvict(file3);

            file4 = CreateFile("sc4", "File4", "Description 4");
            file2.AddChildren(file4);

            this.fileRepository.SaveOrUpdate(file4);
            this.FlushAndEvict(file4);

            fileCategory1 = CreateCategory("fc1", "File category 1", " Categoría 1");

            this.staticContentCategoryRepository.SaveOrUpdate(fileCategory1);
            this.FlushAndEvict(fileCategory1);

            fileCategory2 = CreateCategory("fc2", "File category 2", " Categoría 2");
            fileCategory1.AddChildren(fileCategory2);

            this.staticContentCategoryRepository.SaveOrUpdate(fileCategory2);
            this.FlushAndEvict(fileCategory2);

            fileCategory3 = CreateCategory("fc3", "File category 3", " Categoría 3");
            fileCategory1.AddChildren(fileCategory3);

            this.staticContentCategoryRepository.SaveOrUpdate(fileCategory3);
            this.FlushAndEvict(fileCategory3);

            fileRepository.SetAclEntry(true,false,false,rall,file1);
            this.contentsRepository.SaveOrUpdate(file1);
            this.FlushAndEvict(file1);
            
            //File2 : rall -> -ver, rtest >+ver +editar -delete
            fileRepository.SetAclEntry(false, false, false, rall, file2);
            fileRepository.SetAclEntry(true, true, false, rtest, file2);
            this.contentsRepository.SaveOrUpdate(file2);
            this.FlushAndEvict(file2);
            
            //File 3 : rall -> -ver, rtest >>+ver +editar -delete
            fileRepository.SetAclEntry(false, false, false, rall, file3);
            fileRepository.SetAclEntry(true, true, false, rtest, file3);
           
            this.contentsRepository.SaveOrUpdate(file3);
            this.FlushAndEvict(file3);
            
            //File 4 : rall -> -ver, rtest >-ver -editar -delete
            fileRepository.SetAclEntry(true, false, false, rall, file4);
            fileRepository.SetAclEntry(false, false, false, rtest, file4);
           
            this.contentsRepository.SaveOrUpdate(file4);
            this.FlushAndEvict(file4);
            
            //FileCategory1 : rall> -ver, rtest>+ver
            fileRepository.SetAclEntry(true, false, false, rall, fileCategory1);
            fileRepository.SetAclEntry(true, false, false, rtest, fileCategory1);
            
            this.contentsRepository.SaveOrUpdate(fileCategory1);
            this.FlushAndEvict(fileCategory1);
            
            //FileCategory 2 : rtest > +ver
            fileRepository.SetAclEntry(true, false, false, rtest, fileCategory2);
            this.contentsRepository.SaveOrUpdate(fileCategory2);
            this.FlushAndEvict(fileCategory2);
            
            //FileCategoty 3 : rtest > +ver
            fileRepository.SetAclEntry(true, false, false, rtest, fileCategory3);
            this.contentsRepository.SaveOrUpdate(fileCategory3);
            this.FlushAndEvict(fileCategory3);
        }

        private StaticContentCategory CreateCategory(string code, string title, string description)
        {
            var filecategory = new StaticContentCategory
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Code = code,
                Title = new CultureString("es", title),
                Description = new CultureString("es", description),
                Entity="FileCategory"
            };

            return filecategory;
        }

        private File CreateFile(string code, string name, string description)
        {
            var file = new File
            {
                Code = code,
                Name = name,
                MimeType = "",
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Description = description,
                RepositoryName = "Temp"
            };

            return file;
        }
        [Test]
        public void CheckPermissionsForrTetsOrrallWithPruebaRepo_View_ReturnsThreeFiles()
        {
            var repo = new PruebaRepo<File>();
            var roles = new List<Role> { rall, rtest };

            var files = repo.FindAllFiltered(roles, "View");

            Assert.IsNotAssignableFrom<IQueryable<File>>(files);

            Assert.AreEqual(2, files.AsPagination(1,2).Count());

        }


    }


    public class PruebaRepo<T> : NHibernateBaseRepository<T> where T : StaticContent
    {
        public IEnumerable<T> FindAllFiltered(IList<Role> roles, string permission)
        {
            return FindAllFiltered(null, roles, permission);
        }
        public IEnumerable<T> FindAllFiltered(Expression<Func<T, bool>> expression, IList<Role> roles, string permission)
        {
            var s = this.Session2.QueryOver<T>();
            
            var permissionNameType = (ContentPermissionType)Enum.Parse(typeof(ContentPermissionType), permission, true);

            switch (permissionNameType)
            {
                case ContentPermissionType.Delete:
                    s.JoinQueryOver<AclCacheEntry>(x => x._AclEntries).Where(x => x.DeletePermission && x.IsRemoved == false).JoinQueryOver(x => x.Role).WhereRestrictionOn(x => x.Id).IsIn(roles.Select(x => x.Id).ToArray());
                    break;
                case ContentPermissionType.Edit:
                    s.JoinQueryOver<AclCacheEntry>(x => x._AclEntries).Where(x => x.EditPermission && x.IsRemoved == false).JoinQueryOver(x => x.Role).WhereRestrictionOn(x => x.Id).IsIn(roles.Select(x => x.Id).ToArray());
                    break;
                default:
                    s.JoinQueryOver<AclCacheEntry>(x => x._AclEntries).Where(x => x.ViewPermission && x.IsRemoved == false).JoinQueryOver(x => x.Role).WhereRestrictionOn(x => x.Id).IsIn(roles.Select(x => x.Id).ToArray());
                    break;
            }

            
            if (expression != null)
            {
                s.Where(expression);
            }
            return s.Future();
            
        }
        

        public class CustomerListQuery 
        {

        }
    }

}
