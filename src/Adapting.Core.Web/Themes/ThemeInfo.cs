namespace Adapting.Core.Web.Themes
{
    using System.Drawing;

    /// <summary>
    /// Representa la inforamción de un tema de diseño
    /// </summary>
    public class ThemeInfo
    {
        /// <summary>
        /// Nombre del tema (es su identificador)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Nombre a mostrar
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Obtiene o establece la información del color si el tema admite una css de colores separada de la principal
        /// </summary>
        public ThemeColorInfo ThemeColorInfo { get; set; }

        public override bool Equals(object obj)
        {
            var theme = obj as ThemeInfo;

            if (theme == null) return false;

            return theme.Name == Name;
        }
    }

    /// <summary>
    /// Representa la configuración para los temas que admiten una css de colores
    /// </summary>
    public class ThemeColorInfo
    {
        /// <summary>
        /// Obtiene o establece el color inicial
        /// </summary>
        public Color StartColor { get; set; }

        /// <summary>
        /// Obtiene o establece el color final
        /// </summary>
        public Color EndColor { get; set; }

        /// <summary>
        /// Número de colores que se calcularán a base de degradados entre el color inicial y el final
        /// </summary>
        public int Gradients { get; set; }
    }
}
