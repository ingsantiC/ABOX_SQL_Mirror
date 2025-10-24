namespace Adapting.Document.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Domain;

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    [XmlRoot("dsDocument")]
    public class SerializableKeywordList
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("keywords")]
        public List<SerializableKeyword> Keywords { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keywords"></param>
        /// <returns></returns>
        public static SerializableKeywordList BuildFromKeywordList(IEnumerable<Keyword> keywords)
        {
            var list = new SerializableKeywordList
            {
                Keywords = new List<SerializableKeyword>()
            };

            foreach (var keyword in keywords)
            {
                if (keyword != null)
                {
                    list.Keywords.Add(SerializableKeyword.BuildFromKeyword(keyword));
                }
            }

            return list.Keywords.Count == 0 ? null : list;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class SerializableKeyword
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("word")]
        public string Word { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("definition")]
        public string Definition { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public static SerializableKeyword BuildFromKeyword(Keyword keyword)
        {
            if (keyword == null)
            {
                return null;
            }

            return new SerializableKeyword
                       {
                           Id = keyword.Id.ToString(),
                           Word = keyword.Word == null ? string.Empty : keyword.Word.SingleString,
                           Definition = keyword.Definition == null ? string.Empty : keyword.Definition.SingleString
                       };
        }
    }
}
