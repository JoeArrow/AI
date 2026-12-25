#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.ComponentModel;
using System.Drawing.Drawing2D;

using AIWorkbench.Core.Network;

namespace AIWorkbench
{
    // ------------------------------------------------
    /// <summary>
    ///     Draws what a small network answers at every point of the unit square, blue for an
    ///     answer near 0 and orange for an answer near 1. The white diagonal is the true dividing
    ///     line of the "first is larger" task: the network should be orange below it, where the
    ///     first number is larger, and blue above it.
    /// </summary>

    public class WeightMapControl : Control
    {
        private const int Cells = 40;
        private static readonly Color _low = Color.SteelBlue;
        private static readonly Color _high = Color.OrangeRed;
        private INeuralNetwork? _network;
        private Bitmap? _picture;

        // ------------------------------------------------
        /// <summary>
        ///     Creates the control.
        /// </summary>

        public WeightMapControl()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets the network to draw. Setting it asks the network again and redraws.
        /// </summary>

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public INeuralNetwork? Network
        {
            get => _network;
            set
            {
                _network = value;

                Rebuild();
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Draws the picture and the dividing line.
        /// </summary>

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if(_picture == null)
            {
                e.Graphics.Clear(SystemColors.Control);

                return;
            }

            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            e.Graphics.DrawImage(_picture, ClientRectangle);

            using var pen = new Pen(Color.White, 2);

            e.Graphics.DrawLine(pen, 0, Height - 1, Width - 1, 0);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Releases the picture.
        /// </summary>

        protected override void Dispose(bool disposing)
        {
            if(disposing)
            {
                _picture?.Dispose();
            }

            base.Dispose(disposing);
        }

        // ------------------------------------------------
        private void Rebuild()
        {
            _picture?.Dispose();
            _picture = null;

            if(_network != null)
            {
                var picture = new Bitmap(Cells, Cells);

                for(var row = 0; row < Cells; row++)
                {
                    for(var column = 0; column < Cells; column++)
                    {
                        var second = 1.0 - (row + 0.5) / Cells;
                        var first = (column + 0.5) / Cells;

                        picture.SetPixel(column, row, Shade(_network.Predict(new[] { first, second })[0]));
                    }
                }

                _picture = picture;
            }

            Invalidate();
        }

        // ------------------------------------------------
        private static Color Shade(double answer)
        {
            var t = Math.Clamp(answer, 0.0, 1.0);

            return Color.FromArgb(
                (int)Math.Round(_low.R + (_high.R - _low.R) * t),
                (int)Math.Round(_low.G + (_high.G - _low.G) * t),
                (int)Math.Round(_low.B + (_high.B - _low.B) * t));
        }
    }
}
