namespace CommonSetup
{
    public class VersionInfo
    {
        public int Major { get; private set; }
        public int Minor { get; private set; }
        public int Build { get; private set; }

        public string Value
        {
            get { return string.Format("{0}.{1}.{2}", Major, Minor, Build); }
        }

        public VersionInfo(int major, int minor, int build)
        {
            this.Major = major;
            this.Minor = minor;
            this.Build = build;
        }

        public VersionInfo(string version)
        {
            var numbers = version.Split('.');

            int majorVersion;
            if (int.TryParse(numbers[0], out majorVersion))
            {
                this.Major = majorVersion;
            }

            if (numbers.Length > 1)
            {
                int minorVersion;
                if (int.TryParse(numbers[1], out minorVersion))
                {
                    this.Minor = minorVersion;
                }
            }

            if (numbers.Length > 2)
            {
                int buildVersion;
                if (int.TryParse(numbers[2], out buildVersion))
                {
                    this.Build = buildVersion;
                }
            }
        }

    }
}
