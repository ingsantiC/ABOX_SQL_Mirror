namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Core.Metadata;
    using Core.Web.Models;
    using Domain;
    public class CompressSearchViewModel 
    {
        public string CFCode { get; set; }
        public string MinDate { get; set; }
        public string MaxDate { get; set; }
        public string DocType { get; set; }
        public string DocTypeTextFormat { get; set; }
        public string DocCode { get; set; }
        public string Author { get; set; }
        public string ResultMessage { get; set; }
        public string ResultMsgDocs { get; set; }
        public string ResultMsgRelations { get; set; }
        public bool InitialState { get; set; }
        public bool OnlyShowFields { get; set; }
        public bool ShowMoreFields { get; set; }
        public bool SearchFromDocType { get; set; }
        public bool BuildCsv { get; set; }
        public int DaysBack { get; set; }
        public IList<MetadataCriteria> MetadataCriterias { get; set; }
        public string SelectedTrdVersion { get; set; }
        public string SelectedEntitySubserie { get; set; }
        public bool ExistsTrdSelected { get; set; }
        public bool ShowTrdTree { get; set; }
        public bool HideSearchForm { get; set; }
        public string Name { get; set; }
    }
    public class MetadataCriteria
    {
        public int Id { get; set; }
        public string Value { get; set; }
        public string SelectedId { get; set; }
        public string SelectedCode { get; set; }
        

        public MetadataCriteria(int Id, string Value, string SelectedId, string SelectedCode)
        {
            this.Id = Id;
            this.Value = Value;
            this.SelectedId = SelectedId;
            this.SelectedCode = SelectedCode;
        }

    }
}
