namespace Adapting.Common.Lucene
{
    using System.Globalization;
    using System.IO;
    using System.Text;
    using global::Lucene.Net.Index;
    using global::Lucene.Net.Search;
    using System;
    using global::Lucene.Net.Util;

    /// <summary>
    /// Herramientas para generar consultas de Lucene
    /// </summary>
    public static class SearchUtils
    {
        /// <summary>
        /// Crea un <see cref="PhraseQuery" /> a partir de un campo y un valor especificados.
        /// </summary>
        /// <param name="field">Campo del índice</param>
        /// <param name="value">Valor del campo</param>
        /// <returns>Un <see cref="PhraseQuery" /> para usar en una búsqueda.</returns>
        public static PhraseQuery CreatePhraseQuery(string field, string value)
        {
            var analyzer = AnalyzerFactory.GetCurrentAnalyzer();

            var tokenStream = analyzer.TokenStream(field, new StringReader(value));

            var token = tokenStream.Next();

            var phraseQuery = new PhraseQuery();

            while (token != null)
            {
                if (token.TermLength() > 0)
                {
                    String term = new String(token.TermBuffer(), 0, token.TermLength());
                    phraseQuery.Add(new Term(field, term));
                }
                token = tokenStream.Next(token);
            }

            return phraseQuery;
        }

        /// <summary>
        /// Crea un <see cref="WildcardQuery" /> a partir de un campo y un valor especificados.
        /// </summary>
        /// <param name="field">Campo del índice</param>
        /// <param name="value">Valor del campo</param>
        /// <returns>Un <see cref="WildcardQuery" /> para usar en una búsqueda.</returns>
        public static Query CreateContainsTermQueryAlternative(string field, string value)
        {
            string tokenizedString = TokenizedStringWithSpaces(field, value);
            if (tokenizedString.Contains(" "))
            {
                var booleanQuery = new BooleanQuery(true);
                foreach (var ts in tokenizedString.Split(' '))
                {
                    booleanQuery.Add(new WildcardQuery(new Term(field, string.Format(CultureInfo.CurrentCulture, "*{0}*", ts))), BooleanClause.Occur.MUST);
                }
                return booleanQuery;
            }
            else
            {
                return new WildcardQuery(new Term(field, string.Format(CultureInfo.CurrentCulture, "*{0}*", tokenizedString)));
            }
        }

        /// <summary>
        /// Crea un <see cref="WildcardQuery" /> a partir de un campo y un valor especificados.
        /// </summary>
        /// <param name="field">Campo del índice</param>
        /// <param name="value">Valor del campo</param>
        /// <returns>Un <see cref="WildcardQuery" /> para usar en una búsqueda.</returns>
        public static WildcardQuery CreateContainsTermQuery(string field, string value)
        {
            string tokenizedString = TokenizedString(field, value);
            return new WildcardQuery(new Term(field, string.Format(CultureInfo.CurrentCulture, "*{0}*", tokenizedString)));
        }

        /// <summary>
        /// Crea un <see cref="WildcardQuery" /> a partir de un campo y un valor especificados.
        /// </summary>
        /// <param name="field">Campo del índice</param>
        /// <param name="value">Valor del campo</param>
        /// <returns>Un <see cref="WildcardQuery" /> para usar en una búsqueda.</returns>
        public static WildcardQuery CreateEqualTermQuery(string field, string value)
        {
            string tokenizedString = TokenizedString(field, value);
            return new WildcardQuery(new Term(field, string.Format(CultureInfo.CurrentCulture, "{0}", tokenizedString)));
        }

        /// <summary>
        /// Crea un <see cref="TermQuery" /> a partir de un campo y un valor especificados.
        /// </summary>
        /// <param name="field">Campo del índice</param>
        /// <param name="value">Valor del campo</param>
        /// <returns>Un <see cref="TermQuery" /> para usar en una búsqueda.</returns>
        public static TermQuery CreateTermQuery(string field, string value)
        {
            string tokenizedString = TokenizedString(field, value);
            return new TermQuery(new Term(field, tokenizedString));
        }

