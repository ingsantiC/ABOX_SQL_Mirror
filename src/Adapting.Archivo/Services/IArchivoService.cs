using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Common.Interfaces;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Tasks;
using Adapting.Core.Workflow;
using NHibernate;
using NHibernate.Type;

namespace Adapting.Archivo.Services
{
    using Adapting.Archivo.Models;
    using Adapting.Document.Domain;
    public interface IArchivoService : IService
    {
        /// <summary>
        /// Devuelve el contenedor correspondiente al id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Container GetContainer(Guid id);
        /// <summary>
        /// Devuelve el contenedor correspondiente al codigo.
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        Container GetContainer(string code);
        /// <summary>
        /// Devuelve el contenedor donde se encuentra almacenado el documento.
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        Container GetContainer(Document document);

        Container GetContainerDocument(Guid documentId);
        /// <summary>
        /// Devuelve el contenedor donde se encuentra almacenado el expediente.
        /// </summary>
        /// <param name="casefolder"></param>
        /// <returns></returns>
        Container GetContainer(CaseFolder casefolder);
        Container SaveContainer(Container container,bool reconstruirJerarquia);
        void DeleteContainer(Container container);
        /// <summary>
        /// Borra un contenedor, eliminando también sus hijos.
        /// </summary>
        /// <param name="container"></param>
        void DeleteContainerWithChildren(Container container);
        void DeleteContainer(Guid id);
        IList<Container> FindAllContainer();
        IQueryOver<Container, Container> FindAllContainerQueryOver();
        /// <summary>
        /// Devuelve la lista de contenedores con el tipo de contenedor especificado
        /// </summary>
        /// <returns></returns>
        IList<Container> FindAllContainers(string tipo);

        /// <summary>
        /// Obtiene todos los contenedores que se encuentra dentro de los Guids definidos por el parametro <paramref name="guids"/>
        /// </summary>
        /// <param name="guids">Listado de guids a filtrar dentro del resutado, en el caso que sea nula o vacia
        /// se retorna todos los contenedores</param>
        /// <returns>listado filtrado de contenedores</returns>
        IQueryOver<Container, Container> FindAllContainers(IEnumerable<Guid> guids);

        /// <summary>
        /// Devuelve todos los contenedores asociados a la organización
        /// </summary>
        /// <param name="organization"></param>
        /// <returns></returns>
        IList<Container> FindAllContainers(Organization organization);


        IList<Container> GetChildren(StaticContent container, Type tipo);
        int CountChildren(StaticContent container, Type tipo);
        Container GetRootContainer();
        IList<Container> FindAllRootContainers();
        int CountDocuments(Container container);
        IList<Container> CalculateAllParentContainer(Container container);
        IEnumerable<Container> FindChildContainers(Container container);
        /// <summary>
        /// Devuelve el título que se muestra en los árboles de navegación
        /// </summary>
        /// <param name="container"></param>
        /// <param name="mode"></param>
        /// <param name="isPopup"></param>
        /// <returns></returns>
        string CrearNombreEnPopUps(Container container, string mode, bool isPopup);

        void ActualizarOrganizacionHijos(Container container);
        void ActualizarAlmacenEnHijos(Container container, string almacenParent, string almacenExpediente);

        /// <summary>
        /// Devuelve el valor del metadato Almacén en el expediente correspondiente al del contenedor
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        string GetAlmacenParaExpediente(Container container);

        /// <summary>
        /// Devuelve el valor del metadato Almacén en el expediente correspondiente al del contenedor
        /// </summary>
        /// <param name="almacenContainer"></param>
        /// <returns></returns>
        string GetAlmacenParaExpediente(string almacenContainer);

        void CargarCapacidades(Container container);

        bool IsChildContainer(Container first, Container second);
        /// <summary>
        /// En caso de que permita documentos retorna solo verdadero si tiene documentos. Sino permite docs entonces si tiene contenedores hijos. 
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        bool EstaLleno(Container container);

        /// <summary>
        /// Verifica de forma recursiva si uno de sus hijos contiene documentos 
        /// </summary>
        /// <param name="container"></param>
        /// <returns>Verdadero si uno de sus hijos tiene documentos, en caso contrario falso.</returns>
        bool ContieneDocumentosEnHijos(Container container);


        void RenameContainer(Container containerCopy, Container containerParent, string actionName);

