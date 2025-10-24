using System.Linq;
using Adapting.Core.Contents;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Contents;
using FluentNHibernate.Utils;

namespace Adapting.Core.Serializers
{
    using Adapting.Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition.Hosting;
    using System.IO;
    using System.Web.Mvc;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot(ElementName = "Search")]
    public class SearchParametersSerializer
    {
        [XmlElement(ElementName = "Id")]
        public string Id { get; set; }

        [XmlElement(ElementName = "Code")]
        public string Code { get; set; }

        [XmlElement(ElementName = "Version")]
        public string Version { get; set; }

        [XmlElement(ElementName = "Type")]
        public string EntityType { get; set; }

        [XmlElement(ElementName = "Folder")]
        public string Folder { get; set; }

        [XmlElement(ElementName = "FromCreatedDate")]
        public string FromCreatedDate { get; set; }

        [XmlElement(ElementName = "ToCreatedDate")]
        public string ToCreatedDate { get; set; }

        [XmlElement(ElementName = "Author")]
        public string Author { get; set; }

        [XmlArray("MetadataValues")]
        [XmlArrayItem("MetadataValue")]
        public List<MetadataValueSerializer> MetadataValues { get; set; }

        [XmlElement(ElementName = "Keywords")]
        public string Keywords { get; set; }

        [XmlElement(ElementName = "Parameters")]
        public Parameters Parameters { get; set; }
    }

    [Serializable]
    public class MetadataValueSerializer
    {
        [XmlText]
        public string Value { get; set; }

        [XmlAttribute("code")]
        public string Code { get; set; }

        private static IHasMetadata Content = null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public static List<MetadataValueSerializer> BuildFromContent(IHasMetadata content, string metadataCodes)
        {
            if (content == null || string.IsNullOrWhiteSpace(metadataCodes)) return null;
            if(content.Metadata == null || content.Metadata.Count < 1) return null;

            var codes = metadataCodes.Split(',');
            if (codes.Length < 1) return null;
            Content = content;
            return content.Metadata.Where(x => x.Key.Code.In(codes)).Select(DoMetadataSerializer).ToList();
        }

        private static MetadataValueSerializer DoMetadataSerializer(KeyValuePair<IProperty, IPropertyValue> pair)
        {
            if (pair.Key.Type == "MirrorField")
            {
                var conte = Content as StaticContent;

                var controllerContext = new ControllerContext();
                var helper = GetNewHtmlHelper(controllerContext);

                var fieldValue = conte.GetFieldValue(pair.Key.Code);
                var Value = fieldValue.Field.ViewValue(helper, fieldValue.Value, conte);

                return new MetadataValueSerializer()
                {
                    Code = pair.Key.Code,
                    Value = Value.ToString()
                };
            }

            if (pair.Key.Type == "ContactDataBaseLink")
            {
                var CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                Field field = CustomFieldService.GetField(pair.Key.Code);
                if (field != null)
                {
                    if (!string.IsNullOrEmpty(field.MinValue))
                    {
                        var baseContactTypeNames = field.MinValue.Split(',');
                        //Esto retorna el primer baseContact que encuentre, si se desea que retorne varios se debe modificar por un listado
                        foreach (var baseContactTypeName in baseContactTypeNames)
                        {
                            
                            var baseContactService = CustomFieldService.GetBaseContactService(baseContactTypeName);

                            if (baseContactService != null)
                            {
                                BaseContact baseContact = null;

                                if (Guid.TryParse(pair.Value.Value, out var resultGuid))
                                {
                                    baseContact = baseContactService.GetBaseContact(resultGuid);
                                }

                                if (baseContact != null)
                                {
                                    string value = $"{baseContact.Id}|{baseContact.IdType}|{baseContact.Code}|{baseContact.Name}|{baseContact.LastName}|{baseContact.Email}|{baseContact.CellPhone}|{baseContact.DateCreated}";
                                    return new MetadataValueSerializer()
                                    {
                                        Code = pair.Key.Code,
                                        Value = value
                                    };
                                } 
                            }
                            
                        }
                    }
                }



                
            }

            return new MetadataValueSerializer()
            {
                Code = pair.Key.Code,
                Value = pair.Value.Value
            };
        }

        private static HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }
    }

    [Serializable]
    public class Parameters
    {
        [XmlElement(ElementName = "MetadataCodesToShow")]
        public string MetadataCodesToShow { get; set; }

        [XmlElement(ElementName = "PageNumber")]
        public string PageNumber { get; set; }

        [XmlElement(ElementName = "PageSize")]
        public string PageSize { get; set; }

        [XmlElement(ElementName = "State")]
        public string State { get; set; }
    }
}
