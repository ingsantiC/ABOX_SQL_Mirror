namespace Adapting.Network.Web.Helpers
{
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Common.Util;

    public static class MessageBoxExtensions
    {
        public static MvcHtmlString MessageBox(this HtmlHelper helper, TempDataDictionary tempData)
        {
            var classes = new[] { MessageType.Error, MessageType.Info, MessageType.Success, MessageType.Warning, MessageType.Validation };
           
            if (tempData.Count != 0)
            {
                var builder = new TagBuilder("div");

                foreach (var s in classes)
                {
                    if (tempData.ContainsKey(s))
                    {
                        builder.AddCssClass("Cmessage");
                        builder.AddCssClass(s);
                        builder.Attributes.Add("id", "message");
                        builder.Attributes.Add("style", "display: none;");


                        var html = string.Empty;
                        var messages = tempData[s] as List<string>;
                        if (messages != null)
                        {
                            foreach (var message in messages)
                            {
                                html = message + "<br/>";
                            }

                            builder.SetInnerText(html);
                        }
                        else
                        {
                            builder.SetInnerText(tempData[s].ToString());
                        }
                        
                        break;
                    }
                }

                return new MvcHtmlString(HttpUtility.HtmlDecode(builder.ToString(TagRenderMode.Normal)));
            }

            return MvcHtmlString.Empty;
        }
    }
}
