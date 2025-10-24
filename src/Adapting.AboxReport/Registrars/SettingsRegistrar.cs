namespace Adapting.AboxReport.Registrars
{
    using System.ComponentModel.Composition;
    using Castle.Windsor;
    using Common.Configuration;

    public class SettingsRegistrar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        #region IRegistrar Members

        public void Register()
        {
            //Método sin implementación
        }

        #endregion
    }
}