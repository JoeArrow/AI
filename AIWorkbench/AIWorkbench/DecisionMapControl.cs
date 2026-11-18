#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.ComponentModel;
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
        private int _hoverIndex = -1;
        private Bitmap? _background;
        private readonly ToolTip _toolTip = new ToolTip();
        private readonly IPointDescriber _describer = new PointDescriber();
        private IReadOnlyList<DescribedLine> _lines = [];
        private const TextFormatFlags ToolTipTextFlags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.Top;
        private static readonly Color _goodColor = Color.FromArgb(0, 0, 200);
        private static readonly Color _badColor = Color.FromArgb(200, 0, 0);
        private const int Cells = 50;
        private const int PointRadius = 5;
        private const int ToolTipMargin = 4;
        private IPointExperiment? _experiment;
        private static readonly Color[] _colors = [Color.SteelBlue, Color.OrangeRed, Color.SeaGreen];

        // ------------------------------------------------
        /// <summary>
        ///     Occurs when the user clicks the map.
        /// </summary>

        public event EventHandler<PointClickedEventArgs>? PointClicked;

        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets the names of the categories, in output order,
        ///     as shown in the hover text.
        /// </summary>

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IReadOnlyList<string> ClassNames { get; set; } = ["A", "B", "C"];

        // ------------------------------------------------
        /// <summary>
        ///     Creates the control.
        /// </summary>

        public DecisionMapControl()
        {
            ResizeRedraw = true;

            _toolTip.OwnerDraw = true;
            _toolTip.Popup += OnToolTipPopup;
            _toolTip.Draw += OnToolTipDraw;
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

            HideToolTip();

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
        ///     Shows the details of the taught point under the mouse, if any.
        /// </summary>

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            var index = FindPointAt(e.X, e.Y);

            if(index == _hoverIndex)
            {
                return;
            }

            if(index < 0)
            {
                HideToolTip();

                return;
            }

            _hoverIndex = index;

            var sample = _experiment!.Samples[index];

            _lines = _describer.DescribeLines(sample, _experiment.Network, ClassNames);

            _toolTip.Show(string.Join(Environment.NewLine, _lines.Select(l => l.Text)), this, e.X + 16, e.Y + 16);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Hides the hover text when the mouse leaves the map.
        /// </summary>

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            HideToolTip();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Releases the cached background and the hover text.
        /// </summary>

        protected override void Dispose(bool disposing)
        {
            if(disposing)
            {
                _toolTip.Dispose();
                _background?.Dispose();
            }

            base.Dispose(disposing);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Finds the taught point drawn under a screen position.
        ///     The nearest dot wins when dots overlap.
        /// </summary>
        /// <returns>
        ///     The index of the point, or -1 when none is there.
        /// </returns>

        private int FindPointAt(int screenX, int screenY)
        {
            var retVal = -1;
            var nearest = (PointRadius + 3.0) * (PointRadius + 3.0);

            if(_experiment == null)
            {
                return retVal;
            }

            for(var i = 0; i < _experiment.Samples.Count; i++)
            {
                var inputs = _experiment.Samples[i].Inputs;
                var dx = (inputs[0] + 1.0) / 2.0 * ClientSize.Width - screenX;
                var dy = (1.0 - inputs[1]) / 2.0 * ClientSize.Height - screenY;
                var distance = dx * dx + dy * dy;

                if(distance <= nearest)
                {
                    nearest = distance;
                    retVal = i;
                }
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Works out how big the hover text needs to be.
        /// </summary>

        private void OnToolTipPopup(object? sender, PopupEventArgs e)
        {
            var width = 0;
            var height = 0;

            foreach(var line in _lines)
            {
                using var font = FontFor(line, Font);

                var size = TextRenderer.MeasureText(line.Text, font, Size.Empty, ToolTipTextFlags);

                width = Math.Max(width, size.Width);
                height += size.Height;
            }

            e.ToolTipSize = new Size(width + 2 * ToolTipMargin, height + 2 * ToolTipMargin);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Draws the hover text one line at a time, so the line that says
        ///     whether the model is right or wrong has its own colour.
        /// </summary>

        private void OnToolTipDraw(object? sender, DrawToolTipEventArgs e)
        {
            e.DrawBackground();
            e.DrawBorder();

            var top = ToolTipMargin;

            foreach(var line in _lines)
            {
                using var font = FontFor(line, Font);

                var size = TextRenderer.MeasureText(e.Graphics, line.Text, font, Size.Empty, ToolTipTextFlags);

                TextRenderer.DrawText(e.Graphics, line.Text, font, new Point(ToolTipMargin, top), ColorFor(line), ToolTipTextFlags);

                top += size.Height;
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Blue for a model that is right, red for one that is wrong, and
        ///     the usual tooltip colour for every other line.
        /// </summary>

        private static Color ColorFor(DescribedLine line)
        {
            return line.Tone switch
            {
                LineTone.Good => _goodColor,
                LineTone.Bad => _badColor,
                _ => SystemColors.InfoText
            };
        }

        // ------------------------------------------------
        /// <summary>
        ///     The verdict line is bold; the others use the control's font.
        ///     The caller disposes the font.
        /// </summary>

        private static Font FontFor(DescribedLine line, Font baseFont)
        {
            return new Font(baseFont, line.Tone == LineTone.Normal ? FontStyle.Regular : FontStyle.Bold);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Hides the hover text and forgets which point it was for.
        /// </summary>

        private void HideToolTip()
        {
            _hoverIndex = -1;

            _toolTip.Hide(this);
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
