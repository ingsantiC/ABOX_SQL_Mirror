namespace Adapting.Common.NH
{
    using Interfaces;

    /// <summary>
    /// Contiene las funciones para inicializar y cerrar la sesión con el framework de burrow
    /// </summary>
    public class BurrowDbSession : IDbSession
    {
        /// <summary>
        /// Inilializa la sesión del framework de burrow
        /// </summary>
        public void OpenDbSession()
        {
            var burrow = new NHibernate.Burrow.BurrowFramework();

            if (!burrow.WorkSpaceIsReady)
            {
                burrow.InitWorkSpace();
            }
        }

        /// <summary>
        /// Cierra la sesión del framework de burrow
        /// </summary>
        public void CloseDbSession()
        {
            new NHibernate.Burrow.BurrowFramework().CloseWorkSpace();
        }
    }
}
