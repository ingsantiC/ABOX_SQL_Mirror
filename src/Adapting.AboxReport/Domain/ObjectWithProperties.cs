using System.Linq;
using Adapting.Core.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.AboxReport.Domain
{
    using System;
    using System.Collections.Generic;
    using Core.Metadata;

    public class ObjectWithProperties
    {
        public string Id { get; set; }
        public string WorkflowId { get; set; }
        private List<FieldValue> _fieldValues;
        public Dictionary<string, string> Properties { get; set; }
        public DateTime DateCreated { get; set; }
        public virtual bool Exportable { get; set; }
        public string StaticCode { get; set; }

        private ICustomFieldService _customFieldService;
        private ICustomFieldService CustomFieldService
        {
            get { return _customFieldService ?? ServiceLocator.Current.GetInstance<ICustomFieldService>(); }
        }

        public ObjectWithProperties()
        {
            Exportable = false;
        }

        public void SetFieldValues(List<FieldValue> fieldValues)
        {
            _fieldValues = fieldValues;
        }

        public FieldValue GetFieldValue(string fieldCode)
        {
            return GetFieldValue(null, fieldCode);
        }

        public FieldValue GetFieldValue(StaticContent sc, string fieldCode)
        {
            var fv = _fieldValues.FirstOrDefault(x => x.Field.Code == fieldCode);
            if (fv == null && sc != null)
            {
                fv = CustomFieldService.GetFieldValueContent(sc, fieldCode);
                if(fv != null) _fieldValues.Add(fv);
            }
            return fv;
        }

        public ObjectWithProperties Clone()
        {
            ObjectWithProperties obj = new ObjectWithProperties();
            obj.Properties = new Dictionary<string, string>();
            
            obj.Id = Id;
            obj.WorkflowId = WorkflowId;

            foreach (var prop in Properties)
            {
                obj.Properties.Add(prop.Key, prop.Value);
            }

            obj._fieldValues = new List<FieldValue>();

            foreach (var fieldValue in _fieldValues)
            {
                FieldValue clone = (FieldValue) fieldValue.Clone();
                obj._fieldValues.Add(clone);
            }

            obj.DateCreated = DateCreated;

            return obj;
        }
    }
}