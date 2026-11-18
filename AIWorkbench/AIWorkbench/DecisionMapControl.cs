#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Drawing.Drawing2D;

using AIWorkbench.Core.Experiments;

namespace AIWorkbench
{
    // ----------------------------------------------------
    /// <summary>
    ///     Draws what the network currently believes about every point on
    ///     the plane. Each patch of colour is the category the network would
    ///     choose there; stronger colour means a stronger answer. The points
    ///     it has been taught are drawn on top, and a point the network now
    ///     gets wrong has a thick magenta ring.
    /// </summary>

    public class DecisionMapControl : Control
    {
        private Bitmap? _background;
        private const int Cells = 50;
        private const int PointRadius = 5;
        private IPointExperiment? _experiment;
        private static readonly Color[] _colors = [Color.SteelBlue, Color.OrangeRed, Color.SeaGreen];

        // ------------------------------------------------
        /// <summary>
        ///     Occurs when the user clicks the map.
        /// </summary>

        public event EventHandler<PointClickedEventArgs>? PointClicked;

        // ------------------------------------------------
        /// <summary>
        ///     Creates the control.
        /// </summary>

        public DecisionMapControl()
        {
            ResizeRedraw = true;
            DoubleBuffered = true;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Starts showing an experiment.
        /// </summary>
        /// <param name="experiment">
        ///     The experiment to show.
        /// </param>

        public void ShowExperiment(IPointExperiment experiment)
        {
            ArgumentNullException.ThrowIfNull(experiment);

            _experiment = experiment;

            Rebuild();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Asks the network again what it believes everywhere and redraws.
        ///     Call this only while the network is not being trained on
        ///     another thread.
        /// </summary>

        public void Rebuild()
        {
            if(_experiment == null)
            {
                return;
            }

            var background = new Bitmap(Cells, Cells);

            for(var row = 0; row < Cells; row++)
            {
                for(var column = 0; column < Cells; column++)
                {
                    var y = 1.0 - (row + 0.5) / Cells * 2.0;
                    var x = (column + 0.5) / Cells * 2.0 - 1.0;

                    background.SetPixel(column, row, Shade(_experiment.Network.Predict(new[] { x, y })));
                }
            }

            _background?.Dispose();
            _background = background;

            Invalidate();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Draws the background and the taught points.
        /// </summary>

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if(_background == null || _experiment == null)
            {
                e.Graphics.Clear(BackColor);

                return;
            }

            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            e.Graphics.DrawImage(_background, 0, 0, ClientSize.Width, ClientSize.Height);

            foreach(var sample in _experiment.Samples)
            {
                DrawPoint(e.Graphics, sample.Inputs, ClassOf(sample.Targets));
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Reports where the user clicked, as a point on the plane.
        /// </summary>

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            var x = e.X * 2.0 / ClientSize.Width - 1.0;
            var y = 1.0 - e.Y * 2.0 / ClientSize.Height;

            PointClicked?.Invoke(this, new PointClickedEventArgs(x, y));
        }

        // ------------------------------------------------
        /// <summary>
        ///     Releases the cached background.
        /// </summary>

        protected override void Dispose(bool disposing)
        {
            if(disposing)
            {
                _background?.Dispose();
            }

            base.Dispose(disposing);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Draws one taught point, ringed in magenta when the network
        ///     currently chooses a different category for it.
        /// </summary>

        private void DrawPoint(Graphics graphics, double[] inputs, int correctClass)
        {
            var left = (float)((inputs[0] + 1.0) / 2.0 * ClientSize.Width - PointRadius);
            var top = (float)((1.0 - inputs[1]) / 2.0 * ClientSize.Height - PointRadius);
            var isWrong = _experiment!.Network.Classify(inputs) != correctClass;

            using var brush = new SolidBrush(_colors[correctClass % _colors.Length]);
            using var pen = new Pen(isWrong ? Color.Magenta : Color.Black, isWrong ? 3 : 1);

            graphics.FillEllipse(brush, left, top, PointRadius * 2, PointRadius * 2);
            graphics.DrawEllipse(pen, left, top, PointRadius * 2, PointRadius * 2);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Picks the colour for the category a network chose,
        ///     paler when its answer is weaker.
        /// </summary>

        private static Color Shade(double[] outputs)
        {
            var best = ClassOf(outputs);
            var strength = 0.3 + 0.45 * Math.Clamp(outputs[best], 0.0, 1.0);
            var color = _colors[best % _colors.Length];

            return Color.FromArgb(Blend(color.R, strength), Blend(color.G, strength), Blend(color.B, strength));
        }

        // ------------------------------------------------
        /// <summary>
        ///     Mixes one colour channel with white.
        /// </summary>

        private static int Blend(int channel, double strength)
        {
            return (int)(255 - (255 - channel) * strength);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Returns the index of the largest value.
        /// </summary>

        private static int ClassOf(double[] values)
        {
            var retVal = 0;

            for(var i = 1; i < values.Length; i++)
            {
                if(values[i] > values[retVal])
                {
                    retVal = i;
                }
            }

            return retVal;
        }
    }
}
