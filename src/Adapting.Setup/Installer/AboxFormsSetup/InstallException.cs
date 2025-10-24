namespace AboxFormsSetup
{
    using System;

    public class InstallException : Exception
    {
        public InstallException()
        {
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="InstallException" />.
        /// </summary>
        /// <param name="message"></param>
        public InstallException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="InstallException" />.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        public InstallException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