        /// <summary>
        /// Crea un <see cref="TermRangeQuery" /> a partir del rango de fechas especificado.
        /// </summary>
        /// <param name="initDate">Fecha de inicio del rango.</param>
        /// <param name="endDate">Fecha de fin del rango.</param>
        /// <param name="operatorSearchType">Tipo de operador de búsqueda.</param>
        /// <param name="field">Nombre del campo</param>
        /// <param name="operatorRelativeSearchType">Tipo de operador de búsquedas relativas.</param>
        /// <param name="days">Días a operar en busquedas relativas.</param>
        /// <param name="operatorRelativeBetweenSearchType"> Operador relativo de fecha para rango inicial.</param>
        /// <param name="operatorRelativeBetweenToSearchType"> Operador relativo de fecha para rango final.</param>
        /// <param name="initTime">Hora de inicio del rango.</param>
        /// <param name="endTime">Hora de fin del rango.</param>
        /// <returns></returns>
        public static TermRangeQuery GetDateTimeQuery(DateTime? initDate, DateTime? endDate, OperatorSearchType operatorSearchType, string field, OperatorRelativeSearchType operatorRelativeSearchType, int days, OperatorRelativeSearchType operatorRelativeBetweenSearchType, OperatorRelativeSearchType operatorRelativeBetweenToSearchType, DateTime? initTime, DateTime? endTime)
        {

            bool isValid = false;
            bool includeLower = true;
            bool includeUpper = true;
            DateTime init = new DateTime(1900, 1, 1);
            DateTime end = new DateTime(2999, 1, 1);

            switch (operatorSearchType)
            {
                case OperatorSearchType.Equal:
                    if (initDate.HasValue)
                    {
                        init = initDate.Value;
                        end = initDate.Value;
                        isValid = true;
                    }
                    break;
                case OperatorSearchType.Greater:
                    if (initDate.HasValue)
                    {
                        includeLower = false;
                        includeUpper = false;
                        init = initDate.Value;
                        isValid = true;
                    }
                    break;
                case OperatorSearchType.GreaterOrEqual:
                    if (initDate.HasValue)
                    {
                        init = initDate.Value;
                        isValid = true;
                    }
                    break;
                case OperatorSearchType.LessOrEqual:
                    if (initDate.HasValue)
                    {
                        end = initDate.Value;
                        isValid = true;
                    }
                    break;
                case OperatorSearchType.Less:
                    if (initDate.HasValue)
                    {
                        end = initDate.Value;
                        includeLower = false;
                        includeUpper = false;
                        isValid = true;
                    }
                    break;
                case OperatorSearchType.Between:
                    if (endDate.HasValue && initDate.HasValue)
                    {
                        init = initDate.Value;
                        end = endDate.Value;
                        isValid = true;
                    }
                break;
                case OperatorSearchType.Relative:
                    if (RelativeDateTimeSearch(operatorRelativeSearchType, days,
                        operatorRelativeBetweenSearchType, operatorRelativeBetweenToSearchType, initTime, endTime,
                        out var resultInit, out var resultEnd))
                    {
                        isValid = true;
                        if (resultInit.HasValue) init = resultInit.Value;
                        if (resultEnd.HasValue) end = resultEnd.Value;
                    }
                    break;
            }

            if(isValid)
            {
                string lowerTerm = init.ToUniversalTime().ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                string upperTerm = end.ToUniversalTime().ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                return new TermRangeQuery(field, lowerTerm, upperTerm, includeLower, includeUpper);
            }
            return null;
        }

