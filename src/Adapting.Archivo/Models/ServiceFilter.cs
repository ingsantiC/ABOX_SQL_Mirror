using System;
using System.Collections.Generic;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;
using Adapting.Core.Workflow;
using Microsoft.Practices.ServiceLocation;
using NHibernate;
using NHibernate.Criterion;

namespace Adapting.Archivo.Models
{
    public class ServiceFilter: IViewFilter<Service>
    {
        public string FilterString { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string ServiceType { get; set; }
        public IList<string> AllServiceTypes { get; set; }
        public IDictionary<string, StateInfo> States { get; set; }
        public IDictionary<string, string> ServicesTypes { get; set; }
        public string ServiceState { get; set; }
        public bool ShowClosed { get; set; }
        public bool DevolucionIncompleta { get; set; }
        public bool DevueltosCompletos { get; set; }

        public bool ShowFullFilter
        {
            get
            {
                return (!ServiceState.IsNullOrEmpty() || this.ShowClosed || DevolucionIncompleta || DevueltosCompletos);
            }
        }

        public void Validate()
        {
            
        }

        public IEnumerable<Service> Apply(IEnumerable<Service> collection)
        {
            if (ShowClosed == false)
            {
                collection = collection.Where(x => !x.IsClosed);
            }
            
            if (!string.IsNullOrEmpty(FilterString))
            {
                   collection = collection.Where(x => x != null && x.Name.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(Code))
            {
                collection = collection.Where(x => x.Code.RemoveAccentsAndLowercase().Contains(Code.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(ServiceType))
            {
                collection = collection.Where(x => x.EntityType.Name.SingleString.RemoveAccentsAndLowercase().Contains(ServiceType.RemoveAccentsAndLowercase()));
            }
            if (!string.IsNullOrEmpty(ServiceState))
            {
                collection = collection.Where(x => x.WorkflowState.Equals(ServiceState));

            }

            if (DevolucionIncompleta)
            {
                collection = collection.Where(x => x.CountContenedoresPrestados() > 0 || x.CountDocumentosPrestados() > 0);
            }

            if (DevueltosCompletos)
            {
                
                collection = collection.Where(x => x.CountContenedoresPrestados() == 0 && x.CountDocumentosPrestados() == 0 && (x.CountContenedoresCerrados() > 0 || x.CountDocumentosCerrados() > 0));
            }

            return collection;
        }

        public IQueryOver<Service, Service> Apply(IQueryOver<Service, Service> query)
        {
            if (ShowClosed == false)
            {
                query = query.Where(x => !x.IsClosed);
            }
            if (!string.IsNullOrEmpty(FilterString))
            {
                var queryClone = query.Clone();
                var querySummary = queryClone.Select(x => x.Name, x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        TitleSingleString = (String)properties[0],
                        Id = (Guid)properties[1]
                    });

                var collectionSummaryFiltered = querySummary.Where(x => x.TitleSingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())).Select(x => x.Id);
                query = query.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
            }

            if (!string.IsNullOrEmpty(Code))
            {
                var queryClone = query.Clone();

                var querySummary = queryClone.Select( x => x.Code, x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        Code = (String)properties[0],
                        Id = (Guid)properties[1]
                    });

                var collectionSummaryFiltered = querySummary.Where(x => x.Code.RemoveAccentsAndLowercase().Contains(Code.RemoveAccentsAndLowercase())).Select(x => x.Id);
                query = query.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
            }

            if (DevolucionIncompleta && DevueltosCompletos)
            {
                /*Esta es una busqueda que no arroja resultado porque es inconsistente que se haga esta busqueda*/
                query = query.Where(x => x.Id == null);
            }
            else
            {
                if (DevolucionIncompleta)
                {
                    var swd =
                    QueryOver.Of<ServiceDocumentState>()
                        .Where(x => x.State == "Realizado")
                        .Select(Projections.Distinct(Projections.Property<ServiceDocumentState>(p => p.Service)));

                    var swc =
                        QueryOver.Of<ServiceContainerState>()
                            .Where(x => x.State == "Realizado")
                            .Select(Projections.Distinct(Projections.Property<ServiceContainerState>(p => p.Service)));

                    query = query.Where(Restrictions.Disjunction()
                                    .Add(Subqueries.WhereProperty<Service>(m => m.Id).In(swd))
                                    .Add(Subqueries.WhereProperty<Service>(m => m.Id).In(swc)));
                }

                if (DevueltosCompletos)
                {
                    var swdr =
                    QueryOver.Of<ServiceDocumentState>()
                        .Where(x => x.State == "Realizado")
                        .Select(Projections.Distinct(Projections.Property<ServiceDocumentState>(p => p.Service)));

                    var swdc =
                    QueryOver.Of<ServiceDocumentState>()
                        .Where(x => x.State == "Cerrado")
                        .Select(Projections.Distinct(Projections.Property<ServiceDocumentState>(p => p.Service)));

                    var swcr =
                        QueryOver.Of<ServiceContainerState>()
                            .Where(x => x.State == "Realizado")
                            .Select(Projections.Distinct(Projections.Property<ServiceContainerState>(p => p.Service)));

                    var swcc =
                        QueryOver.Of<ServiceContainerState>()
                            .Where(x => x.State == "Cerrado")
                            .Select(Projections.Distinct(Projections.Property<ServiceContainerState>(p => p.Service)));

                    query = query.WithSubquery.WhereProperty(m => m.Id).NotIn(swdr).WithSubquery.WhereProperty(m => m.Id).NotIn(swcr).And(Restrictions.Disjunction()
                                    .Add(Subqueries.WhereProperty<Service>(m => m.Id).In(swdc))
                                    .Add(Subqueries.WhereProperty<Service>(m => m.Id).In(swcc)));
                }
                
            }

            if (!string.IsNullOrEmpty(ServiceState))
            {
                query = query.Where(x => x.WorkflowState == ServiceState);
            }

            
            if (!string.IsNullOrEmpty(ServiceType))
            {
                var ss = ServiceLocator.Current.GetInstance<IServiceService>();
                var eT = ss.GetServiceType(ServiceType);
                query = query.Where(x => x.EntityType == eT);
            }
            return query;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString) && string.IsNullOrEmpty(Code) && string.IsNullOrEmpty(ServiceType) && string.IsNullOrEmpty(ServiceState) && (ShowClosed == false || ShowClosed == null) && (DevolucionIncompleta == null || DevolucionIncompleta == false) && (DevueltosCompletos == null || DevueltosCompletos == false)); }
        }

        public int PageSize
        {
            get; set;
        }
    }
}
