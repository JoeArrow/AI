#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;

namespace AIWorkbench
{
    // ----------------------------------------------------
    /// <summary>
    ///     Draws the predicted close and the actual close for each held-back
    ///     day as two lines, so that the model's misses can be seen.
    /// </summary>

    public class ForecastChartControl : Control
    {
        private static readonly Color ActualColor = Color.FromArgb(60, 60, 60);
        private static readonly Color PredictedColor = Color.FromArgb(0, 0, 200);
        private const int LeftMargin = 56;
        private const int RightMargin = 12;
        private const int TopMargin = 26;
        private const int BottomMargin = 22;
        private IReadOnlyList<ForecastPoint> _points = [];

        // ------------------------------------------------
        /// <summary>
        ///     Creates the chart with nothing to draw.
        /// </summary>

        public ForecastChartControl()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Sets the days to draw, oldest first, and redraws.
        /// </summary>
        /// <param name="points">
        ///     The predicted and actual close for each day.
        /// </param>

        public void SetPoints(IReadOnlyList<ForecastPoint> points)
        {
            _points = points ?? [];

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

            graphics.Clear(BackColor);

            if(_points.Count < 2)
            {
                TextRenderer.DrawText(graphics, "Train a model to see its predicted closes against the actual closes.", Font, ClientRectangle, SystemColors.GrayText, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);

                return;
            }

            var plot = new Rectangle(LeftMargin, TopMargin, Math.Max(10, Width - LeftMargin - RightMargin), Math.Max(10, Height - TopMargin - BottomMargin));
            var low = _points.Min(p => Math.Min(p.Predicted, p.Actual));
            var high = _points.Max(p => Math.Max(p.Predicted, p.Actual));
            var span = high > low ? high - low : 1.0;

            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using(var border = new Pen(Color.Silver))
            {
                graphics.DrawRectangle(border, plot);
            }

            DrawLine(graphics, plot, low, span, p => p.Actual, ActualColor);
            DrawLine(graphics, plot, low, span, p => p.Predicted, PredictedColor);

            TextRenderer.DrawText(graphics, high.ToString("0.00"), Font, new Rectangle(0, plot.Top - 8, LeftMargin - 4, 16), ForeColor, TextFormatFlags.Right);
            TextRenderer.DrawText(graphics, low.ToString("0.00"), Font, new Rectangle(0, plot.Bottom - 8, LeftMargin - 4, 16), ForeColor, TextFormatFlags.Right);
            TextRenderer.DrawText(graphics, _points[0].TargetDate.ToString("yyyy-MM-dd"), Font, new Point(plot.Left, plot.Bottom + 3), ForeColor);
            TextRenderer.DrawText(graphics, _points[^1].TargetDate.ToString("yyyy-MM-dd"), Font, new Rectangle(plot.Right - 100, plot.Bottom + 3, 100, 16), ForeColor, TextFormatFlags.Right);

            DrawLegend(graphics);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Draws one of the two lines.
        /// </summary>

        private void DrawLine(Graphics graphics, Rectangle plot, double low, double span, Func<ForecastPoint, double> value, Color color)
        {
            var last = _points.Count - 1;
            var points = new PointF[_points.Count];

            for(var i = 0; i < points.Length; i++)
            {
                var x = plot.Left + (float)i / last * plot.Width;
                var y = plot.Bottom - (float)((value(_points[i]) - low) / span) * plot.Height;

                points[i] = new PointF(x, y);
            }

            using var pen = new Pen(color, 1.5f);

            graphics.DrawLines(pen, points);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Draws the key naming the two lines.
        /// </summary>

        private void DrawLegend(Graphics graphics)
        {
            using(var actual = new Pen(ActualColor, 2f))
            using(var predicted = new Pen(PredictedColor, 2f))
            {
                graphics.DrawLine(actual, LeftMargin, 12, LeftMargin + 24, 12);
                graphics.DrawLine(predicted, LeftMargin + 110, 12, LeftMargin + 134, 12);
            }

            TextRenderer.DrawText(graphics, "Actual close", Font, new Point(LeftMargin + 28, 4), ForeColor);
            TextRenderer.DrawText(graphics, "Predicted close", Font, new Point(LeftMargin + 138, 4), ForeColor);
        }
    }
}
