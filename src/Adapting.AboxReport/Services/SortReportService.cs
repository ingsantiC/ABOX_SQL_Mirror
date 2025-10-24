namespace Adapting.AboxReport.Services
{
    using System;
    using System.Collections.Generic;
    using Core.Metadata;
    using Domain;
    using System.Linq;
    using Utils;

    public class SortReportService : ISortReportService
    {
        public void Initialize()
        {
        }

        private static string GetOrderColumnType(Field field)
        {
            if (field.Type == "Date" || field.Type == "AdvancedDate")
            {
                return "Date";
            }

            if (field.Code.ToLower() == "aboxreportbasicdata.datecreated" ||
                field.Code.ToLower() == "aboxreportcasefolderbasicdata.datecreated" ||
                field.Code.ToLower() == "aboxreportfolderbasicdata.datecreated" ||

                field.Code.ToLower() == "aboxreportbasicdata.datemodified" ||
                field.Code.ToLower() == "aboxreportcasefolderbasicdata.datemodified" ||
                field.Code.ToLower() == "aboxreportfolderbasicdata.datemodified" ||

                field.Code.ToLower() == "aboxreportbasicdata.workflowstatedate" ||
                field.Code.ToLower() == "aboxreportcasefolderbasicdata.workflowstatedate" ||
                field.Code.ToLower() == "aboxreportfolderbasicdata.workflowstatedate" ||

                field.Code.ToLower() == "aboxreportbasicdata.timeinlaststate" ||
                field.Code.ToLower() == "aboxreportcasefolderbasicdata.timeinlaststate" ||
                field.Code.ToLower() == "aboxreportfolderbasicdata.timeinlaststate")
            {
                return "Date";
            }

            return field.Type;
        }

        public List<ObjectWithProperties> SortReport(AboxReport aboxReport, IEnumerable<ObjectWithProperties> objs)
        {
            IEnumerable<RowOrder> order1 = aboxReport.RowsOrder.Where(x => x.OrderName == "Order1");
            var orderColumn1 = string.Empty;
            var sortType1 = string.Empty;
            var fieldType1 = string.Empty;

            if (order1.Count() > 0)
            {
                RowOrder rowOrder = order1.First();
                orderColumn1 = rowOrder.AboxReportTypeField.Field.Code;
                sortType1 = rowOrder.SortType;

                fieldType1 = GetOrderColumnType(rowOrder.AboxReportTypeField.Field);
                
                orderColumn1 = AboxReportUtil.GetRealCode(orderColumn1);
            }

            IEnumerable<RowOrder> order2 = aboxReport.RowsOrder.Where(x => x.OrderName == "Order2");
            var orderColumn2 = string.Empty;
            var sortType2 = string.Empty;
            var fieldType2 = string.Empty;

            if (order2.Count() > 0)
            {
                RowOrder rowOrder = order2.First();
                orderColumn2 = rowOrder.AboxReportTypeField.Field.Code;
                sortType2 = rowOrder.SortType;

                fieldType2 = GetOrderColumnType(rowOrder.AboxReportTypeField.Field);

                orderColumn2 = AboxReportUtil.GetRealCode(orderColumn2);
            }

            IEnumerable<RowOrder> order3 = aboxReport.RowsOrder.Where(x => x.OrderName == "Order3");
            var orderColumn3 = string.Empty;
            var sortType3 = string.Empty;
            var fieldType3 = string.Empty;

            if (order3.Count() > 0)
            {
                RowOrder rowOrder = order3.First();
                orderColumn3 = rowOrder.AboxReportTypeField.Field.Code;
                sortType3 = rowOrder.SortType;

                fieldType3 = GetOrderColumnType(rowOrder.AboxReportTypeField.Field);

                orderColumn3 = AboxReportUtil.GetRealCode(orderColumn3);
            }

            if (!string.IsNullOrEmpty(orderColumn1))
            {
                if (!string.IsNullOrEmpty(orderColumn2))
                {
                    if (!string.IsNullOrEmpty(orderColumn3))
                    {
                        // ADD
                        if (sortType1 == "ascendant" && sortType2 == "descendant" && sortType3 == "descendant")
                        {
                            // DDD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // DDS
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SSS
                            if (fieldType1 != "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSD
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SDS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SDD
                            if (fieldType1 != "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SSD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            return objs.ToList();
                        }

                        // AAD
                        if (sortType1 == "ascendant" && sortType2 == "ascendant" && sortType3 == "descendant")
                        {
                            // DDD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // DDS
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SSS
                            if (fieldType1 != "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSD
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SDS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SDD
                            if (fieldType1 != "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SSD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            return objs.ToList();
                        }

                        // AAA
                        if (sortType1 == "ascendant" && sortType2 == "ascendant" && sortType3 == "ascendant")
                        {
                            // DDD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // DDS
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SSS
                            if (fieldType1 != "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSD
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SDS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SDD
                            if (fieldType1 != "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SSD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            return objs.ToList();
                        }

                        // DAA
                        if (sortType1 == "descendant" && sortType2 == "ascendant" && sortType3 == "ascendant")
                        {
                            // DDD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // DDS
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SSS
                            if (fieldType1 != "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSD
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SDS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SDD
                            if (fieldType1 != "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SSD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            return objs.ToList();
                        }

                        // DDA
                        if (sortType1 == "descendant" && sortType2 == "descendant" && sortType3 == "ascendant")
                        {
                            // DDD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // DDS
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SSS
                            if (fieldType1 != "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSD
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SDS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SDD
                            if (fieldType1 != "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SSD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            return objs.ToList();
                        }

                        // DDD
                        if (sortType1 == "descendant" && sortType2 == "descendant" && sortType3 == "descendant")
                        {
                            // DDD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // DDS
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SSS
                            if (fieldType1 != "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSD
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SDS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SDD
                            if (fieldType1 != "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SSD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            return objs.ToList();
                        }

                        // ADA
                        if (sortType1 == "ascendant" && sortType2 == "descendant" && sortType3 == "ascendant")
                        {
                            // DDD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // DDS
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SSS
                            if (fieldType1 != "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSD
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SDS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SDD
                            if (fieldType1 != "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SSD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            return objs.ToList();
                        }

                        // DAD
                        if (sortType1 == "descendant" && sortType2 == "ascendant" && sortType3 == "descendant")
                        {
                            // DDD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // DDS
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SSS
                            if (fieldType1 != "Date" && fieldType2 != "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // DSD
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SDS
                            if (fieldType1 == "Date" && fieldType2 != "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn3).Value);
                            }

                            // SDD
                            if (fieldType1 != "Date" && fieldType2 == "Date" && fieldType3 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            // SSD
                            if (fieldType1 == "Date" && fieldType2 == "Date" && fieldType3 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn3).Value));
                            }

                            return objs.ToList();
                        }
                    }
                    else
                    {
                        //AA
                        if (sortType1 == "ascendant" && sortType2 == "ascendant")
                        {
                            if (fieldType1 == "Date" && fieldType2 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value));
                            }

                            if (fieldType1 == "Date" && fieldType2 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value);
                            }

                            if (fieldType1 != "Date" && fieldType2 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value));
                            }

                            if (fieldType1 != "Date" && fieldType2 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value);
                            }

                            return objs.ToList();
                        }

                        //AD
                        if (sortType1 == "ascendant" && sortType2 == "descendant")
                        {
                            if (fieldType1 == "Date" && fieldType2 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value));
                            }

                            if (fieldType1 == "Date" && fieldType2 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value);
                            }

                            if (fieldType1 != "Date" && fieldType2 == "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value));
                            }

                            if (fieldType1 != "Date" && fieldType2 != "Date")
                            {
                                objs = objs
                                .OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value);
                            }

                            return objs.ToList();
                        }

                        //DA
                        if (sortType1 == "descendant" && sortType2 == "ascendant")
                        {
                            if (fieldType1 == "Date" && fieldType2 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value));
                            }

                            if (fieldType1 == "Date" && fieldType2 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value);
                            }

                            if (fieldType1 != "Date" && fieldType2 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value));
                            }

                            if (fieldType1 != "Date" && fieldType2 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenBy(x => x.Properties.First(y => y.Key == orderColumn2).Value);
                            }

                            return objs.ToList();
                        }

                        //DD
                        if (sortType1 == "descendant" && sortType2 == "descendant")
                        {
                            if (fieldType1 == "Date" && fieldType2 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value));
                            }

                            if (fieldType1 == "Date" && fieldType2 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value))
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value);
                            }

                            if (fieldType1 != "Date" && fieldType2 == "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn2).Value));
                            }

                            if (fieldType1 != "Date" && fieldType2 != "Date")
                            {
                                objs = objs
                                .OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value)
                                .ThenByDescending(x => x.Properties.First(y => y.Key == orderColumn2).Value);
                            }

                            return objs.ToList();
                        }
                    }
                }
                else
                {
                    //A
                    if (sortType1 == "ascendant")
                    {
                        if (fieldType1 == "Date")
                        {
                            objs = objs.OrderBy(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value));
                        }
                        else
                        {
                            objs = objs.OrderBy(x => x.Properties.First(y => y.Key == orderColumn1).Value);
                        }

                        return objs.ToList();
                    }

                    //D
                    if (sortType1 == "descendant")
                    {
                        if (fieldType1 == "Date")
                        {
                            objs = objs.OrderByDescending(x => DateTime.Parse(x.Properties.First(y => y.Key == orderColumn1).Value));
                        }
                        else
                        {
                            objs = objs.OrderByDescending(x => x.Properties.First(y => y.Key == orderColumn1).Value);
                        }

                        return objs.ToList();
                    }
                }
            }

            return objs.ToList();
        }
    }
}