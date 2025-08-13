using ChartJs.Blazor.ChartJS.BarChart;
using ChartJs.Blazor.ChartJS.BarChart.Axes;
using ChartJs.Blazor.ChartJS.Common.Axes;
using ChartJs.Blazor.ChartJS.Common.Axes.Ticks;
using ChartJs.Blazor.ChartJS.Common.Enums;
using ChartJs.Blazor.ChartJS.Common.Handlers;
using ChartJs.Blazor.ChartJS.Common.Properties;
using ChartJs.Blazor.ChartJS.Common.Time;
using ChartJs.Blazor.ChartJS.LineChart;
using ChartJs.Blazor.ChartJS.PieChart;
using ChartJs.Blazor.ChartJS.PolarAreaChart;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MoltenCore.Web.UI
{
    public static class ChartHelpers
    {
        public class CountGroupModel
        {
            public string Title { get; set; }
            public List<CountGroupDataItem> DataSets { get; set; } = new List<CountGroupDataItem>();

            public class CountGroupDataItem
            {
                public string Name { get; set; }
                public double Count { get; set; }
            }
        }

        public class XYDateTimeModel
        {
            public string Title { get; set; }
            public List<XYDateTimeDataGroup> DataSets { get; set; } = new List<XYDateTimeDataGroup>();

            public class XYDateTimeDataGroup
            {
                public string Name { get; set; }
                public List<XYDateTimeDataPoint> Items { get; set; } = new List<XYDateTimeDataPoint>();
            }

            public class XYDateTimeDataPoint
            {
                public DateTime Date { get; set; }
                public double Count { get; set; }
            }
        }

        public static List<string> Colors = new List<string>() {
                      "#926dde",
                          "#57c7d4",
                        "#f96197",
                            "#fdd501",
            "#33cabb",
                  "#f2a654",
              "#46be8a",
                    "#f96868",
                "#48b0f7",
                              "#8d6658",
                                "#bcfa5f",
                                "#fabc5f"
        };

        public static List<string> TransarentColours => Colors.Select(s => s + "CC").ToList();

        public static BarConfig MakeStackedBar(XYDateTimeModel pie)
        {
           var _config = new BarConfig
            {
                Options = new BarOptions
                {
                    Legend = new Legend()
                    {
                         Position = Position.Bottom,
                        Labels = new LegendLabelConfiguration()
                        {
                            BoxWidth = 10,
                            FontSize = 11
                        }
                    },
                    Title = new OptionsTitle
                    {
                        Display = false
                    },
                    Scales = new BarScales
                    {
                        XAxes = new List<CartesianAxis>
                    {
                        new BarCategoryAxis
                        {
                            BarThickness = BarThickness.Flex,
                            Stacked = true,
                             
                        }
                    }
                    },
                    Responsive = true
                }
            };

            _config.Data.Labels.AddRange(pie.DataSets.SelectMany(s => s.Items).Select(s => s.Date).Distinct().OrderBy(o => o).Select(s => s.ToString("dd/MM/yyyy")));

            int i = 0;
            foreach (var set in pie.DataSets.OrderBy(o => o.Items.Sum(o => o.Count)))
            {
                var barSet1 = new BarDataset<object>
                {
                    Label = set.Name,
                    BackgroundColor = Colors[i],
                    BorderWidth = 1,
                    HoverBackgroundColor = "#465161",
                    HoverBorderColor = "#465161",
                    HoverBorderWidth = 1,
                    BorderColor = "#ffffff",
                };

                barSet1.AddRange(set.Items.Select(s => (object)s.Count));
                _config.Data.Datasets.Add(barSet1);
                i++;
            }

           return _config;
        }
        public static BarConfig MakeBarHorizontal(XYDateTimeModel pie)
        {
            var _config = new BarConfig(ChartType.Bar)
            {
                Options = new BarOptions
                {
                    Legend = new Legend()
                    {
                        Display = true,
                        Position = Position.Bottom,
                        Labels = new LegendLabelConfiguration()
                        {
                            BoxWidth = 10,
                            FontSize = 11
                        }
                    },
                    Title = new OptionsTitle
                    {
                        Display = false,
                    },
                    Scales = new BarScales
                    {
                        XAxes = new List<CartesianAxis>
                    {
                        new BarCategoryAxis
                        {
                            BarPercentage = 0.5,
                            BarThickness = BarThickness.Flex,
                             Position = Position.Left
                        }
                    },
                        YAxes = new List<CartesianAxis>
                    {
                        new BarLinearCartesianAxis
                        {
                            Ticks = new LinearCartesianTicks
                            {
                                BeginAtZero = true
                            }
                        }
                    }
                    }
                }
            };

            _config.Data.Labels.AddRange(pie.DataSets.SelectMany(s => s.Items).Select(s => s.Date).Distinct().OrderBy(o => o).Select(s => s.ToString("dd/MM/yyyy")));

            int i = 0;
            foreach (var set in pie.DataSets.OrderBy(o => o.Items.Sum(o => o.Count)))
            {
                var barSet1 = new BarDataset<object>
                {
                    Label = set.Name,
                    BackgroundColor = Colors[i],
                    BorderWidth = 1,
                    HoverBackgroundColor = Colors[i],
                    HoverBorderColor = "#465161",
                    HoverBorderWidth = 1,
                    BorderColor = Colors[i],
                };

                barSet1.AddRange(set.Items.Select(s => (object)s.Count));
                _config.Data.Datasets.Add(barSet1);
                i++;
            }

            return _config;
        }
        public static BarConfig MakeBar(XYDateTimeModel pie)
        {
            var _config = new BarConfig
            {
                Options = new BarOptions
                {
                    Legend = new Legend()
                    {
                        Display = true,
                        Position = Position.Bottom,
                        Labels = new LegendLabelConfiguration()
                        {
                            BoxWidth = 10,
                            FontSize = 11
                        }
                    },
                    Title = new OptionsTitle
                    {
                        Display = false,
                    },
                    Scales = new BarScales
                    {
                        XAxes = new List<CartesianAxis>
                    {
                        new BarCategoryAxis
                        {
                            BarPercentage = 0.5,
                            BarThickness = BarThickness.Flex,

                        }
                    },
                        YAxes = new List<CartesianAxis>
                    {
                        new BarLinearCartesianAxis
                        {
                            Ticks = new LinearCartesianTicks
                            {
                                BeginAtZero = true
                            }
                        }
                    }
                    }
                }
            };

            _config.Data.Labels.AddRange(pie.DataSets.SelectMany(s => s.Items).Select(s => s.Date).Distinct().OrderBy(o => o).Select(s => s.ToString("dd/MM/yyyy")));

            int i = 0;
            foreach (var set in pie.DataSets.OrderBy(o => o.Items.Sum(o => o.Count)))
            {
                var barSet1 = new BarDataset<object>
                {
                    Label = set.Name,
                    BackgroundColor = Colors[i],
                    BorderWidth = 1,
                    HoverBackgroundColor = Colors[i],
                    HoverBorderColor = "#465161",
                    HoverBorderWidth = 1,
                    BorderColor = Colors[i],
                };

                barSet1.AddRange(set.Items.Select(s => (object)s.Count));
                _config.Data.Datasets.Add(barSet1);
                i++;
            }

            return _config;
        }
        public static BarConfig MakeBarHorizontal(CountGroupModel pie)
        {
            var _barChartConfig = new BarConfig(ChartType.HorizontalBar)
            {
                Options = new BarOptions
                {
                    Legend = new Legend()
                    {
                        Display = false
                    },
                    Title = new OptionsTitle
                    {
                        Display = false,
                        Text = pie.Title
                    },
                    Scales = new BarScales
                    {
                        XAxes = new List<CartesianAxis>
                    {
                        new BarCategoryAxis
                        {
                            BarPercentage = 0.5,
                            BarThickness = BarThickness.Flex,

                        }
                    },
                        YAxes = new List<CartesianAxis>
                    {
                        new BarLinearCartesianAxis
                        {
                            Ticks = new LinearCartesianTicks
                            {
                                BeginAtZero = true
                            }
                        }
                    }
                    }
                }
            };

            _barChartConfig.Data.Labels.AddRange(pie.DataSets.OrderBy(o => o.Name).Select(s => s.Name));

            var _barDataSet = new BarDataset<object>
            {
                BackgroundColor = Colors.ToArray(),
                BorderWidth = 0,
                HoverBackgroundColor = "#465161",
                HoverBorderColor = "#465161",
                HoverBorderWidth = 1,
                BorderColor = "#ffffff",
            };

            _barDataSet.AddRange(pie.DataSets.OrderBy(o => o.Name).Select(s => (object)s.Count));
            _barChartConfig.Data.Datasets.Add(_barDataSet);
            return _barChartConfig;
        }
        public static BarConfig MakeBar(CountGroupModel pie)
        {
            var _barChartConfig = new BarConfig
            {
                Options = new BarOptions
                {
                    Legend = new Legend() { 
                         Display = false
                    },
                    Title = new OptionsTitle
                    {
                        Display = false,
                        Text = pie.Title
                    },
                    Scales = new BarScales
                    {
                        XAxes = new List<CartesianAxis>
                    {
                        new BarCategoryAxis
                        {
                            BarPercentage = 0.5,
                            BarThickness = BarThickness.Flex,
                            
                        }
                    },
                        YAxes = new List<CartesianAxis>
                    {
                        new BarLinearCartesianAxis
                        {
                            Ticks = new LinearCartesianTicks
                            {
                                BeginAtZero = true
                            }
                        }
                    }
                    }
                }
            };

            _barChartConfig.Data.Labels.AddRange(pie.DataSets.OrderBy(o => o.Name).Select(s => s.Name));

            var _barDataSet = new BarDataset<object>
            {
                BackgroundColor = Colors.ToArray(),
                BorderWidth = 0,
                HoverBackgroundColor = "#465161",
                HoverBorderColor = "#465161",
                HoverBorderWidth = 1,
                BorderColor = "#ffffff",
            };

            _barDataSet.AddRange(pie.DataSets.OrderBy(o => o.Name).Select(s => (object)s.Count));
            _barChartConfig.Data.Datasets.Add(_barDataSet);
            return _barChartConfig;
        }

        public static PolarAreaConfig MakePolar(CountGroupModel pie)
        {
           var _config = new PolarAreaConfig
            {
                Options = new PolarAreaOptions
                {
                    Legend = new Legend
                    {
                        Position = ChartJs.Blazor.ChartJS.Common.Enums.Position.Bottom,
                        Labels = new LegendLabelConfiguration()
                        {
                            BoxWidth = 10,
                            FontSize = 11
                        }
                    },
                    Title = new OptionsTitle
                    {
                        Display = false,
                        Text = pie.Title
                    },
                    Responsive = true,
                    Animation = new ArcAnimation
                    {
                        AnimateRotate = true,
                        AnimateScale = true
                    }
                }
            };

            _config.Data.Labels.AddRange(pie.DataSets.OrderBy(o => o.Name).Select(s => s.Name));

            PolarAreaDataset polarAreaSet = new PolarAreaDataset
            {
                BackgroundColor = TransarentColours.ToArray(),
                BorderWidth = 0,
                HoverBackgroundColor = "#000000",
                HoverBorderColor = "#000000",
                HoverBorderWidth = 1,
                BorderColor = "#ffffff",
            };

            polarAreaSet.Data.AddRange(pie.DataSets.OrderBy(o => o.Name).Select(s => s.Count));
            _config.Data.Datasets.Add(polarAreaSet);
            return _config;
        }

        public static PieConfig MakeDoughnut(CountGroupModel pie)
        {
            var ret = BakePie(pie);
            ret.Options.CutoutPercentage = 50;
            return ret;
        }
        public static PieConfig BakePie(CountGroupModel pie)
        {
            var _config = new PieConfig
            {
                Options = new PieOptions
                {
                     
                    Title = new OptionsTitle
                    {
                        Display = false,
                        Text = pie.Title
                    },
                    Responsive = true,
                    Animation = new ArcAnimation
                    {
                        AnimateRotate = true,
                        AnimateScale = true
                    },
                    Legend = new Legend
                    {
                          Position = ChartJs.Blazor.ChartJS.Common.Enums.Position.Bottom,
                          Labels = new LegendLabelConfiguration()
                          {
                               BoxWidth = 10,
                               FontSize = 11
                          }
                    }
                }
            };
            _config.Data.Labels.AddRange(pie.DataSets.OrderBy(o => o.Name).Select(s => s.Name));

            var pieSet = new PieDataset
            {
                BackgroundColor = Colors.ToArray(),
                BorderWidth = 0,
                HoverBackgroundColor = "#465161",
                HoverBorderColor = "#465161",
                HoverBorderWidth = 1,
                BorderColor = "#ffffff",
            };
            pieSet.Data.AddRange(pie.DataSets.OrderBy(o => o.Name).Select(s => s.Count));
            _config.Data.Datasets.Add(pieSet);
            return _config;
        }

        public static LineConfig DateAndCountChart(XYDateTimeModel line)
        {
           var _lineConfig = new LineConfig
           {
               Options = new LineOptions
               {
                   Responsive = true,
                   Title = new OptionsTitle
                   {
                       Display = false,
                   },
                   Legend = new Legend
                   {
                       Position = Position.Bottom,
                       Labels = new LegendLabelConfiguration()
                       {
                           BoxWidth = 10,
                           FontSize = 11
                       }
                   },
                   Tooltips = new Tooltips
                   {
                       Mode = InteractionMode.Nearest,
                       Intersect = false
                   },
                   Scales = new Scales
                   {
                       xAxes = new List<CartesianAxis>
                    {
                        new TimeAxis
                        {
                            Distribution = TimeDistribution.Linear,
                            Ticks = new TimeTicks
                            {
                                Source = TickSource.Data
                            },
                            Time = new TimeOptions
                            {
                                Unit = TimeMeasurement.Day,
                                Round = TimeMeasurement.Day,
                                TooltipFormat = "DD.MM.YYYY",
                                DisplayFormats = TimeDisplayFormats.DE_CH
                            },
                            ScaleLabel = new ScaleLabel
                            {
                                LabelString = "Date"
                            }
                        }
                    },
                 
                       yAxes = new List<CartesianAxis>
                    {
                        new LinearCartesianAxis
                        {
                            ScaleLabel = new ScaleLabel
                            {
                                LabelString = "Count"
                            },
                            Ticks = new  ChartJs.Blazor.ChartJS.Common.Axes.Ticks.LinearCartesianTicks(){ 
                                 BeginAtZero = true
                            }
                        }
                    }
                   },
                   Hover = new LineOptionsHover
                   {
                       Intersect = true,
                       Mode = InteractionMode.Y
                   }
               }
           };


            foreach(var group in line.DataSets)
            {
                var _set = new LineDataset<TimeTuple<double>>
                {
                    BackgroundColor = Colors[line.DataSets.IndexOf(group)],
                    BorderColor = Colors[line.DataSets.IndexOf(group)],
                    Label = group.Name,
                    Fill = false,
                    PointBackgroundColor = Colors[line.DataSets.IndexOf(group)],
                    BorderWidth = 3,
                    PointRadius = 6,
                     BorderDash = new int[] { 12, 8 },
                     BorderCapStyle = BorderCapStyle.Round,
                    PointBorderWidth = 0,
                    SteppedLine = SteppedLine.False,
                };
                _set.AddRange(group.Items.Select(p => new TimeTuple<double>(new Moment(p.Date), p.Count)));
                _lineConfig.Data.Datasets.Add(_set);
            }

            return _lineConfig;
        }
    }
}