        private static bool RelativeDateTimeSearch(OperatorRelativeSearchType operatorRelativeSearchType, int days, OperatorRelativeSearchType operatorRelativeBetweenSearchType, OperatorRelativeSearchType operatorRelativeBetweenToSearchType, DateTime? initTime, DateTime? endTime, out DateTime? init, out DateTime? end)
        {
            init = null;
            end = null;

            switch (operatorRelativeSearchType)
            {
                case OperatorRelativeSearchType.Today:
                    init = DateTime.Today;
                    end = DateTime.Today.AddDays(1);
                    return true;

                case OperatorRelativeSearchType.ThisWeek:
                    init = DateTime.Today.StartOfWeek(DayOfWeek.Monday);
                    end = DateTime.Today.AddDays(1);
                    return true;

                case OperatorRelativeSearchType.ThisMonth:
                    init = DateTime.Today.ThisMonth();
                    end = DateTime.Today.AddDays(1);
                    return true;

                case OperatorRelativeSearchType.ThisYear:
                    init = DateTime.Today.ThisYear();
                    end = DateTime.Today.AddDays(1);
                    return true;

                case OperatorRelativeSearchType.In:
                    init = DateTime.Today.AddDays(days);
                    end = DateTime.Today.AddDays(days + 1);
                    return true;

                case OperatorRelativeSearchType.DaysAgo:
                    init = DateTime.Today.AddDays(-days);
                    end = DateTime.Today.AddDays(-days + 1);
                    return true;

                case OperatorRelativeSearchType.InLessThan:
                    init = DateTime.Today;
                    end = DateTime.Today.AddDays(days + 1);
                    return true;

                case OperatorRelativeSearchType.InMoreThan:
                    init = DateTime.Today.AddDays(days);
                    return true;

                case OperatorRelativeSearchType.LessThanDaysAgo:
                    init = DateTime.Today.AddDays(-days); ;
                    end = DateTime.Today.AddDays(1);
                    return true;

                case OperatorRelativeSearchType.MoreThanDaysAgo:
                    end = DateTime.Today.AddDays(-days + 1);
                    return true;

                case OperatorRelativeSearchType.Between:
                    if (initTime.HasValue)
                    {
                        return RelativeBetweenDateTimeSearch(operatorRelativeBetweenSearchType, operatorRelativeBetweenToSearchType, initTime, endTime, out init, out end);
                    }
                    break;
                    //TENER EN CUENTA METADATACRITERIAPAIR y SpecificMetadataCriteriaModel
            }

            return false;
        }

        private static bool RelativeBetweenDateTimeSearch(OperatorRelativeSearchType operatorRelativeBetweenSearchType, OperatorRelativeSearchType operatorRelativeBetweenToSearchType, DateTime? initTime, DateTime? endTime, out DateTime? init, out DateTime? end)
        {
            init = null;
            end = null;

            if (initTime.HasValue)
            {
                switch (operatorRelativeBetweenSearchType)
                {
                    case OperatorRelativeSearchType.Today:
                        init = initTime.Value;
                        break;
                    case OperatorRelativeSearchType.Yesterday:
                        init = initTime.Value.AddDays(-1);
                        break;
                    case OperatorRelativeSearchType.LastMonday:
                        init = initTime.Value.StartOfWeek(DayOfWeek.Monday, false);
                        break;
                    case OperatorRelativeSearchType.LastTuesday:
                        init = initTime.Value.StartOfWeek(DayOfWeek.Tuesday, false);
                        break;
                    case OperatorRelativeSearchType.LastWednesday:
                        init = initTime.Value.StartOfWeek(DayOfWeek.Wednesday, false);
                        break;
                    case OperatorRelativeSearchType.LastThursday:
                        init = initTime.Value.StartOfWeek(DayOfWeek.Thursday, false);
                        break;
                    case OperatorRelativeSearchType.LastFriday:
                        init = initTime.Value.StartOfWeek(DayOfWeek.Friday, false);
                        break;
                    case OperatorRelativeSearchType.LastSaturday:
                        init = initTime.Value.StartOfWeek(DayOfWeek.Saturday, false);
                        break;
                    case OperatorRelativeSearchType.LastSunday:
                        init = initTime.Value.StartOfWeek(DayOfWeek.Sunday, false);
                        break;
                }
            }

            switch (operatorRelativeBetweenToSearchType)
            {
                case OperatorRelativeSearchType.Now:
                    end = DateTime.Now;
                    return true;
                case OperatorRelativeSearchType.Today:
                    if (endTime.HasValue)
                    {
                        end = endTime.Value;
                        return true;
                    }
                    break;
                case OperatorRelativeSearchType.Yesterday:
                    if (endTime.HasValue)
                    {
                        end = endTime.Value.AddDays(-1);
                        return true;
                    }
                    break;
                case OperatorRelativeSearchType.LastMonday:
                    if (endTime.HasValue)
                    {
                        end = endTime.Value.StartOfWeek(DayOfWeek.Monday, false);
                        return true;
                    }
                    break;
                case OperatorRelativeSearchType.LastTuesday:
                    if (endTime.HasValue)
                    {
                        end = endTime.Value.StartOfWeek(DayOfWeek.Tuesday, false);
                        return true;
                    }
                    break;
                case OperatorRelativeSearchType.LastWednesday:
                    if (endTime.HasValue)
                    {
                        end = endTime.Value.StartOfWeek(DayOfWeek.Wednesday, false);
                        return true;
                    }
                    break;
                case OperatorRelativeSearchType.LastThursday:
                    if (endTime.HasValue)
                    {
                        end = endTime.Value.StartOfWeek(DayOfWeek.Thursday, false);
                        return true;
                    }
                    break;
                case OperatorRelativeSearchType.LastFriday:
                    if (endTime.HasValue)
                    {
                        end = endTime.Value.StartOfWeek(DayOfWeek.Friday, false);
                        return true;
                    }
                    break;
                case OperatorRelativeSearchType.LastSaturday:
                    if (endTime.HasValue)
                    {
                        end = endTime.Value.StartOfWeek(DayOfWeek.Saturday, false);
                        return true;
                    }
                    break;
                case OperatorRelativeSearchType.LastSunday:
                    if (endTime.HasValue)
                    {
                        end = endTime.Value.StartOfWeek(DayOfWeek.Sunday, false);
                        return true;
                    }
                    break;
            }

            return false;
        }

