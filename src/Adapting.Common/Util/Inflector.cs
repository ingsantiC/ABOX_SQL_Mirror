namespace Adapting.Common.Util
{
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Copiado directamente de http://andrewpeters.net/inflectornet/
    /// </summary>
    public static class Inflector
    {
        #region Default Rules

        [SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline")]
        static Inflector()
        {
            AddPlural("$", "s");
            AddPlural("s$", "s");
            AddPlural("(ax|test)is$", "$1es");
            AddPlural("(octop|vir)us$", "$1i");
            AddPlural("(alias|status)$", "$1es");
            AddPlural("(bu)s$", "$1ses");
            AddPlural("(buffal|tomat)o$", "$1oes");
            AddPlural("([ti])um$", "$1a");
            AddPlural("sis$", "ses");
            AddPlural("(?:([^f])fe|([lr])f)$", "$1$2ves");
            AddPlural("(hive)$", "$1s");
            AddPlural("([^aeiouy]|qu)y$", "$1ies");
            AddPlural("(x|ch|ss|sh)$", "$1es");
            AddPlural("(matr|vert|ind)ix|ex$", "$1ices");
            AddPlural("([m|l])ouse$", "$1ice");
            AddPlural("^(ox)$", "$1en");
            AddPlural("(quiz)$", "$1zes");

            AddSingular("s$", "");
            AddSingular("(n)ews$", "$1ews");
            AddSingular("([ti])a$", "$1um");
            AddSingular("((a)naly|(b)a|(d)iagno|(p)arenthe|(p)rogno|(s)ynop|(t)he)ses$", "$1$2sis");
            AddSingular("(^analy)ses$", "$1sis");
            AddSingular("([^f])ves$", "$1fe");
            AddSingular("(hive)s$", "$1");
            AddSingular("(tive)s$", "$1");
            AddSingular("([lr])ves$", "$1f");
            AddSingular("([^aeiouy]|qu)ies$", "$1y");
            AddSingular("(s)eries$", "$1eries");
            AddSingular("(m)ovies$", "$1ovie");
            AddSingular("(x|ch|ss|sh)es$", "$1");
            AddSingular("([m|l])ice$", "$1ouse");
            AddSingular("(bus)es$", "$1");
            AddSingular("(o)es$", "$1");
            AddSingular("(shoe)s$", "$1");
            AddSingular("(cris|ax|test)es$", "$1is");
            AddSingular("(octop|vir)i$", "$1us");
            AddSingular("(alias|status)es$", "$1");
            AddSingular("^(ox)en", "$1");
            AddSingular("(vert|ind)ices$", "$1ex");
            AddSingular("(matr)ices$", "$1ix");
            AddSingular("(quiz)zes$", "$1");

            AddIrregular("person", "people");
            AddIrregular("man", "men");
            AddIrregular("child", "children");
            AddIrregular("sex", "sexes");
            AddIrregular("move", "moves");

            AddUncountable("equipment");
            AddUncountable("information");
            AddUncountable("rice");
            AddUncountable("money");
            AddUncountable("species");
            AddUncountable("series");
            AddUncountable("fish");
            AddUncountable("sheep");
        }

        #endregion

        private class Rule
        {
            private readonly Regex regex;
            private readonly string replacement;

            public Rule(string pattern, string replacement)
            {
                regex = new Regex(pattern, RegexOptions.IgnoreCase);
                this.replacement = replacement;
            }

            public string Apply(string word)
            {
                if (!regex.IsMatch(word))
                {
                    return null;
                }

                return regex.Replace(word, replacement);
            }
        }

        private static void AddIrregular(string singular, string plural)
        {
            AddPlural("(" + singular[0] + ")" + singular.Substring(1) + "$", "$1" + plural.Substring(1));
            AddSingular("(" + plural[0] + ")" + plural.Substring(1) + "$", "$1" + singular.Substring(1));
        }

        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        private static void AddUncountable(string word)
        {
            Uncountables.Add(word.ToLowerInvariant());
        }

        private static void AddPlural(string rule, string replacement)
        {
            Plurals.Add(new Rule(rule, replacement));
        }

        private static void AddSingular(string rule, string replacement)
        {
            Singulars.Add(new Rule(rule, replacement));
        }

        private static readonly List<Rule> Plurals = new List<Rule>();
        private static readonly List<Rule> Singulars = new List<Rule>();
        private static readonly List<string> Uncountables = new List<string>();

        /// <summary>
        /// Convierte a plural una palabra dada
        /// </summary>
        /// <param name="word">Palabra a pluralizar</param>
        /// <returns>La palabra en plural</returns>
        public static string Pluralize(string word)
        {
            return ApplyRules(Plurals, word);
        }

        /// <summary>
        /// Convierte una palabra en plural a singular.
        /// </summary>
        /// <param name="word">Palabla a singularizar</param>
        /// <returns>La palabra en singular</returns>
        public static string Singularize(string word)
        {
            return ApplyRules(Singulars, word);
        }

        /// <summary>
        /// Convierte una cadena dada a un título (primeras letras en mayúscula)
        /// </summary>
        /// <param name="word">Palabra o frase a hacer titulo.</param>
        /// <returns>La palabra o frase titularizada.</returns>
        public static string Titleize(string word)
        {
            return Regex.Replace(Humanize(Underscore(word)), @"\b([a-z])",
                                 match => match.Captures[0].Value.ToUpperInvariant());
        }

        /// <summary>
        /// Convierte una cadena en minúsculas y con guiones bajos a una normal con espacios.
        /// </summary>
        /// <param name="lowercaseAndUnderscoredWord">Palabra en minúsculas y guiones bajos.</param>
        /// <returns>Frase humanizada.</returns>
        public static string Humanize(string lowercaseAndUnderscoredWord)
        {
            return Capitalize(Regex.Replace(lowercaseAndUnderscoredWord, @"_", " "));
        }

        /// <summary>
        /// Convierte una cadena en formato Pascal, con todas las palabras juntas en mayúsculas la primera letra
        /// </summary>
        /// <param name="lowercaseAndUnderscoredWord">Palabra en minúsculas y guiones bajos.</param>
        /// <returns>Frase pascalizada.</returns>
        public static string Pascalize(string lowercaseAndUnderscoredWord)
        {
            return Regex.Replace(lowercaseAndUnderscoredWord, "(?:^|_)(.)",
                                 match => match.Groups[1].Value.ToUpperInvariant());
        }

        /// <summary>
        /// Convierte una cadena en formato Camel, con todas las palabras juntas en mayúsculas la primera letra
        /// menos la primera
        /// </summary>
        /// <param name="lowercaseAndUnderscoredWord">Palabra en minúsculas y guiones bajos.</param>
        /// <returns>Frase camelizada.</returns>
        public static string Camelize(string lowercaseAndUnderscoredWord)
        {
            return Uncapitalize(Pascalize(lowercaseAndUnderscoredWord));
        }

        /// <summary>
        /// Separa las palabras de una frase en Pascal case a una con las palabras separadas por guiones bajos.
        /// </summary>
        /// <param name="pascalCasedWord">Palabra en Pascal case</param>
        /// <returns>Una frase con cada palabra separada por _</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static string Underscore(string pascalCasedWord)
        {
            return Regex.Replace(
              Regex.Replace(
                Regex.Replace(pascalCasedWord, @"([A-Z]+)([A-Z][a-z])", "$1_$2"), @"([a-z\d])([A-Z])",
                "$1_$2"), @"[-\s]", "_").ToLowerInvariant();
        }

        /// <summary>
        /// Pasa a mayúscula la primera letra de todas las palabras de la frase
        /// </summary>
        /// <param name="word">Frase a capitalizar</param>
        /// <returns>Frase capitalizada.</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static string Capitalize(string word)
        {
            return word.Substring(0, 1).ToUpperInvariant() + word.Substring(1).ToLowerInvariant();
        }

        /// <summary>
        /// Pasa a minúsculas todas las palabras de la frase.
        /// </summary>
        /// <param name="word">Frase a descapitalizar</param>
        /// <returns>Frase descapitalizada.</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static string Uncapitalize(string word)
        {
            return word.Substring(0, 1).ToLowerInvariant() + word.Substring(1);
        }

        /// <summary>
        /// Pasa un valor cardinal a un valor ordinal
        /// </summary>
        /// <param name="number">Número cardinal.</param>
        /// <returns>Número ordinal.</returns>
        public static string Ordinalize(string number)
        {
            int n = int.Parse(number, CultureInfo.InvariantCulture);
            int nMod100 = n % 100;

            if (nMod100 >= 11 && nMod100 <= 13)
            {
                return number + "th";
            }

            switch (n % 10)
            {
                case 1:
                    return number + "st";
                case 2:
                    return number + "nd";
                case 3:
                    return number + "rd";
                default:
                    return number + "th";
            }
        }

        /// <summary>
        /// Cambia los _ por -
        /// </summary>
        /// <param name="underscoredWord">Palabra con guiones bajos.</param>
        /// <returns>La palabra con guiones normales.</returns>
        public static string Dasherize(string underscoredWord)
        {
            return underscoredWord.Replace('_', '-');
        }

        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        private static string ApplyRules(List<Rule> rules, string word)
        {
            string result = word;

            if (!Uncountables.Contains(word.ToLowerInvariant()))
            {
                for (int i = rules.Count - 1; i >= 0; i--)
                {
                    if ((result = rules[i].Apply(word)) != null)
                    {
                        break;
                    }
                }
            }

            return result;
        }
    }
}
