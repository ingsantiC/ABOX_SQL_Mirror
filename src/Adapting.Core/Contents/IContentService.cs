using System.IO;
using System.Web;

namespace Adapting.Core.Contents
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using NHibernate;
    using Common.Interfaces;
    using Application;
    using Membership;

    public interface IContentService : IService
    {
        IQueryable<StaticContent> FindAllContents();
        IQueryOver<StaticContent, StaticContent> FindAllContentsQueryOver();
        StaticContent GetContent(Guid id);
        StaticContent GetContent(string reference);
        Type GetBaseContactType(string type);
        StaticContent GetContentByCode(string code);
        IList<StaticContent> FindContentsByCodeExceptActualContent(string code, Guid id);
        IList<StaticContent> FindContentsByCode(string code);
        StaticContent SaveContent(StaticContent staticContent);
        StaticContent SaveContent(StaticContent staticContent, bool changeDateModified);
        StaticContent NotInheritPermissionsStaticContent(StaticContent staticContent);
        StaticContent InheritPermissionsStaticContent(StaticContent staticContent);

        StaticContentLog GetContentLog(Guid id);
        IEnumerable<StaticContentLog> GetContentLogs(StaticContent content);
        IEnumerable<StaticContentLog> GetContentsLogsByUser(User user);
        IQueryable<StaticContentLog> FindAllContentLogs();

        /// <summary>
        /// Obtiene todas los entradas del log  .
        /// </summary>
        /// <returns></returns>
        IQueryOver<StaticContentLog, StaticContentLog> FindAllContentLogsQO();

        Annex GetAnnex(Guid id);
        File GetFile(Guid id);
        File SaveFile(File file);
        File SaveFile(File file, bool isChild);
        File SaveFile(File file, bool isChild, bool rebuildHierarchie);
        File SaveFileWithoutHash(File file);
        File UpdateFile(File file);
        File GetFile(string code);
        void DeleteFile(File file);
        void DeleteFile(Guid id);
        void DeleteComment(Comment comment);

        string CalculateFileHash(File file);
        string CalculateFileHash(Stream stream);

        IQueryable<File> FindAllFiles();
        IQueryOver<File, File> FindAllFilesQueryOver();
        IList<File> FindFilesByName(string search);

        /// <summary>
        /// Obtiene una releación entre dos contenidos
        /// </summary>        
        ContentRelation GetContentRelation(int id);

        /// <summary>
        /// Guarda una relación entre dos contenidos, si la relación es bidireccional se debe guardar dos veces cambiando el target por el source en ContentRelation
        /// </summary>        
        ContentRelation SaveContentRelation(ContentRelation relation);

        /// <summary>
        /// Elimina una relación entre dos contenidos indicando el id de la relación
        /// </summary>
        /// <param name="id"></param>
        void DeleteContentRelation(int id);

        /// <summary>
        /// Elimina una relación entre dos contenidos indicando los contenidos relacionados
        /// </summary>        
        void DeleteContentRelation(Guid source, Guid target);

        /// <summary>
        /// Indica si una relación es bidireccional
        /// </summary>        
        bool HasBidirectionalRelation(StaticContent source, StaticContent target);
        /// <summary>
        /// Obtiene el tipo de reslacion apartir del contenido origen y final
        /// </summary> 
        RelationType GetRelationType(StaticContent source, StaticContent target);

        /// <summary>
        /// Borra todas las realciones en las que aparece el contenido estático especificado
        /// </summary>
        /// <param name="content"></param>
        void DeleteAllContentRelations(StaticContent content);

        /// <summary>
        /// Obtiene todas las relaciones de un contenido
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        IList<ContentRelation> FindAllContentRelations(StaticContent source);

        /// <summary>
        /// Obtiene los tipos de relaciones registradas
        /// </summary>
        /// <returns></returns>
        IList<RelationType> FindAllRelationsTypes();

        /// <summary>
        /// Obtiene los grupos de tipos de relaciones registradas
        /// </summary>
        /// <returns></returns>
        IList<RelationTypeGroup> FindAllRelationsTypesGroup();

        /// <summary>
        /// Obtiene todos las las relaciones de todos los contenidos
        /// </summary>
        /// <returns></returns>
        IQueryable<ContentRelation> FindAllContentRelations();

        // MEJORAS DE PERFORMANCE
        IQueryable<StaticContent> GetChildren(Guid contentId);
        IList<StaticContent> GetChildren(StaticContent content, Type type);
        int CountChildren(StaticContent content, Type type);
        int CountChildren(StaticContent content);

        int CountContentsByCode(string code);

        /// <summary>
        /// Método que llama al evento que muestra las acciones relacionadas en la ficha de un contenido
        /// </summary>
        /// <param name="sender">En contenido que invoca al evento (documento, rol, notica, etc.)</param>
        void BeforeShowFormRelatedActionsEvent(object sender, EventArgs e);

        /// <summary>
        /// Método que llama al evento que pinta muestra las acciones en el combo de acciones de un listado
        /// </summary>
        /// <param name="listType">Tipo del listado que invoca al evento (documento, rol, notica, etc.)</param>
        void BeforeShowListDropDownActionsEvent(Type listType, EventArgs e);

        File UploadFileToTempRepository(HttpPostedFileBase rfile);


        #region Comment
        Comment SaveComment(Comment comment);
        [Obsolete("Utilizar la otra función FindAllCommentsQueryable")]
        IList<Comment> FindAllComments();
        IQueryable<Comment> FindAllCommentsQueryable();
        Comment GetComment(Guid id);
        IList<Comment> FindAllComments(StaticContent content);
        #endregion
    }
}