using System;
using System.Collections.Generic;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Core.Web.Models;
using NHibernate;

namespace Adapting.Archivo.Models
{
    public class InformeFilter : INhViewFilter<EstructuraInforme>
    {
        public IDictionary<string, string> Bodegas { get; set; }
        public string Bodega { get; set; }
        public DateTime FechaInicial { get; set; }
        public DateTime FechaFinal { get; set; }
        public int PageSize { get; set; }

        public IEnumerable<EstructuraInforme> Apply(IEnumerable<EstructuraInforme> collection)
        {
            if (!string.IsNullOrEmpty(FechaInicial.ToShortDateString()))
            {
                collection = collection.Where(x => x.Container.DateCreated>=FechaInicial);
            }

            if (!string.IsNullOrEmpty(FechaFinal.ToShortDateString()))
            {
                collection = collection.Where(x => x.Container.DateCreated <= FechaFinal);
            }
            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(Bodega)); }
        }
        public void Validate()
        {
            
        }


        public IQueryOver<EstructuraInforme, EstructuraInforme> Apply(IQueryOver<EstructuraInforme, EstructuraInforme> query)
        {
            if (!string.IsNullOrEmpty(FechaInicial.ToShortDateString()))
            {
                query = query.Where(x => x.Container.DateCreated >= FechaInicial);
            }

            if (!string.IsNullOrEmpty(FechaFinal.ToShortDateString()))
            {
                query = query.Where(x => x.Container.DateCreated <= FechaFinal);
            }
            return query;
        }
    }
}