        Container MoveContainerToContainer(Container container);
        
        
        /// <summary>
        /// Cambia el padre, siendo opcional añadirle (Movido) en caso de que ya en este exista uno con el mismo nombre
        /// </summary>
        string MoveContainerToContainer(Container container, Container destinationContainer, string codeDestino,
                                        Organization organizacionPadre, FieldValue almacenDestinationContainer, 
            bool isTest, Controller controller, bool rename);
        double GetCapacityContainerToArchive(Container container, int numFolios);
        int GetCapacidadContenedoresRestante(Container container);
        /// <summary>
        /// Sirve para conocer el número de folios
        /// que tiene un documento, con la finalidad de
        /// conocer si el contenedor en el que será almacenado
        /// tiene la capacidad suficiente
        /// </summary>
        /// <param name="document">El documento a contar los folios</param>
        /// <returns>un entero con la cantidad de folios</returns>
        int GetFolioNumber(Document document);

        /// <summary>
        /// Método para autogenerar el código del contenedor a partir de su padre
        /// </summary>
        /// <param name="parentContainer">Contenedor</param>
        /// <returns>Código secuencial</returns>
        string GenerateContainerCode(Container parentContainer,string prefix);

        /// <summary>
        /// Genera un código a partir del xml de generación de códigos.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="container"></param>
        /// <returns></returns>
        string GenerateXmlContainerCode(EntityTypeBase type, Container container, bool commit);
        

        bool IsNewsItemCodeEditable();

        /// <summary>
        /// Limpia los metadatos de todos los documentos pertenecientes al listado.
        /// Código del contenedor: Vacio
        /// Estado: No almacenado
        /// Almacen: No almacenado
        /// </summary>
        /// <param name="container"></param>
        /// <param name="documents"></param>
        /// <param name="delete"></param>
        /// <returns></returns>
        Container DeleteRelationsContainer(Container container, List<Document> documents,bool delete);
        Container DeleteRelationsContainer(Container container, List<ArchiveViewerEntity> casefolders, bool delete);

        /// <summary>
        /// Limpia los metadatos del documento.
        /// Código del contenedor: Vacio
        /// Estado: No almacenado
        /// Almacen: No almacenado
        /// </summary>
        /// <param name="document"></param>
        /// <param name="delete"></param>
        /// <returns></returns>
        Container DeleteRelationsContainer(Document document, bool delete);

        /// <summary>
        /// Limpia los metadatos del expediente
        /// </summary>
        /// <param name="casefolder"></param>
        void DeleteRelationsContainer(CaseFolder casefolder);

        Container GetContainerByFolderCompressed(Guid folderCompressedId);

        //ContainerType
        /// <summary>
        ///Devuelve un tipo de Contenedor 
        /// </summary>
        /// <param name="id">el Guid Tipo de Contenedor</param>
        /// <returns></returns>
        ContainerType GetContainerType(Guid id);

        /// <summary>
        /// Devuelve un tipo de Contenedor 
        /// </summary>
        /// <param name="code">el codigo del Tipo de Contenedor</param>
        /// <returns></returns>
        ContainerType GetContainerType(string code);

        /// <summary>
        /// Guardar un tipo de contenedor
        /// </summary>
        /// <param name="containerType">Tipo de contendor</param>
        /// <returns></returns>Tipo de contendor
        ContainerType SaveContainerType(ContainerType containerType);

        /// <summary>
        /// Actualizar un tipo de contenedor, editarlo
        /// </summary>
        /// <param name="containerType">Tipo de contendor</param>
        /// <returns></returns>
        ContainerType UpdateContainerType(ContainerType containerType);

        /// <summary>
        /// Eliminar un tipo de contedor
        /// </summary>
        /// <param name="containerType">Tipo de contendor</param>
        void DeleteContainerType(ContainerType containerType);

        /// <summary>
        /// Método para verificar si no existe un contenedor asociado 
        /// al tipo de contenedor especifico
        /// </summary>
        /// <param name="containerType">Tipo de contenedor a eliminar</param>
        /// <returns>Booleano false=No esta permitido borrar por que existen
        /// contenedores con ese tipo, true= es posible eliminar</returns>
        bool AllowDeleteContainerType(ContainerType containerType);

        /// <summary>
        /// Ver todos los tipos de contendores en una lista
        /// </summary>
        /// <returns></returns>
        IList<ContainerType> FindAllContainerTypes();

        /// <summary>
        /// Método para autogenerar el código del tipo de Contenedor
        /// </summary>
        /// <param name="parentEntityType">Tipo de Contedor</param>
        /// <returns>Código secuencial</returns>
        string GenerateContainerTypeCode(EntityTypeBase parentEntityType);

        IList<ContainerType> FindContainerTypeByCodeExceptActual(string code, Guid id);

