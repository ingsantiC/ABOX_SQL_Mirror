namespace Adapting.Core.Contents
{
    using System;
    using System.Linq;
    using Common.Interfaces;

    public interface ICategoryService : IService
    {
        StaticContentCategory GetCategory(Guid id);
        StaticContentCategory GetCategory(string code);

        StaticContentCategory GetRootCategory<T>() where T: StaticContentCategory;

        IQueryable<StaticContentCategory> FindAllCategories<T>() where T : StaticContentCategory;
        IQueryable<StaticContentCategory> FindAllRootCategories<T>() where T : StaticContentCategory;
        IQueryable<StaticContentCategory> FindAllNotRootCategories<T>() where T : StaticContentCategory;
    }
}
