namespace Adapting.Network.Services
{
    using System;
    using System.Linq;
    using Common.Attributes;
    using Common.Data;
    using Core.Contents;

     [Service]
    public class CategoryService: ICategoryService
    {
        public IRepository<StaticContentCategory> StaticContentCategoryRepository { get; set; }

        public void Initialize()
        {
            
        }

        public StaticContentCategory GetCategory(Guid id)
        {
            return StaticContentCategoryRepository.Get(id);
        }

        public StaticContentCategory GetCategory(string code)
        {
            return StaticContentCategoryRepository.FindAll().Where(x=>x.Code==code).FirstOrDefault();
        }

         public StaticContentCategory GetRootCategory<T>() where T : StaticContentCategory
         {
             var type = typeof(T);
             
             var allCategories = this.StaticContentCategoryRepository.FindAll(). Where(x=>x.Entity==type.Name).ToList();

             var rootCategories = from f in allCategories where f.Parent == null select f;

             return rootCategories.FirstOrDefault();
         }

         public IQueryable<StaticContentCategory> FindAllCategories<T>() where T : StaticContentCategory
        {
            var type = typeof (T);
            
            return StaticContentCategoryRepository.FindAll().Where(x => x.Entity == type.Name);
        }

         public IQueryable<StaticContentCategory> FindAllRootCategories<T>() where T : StaticContentCategory
         {
             var type = typeof(T);

             var allCategories = this.StaticContentCategoryRepository.FindAll();

             var rootCategories = from f in allCategories where f.Parent == null && f.Entity==type.Name select f;

             return rootCategories;
         }

         public IQueryable<StaticContentCategory> FindAllNotRootCategories<T>() where T : StaticContentCategory
         {
             var type = typeof(T);

             var allCategories = this.StaticContentCategoryRepository.FindAll();

             var rootCategories = from f in allCategories where f.Parent != null && f.Entity == type.Name select f;

             return rootCategories;
         }
    }
}
