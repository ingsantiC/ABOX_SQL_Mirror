using Adapting.Common.XmlRpc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.WebServices.FormData
{
    public class CreateDocumentFormData
    {
        public string token { get; set; }
        public string title { get; set; }
        public string code { get; set; }
        public string documentTypeCode { get; set; }
        public string folderCode { get; set; }
        public string description { get; set; }
        public string keywords { get; set; }
        public string filename { get; set; }
        public string fileDescription { get; set; }
        public string fileBase64 { get; set; }
        public MetadataValue[] metadataValues { get; set; }
    }


    public class MetadataValue
    {
        public string metadataCode { get; set; }
        public string metadataValue { get; set; }
    }

    public class AnnexFileFormData
    {
        public string token { get; set; }
        public string codigo { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public string fileBase64 { get; set; }
        public string updatemode { get; set; } = "";
    }

    public class WorkFlowFormData
    {
        public string token { get; set; }
        public string action { get; set; }
    }

    public class GetMLFormData
    {
        public string token { get; set; }
        public string code { get; set; }
    }

    public class MultimediaInfo
    {
        public string token { get; set; }
        public string code { get; set; }
        public string isEncrypted { get; set; }
        public MetadataValueMultimedia[] metadataValues { get; set; }
    }

    public class MetadataValueMultimedia
    {
        public string metadataCode { get; set; }
    }

    public class DetailsAnnexes
    {
        public string idFile { get; set; }
        public string name { get; set; }
        public string size { get; set; }
        public string MimeType { get; set; }
        public bool isMainFile { get; set; }

    }

    public class ResultDetailsDocument
    {
        public string id { get; set; }
        public string name { get; set; }
        public string date { get; set; }
        public string code { get; set; }
        public string entityType { get; set; }
        public string entityTypeName { get; set; }
        public string service { get; set; }
        public string state { get; set; }
        public string dependenceName { get; set; }
        public string senderOfName { get; set; }
        public string siteName { get; set; }
        public string companyName { get; set; }


        public List<DetailsMetadataResult> metadatas { get; set; }
        //public DetailsAnnexes MainFile { get; set; }
        public List<DetailsHistoricalResult> Historical { get; set; }
        public List<DetailsAnnexes> Files { get; set; }
        public List<RelatedItemDocument> ListRelatedDocuments { get; set; }//clase anteriorRelatedListDocuments
    }

    public class DetailsHistoricalResult
    {
        public string dependenceCode { get; set; }
        public string dependenceName { get; set; }
        public string User { get; set; }
        public string Date { get; set; }
        public string transaction { get; set; }
        public string comentarios { get; set; }

    }

    public class DetailsMetadataResult
    {
        public string code { get; set; }
        public string value { get; set; }
    }

    public class RelatedItemDocument
    {
        public string IdDocument { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public string entityType { get; set; }
        public string entityTypeName { get; set; }
        public string mode { get; set; }
        public List<DetailsAnnexes> Files { get; set; }
    }

    public class RuleState
    {
        public string DocumentState { get; set; }
        public string CasefolderState { get; set; }
        public string State { get; set; }

        public string FirstDefaultValue { get; set; }
        public string LastDefaultValue { get; set; }
        public string RuleFields { get; set; }
        public string stateRelation { get; set; }
        public string EntityTypeRelation { get; set; }
    }

    public class ResultState
    {
        public string result { get; set; }
        public XmlRpcResult<object> Response { get; set; }

    }

    public class SearchDocumentsParameters
    {
        public string token { get; set; }
        public string Id { get; set; }
        public string Code { get; set; }
        public string Version { get; set; }
        public string EntityType { get; set; }
        public string Folder { get; set; }
        public string FromCreatedDate { get; set; }

        public string ToCreatedDate { get; set; }

        public string Author { get; set; }

        public MetadataValue[] metadataValues { get; set; }
        public string Keywords { get; set; }

        public Parameters Parameters { get; set; }
    }


    public class Parameters
    {
        public string MetadataCodesToShow { get; set; }
        public string PageNumber { get; set; }

        public string PageSize { get; set; }

        public string State { get; set; }
    }
}
