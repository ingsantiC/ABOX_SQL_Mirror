using System.IO;
using System.Web;
using NHibernate;

namespace Adapting.Document.Tests.TestServices
{
    using System;
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Application;
    using Core.Membership;
    using Core.Metadata;
    using Document.Domain;
    using System.Linq;

    public class TestContentsService : IContentService
    {
        private readonly StaticContent staticContent1;
        private readonly StaticContent staticContent2;

        private readonly ContentRelation contentRelation1;

        private readonly IList<StaticContent> contents;
        private readonly IList<ContentRelation> contentRelations;

        public TestContentsService()
        {
            staticContent1 = new Document {Name = "Content 1", Code = "Cod 1"};
            staticContent2 = new Document { Name = "Content 2", Code = "Cod 2" };
        
            contents = new List<StaticContent> {staticContent1, staticContent2};

            contentRelation1 = new ContentRelation {Source = staticContent1, Target = staticContent2, Position = 1};

            contentRelations = new List<ContentRelation> {contentRelation1};
        }

        public IQueryable<StaticContent> FindAllContents()
        {
            return contents.AsQueryable();
        }

        public IQueryOver<StaticContent, StaticContent> FindAllContentsQueryOver()
        {
            throw new NotImplementedException();
        }

        public StaticContent GetContent(Guid id)
        {
            throw new NotImplementedException();
        }

        public StaticContent GetContent(string reference)
        {
            throw new NotImplementedException();
        }

        public StaticContent GetContentByCode(string code)
        {
            throw new NotImplementedException();
        }

        public IList<StaticContent> FindContentsByCodeExceptActualContent(string code, Guid id)
        {
            throw new NotImplementedException();
        }

        public IList<StaticContent> FindContentsByCode(string code)
        {
            throw new NotImplementedException();
        }

        public StaticContent SaveContent(StaticContent staticContent)
        {
            throw new NotImplementedException();
        }

        public StaticContent SaveContent(StaticContent staticContent, bool changeDateModified)
        {
            throw new NotImplementedException();
        }

        public StaticContent NotInheritPermissionsStaticContent(StaticContent staticContent)
        {
            throw new NotImplementedException();
        }

        public StaticContent InheritPermissionsStaticContent(StaticContent staticContent)
        {
            throw new NotImplementedException();
        }

        public StaticContentLog GetContentLog(Guid id)
        {
            return new StaticContentLog();
        }

        public IEnumerable<StaticContentLog> GetContentLogs(StaticContent content)
        {
            return null;
        }

        public IEnumerable<StaticContentLog> GetContentsLogsByUser(User user)
        {
            throw new NotImplementedException();
        }

        public IQueryable<StaticContentLog> FindAllContentLogs()
        {
            throw new NotImplementedException();
        }

        public Annex GetAnnex(Guid id)
        {
            throw new NotImplementedException();
        }

        public IQueryable<EntityTypeBase> FindEntityTypesByEntity(string entityName)
        {
            throw new NotImplementedException();
        }

        public File GetFile(Guid id)
        {
            throw new NotImplementedException();
        }

        public File SaveFile(File file)
        {
            throw new NotImplementedException();
        }

        public File SaveFile(File file, bool isChild)
        {
            throw new NotImplementedException();
        }

        public File SaveFile(File file, bool isChild, bool rebuildHierarchie)
        {
            throw new NotImplementedException();
        }

        public File SaveFileWithoutHash(File file)
        {
            throw new NotImplementedException();
        }

        public File UpdateFile(File file)
        {
            throw new NotImplementedException();
        }

        public File GetFile(string code)
        {
            throw new NotImplementedException();
        }

        public void DeleteFile(File file)
        {
            throw new NotImplementedException();
        }

        public void DeleteFile(Guid id)
        {
            throw new NotImplementedException();
        }

        public void DeleteComment(Comment comment)
        {
            throw new NotImplementedException();
        }

        public string CalculateFileHash(File file)
        {
            throw new NotImplementedException();
        }

        public string CalculateFileHash(Stream stream)
        {
            throw new NotImplementedException();
        }

        public IQueryable<File> FindAllFiles()
        {
            throw new NotImplementedException();
        }

        public IQueryOver<File, File> FindAllFilesQueryOver()
        {
            throw new NotImplementedException();
        }

        public IList<File> FindFilesByName(string search)
        {
            throw new NotImplementedException();
        }

        public ContentRelation GetContentRelation(int id)
        {
            throw new NotImplementedException();
        }

        public ContentRelation SaveContentRelation(ContentRelation relation)
        {
            contentRelations.Add(relation);
            return relation;
        }

        public void DeleteContentRelation(int id)
        {
            throw new NotImplementedException();
        }

        public void DeleteContentRelation(Guid source, Guid target)
        {
            throw new NotImplementedException();
        }

        public bool HasBidirectionalRelation(StaticContent source, StaticContent target)
        {
            throw new NotImplementedException();
        }
        public RelationType GetRelationType(StaticContent source, StaticContent target)
        {
            throw new NotImplementedException();
        }

        public void DeleteAllContentRelations(StaticContent content)
        {
            throw new NotImplementedException();
        }

        public IList<ContentRelation> FindAllContentRelations(StaticContent source)
        {
            return contentRelations.Where(x => x.Source == source).ToList();
        }

        public IQueryable<ContentRelation> FindAllContentRelations()
        {
            throw new NotImplementedException();
        }
        public IList<RelationType> FindAllRelationsTypes()
        {
            throw new NotImplementedException();
        }
        public IList<RelationTypeGroup> FindAllRelationsTypesGroup()
        {
            throw new NotImplementedException();
        }
        public IQueryable<StaticContent> GetChildren(Guid contentId)
        {
            throw new NotImplementedException();
        }
        public IList<StaticContent> GetChildren(StaticContent content, Type type)
        {
            throw new NotImplementedException();
        }

        public int CountChildren(StaticContent content, Type type)
        {
            throw new NotImplementedException();
        }

        public int CountChildren(StaticContent content)
        {
            throw new NotImplementedException();
        }

        public int CountContentsByCode(string code)
        {
            throw new NotImplementedException();
        }

        public void BeforeShowFormRelatedActionsEvent(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        public void BeforeShowListDropDownActionsEvent(Type listType, EventArgs e)
        {
            throw new NotImplementedException();
        }

        public File UploadFileToTempRepository(HttpPostedFileBase rfile)
        {
            throw new NotImplementedException();
        }

        public Comment SaveComment(Comment comment)
        {
            throw new NotImplementedException();
        }

        public IList<Comment> FindAllComments()
        {
            throw new NotImplementedException();
        }

        public IList<Comment> FindAllComments(StaticContent content)
        {
            throw new NotImplementedException();
        }

        public void Initialize()
        {
            // Do nothing because of X and Y.
        }

        public Type GetBaseContactType(string type)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<StaticContentLog, StaticContentLog> FindAllContentLogsQO()
        {
            throw new NotImplementedException();
        }

        public IQueryable<Comment> FindAllCommentsQueryable()
        {
            throw new NotImplementedException();
        }

        public Comment GetComment(Guid id)
        {
            throw new NotImplementedException();
        }

        public void DeleteContentQueryInBD(IContent content)
        {
            throw new NotImplementedException();
        }
    }
}
