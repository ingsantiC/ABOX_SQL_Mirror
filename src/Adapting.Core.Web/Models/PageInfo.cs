namespace Adapting.Core.Web.Models
{
    using System.Collections.Generic;
    using System.Web;

    public class PageInfo
    {
        public static string HeaderPageKey = "HeaderPage";
        public static string SubHeaderPageKey = "SubHeaderPage";
        public static string EntityLogoPageKey = "EntityLogoPage";

        public string Title { get; set; }

        public string Header { get; set; }
        public bool HeaderActive { get; set; }

        public string SubHeader { get; set; }
        public bool SubHeaderActive { get; set; }

        public ListAction Home { get; set; }

        public IList<ListAction> Crumbs { get; set; }

        public string MetaTitle { get; set; }

        public string Description { get; set; }

        public string Keywords { get; set; }

        public string EntityLogo { get; set; }

        public IEnumerable<ListAction> GetBreadCrumbElements()
        {
            var elements = new List<ListAction>();

            // Añadimos primer elemento del rastro de migas
            elements.Add(
                new ListAction(
                    Home == null ? "Home" : Home.Action,
                    Home == null ? "Index" : Home.ActionName.TrimEnd('?'),
                    new
                        {
                            Controller = Home != null && !string.IsNullOrEmpty(Home.Action) ? Home.Action : "Home",
                            Area = Home != null && Home.RouteValues.ContainsKey("area") ? Home.RouteValues["area"] : "Core"
                        }));

            // Añadimos la página actual
            if (!string.IsNullOrEmpty(this.SubHeader))
            {
                elements.Add(new ListAction(string.Empty, this.SubHeader));
            }

            return elements;
        }

        public string[] GetTitleElements()
        {
            if (string.IsNullOrEmpty(Title))
            {
                return new[] {this.SubHeader};
            }

            int indexOfComa = Title.IndexOf(",");

            if (indexOfComa != -1)
            {
                var resourceName = Title.Substring(0, indexOfComa);

                var title = Title.Substring(indexOfComa + 1, Title.Length - indexOfComa - 1);
    
                return new []{ resourceName, title};
            }
            
            return new []{ this.Title };
        }

        public static string GetPageValues(string key)
        {
            var result = "";
            //Se verifica si se cambio el logo de la entidad.
            if (HttpContext.Current != null && HttpContext.Current.Items.Contains(key))
            {
                result = (string)HttpContext.Current.Items[key];
            }
            return result;
        }

        public static void SetPageValues(string key, string value)
        {
            if (HttpContext.Current != null)
            {
                if (!HttpContext.Current.Items.Contains(key))
                {
                    HttpContext.Current.Items.Add(key, value);
                }
                else
                {
                    HttpContext.Current.Items[key] = value;
                }
            }
        }

        public static void SetPageValuesWithResource(string key, string[] classKey, string[] resourceKey)
        {
            var result = "";
            if (HttpContext.Current != null)
            {
                for (int i = 0; i < classKey.Length; i++)
                {
                    if (i < resourceKey.Length)
                    {
                        var resource = HttpContext.GetGlobalResourceObject(classKey[i], resourceKey[i]);
                        if (i == 0)
                        {
                            result += (resource != null) ? (string)resource : resourceKey[i];
                        }
                        else
                        {
                            result += (resource != null) ? string.Format(" {0}", ((string)resource).ToLower()) : resourceKey[i];
                        }
                    }
                }
                SetPageValues(key, result);
            }
        }
    }
}