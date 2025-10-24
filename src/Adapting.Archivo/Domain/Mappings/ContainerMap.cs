using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Adapting.Common.Culture;
using FluentNHibernate.Mapping;

namespace Adapting.Archivo.Domain.Mappings
{
    public class ContainerMap : SubclassMap<Container>
    {
        public ContainerMap()
        {
            Table("Containers");
            KeyColumn("containerId");
            Map(x => x.SignaturaTopografica);
            Map(x => x.Title).CustomType(typeof(CultureStringUserType)).Column("Title").Not.Nullable();
            Map(x => x.IsArchived);
            Map(x => x.IsClosed);
            Map(x => x.PorcetajeUso);
            Map(x => x.NDocs);
            Map(x => x.NFolios);
            Map(x => x.NCajas);
            Map(x => x.NFolders);
            References(x => x.ParentContainer).Column("parentContainer").Nullable().Fetch.Join();
            Map(x => x.Description);
            Map(x => x.IsLabeled).Not.Nullable().Default("false");
            References(x => x.EntityType).Not.LazyLoad();
            References(x => x.Organizations).Column("OrganizationId");
            HasManyToMany(x => x.Documents).Table("ContainersDocuments").ForeignKeyConstraintNames("containerId",
                                                                                                   "documentId");
            HasManyToMany(x => x.CaseFolders).Table("ContainersCaseFolders").ForeignKeyConstraintNames("containerId",
                                                                                                   "CasefolderId");
            HasManyToMany(x => x.FoldersCompressed).Table("ContainersFoldersCompressed").ForeignKeyConstraintNames("containerId",
                                                                                                   "FolderCompressedId");
            Map(x => x.SelectBox);
            Map(x => x.RegistrationDate);
            Map(x => x.OcupationElem);
            Map(x => x.AvailableElem);
            Map(x => x.CapacityElem);
            Map(x => x.OcupationML);
            Map(x => x.AvailableML);
            Map(x => x.CapacityML);            
        }
    }
}
