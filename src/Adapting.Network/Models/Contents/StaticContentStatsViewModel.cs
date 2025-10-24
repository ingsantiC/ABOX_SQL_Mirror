namespace Adapting.Network.Models.Contents
{
    using System;
    using System.Collections.Generic;
    using Adapting.Core.Web.Models;
    using Core.Application;
    using Core.Contents;

    public class StaticContentStatsViewModel : BaseViewModel
    {
        public StaticContent Item { get; set; }

        public IList<StaticContentLog> Stats { get; set; }

        /// <summary>
        /// Obtiene o establece el módulo al que pertenecen las estadísticas
        /// </summary>
        public string Module { get; set; }
    }
}