        public static TermRangeQuery GetDecimalQuery(decimal? minValue, decimal? maxValue, OperatorSearchType operatorSearchType, string field)
        {
            decimal min = decimal.MinValue;
            Decimal max = decimal.MaxValue;
            bool includeLower = true;
            bool includeUpper = true;

            if (minValue.HasValue)
            {
                switch (operatorSearchType)
                {
                    case OperatorSearchType.Equal:
                        min = minValue.Value;
                        max = minValue.Value;
                        break;
                    case OperatorSearchType.Greater:
                        includeLower = false;
                        includeUpper = false;
                        min = minValue.Value;
                        break;
                    case OperatorSearchType.GreaterOrEqual:
                        min = minValue.Value;
                        break;
                    case OperatorSearchType.LessOrEqual:
                        max = minValue.Value;
                        break;
                    case OperatorSearchType.Less:
                        max = minValue.Value;
                        includeLower = false;
                        includeUpper = false;
                        break;
                    case OperatorSearchType.Between:
                        if (maxValue.HasValue)
                        {
                            min = minValue.Value;
                            max = maxValue.Value;
                            break;
                        }

                        return null;
                }
            }

            decimal minval = min;
            decimal maxval = max;

            if (min < 0)
            {
                minval = min * (-1);
            }

            if (max < 0)
            {
                maxval = max * (-1);
            }


            string lowerTerm = string.Format(min < 0 ? "n{0}" : "p{0}",
                                             min < 0
                                                 ? InvertNegativeString(
                                                     minval.ToString("00000000000000000000000000000.0000")).Replace(
                                                         ",", "d")
                                                 : minval.ToString("00000000000000000000000000000.0000").Replace(",",
                                                                                                                 "d"));


            string upperTerm = string.Format(max < 0 ? "n{0}" : "p{0}",
                                             max < 0
                                                 ? InvertNegativeString(
                                                     maxval.ToString("00000000000000000000000000000.0000").Replace(",",
                                                                                                                   "d"))
                                                 : maxval.ToString("00000000000000000000000000000.0000").Replace(",",
                                                                                                                 "d"));

            return new TermRangeQuery(field, lowerTerm, upperTerm, includeLower, includeUpper);
        }

