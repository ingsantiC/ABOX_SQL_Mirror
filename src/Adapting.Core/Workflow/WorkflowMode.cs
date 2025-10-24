namespace Adapting.Core.Workflow
{
    /// <summary>
    /// Indica los modos en los que un tipo puede asociarse al workflow
    /// </summary>
    public static class WorkflowMode
    {
        /// <summary>
        /// Hereda el workflow de algún tipo padre
        /// </summary>
        public static string InheritWorkflow = "inheritWorkflow";

        /// <summary>
        /// El workflow será el propio del tipo
        /// </summary>
        public static string OwnWorkflow = "ownWorkflow";

        /// <summary>
        /// No se asocia ningún workflow al tipo
        /// </summary>
        public static string NoWorkflow = "noWorkflow";
    }
}
