namespace Adapting.Core.Membership
{
    /// <summary>
    /// Respresenta una colección de permisos con los pares "entidad"-"acción"
    /// </summary>
    public class PermissionValue
    {
        public PermissionValue(string entity, string action, string translatedAction)
        {
            this.Entity = entity;
            this.Action = action;
            this.TranslatedAction = translatedAction;
        }

        public PermissionValue(string entity, string action)
        {
            this.Entity = entity;
            this.Action = action;
            this.TranslatedAction = string.Empty;
        }

        /// <summary>
        /// Representa la entidad sobre la que se aplica el permiso
        /// </summary>
        public string Entity { get; private set; }

        /// <summary>
        /// Representa la acción a ejecutar
        /// </summary>
        public string Action { get; private set; }


        /// <summary>
        /// Representa la acción a ejecutar que se muestra en la aplicación
        /// </summary>
        public string TranslatedAction { get; private set; }


        public override bool Equals(object obj)
        {
            var value = obj as PermissionValue;

            if (value == null)
            {
                return false;
            }

            if (this.Action.Equals(value.Action) && this.Entity.Equals(value.Entity))
            {
                return true;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return this.Action.GetHashCode() ^ this.Entity.GetHashCode();
        }
    }
}