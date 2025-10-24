using Adapting.Common;
using Adapting.Core.Membership;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace Adapting.Core.Application
{
    public class TrdVersionLog : PersistentObject
    {
        public virtual TrdVersionLog BuildTrdVersionLog(User user, Guid entityId, object target)
        {
            this.User = user;
            this.EntityId = entityId;
            this.Date = DateTime.Now.ToUniversalTime();
            this.Module = target.GetType().Name;
            string currentIp = "127.0.0.1";
            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIp = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (string.IsNullOrEmpty(currentIp) || currentIp.ToLowerInvariant() == "unknown")
                    currentIp = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                if (string.IsNullOrEmpty(currentIp) || currentIp.ToLowerInvariant() == "unknown")
                    currentIp = "127.0.0.1";
            }
            this.Ip = currentIp;
            return this;
        }
        /// <summary>
        /// Obtiene o establece el usuario al que se contabiliza la estadística
        /// </summary>
        public virtual User User { get; set; }

        /// <summary>
        /// Obtiene o establece el contenido estático 
        /// </summary>
        public virtual Guid EntityId { get; set; }

        /// <summary>
        /// Obtiene o establece la fecha y hora en que tuvo lugar
        /// </summary>
        public virtual DateTime Date { get; set; }

        /// <summary>
        /// Obtiene o estable la ip del usuario
        /// </summary>
        public virtual string Ip { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del modulo
        /// </summary>
        public virtual string Module { get; set; }

    }
}