        /// <summary>
        /// Devuelve la lista de contenedores que tienen el mismo código al pasada excluyendo el del id.
        /// </summary>
        /// <param name="code"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        IList<Container> FindContainerCodeExceptActual(string code, Guid id);

        ContainerType FindAllRootContainersTypes();

        /// <summary>
        /// Etiquetar contenedor
        /// </summary>
        /// <param name="container">Contenedor que va a ser etiquetado</param>
        void LabelContainer(Container container);
       
        /// <summary>
        /// Encontrar documentos que estan archivados
        /// </summary>
        /// <param name="allDocuments"></param>
        /// <param name="isArchived"></param>
        /// <returns></returns>
        List<Document> FindDocumentArchived(List<Document> allDocuments, bool isArchived);

       

      
       

        int GetIndex(Container parent, string prefix);
        List<Document> GetDocumentsToArchive(IEnumerable<Document> documents, Organization organization);
        List<ContainerType> FindContainerTypeHierchice(string containerTypeParentCode, string opcion, string containerTypeCode);
        List<Document> GetDocumentToArchive(List<Document> allDocuments);
        Document SetDocumentArchivo(Document document, Container container, string almacen);
        List<Document> GetDocuments(IEnumerable<Document> documents, string bodega);
        bool IsArchived(Document document);

        void OpenContainer(Container container);
        void CloseContainer(Container container);

        /// <summary>
        ///  Metadata by the containers that allow documents
        /// </summary>
        /// <param name="codigoAlmacen"></param>
        /// <returns></returns>
        string GetNombreAlmacen(string codigoAlmacen);


        // Metadata by the resume of containers
        string ResumeContainers(Container container, string typeFolder);
        

     

        /// <summary>
        /// Script que crea una cantidad de documentos de forma automática, incluyendole un anexo principal, permisos y metadatos.
        /// </summary>
        /// <param name="maximo"></param>
        void ScriptCrearDocumentos(int maximo);

        ChangeEntityTypeResult ChangeContainerType(Container container, ContainerType containerType,
                                                   Controller controller,string almacen);

        string GetOrganizationName(Document document);
        string GetOrganizationName(CaseFolder casefolder);

        /// <summary>
        /// Devuelve la cantidad más uno de documentos cuyo nombre empieza con ese prefijo.
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="separador">Separador entre el prefijo y un consecutivo</param>
        /// <param name="digitos"></param>
        /// <returns>Cantidad más uno de documentos cuyo nombre empieza con el prefijo</returns>
        int GetIndexDoc(string prefix, string separador, int digitos);

        /// <summary>
        /// Devuelve la cantidad más uno de expedientes cuyo nombre empieza con ese prefijo.
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="separador"></param>
        /// <param name="digitos"></param>
        /// <returns></returns>
        int GetIndexExpediente(string prefix, string separador, int digitos);

        /// <summary>
        /// Devuelve la cantidad más uno de contenedores cuyo nombre empieza con ese prefijo.
        /// </summary>
        /// <param name="prefix"></param>
        /// /// <param name="separador">Separador entre el prefijo y un consecutivo</param>
        /// <param name="digitos"></param>
        /// <returns>Cantidad más uno de contenedores cuyo nombre empieza con el prefijo</returns>
        int GetIndexContainer(string prefix, string separador, int digitos);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="tipoDocumental"></param>
        /// <returns>Diccionario con los estados de workflow del tipo documental.</returns>
        Dictionary<string, StateInfo> GetStatesWorkFLow(EntityTypeBase tipoDocumental);
        IList<Document>GetAllDocumentsInArchive();


        /// <summary>
        /// Para cada contenedor del tipo enviado, se mira cuantos contenedores hijos tiene y se devuelve el mayor
        /// valor encontrado.
        /// </summary>
        /// <param name="containerType"></param>
        /// <returns>El mayor número de hijos que tienen los contenedores de este tipo</returns>
        int GetCapacidadMaximaHijos(ContainerType containerType);

        /// <summary>
        /// Para cada contenedor del tipo enviado, se mira la cantidad de folios que tienen los documentos que contiene y devuelve el mayor
        /// valor encontrado.
        /// </summary>
        /// <param name="containerType"></param>
        /// <returns>El mayor número de hojas que contienen los documentos que tienen los contenedores de este tipo</returns>
        int GetCapacidadMaximaDocsHijos(ContainerType containerType);

        /// <summary>
        /// Revisa los metadatos del documento a archivar e indica si se puede o no guardar en el contenedor:
        /// El documento soporta papel
        /// Estado del workflow del documento igual al almacen del contenedor
        /// Oficina productora del contenedor igual a la del documento
        /// </summary>
        /// <param name="container"></param>
        /// <param name="document"></param>
        /// <returns></returns>
        bool IsMetadatosOkArchive(Container container, Document document);


