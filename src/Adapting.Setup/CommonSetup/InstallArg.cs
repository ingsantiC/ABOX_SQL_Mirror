namespace CommonSetup
{
    /// <summary>
    /// Representa un parámetro pasado desde el instalador
    /// </summary>
    public class InstallArg
    {        
        public string Name { get; set; }

        public string Value { get; set; }

        public InstallArg() {}

        public InstallArg(string name, string value)
        {
            this.Name = name;
            this.Value = value;
        }
    }
}
