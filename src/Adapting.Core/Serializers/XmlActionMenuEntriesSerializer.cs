namespace Adapting.Core.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Xml.Serialization;
    using Common.Culture;
    using Portal;
    using Membership;
    using System.Threading;

    /// <summary>
    /// Representa un conjunto de entradas de menú para importarlos
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlActionMenuEntriesSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("actionmenuentry")]
        public List<XmlActionMenuEntrySerializer> ActionMenuEntries { get; set; }
    }
    
    /// <summary>
    /// Representa las propiedades básicas de entradas de menú para importaciones
    /// </summary>
    [Serializable]
    public class XmlActionMenuEntrySerializer
    {
        [XmlElement("Id")]
        public Guid Id { get; set; }

        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("NewCode")]
        public string NewCode { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("ViewRoles")]
        public string ViewRoles { get; set; }

        [XmlElement("Parameters")]
        public string Parameters { get; set; }

        [XmlElement("Parent")]
        public string Parent { get; set; }

        [XmlElement("ControllerName")]
        public string ControllerName { get; set; }

        [XmlElement("ActionName")]
        public string ActionName { get; set; }

        [XmlElement("Module")]
        public string Module { get; set; }

        [XmlElement("Url")]
        public string Url { get; set; }

        [XmlElement("LinkType")]
        public string LinkType { get; set; }

        [XmlElement("FriendlyUrl")]
        public string FriendlyUrl { get; set; }

        [XmlElement("Target")]
        public string Target { get; set; }

        [XmlElement("StaticContent")]
        public string StaticContent { get; set; }

        [XmlElement("Active")]
        public bool Active { get; set; }
        
        [XmlElement("HasFriendlyUrl")]
        public bool HasFriendlyUrl { get; set; }

        [XmlElement("ShowInSiteMap")]
        public bool ShowInSiteMap { get; set; }
        
        [XmlElement("Position")]
        public int Position { get; set; }


        /// <summary>
        /// Obtiene una entrada de menu a partir de las propiedades de la serialización
        /// </summary>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public ActionMenuEntry GetActionMenuEntry()
        {
            return new ActionMenuEntry()
            {
                Name = new CultureString(Thread.CurrentThread.CurrentCulture.Name, Name ?? string.Empty),
                Parameters = Parameters,
                ViewRoles = new List<Role>(),
                ActionName = ActionName,
                Active = Active,
                ChildEntries = new List<ActionMenuEntry>(),
                ControllerName = ControllerName,
                FriendlyUrl = new CultureString(Thread.CurrentThread.CurrentCulture.Name, FriendlyUrl ?? string.Empty),
                HasFriendlyUrl = HasFriendlyUrl,
                Url = Url,
                Code = Code
            };
        }
    }
}
