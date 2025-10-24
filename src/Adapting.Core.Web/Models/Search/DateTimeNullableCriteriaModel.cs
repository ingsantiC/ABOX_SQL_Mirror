namespace Adapting.Core.Web.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Web.Mvc;
    using Attributes;
    using Binding;
    using Common.Lucene;
    using Extensions;
    using Lucene.Net.Search;
    using Web.Search;

    [CriteriaModel(typeof(DateTime?), typeof(DateTimeCriteriaModel), Description = "Criterio de tipo texto")]
    public class DateTimeNullableCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {
        public DateTime? InitDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? InitTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int Days { get; set; }
        private readonly string name;
        private IDictionary<OperatorSearchType, string> operators;
        public string ModuleName { get; set; }

        [ImportingConstructor]
        public DateTimeNullableCriteriaModel()
        {
            this.name = "Date";
        }

        public DateTimeNullableCriteriaModel(string name)
        {
            this.name = name;
        }

        public string Name
        {
            get { return this.name; }
        }

        public string Label
        {
            get { return string.Format("{0}, {1}", this.ModuleName, this.name); }
        }

        public Query Query
        {
            get
            {
                return SearchUtils.GetDateTimeQuery(InitDate, EndDate, SelectedOperator, name, SelectedRelativeOperator, Days, SelectedRelativeBetweenOperator, SelectedRelativeBetweenToOperator, InitTime, EndTime);
            }
        }

        public string ViewName
        {
            get { return "DateTimeCriteria"; }
        }

        public string GetQueryString(HtmlHelper helper)
        {
            switch (this.SelectedOperator)
            {
                case OperatorSearchType.Greater:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> :  {2}", helper.Resource(this.Label),
                                         helper.Resource("Core, Greater").ToLower(), this.InitDate.Value.ToString("dd/MM/yyyy HH:mm"));
                case OperatorSearchType.GreaterOrEqual:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> :  {2}", helper.Resource(this.Label),
                                         helper.Resource("Core, GreaterOrEqual").ToLower(),
                                         this.InitDate.Value.ToString("dd/MM/yyyy HH:mm"));
                case OperatorSearchType.LessOrEqual:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> :  {2}", helper.Resource(this.Label),
                                         helper.Resource("Core, LessOrEqual").ToLower(), this.InitDate.Value.ToString("dd/MM/yyyy HH:mm"));
                case OperatorSearchType.Less:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> :  {2}", helper.Resource(this.Label),
                                         helper.Resource("Core, Less").ToLower(), this.InitDate.Value.ToString("dd/MM/yyyy HH:mm"));
                case OperatorSearchType.Between:
                    if (this.EndDate.HasValue)
                    {
                        return string.Format("<strong>{0}</strong> : <strong>{4}</strong> {1} <strong>{2}</strong> {3}",
                                             helper.Resource(this.Label), this.InitDate.Value.ToString("dd/MM/yyyy HH:mm"),
                                             helper.Resource("Core, To").ToLower(), this.EndDate.Value.ToString("dd/MM/yyyy HH:mm"),
                                             helper.Resource("Core, Between").ToLower());
                    }
                    break;
                case OperatorSearchType.Relative:
                    if (SelectedRelativeOperator == OperatorRelativeSearchType.In ||
                          SelectedRelativeOperator == OperatorRelativeSearchType.DaysAgo ||
                          SelectedRelativeOperator == OperatorRelativeSearchType.InLessThan ||
                          SelectedRelativeOperator == OperatorRelativeSearchType.InMoreThan ||
                          SelectedRelativeOperator == OperatorRelativeSearchType.LessThanDaysAgo ||
                          SelectedRelativeOperator == OperatorRelativeSearchType.MoreThanDaysAgo)
                    {
                        return string.Format("<strong>{0}</strong> : <strong>{1}</strong> {2} {3}",
                                             helper.Resource(this.Label),
                                             helper.Resource("Core, " + SelectedRelativeOperator), Days, helper.Resource("Core, Days"));
                    }
                    if (SelectedRelativeOperator == OperatorRelativeSearchType.Between)
                    {
                        if (this.InitTime.HasValue)
                        {
                            if (SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.Now)
                            {
                                return string.Format("<strong>{0}</strong> : {1} {2} ({3}) <strong>{4}</strong> {5}",
                                                     helper.Resource(this.Label),
                                                     helper.Resource("Core, " + SelectedRelativeOperator),
                                                     helper.Resource("Core, " + SelectedRelativeBetweenOperator),
                                                     this.InitTime.Value.ToString("H:mm"),
                                                     helper.Resource("Core, To").ToLower(),
                                                     helper.Resource("Core, " + SelectedRelativeBetweenToOperator));
                            }
                            else
                            {
                                if (this.EndTime.HasValue)
                                {
                                    return string.Format("<strong>{0}</strong> : {1} {2} ({3}) <strong>{4}</strong> {5} ({6})",
                                                         helper.Resource(this.Label),
                                                         helper.Resource("Core, " + SelectedRelativeOperator),
                                                         helper.Resource("Core, " + SelectedRelativeBetweenOperator),
                                                         this.InitTime.Value.ToString("H:mm"),
                                                         helper.Resource("Core, To").ToLower(),
                                                         helper.Resource("Core, " + SelectedRelativeBetweenToOperator),
                                                         this.EndTime.Value.ToString("H:mm"));
                                }
                            }
                        }
                    }
                    return string.Format("<strong>{0}</strong> : <strong>{1}</strong>",
                                         helper.Resource(this.Label),
                                         helper.Resource("Core, " + SelectedRelativeOperator));
            }
            return string.Empty;
        }

        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            this.InitDate = helper.BindNullableDateTime(string.Format(stringValue, Name));
            this.EndDate = helper.BindNullableDateTime(string.Format(stringValueTo, Name));
            this.SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));
            this.SelectedRelativeOperator = string.IsNullOrEmpty(helper.BindText("operator_relative_" + this.Name)) ? OperatorRelativeSearchType.None : (OperatorRelativeSearchType)Enum.Parse(typeof(OperatorRelativeSearchType), helper.BindText("operator_relative_" + this.Name));
            var days = 0;
            if (!string.IsNullOrEmpty(helper.BindText("value_days_" + this.Name)) && int.TryParse(helper.BindText("value_days_" + this.Name), out days))
            {
                days = int.Parse(helper.BindText("value_days_" + this.Name));
            }
            this.SelectedRelativeBetweenOperator = string.IsNullOrEmpty(helper.BindText("operator_between_relative_" + this.Name)) ? OperatorRelativeSearchType.None : (OperatorRelativeSearchType)Enum.Parse(typeof(OperatorRelativeSearchType), helper.BindText("operator_between_relative_" + this.Name));
            this.SelectedRelativeBetweenToOperator = string.IsNullOrEmpty(helper.BindText("operator_between_to_relative_" + this.Name)) ? OperatorRelativeSearchType.None : (OperatorRelativeSearchType)Enum.Parse(typeof(OperatorRelativeSearchType), helper.BindText("operator_between_to_relative_" + this.Name));
            this.InitTime = helper.BindNullableDateTime(string.Format(stringTimeValue, Name));
            this.EndTime = helper.BindNullableDateTime(string.Format(stringTimeValueTo, Name));

            this.Days = days;
            if (this.ModuleName == "Network")
            {
                this.ModuleName = "Core";
            }
        }

        public override void LoadModel(Controller controller)
        {
            operators = new Dictionary<OperatorSearchType, string>
                            {
                                {OperatorSearchType.Greater, controller.Resource("Core, Greater")},
                                {OperatorSearchType.GreaterOrEqual, controller.Resource("Core, GreaterOrEqual")},
                                {OperatorSearchType.LessOrEqual, controller.Resource("Core, LessOrEqual")},
                                {OperatorSearchType.Less, controller.Resource("Core, Less")},
                                {OperatorSearchType.Between,controller.Resource("Core, Between")},
                                {OperatorSearchType.Relative,controller.Resource("Core, Relative")}
                            };

            RelativeOperators = new Dictionary<OperatorRelativeSearchType, string>
                            {
                                //Hoy
                                {OperatorRelativeSearchType.Today,controller.Resource("Core, Today")},
                                //Esta semana
                                {OperatorRelativeSearchType.ThisWeek,controller.Resource("Core, ThisWeek")},
                                //Este mes
                                {OperatorRelativeSearchType.ThisMonth,controller.Resource("Core, ThisMonth")},
                                //Este año
                                {OperatorRelativeSearchType.ThisYear,controller.Resource("Core, ThisYear")},
                                //En
                                //{OperatorRelativeSearchType.In,controller.Resource("Core, In")},
                                //Hace
                                {OperatorRelativeSearchType.DaysAgo,controller.Resource("Core, DaysAgo")},
                                //En menos que
                                //{OperatorRelativeSearchType.InLessThan,controller.Resource("Core, InLessThan")},
                                //En más que
                                //{OperatorRelativeSearchType.InMoreThan,controller.Resource("Core, InMoreThan")},
                                //Hace Menos de
                                {OperatorRelativeSearchType.LessThanDaysAgo,controller.Resource("Core, LessThanDaysAgo")},
                                //Hace Más de
                                {OperatorRelativeSearchType.MoreThanDaysAgo,controller.Resource("Core, MoreThanDaysAgo")},
                                //Entre
                                {OperatorRelativeSearchType.Between,controller.Resource("Core, Between")}
                            };

            RelativeBetweenOperators = new Dictionary<OperatorRelativeSearchType, string>
                            {
                                //Hoy
                                {OperatorRelativeSearchType.Today,controller.Resource("Core, Today")},
                                //Ayer
                                {OperatorRelativeSearchType.Yesterday,controller.Resource("Core, Yesterday")},
                                //Lunes pasado
                                {OperatorRelativeSearchType.LastMonday,controller.Resource("Core, LastMonday")},
                                //Martes pasado
                                {OperatorRelativeSearchType.LastTuesday,controller.Resource("Core, LastTuesday")},
                                //Miercoles pasado
                                {OperatorRelativeSearchType.LastWednesday,controller.Resource("Core, LastWednesday")},
                                //Jueves pasado
                                {OperatorRelativeSearchType.LastThursday,controller.Resource("Core, LastThursday")},
                                //Viernes pasado
                                {OperatorRelativeSearchType.LastFriday,controller.Resource("Core, LastFriday")},
                                //Sabado pasado
                                {OperatorRelativeSearchType.LastSaturday,controller.Resource("Core, LastSaturday")},
                                //Domingo pasado
                                {OperatorRelativeSearchType.LastSunday,controller.Resource("Core, LastSunday")}
                            };

            RelativeBetweenToOperators = new Dictionary<OperatorRelativeSearchType, string>
                            {
                                //Now
                                {OperatorRelativeSearchType.Now,controller.Resource("Core, Now")},
                                //Hoy
                                {OperatorRelativeSearchType.Today,controller.Resource("Core, Today")},
                                //Ayer
                                {OperatorRelativeSearchType.Yesterday,controller.Resource("Core, Yesterday")},
                                //Lunes pasado
                                {OperatorRelativeSearchType.LastMonday,controller.Resource("Core, LastMonday")},
                                //Martes pasado
                                {OperatorRelativeSearchType.LastTuesday,controller.Resource("Core, LastTuesday")},
                                //Miercoles pasado
                                {OperatorRelativeSearchType.LastWednesday,controller.Resource("Core, LastWednesday")},
                                //Jueves pasado
                                {OperatorRelativeSearchType.LastThursday,controller.Resource("Core, LastThursday")},
                                //Viernes pasado
                                {OperatorRelativeSearchType.LastFriday,controller.Resource("Core, LastFriday")},
                                //Sabado pasado
                                {OperatorRelativeSearchType.LastSaturday,controller.Resource("Core, LastSaturday")},
                                //Domingo pasado
                                {OperatorRelativeSearchType.LastSunday,controller.Resource("Core, LastSunday")}
                            };

        }

        public override IDictionary<OperatorSearchType, string> Operators
        {
            get
            {
                return this.operators;
            }
        }

        public IDictionary<OperatorRelativeSearchType, string> RelativeOperators { get; private set; }

        public IDictionary<OperatorRelativeSearchType, string> RelativeBetweenOperators { get; private set; }

        public IDictionary<OperatorRelativeSearchType, string> RelativeBetweenToOperators { get; private set; }

        public OperatorRelativeSearchType SelectedRelativeOperator { get; set; }

        public OperatorRelativeSearchType SelectedRelativeBetweenOperator { get; set; }

        public OperatorRelativeSearchType SelectedRelativeBetweenToOperator { get; set; }

    }
}