        public static TermRangeQuery GetIntQuery(int? minValue, int? maxValue, OperatorSearchType operatorSearchType, string field, string fieldType)
        {

            var min = int.MinValue;
            var max = int.MaxValue;

            bool includeLower = true;
            bool includeUpper = true;

            if (minValue.HasValue)
            {
                switch (operatorSearchType)
                {
                    case OperatorSearchType.Equal:
                        min = minValue.Value;
                        max = minValue.Value;
                        break;
                    case OperatorSearchType.Greater:
                        includeLower = false;
                        includeUpper = false;
                        min = minValue.Value;
                        break;
                    case OperatorSearchType.GreaterOrEqual:
                        min = minValue.Value;
                        break;
                    case OperatorSearchType.LessOrEqual:
                        max = minValue.Value;
                        break;
                    case OperatorSearchType.Less:
                        max = minValue.Value;
                        includeLower = false;
                        includeUpper = false;
                        break;
                    case OperatorSearchType.Between:
                        if (maxValue.HasValue)
                        {
                            min = minValue.Value;
                            max = maxValue.Value;
                            break;
                        }

                        return null;
                }
            }

            string lowerTerm;
            int minval = min;
            int maxval = max;

            if (min < 0)
            {
                minval = min * (-1);
            }

            if (max < 0)
            {
                maxval = max * (-1);
            }

            lowerTerm = string.Format(min < 0 ? "n{0}" : "p{0}",
                                      min < 0
                                          ? InvertNegativeString(minval.ToString("0000000000"))
                                          : minval.ToString("0000000000"));


            string upperTerm = string.Format(max < 0 ? "n{0}" : "p{0}",
                                             max < 0
                                                 ? InvertNegativeString(maxval.ToString("0000000000"))
                                                 : maxval.ToString("0000000000"));


            return new TermRangeQuery(field, lowerTerm, upperTerm, includeLower, includeUpper);
        }


        private static string TokenizedString(string field, string value)
        {
            var analyzer = AnalyzerFactory.GetCurrentAnalyzer();

            var tokenStream = analyzer.TokenStream(field, new StringReader(value));

            var token = tokenStream.Next();

            string termResult = string.Empty;

            while (token != null)
            {
                if (token.TermLength() > 0)
                {
                    string term = new string(token.TermBuffer(), 0, token.TermLength());
                    termResult += term;
                }

                token = tokenStream.Next(token);
            }

            return termResult;
        }

        private static string TokenizedStringWithSpaces(string field, string value)
        {
            var analyzer = AnalyzerFactory.GetCurrentAnalyzer();

            var tokenStream = analyzer.TokenStream(field, new StringReader(value));

            var token = tokenStream.Next();

            string termResult = string.Empty;

            bool first = true;

            while (token != null)
            {
                if (token.TermLength() > 0)
                {
                    string term = new string(token.TermBuffer(), 0, token.TermLength());
                    if (first)
                    {
                        termResult = term;
                        first = false;
                    }
                    else
                    {
                        termResult += " " + term;
                    }
                }

                token = tokenStream.Next(token);
            }

            return termResult;
        }

        public static string FormatQuery(string query)
        {
            string result = string.Empty;

            var querySplit = new QueryStringParser().SingleSearchParse(query);

            foreach (var singleQuery in querySplit)
            {
                if (!string.IsNullOrEmpty(singleQuery))
                {
                    result = string.Format(
                        singleQuery.StartsWith("\"") ? "{0}{2}({1})" : "{0}{2}(*{1}*)",
                        result,
                        singleQuery,
                        string.IsNullOrEmpty(result) ? string.Empty : " ");
                }
            }
            return result;
        }

        public static string InvertNegativeString(string negstring)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < negstring.Length; i++)
            {
                var digit = negstring[i];
                if (digit >= '0' && digit <= '9')
                {
                    int x = '9' - digit;
                    sb.Append(x);
                }
                else
                {
                    sb.Append(digit);
                }
            }
            return sb.ToString();
        }

        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek, bool countThisDay)
        {
            int diff = dt.DayOfWeek - startOfWeek;
            if(countThisDay)
            {
                if (diff < 0)
                {
                    diff += 7;
                }
            }
            else
            {
                if (diff <= 0)
                {
                    diff += 7;
                }
            }
            return dt.AddDays(-1 * diff);
        }

        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
        {
            return dt.StartOfWeek(startOfWeek, true);
        }

        public static DateTime ThisMonth(this DateTime dt)
        {
            return new DateTime(dt.Year, dt.Month, 1);
        }

        public static DateTime ThisYear(this DateTime dt)
        {
            return new DateTime(dt.Year, 1, 1);
        }
    }
}
