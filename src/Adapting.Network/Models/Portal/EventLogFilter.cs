namespace Adapting.Network.Web.Models.Portal
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Providers;
    using Core.Application;
    using Core.Membership;
    using Common.Interfaces;
    using Common.Util;
    using NHibernate;
    using Adapting.Core.Web.Models;
    using Adapting.Common.NH;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Criterion;

    public class EventLogFilter : INhViewFilter<EventLog>
    {
        public bool IsActive
        {
            get
            {
                return !(string.IsNullOrEmpty(FilterString) &&
                         this.StartDate == null &&
                         this.EndDate == null &&
                         !this.ShowFullFilter);
            }
        }

        public bool ShowFullFilter
        {
            get
            {
                return !(this.Role == null &&
                         this.Organization == null &&
                         this.UserGroup == null &&
                         this.Module == string.Empty &&
                         this.Entity == string.Empty &&
                         this.Action == string.Empty
                         );
            }
        }

        /// <summary>
        /// Obtiene o establece el filtro para el listado de noticias
        /// </summary>
        public string FilterString { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Role Role { get; set; }
        public UserGroup UserGroup { get; set; }
        public Organization Organization { get; set; }

        public string Module { get; set; }
        public string Entity { get; set; }
        public string Action { get; set; }

        public IList<Role> Roles { get; set; }
        public IList<Organization> Organizations { get; set; }
        public IList<UserGroup> UserGroups { get; set; }

        public bool HasUserGroups { get; set; }
        public bool HasOrganizations { get; set; }

        // Obtiene o establece los nombres de los módulos <código, traducción>
        public IDictionary<string, string> Modules { get; set; }

        public SelectList Entities { get; set; }

        public SelectList Actions { get; set; }       

        public int PageSize { get; set; }
        public string ErrorMessage { get; set; }

        private IUserService _userService { get; set; }

        private IUserService UserService
        {
            get { return _userService ?? ServiceLocator.Current.GetInstance<IUserService>(); }
        }



        public void Validate()
        {
        }

        public IEnumerable<EventLog> Apply(IEnumerable<EventLog> collection)
        {
            var queryableCollection = collection.AsQueryable();

            if (!string.IsNullOrEmpty(this.FilterString))
            {
                queryableCollection = queryableCollection.Where(x => x.UserName.Contains(this.FilterString));
            }

            if (StartDate.HasValue)
            {
                queryableCollection = queryableCollection.Where(a => a.Date > StartDate.Value.ToUniversalTime());
            }

            if (EndDate.HasValue)
            {
                queryableCollection = queryableCollection.Where(a => a.Date < EndDate.Value.ToUniversalTime());
            }

            if (!string.IsNullOrEmpty(this.Module))
            {
                if (this.Module == "Core")
                {
                    queryableCollection =
                        queryableCollection.Where(x => x.Module == this.Module.ToLower() || x.Module == "network");
                }
                else
                {
                    queryableCollection = queryableCollection.Where(x => x.Module == this.Module.ToLower());
                }

            }

            if (!string.IsNullOrEmpty(this.Entity))
            {
                //Condicion Temporal para filtrar por todos los metadatos
                if(Entity == "field")
                {
                    return queryableCollection.Where(x => x.Target.ToLower().Contains("field"));
                }
                var entity = EntityRegistry.GetType(KnowTypes.AuditableTypes, this.Entity);

                queryableCollection = queryableCollection.Where(x => x.Target.Contains(entity.FullName));

            }


            return queryableCollection;
        }

        private EventAction GetEventAction()
        {
            EventAction result = EventAction.AdvancedImport;

            var eventActions = Enum.GetValues(typeof(EventAction)).Cast<EventAction>();

            foreach (var eventAction in eventActions)
            {
                if (eventAction.ToString() == this.Action)
                {
                    result = eventAction;
                    break;
                }
            }

            return result;
        }

        public IQueryOver<EventLog, EventLog> Apply(IQueryOver<EventLog, EventLog> collection)
        {

            if (StartDate.HasValue)
            {
                collection = collection.Where(a => a.Date > StartDate.Value.ToUniversalTime());
            }

            if (EndDate.HasValue)
            {
                collection = collection.Where(a => a.Date < EndDate.Value.ToUniversalTime());
            }

            if (!string.IsNullOrEmpty(this.Module))
            {
                if (this.Module == "Core")
                {
                    collection = collection.Where(x => x.Module == this.Module.ToLower() || x.Module == "network");
                }
                else
                {
                    collection = collection.Where(x => x.Module == this.Module.ToLower());
                }

            }

            if (!string.IsNullOrEmpty(this.Action))
            {
                var actionfilter = GetEventAction();

                collection = collection.Where(y => y.Action == actionfilter);           
            }

            if (!string.IsNullOrEmpty(this.FilterString))
            {

                FilterString = FilterString.RemoveAccentsAndLowercase();
                collection = collection.WhereRestrictionOn(x => x.UserName).IsLike("%"+ FilterString + "%");
            }

            if (!string.IsNullOrEmpty(this.Entity))
            {

                if (!string.IsNullOrEmpty(this.FilterString))
                {
                    //Si se filtró también por filterString entonces el filtro de entidad se hace directo sin IsIn porque podría superar los 2100 parametros al hacer dos IsIn en la misma consulta.
                    if (Entity == "field")
                    {
                        collection = collection.WhereRestrictionOn(x => x.Target).IsLike("%Field%");
                    }
                    else
                    {
                        var entity = EntityRegistry.GetType(KnowTypes.AuditableTypes, this.Entity);
                        collection = collection.WhereRestrictionOn(x => x.Target).IsLike("%" + entity.FullName + "%");
                    }
                }
                else
                {
                    //Condicion Temporal para filtrar por todos los metadatos
                    if (Entity == "field")
                    {
                        var collectionClone = collection.Clone();

                        var collectionSummary = collectionClone.Select(x => x.Target,
                                x => x.Id).List<object[]>()
                            .Select(properties => new
                            {
                                TargetSingleString = (String)properties[0],
                                Id = (int)properties[1]
                            });

                        var collectionSummaryFiltered = collectionSummary.Where(x => x.TargetSingleString != null && x.TargetSingleString.RemoveAccentsAndLowercase().Contains("field")).Select(x => x.Id);

                        //Se genera excepcion cuando el numero de elementos del filtro superan los 2000.
                        if (collectionSummaryFiltered.Count() < 2000)
                        {
                            collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                        }
                        else
                        {
                            ErrorMessage = "Messages, ImpreciseFilter";
                            collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.Take(2000).ToArray());
                        }
                    }
                    else
                    {
                        var entity = EntityRegistry.GetType(KnowTypes.AuditableTypes, this.Entity);

                        var collectionClone = collection.Clone();

                        var collectionSummary = collectionClone.Select(x => x.Target,
                                x => x.Id).List<object[]>()
                            .Select(properties => new
                            {
                                TargetSingleString = (String)properties[0],
                                Id = (int)properties[1]
                            });

                        var collectionSummaryFiltered = collectionSummary.Where(x => x.TargetSingleString != null && x.TargetSingleString.RemoveAccentsAndLowercase().Contains(entity.FullName.RemoveAccentsAndLowercase())).Select(x => x.Id);

                        //Se genera excepcion cuando el numero de elementos del filtro superan los 2000.
                        if (collectionSummaryFiltered.Count() < 2000)
                        {
                            collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                        }
                        else
                        {
                            ErrorMessage = "Messages, ImpreciseFilter";
                            collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.Take(2000).ToArray());
                        }
                    }
                }
            }


            return collection;
        }
    }
}
