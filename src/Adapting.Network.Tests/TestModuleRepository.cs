namespace Adapting.Network.Tests
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Xml.Linq;
    using Common.Data;
    using Common.Interfaces;
    using Common.Util;
    using NHibernate;

    class TestModuleRepository : BaseRepository<IModule>, IRepository<IModule>
    {
        IList<IModule> modules;

        public TestModuleRepository()
        {
            modules = new List<IModule>();

            var assembly = Assembly.GetExecutingAssembly();
            
            var doc = XDocument.Load(new StreamReader(assembly.GetManifestResourceStream("Adapting.Network.Tests.Modules.xml")));

            foreach(var m in doc.Descendants("module"))
            {
                var name = m.Attribute("name").Value;
                var assemblyName = m.Attribute("assembly").Value;

                if (!name.EndsWith("Module"))
                {
                    name += "Module";
                }

                modules.Add(ConfigurationHelper.GetInstance<IModule>(name, assemblyName));
            }
        }

        public IModule FindOne(Expression<Func<IModule, bool>> expression)
        {
            throw new System.NotImplementedException();
        }

        public IQueryable<IModule> FindAll()
        {
            return modules.AsQueryable();
        }

        public IQueryable<IModule> FindAll(Expression<Func<IModule, bool>> expression)
        {
            throw new System.NotImplementedException();
        }

        public IQueryable<IModule> FindAll(int firstIndex, int maxResults)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Finds all entities within the pagination constraints.
        /// </summary>
        /// <param name="maxRows">Maximum number of elements to return.</param>
        /// <param name="startIndex">Index of the first element to return.</param>
        /// /// <param name="orderby">Column to order by.</param>
        /// <returns>An <see cref="IQueryable"/> collection to perform delayed queries using Linq.</returns>
        public IQueryable<IModule> FindAll(int maxRows, int startIndex, string orderby)
        {
            throw new NotImplementedException();
        }

        public IQueryable<IModule> FindAll(Expression<Func<IModule, bool>> expression, int firstIndex, int maxResults)
        {
            throw new System.NotImplementedException();
        }

        public IQueryable<IModule> FindAll(int maxRows, int startIndex, string orderby, DateTime? fromDate, DateTime? toDate)
        {
            throw new NotImplementedException();
        }

        public IList<IModule> FindByExample(IModule example)
        {
            throw new System.NotImplementedException();
        }
        
        public IModule Get(object id)
        {
            throw new System.NotImplementedException();
        }

        public IModule Load(object id)
        {
            throw new System.NotImplementedException();
        }

        public IModule Save(IModule entity)
        {
            throw new System.NotImplementedException();
        }

        public IModule Update(IModule entity)
        {
            throw new System.NotImplementedException();
        }

        public IModule SaveOrUpdate(IModule entity)
        {
            throw new System.NotImplementedException();
        }

        public void Delete(IModule entity)
        {
            throw new System.NotImplementedException();
        }

        public void Flush()
        {
            throw new System.NotImplementedException();
        }

        public IModule GetBySpec(object parameters)
        {
            throw new System.NotImplementedException();
        }

        public IList<IModule> FindBySpec(object parameters)
        {
            throw new System.NotImplementedException();
        }

        public IList<IModule> FindBySpec(object parameters, object order)
        {
            throw new System.NotImplementedException();
        }

        public int CountBySpec(object parameters)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<IModule, IModule> FindAllQueryOver()
        {
            throw new NotImplementedException();
        }

        #region Implementation of IEnumerable

        public IEnumerator<IModule> GetEnumerator()
        {
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        

        public IQueryable<IModule> FindAll(bool IsReadUncommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryable<IModule> FindAll(Expression<Func<IModule, bool>> expression, bool IsReadUncommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryable<IModule> FindAll(int maxRows, int startIndex, bool IsReadUncommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryable<IModule> FindAll(int maxRows, int startIndex, string orderby, bool IsReadUncommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryable<IModule> FindAll(int maxRows, int startIndex, string orderby, DateTime? fromDate, DateTime? toDate, bool IsReadUcommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryable<IModule> FindAll(Expression<Func<IModule, bool>> expression, int firstIndex, int maxResults, bool IsReadUcommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<IModule, IModule> FindAllQueryOver(bool IsReadUncommit = false)
        {
            throw new NotImplementedException();
        }

        public bool IsReadUnCommit()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Implementation of IQueryable

        public Expression Expression
        {
            get { throw new NotImplementedException(); }
        }

        public Type ElementType
        {
            get { throw new NotImplementedException(); }
        }

        public IQueryProvider Provider
        {
            get { throw new NotImplementedException(); }
        }

        #endregion
    }
}