        Organization GetOrganization(Document document);
        bool IsMetadatosOkCaseFolderArchive(Container container, CaseFolder caseFolder, bool esAltaMasiva);
        bool CreateCasefolderArchive(FieldValue signaturaTopografica, CaseFolder casefolder, Container container, string tipoAlmacen);

        bool CreateCasefolderArchive2(FieldValue signaturaTopografica, CaseFolder casefolder, Container container,
                                      string tipoAlmacen);

        /// <summary>
        /// Devuelve la organización productora a la que pertenece el expediente, si este tiene metadato de referencia.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="codeField"></param>
        /// <returns></returns>
        Organization GetOrganizationCaseFolder(CaseFolder item, string codeField);

        /// <summary>
        /// Devuelve la organización productora a la que pertenece el expediente.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        Organization GetOrganizationCaseFolder(CaseFolder item);

        void FillResummeMetadata(Dictionary<string, int> cont, Container container);

        void UpdateMetadataRessume(Container container);

        string GetSignaturaTopografica(Container container);

        
        /// <summary>
        /// Devuelve el folder cuya representación física es el contenedor.
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        Folder GetFolder (Container container);

        string Migration(int index, int cantidad);
        /// <summary>
        /// Devuelve todos los hijos del contenedor a los que se tengan permiso
        /// </summary>
        /// <param name="container"></param>
        /// <param name="principal"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        IQueryOver<Container, Container> FindAllowedChidContainers(Container container, IPrincipal principal,
                                                                   string permission);

        IEnumerable<Container> FindAllowedChidContainersPaged(Container container, IPrincipal principal,
                                                              string permission, int? page, int? size, out int count);

        IQueryOver<Container, Container> OrderContainersQuery(IQueryOver<Container, Container> c, string column,
                                                           bool @descending);

        IQueryOver<Container, Container> FindAllowedChildContainers(Container container, IPrincipal principal,
                                                                    string permission);

        /// <summary>
        /// Cambia a rootOrganization las organizaciones de los contenedores que hacen parte de la organización enviada.
        /// </summary>
        /// <param name="organization"></param>
        void LimpiarContenedoresConOrganizacion(Organization organization);


        /// <summary>
        /// Carga la lista de contenedores en el orden en que se mostrarán en el informe con cajas y documentos creados entre las fechas dadas
        /// </summary>
        /// <returns></returns>
        IList <EstructuraInforme>CargarItemsInforme();

        /// <summary>
        /// Recalcula los datos de la cantidad de contenedores indicada y devuelve si llegó al final
        /// </summary>
        /// <param name="index"></param>
        /// <param name="cantidad"></param>
        bool CargarInformePorCantidad(int index, int cantidad);

        /// <summary>
        /// Carga el informe partiendo del contenedor padre enviado, teniendo en cuenta solo las cajas, folders y documentos creados entre las
        /// fechas enviadas.
        /// </summary>
        /// <param name="containerPadre"></param>
        /// <param name="containersHijos">Se envían para evitar recalcularlo dos veces dentro método</param>
        /// <param name="estructura"></param>
        /// <param name="estructuraPadre"></param>
        /// <param name="fechaInicial"></param>
        /// <param name="fechaFinal"></param>
        /// <param name="nivel">Indica el nivel que ocuparán sus hijos dentro de la jerarquia</param>
        void CargarInforme(Container containerPadre, IList<Container> containersHijos, IList<EstructuraInforme> estructura,
                           ref EstructuraInforme estructuraPadre, DateTime fechaInicial, DateTime fechaFinal, int nivel);

        
       /// <summary>
       /// Suma los valores indicados a toda la jerarquia, desde el propio contenedor hacia arriba.
       /// </summary>
       /// <param name="container"></param>
       /// <param name="numDocs"></param>
       /// <param name="numFolios"></param>
       /// <param name="numCajas"></param>
       /// <param name="numFolders"></param>
        void SumarJerarquia(Container container, int numDocs, int numFolios, int numCajas, int numFolders);

        /// <summary>
        /// Resta los valores indicados a toda la jerarquia, desde el propio contenedor hacia arriba.
        /// </summary>
        /// <param name="container"></param>
        /// <param name="numDocs"></param>
        /// <param name="numFolios"></param>
        /// <param name="numCajas"></param>
        /// <param name="numFolders"></param>
        void RestarJerarquia(Container container, int numDocs, int numFolios, int numCajas, int numFolders);


    }
}
