namespace Adapting.Network.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Web.Mvc;
    using Common.Interfaces;

    public static class EntityListParseHelper
    {

        public static MvcHtmlString ConcatCollectionNamesEntityId<T>(this HtmlHelper htmlHelper, IList<T> entities, int length) where T : IEntity<Guid>
     {
         var sb = new StringBuilder();
         
         var names = string.Empty;
         foreach (var entity in entities)
         {
             names += string.Format("{0}, ", entity.Name);
         }

         if (names.Length > length && length != -1)
         {
             sb.AppendFormat("{0}<span title='{1}'>...</span>", names.Substring(0, length), names);
         }
         else
         {
             sb.Append(names);
         }
         
         return MvcHtmlString.Create(sb.ToString());
     }



    }
}
