#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace AIWorkbench
{
    // ------------------------------------------------
    /// <summary>
    ///     Draws a simple line chart of error, where lower is better. The error scale starts at zero.
    /// </summary>

    public class OptimizerChartControl : Control
    {
        private const int LeftMargin = 56;
        private const int TopMargin = 34;
        private const int RightMargin = 14;
        private const int BottomMargin = 34;
        private const int TickCount = 5;
        private IReadOnlyList<ChartSeries> _series = Array.Empty<ChartSeries>();
        private string _title = "";
        private string _xLabel = "";
        private int _firstX;

        // ------------------------------------------------
        /// <summary>
        ///     Creates the control.
        /// </summary>

        public OptimizerChartControl()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets whether the key to the lines sits in the lower right corner of the plot instead of
        ///     the upper right. Use it when the lines run high on the right.
        /// </summary>

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool LegendAtBottom { get; set; }

        // ------------------------------------------------
        /// <summary>
        ///     Shows these lines, replacing any that were shown, along with the heading, the label
        ///     under the bottom of the chart, and the number that the first point stands for.
        /// </summary>
        /// <param name="title">
        ///     The heading.
        /// </param>
        /// <param name="xLabel">
        ///     The label under the bottom of the chart.
        /// </param>
        /// <param name="firstX">
        ///     The number the first point stands for, such as 0 for the start or 1 for the first generation.
        /// </param>
        /// <param name="series">
        ///     The lines.
        /// </param>

        public void Show(string title, string xLabel, int firstX, IReadOnlyList<ChartSeries> series)
        {
            ArgumentNullException.ThrowIfNull(title);
            ArgumentNullException.ThrowIfNull(xLabel);
            ArgumentNullException.ThrowIfNull(series);

            _title = title;
            _xLabel = xLabel;
            _firstX = firstX;
            _series = series;

            Invalidate();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Draws the chart.
        /// </summary>

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var graphics = e.Graphics;

            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using var bold = new Font(Font, FontStyle.Bold);

            graphics.DrawString(_title, bold, Brushes.Black, 6, 6);

            var plot = new Rectangle(LeftMargin, TopMargin, Width - LeftMargin - RightMargin, Height - TopMargin - BottomMargin);

            if(plot.Width < 40 || plot.Height < 40)
            {
                return;
            }

            var points = _series.Count == 0 ? 0 : _series.Max(series => series.Values.Count);
            var top = NiceTop(_series.Count == 0 ? 1.0 : _series.Max(series => series.Values.Count == 0 ? 0.0 : series.Values.Max()));

            using var grid = new Pen(Color.Gainsboro);

            for(var tick = 0; tick <= TickCount; tick++)
            {
                var y = plot.Bottom - plot.Height * tick / TickCount;

                graphics.DrawLine(grid, plot.Left, y, plot.Right, y);
                graphics.DrawString((top * tick / TickCount).ToString("0.00"), Font, Brushes.DimGray, 6, y - 7);
            }

            graphics.DrawRectangle(Pens.Gray, plot);

            if(points >= 2)
            {
                for(var tick = 0; tick <= 4; tick++)
                {
                    var index = (int)Math.Round((points - 1) * tick / 4.0);
                    var x = plot.Left + plot.Width * index / (float)(points - 1);

                    graphics.DrawString((_firstX + index).ToString(), Font, Brushes.DimGray, x - 8, plot.Bottom + 3);
                }
            }

            graphics.DrawString(_xLabel, Font, Brushes.DimGray, plot.Left + plot.Width / 2 - 40, plot.Bottom + 17);

            var legendY = LegendAtBottom ? plot.Bottom - 8 - 16 * _series.Count : plot.Top + 6;

            foreach(var series in _series)
            {
                using var pen = new Pen(series.Color, 2) { DashStyle = series.Dashed ? DashStyle.Dash : DashStyle.Solid };

                if(series.Values.Count >= 2)
                {
                    var line = new PointF[series.Values.Count];

                    for(var i = 0; i < line.Length; i++)
                    {
                        var x = plot.Left + plot.Width * i / (float)(points - 1);
                        var y = plot.Bottom - (float)(plot.Height * Math.Min(series.Values[i], top) / top);

                        line[i] = new PointF(x, y);
                    }

                    graphics.DrawLines(pen, line);
                }

                graphics.DrawLine(pen, plot.Right - 170, legendY + 7, plot.Right - 146, legendY + 7);
                graphics.DrawString(series.Name, Font, Brushes.Black, plot.Right - 142, legendY);

                legendY += 16;
            }
        }

        // ------------------------------------------------
        private static double NiceTop(double largest)
        {
            if(largest <= 0.0)
            {
                return 1.0;
            }

            var step = Math.Pow(10.0, Math.Floor(Math.Log10(largest)));
            var scaled = largest / step;
            var nice = scaled <= 1.0 ? 1.0 : scaled <= 2.0 ? 2.0 : scaled <= 5.0 ? 5.0 : 10.0;

            return nice * step;
        }
    }
}
