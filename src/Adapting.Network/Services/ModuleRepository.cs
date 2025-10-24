// <copyright file="ModuleRepository.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-09-29</date>
// <summary>Module repository.</summary>

namespace Adapting.Network.Services
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Linq.Expressions;
    using Adapting.Common.Configuration;
    using Adapting.Common.Data;
    using Adapting.Common.Interfaces;
    using NHibernate;

    /// <summary>
    /// Contains a <see cref="IModule"/> repository in memory that is loaded from the IModule implementations.
    /// </summary>
    [Export(typeof(IRepository<IModule>))]
    public class ModuleRepository : BaseRepository<IModule>, IRepository<IModule>
    {
        /// <summary>
        /// List of modules.
        /// </summary>
        private IList<IModule> modules;

        [ImportMany]
        public IEnumerable<Lazy<IModule, IModuleMetadata>> MefModules { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleRepository"/> class.
        /// </summary>
        /// <param name="configurator">The configurator.</param>
        [ImportingConstructor]
        public ModuleRepository(IConfigurator configurator)
        {
            this.Configurator = configurator;
        }

        private IList<IModule> Modules
        {
            get
            {
                if (this.modules == null)
                {
                    this.modules = this.Configurator.RegisterModules();
                }

                return this.modules;
            }
        }

        private IConfigurator Configurator { get; set; }

        /// <summary>
        /// Gets the module with the specified id or returns null if the module with that id doe not exist.
        /// NOTE :: Not implemented.
        /// </summary>
        /// <param name="id">The id of the module.</param>
        /// <returns>The module with that id.</returns>
        public IModule Get(object id)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Loads the module with the specified id assuming that it exists. Will fail if the module is not found.
        /// NOTE :: Not implemented.
        /// </summary>
        /// <param name="id">The id of the module.</param>
        /// <returns>The module with that id.</returns>
        public IModule Load(object id)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Saves the specified module. The module identifier should not be initialized.
        /// NOTE :: Not implemented.
        /// </summary>
        /// <param name="entity">The module to save.</param>
        /// <returns>The saved module.</returns>
        public IModule Save(IModule entity)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Updates the specified entity. If it does not have an identifier will throw an exception.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        /// <returns>The updated entity.</returns>
        public IModule Update(IModule entity)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Saves or updates the specified entity. If it does not have an identifier will do the
        /// same as Save.
        /// NOTE :: Not implemented.
        /// </summary>
        /// <param name="entity">The module to save or update.</param>
        /// <returns>The updated module.</returns>
        public IModule SaveOrUpdate(IModule entity)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Deletes the specified module.
        /// NOTE :: Not implemented.
        /// </summary>
        /// <param name="entity">The module to delete.</param>
        public void Delete(IModule entity)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Persiste los cambios pendientes en la base de datos.
        /// NOTE :: Not implemented.
        /// </summary>
        /// <remarks>
        /// En general el flush se hace de forma automática cuando es necesario (por lo menos hasta la v2.2)
        /// pero al usar las funciones XXXBySpec, se desactiva el flush automático y si se vuelven a usar en
        /// la misma sesión, devolverán datos incrorrectos a menos que se haga flush.
        /// </remarks>
        public void Flush()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Finds one module with the given expression. If more than on is found, an error will be
        /// thrown.
        /// NOTE :: Not implemented.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The searched module.</returns>
        public IModule FindOne(Expression<Func<IModule, bool>> expression)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Finds all modules.
        /// </summary>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        public IQueryable<IModule> FindAll()
        {
            return (from m in MefModules select m.Value).AsQueryable();
        }

        /// <summary>
        /// Finds all the modules matching the specified expression.
        /// NOTE :: Not implemented.
        /// </summary>
        /// <param name="expression">The expression to filter the query.</param>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        public IQueryable<IModule> FindAll(Expression<Func<IModule, bool>> expression)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Finds all modules within the pagination constraints.
        /// NOTE :: Not implemented.
        /// </summary>
        /// <param name="maxRows">Maximum number of elements to return.</param>
        /// <param name="startIndex">Index of the first element to return.</param>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        public IQueryable<IModule> FindAll(int maxRows, int startIndex)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Finds all entities within the pagination constraints.
        /// </summary>
        /// <param name="maxRows">Maximum number of elements to return.</param>
        /// <param name="startIndex">Index of the first element to return.</param>
        /// /// <param name="orderby">Column to order.</param>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        public IQueryable<IModule> FindAll(int maxRows, int startIndex, string orderby)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Finds all modules within the pagination constraints and the given filter.
        /// NOTE :: Not implemented.
        /// </summary>
        /// <param name="expression">The expression to filter the query.</param>
        /// <param name="firstIndex">Index of the first element to return.</param>
        /// <param name="maxResults">Maximum number of results to return.</param>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        public IQueryable<IModule> FindAll(Expression<Func<IModule, bool>> expression, int firstIndex, int maxResults)
        {
            throw new System.NotImplementedException();
        }

        public IQueryable<IModule> FindAll(int maxRows, int startIndex, string orderby, DateTime? fromDate, DateTime? toDate)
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
            return this.Modules.GetEnumerator();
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
            get { return this.Modules.AsQueryable().Expression; }
        }

        public Type ElementType
        {
            get { return this.Modules.AsQueryable().ElementType; }
        }

        public IQueryProvider Provider
        {
            get { return this.Modules.AsQueryable().Provider; }
        }

        #endregion
    }
}