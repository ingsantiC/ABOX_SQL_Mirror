namespace Adapting.Core.Web.Helpers
{
    using System;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Contents;
    using Extensions;
    using Microsoft.Practices.ServiceLocation;
	using System.Collections.Generic;
	using System.Linq;
	using System.Web;
    using System.Web.Routing;

    public static class ImageHelper
    {
        private static IDictionary<string, File> FilespreLoad { get; set; }

        private static IList<string> FilesNulleablepreLoad { get; set; }

        public static ImageFactory Image(this HtmlHelper helper, Guid? imageId, string repositoryName)
        {
            return new ImageFactory(helper.ViewContext.HttpContext, imageId, repositoryName);
        }

        /// <summary>
        /// Busca la imagen en el repositorio correspondiente y la muestra
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="imageId"></param>
        /// <param name="repository"></param>
        /// <returns></returns>
        public static MvcHtmlString ShowImage(this HtmlHelper helper, Guid? imageId, string repository, string alt)
        {                        
            return ShowImage(helper, imageId, repository, alt, Guid.Empty, string.Empty);
        }

        public static MvcHtmlString ShowImage(this HtmlHelper helper, Guid? imageId, string repository, string alt, Guid defaultImageId)
        {
            return ShowImage(helper, imageId, repository, alt, defaultImageId, string.Empty);    
        }

        public static MvcHtmlString ShowImage(this HtmlHelper helper, Guid? imageId, string repository, string alt, Guid defaultImageId, string htmlProperties)
        {
            try
            {
                var sb = new StringBuilder();

                var image = GetFileCache(imageId ?? Guid.Empty);

                var baseUrl = BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext);

                if (image != null && ExistsImage(repository, image.Id))
                {
                    sb.Append(GetHtmlImage(baseUrl, repository, image, alt, htmlProperties));
                }
                else
                {
                    if (defaultImageId != Guid.Empty)
                    {
                        var defaultImage = GetFileCache(defaultImageId);

                        if (defaultImage != null && ExistsImage(repository, defaultImage.Id))
                        {
                            sb.Append(GetHtmlImage(baseUrl, repository, defaultImage, alt, htmlProperties));
                        }
                    }
                }
                return MvcHtmlString.Create(sb.ToString());
            }
            catch (Exception)
            {

                return MvcHtmlString.Empty;
            }
           
        }

        public static MvcHtmlString ImageActionLinkByEntity(this HtmlHelper helper, string action, string controller, RouteValueDictionary routeValues, object htmlAttributes, string typeId, string suffix, string repository, string defaultImageSrc, string alt)
        {
            try
            {
                RouteValueDictionary htmlAttributesNew = new RouteValueDictionary(htmlAttributes);
                string url = helper.ActionLink("[replaceMe]", action, controller, routeValues, htmlAttributesNew).ToString();
                url = url.Replace("[replaceMe]", ShowImageByEntity(helper, typeId, suffix, repository, defaultImageSrc, alt, string.Empty).ToString());

                return MvcHtmlString.Create(url);
            }
            catch (Exception)
            {
                return MvcHtmlString.Empty;
            }
            
        }

        public static MvcHtmlString ImageActionLinkByEntity(this HtmlHelper helper, string action, string controller, object routeValues, object htmlAttributes, string typeId, string suffix, string repository, string defaultImageSrc, string alt)
        {
            try
            {
                string url = helper.ActionLink("[replaceMe]", action, controller, routeValues, htmlAttributes).ToString();
                //imageRelativeUrl, string.IsNullOrEmpty(alt) ? linkText : alt
                url = url.Replace("[replaceMe]", ShowImageByEntity(helper, typeId, suffix, repository, defaultImageSrc, alt, string.Empty).ToString());

                return MvcHtmlString.Create(url);
            }
            catch (Exception)
            {

                return MvcHtmlString.Empty;
            }
            
        }

        public static MvcHtmlString ShowImageByEntity(this HtmlHelper helper, string typeId, string suffix,
            string repository, string defaultImageSrc, string alt, string htmlProperties)
        {
            return ShowImageByEntity(helper, typeId, suffix, repository, defaultImageSrc, alt, htmlProperties, true);
        }

        public static MvcHtmlString ShowImageByEntity(this HtmlHelper helper, string typeId, string suffix, string repository, string defaultImageSrc, string alt, string htmlProperties, bool usingCache)
        {
            try
            {
                var sb = new StringBuilder();

                var imageCode = typeId + "_" + suffix;

                var contentsService = ServiceLocator.Current.GetInstance<IContentService>();

                if (string.IsNullOrEmpty(imageCode)) return MvcHtmlString.Empty;

                var image = usingCache ? GetFileCache(imageCode) : contentsService.GetFile(imageCode);


                var urlHelper = new UrlHelper(helper.ViewContext.RequestContext);
                var baseUrl = BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext);

                if (image != null && ExistsImage(repository, image.Id))
                {
                    sb.Append(GetHtmlImage(baseUrl, repository, image, alt, htmlProperties));
                }
                else
                {
                    if (!string.IsNullOrEmpty(defaultImageSrc))
                    {
                        var imageUrlT = urlHelper.Content(defaultImageSrc);
                        if (!string.IsNullOrEmpty(imageUrlT))
                        {
                            sb.Append(string.Format("<img src=\"{0}\" alt=\"{1}\" title=\"{1}\" id=\"{2}\" {3}>", imageUrlT, alt,
                                                    imageCode, htmlProperties));
                        }

                    }
                }
                return MvcHtmlString.Create(sb.ToString());
            }
            catch (Exception)
            {

                return MvcHtmlString.Empty;
            }
          
        }

        public static MvcHtmlString ShowImageByEntityDeleteLink(this HtmlHelper helper, string name, string itemId,
            string suffix, string repository, string controllerName, string actionName, string area, string alt,
            string defaultImageSrc, string htmlProperties, string linkText)
        {
            return ShowImageByEntityDeleteLink(helper, name, itemId, suffix, repository, controllerName, actionName,
                area, alt, defaultImageSrc, htmlProperties, linkText, true);
        }

        public static MvcHtmlString ShowImageByEntityDeleteLink(this HtmlHelper helper, string name, string itemId, string suffix, string repository, string controllerName, string actionName, string area, string alt, string defaultImageSrc, string htmlProperties, string linkText, bool usingCache)
        {
            try
            {
                var sb = new StringBuilder();

                var imageCode = itemId + "_" + suffix;

                var contentsService = ServiceLocator.Current.GetInstance<IContentService>();

                if (string.IsNullOrEmpty(imageCode)) return MvcHtmlString.Empty;

                var image = usingCache ? GetFileCache(imageCode) : contentsService.GetFile(imageCode);

                var urlHelper = new UrlHelper(helper.ViewContext.RequestContext);
                var baseUrl = BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext);

                if (image != null && ExistsImage(repository, image.Id))
                {
                    sb.Append(GetHtmlImage(baseUrl, repository, image, alt, htmlProperties + "class =" + image.Id));

                    // Pintamos link
                    sb.Append(ImageDeleteLink(helper, image.Id, repository, controllerName, actionName, itemId, linkText, area));

                }
                else
                {
                    if (!string.IsNullOrEmpty(defaultImageSrc))
                    {
                        var imageUrlT = urlHelper.Content(defaultImageSrc);
                        if (!string.IsNullOrEmpty(imageUrlT))
                        {
                            sb.Append(string.Format("<img src=\"{0}\" alt=\"{1}\" title=\"{1}\" id=\"{2}\">", imageUrlT, alt,
                                                    imageCode));
                        }

                    }
                }
                sb.Append("<input type=\"file\" id=\"" + name + "\" name=\"" + name + "\" value=\"\" />");

                return MvcHtmlString.Create(sb.ToString());
            }
            catch (Exception)
            {

                return MvcHtmlString.Empty;
            }
          
        }

        public static MvcHtmlString ShowImageLink(this HtmlHelper helper, Guid? imageId, string repository, string alt, Guid defaultImageId, string htmlProperties, string linkUrl,string aLinkProperties=null)
        {
            var htmlImage = ShowImage(helper, imageId, repository, alt, defaultImageId, htmlProperties);

            return MvcHtmlString.Create(string.Format("<a href=\"{0}\" alt=\"{1}\"" + ((!string.IsNullOrEmpty(aLinkProperties))?" "+aLinkProperties:"") + ">{2}</a>", linkUrl, alt, htmlImage));
        }

        public static MvcHtmlString ShowImageLinkByEntity(this HtmlHelper helper, Guid? imageId, string repository, string alt, Guid defaultImageId, string htmlProperties, string linkUrl)
        {
            var htmlImage = ShowImage(helper, imageId, repository, alt, defaultImageId, htmlProperties);

            return MvcHtmlString.Create(string.Format("<a href=\"{0}\" alt=\"{1}\">{2}</a>", linkUrl, alt, htmlImage));
        }

        public static MvcHtmlString GetHtmlImage(string baseUrl, string repository, File image, string alt, string htmlProperties)
        {
            return MvcHtmlString.Create(string.Format("<img src=\"{0}\" alt=\"{1}\" title=\"{1}\" id=\"{2}\" {3}>",
                                        baseUrl + "File/GetFile/" + image.Id + "?repository=" + repository,
                                        alt,
                                        image.Id,
                                        htmlProperties));
        }

        public static bool ExistsImage(string repository, Guid? imageId)
        {
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            return imageId.HasValue && imageId != Guid.Empty && repositoryService.ExistFile(repository, imageId.Value);           
        }

        public static bool ExistsImage(string repository, string imageCode)
        {
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            return !string.IsNullOrEmpty(imageCode) && repositoryService.ExistFile(repository, imageCode);
        }

        /// <summary>
        /// Muestra una imagen con un link para eliminarla.
        /// </summary>   
        /// <param name="helper"></param>
        /// <param name="imageId"></param>
        /// <param name="repository"></param>
        /// <param name="controller"></param>
        /// <param name="action"></param>
        /// <param name="itemId">Item al que pertenece la imagen</param>
        /// <param name="linkText">Texto del enlace</param> 
        /// <param name="alt">Texto alternativo de la images</param>
        /// <param name="area">Area donde esta la vista de la imagen</param>
        /// <param name="htmlImageProperties">Otras propiedades html de la imagen (altura, anchura, etc)</param>    
        public static MvcHtmlString ShowImageWithDeleteLink(this HtmlHelper helper, Guid? imageId, string repository, string controller, string action, string itemId, string linkText, string alt, string area, string htmlImageProperties)
        {
            return ShowImageWithDeleteLink(helper, imageId, repository, controller, action, itemId, linkText, alt, Guid.Empty, area, htmlImageProperties);
        }

       
        /// <summary>
        /// Muestra una imagen con un link para eliminarla. Si la imagen no existe muestra la imagen por defecto indicada.
        /// </summary>
        /// <param name="defaultImageId">Imagen a mostrar si no existe imageId</param>                
        public static MvcHtmlString ShowImageWithDeleteLink(this HtmlHelper helper, Guid? imageId, string repository, string controller, string action, string itemId, string linkText, string alt, Guid defaultImageId, string area, string htmlProperties)
        {
            try
            {
                var sb = new StringBuilder();

                // Pintamos imagen
                sb.Append(helper.Image(imageId, repository).Default(defaultImageId).Titled(alt).MaxDimensions(200).Render());

                // Pintamos link
                sb.Append(ImageDeleteLink(helper, imageId, repository, controller, action, itemId, linkText, area));

                return MvcHtmlString.Create(sb.ToString());
            }
            catch (Exception)
            {

                return MvcHtmlString.Empty;
            }
            
        }

        /// <summary>
        /// Muestra una imagen con link a la imagen original en nueva ventana y un link para eliminarla. Si la imagen no existe muestra la imagen por defecto indicada.
        /// </summary>
        /// <param name="defaultImageId">Imagen a mostrar si no existe imageId</param>                
        /// <param name="linkImage">Url con la imagen a tamaño completo</param>
        public static MvcHtmlString ShowImageLinkWithDeleteLink(this HtmlHelper helper, Guid? imageId, string repository, string controller, string actionDelete, string itemId, string linkText, string alt, Guid defaultImageId, string area, string htmlProperties, string aLinkProperties=null)
        {
            try
            {
                var sb = new StringBuilder();

                string baseUrl = BaseUrlHelper.GetBaseUrl(HttpContext.Current);
                var imagePath = string.Format("{0}Core/Images/Show/{1}?repository={2}", baseUrl, imageId, repository);
                sb.AppendFormat("<span class=\"{0}\">", imageId);
                sb.Append(helper.ShowImageLink(imageId, repository, alt, defaultImageId, htmlProperties, imagePath, aLinkProperties));
                sb.Append("</span>");

                // Si existe la imagen añadimos el link para borrar por Ajax
                sb.Append(ImageDeleteLink(helper, imageId, repository, controller, actionDelete, itemId, linkText, area));

                return MvcHtmlString.Create(sb.ToString());
            }
            catch (Exception)
            {

                return MvcHtmlString.Empty;
            }
         
        }

        /// <summary>
        /// Muestra un link que apunta a una acción para borrar la imagen
        /// </summary>        
        public static string ImageDeleteLink(HtmlHelper helper, Guid? imageId, string repository, string controller, string action, string itemId, string linkText, string area)
        {
            try
            {
                var sb = new StringBuilder();
                if (ExistsImage(repository, imageId))
                {
                    var onclickScript =
                        "$.post(this.href, function(){})" +
                                      ".done(function(data, status, xhr) { " +
                                        "if(data == true){ " +
                                            "$('#deleteLink" + imageId + "').siblings('#" + imageId + "').remove(); " +
                                            "$('#deleteLink" + imageId + "').remove();" +
                                        "}else{" +
                                            "alert('usted no posee permisos');" +
                                        "}" +
                                      "});" +
                                      "return false;";


                    var link = helper.ActionLink(linkText, action, controller,
                                                 new { Id = itemId, Area = area },
                                                 new { id = "deleteLink" + imageId, onclick = onclickScript });

                    sb.Append(link + "<br/>");
                }

                return sb.ToString();
            }
            catch (Exception)
            {

                return string.Empty;
            }
           
        }

        public static void DeleteImage(Guid? photoId, string repository)
        {
            var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            if (photoId.HasValue && photoId != Guid.Empty)
            {
                var photo = contentsService.GetFile(photoId.Value);

                // Borrado físico
                repositoryService.DeleteFile(repository, photo.Id);

                // Borrado lógico
                contentsService.DeleteFile(photo);
            }
        }

        private static File GetFileCache(string code, Guid id)
        {
            //TODO:Crear un diccionario o lista de File nulls ya que el IDictionary no acepta Nullable

            if (FilespreLoad == null)
            {
                FilespreLoad = new Dictionary<string, File>();
            }

            if (FilesNulleablepreLoad == null)
            {
                FilesNulleablepreLoad = new List<string>();
            }

            //Valida que esten mandando por lo menos un código o un GUID
            if (string.IsNullOrEmpty(code) && (id == Guid.Empty))
                return null;

            var search = id != Guid.Empty ? id.ToString() : code;

            //Se valida que el contenido tenga imagen por que siempre busca y trae null
            if (FilesNulleablepreLoad.Contains(search))
                return null;

            var key = FilespreLoad.Keys.FirstOrDefault(x => search != null && x.Contains(search));

            if (key != null)
            {
                return FilespreLoad[key];
            }

            if(FilespreLoad.Count > 200)
                FilespreLoad.Clear();

            var contentsService = ServiceLocator.Current.GetInstance<IContentService>();

            var file = !string.IsNullOrEmpty(code) ? contentsService.GetFile(code) : contentsService.GetFile(id);

            if (file != null)
            {
                FilespreLoad.Add(file.Code + "_" + file.Id, file);
            }
            else
            {
                FilesNulleablepreLoad.Add(search);
            }

            return file;
        }

        private static File GetFileCache(string code)
        {
            return GetFileCache(code, Guid.Empty);
        }

        private static File GetFileCache(Guid id)
        {
            return GetFileCache(string.Empty, id);
        }
    }
}
