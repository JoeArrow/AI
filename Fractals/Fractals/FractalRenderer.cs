#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>Builds fractal images using all processor cores.</summary>

public class FractalRenderer : IFractalRenderer
{
    public const int BaseIterations = 200;
    public const int MaxIterations = 4000;

    private readonly IPalette _palette;
    private readonly IViewportCalculator _calculator;

    // ----------------------------------------------------
    /// <summary>Creates a renderer.</summary>
    /// <param name="palette">Colors the samples.</param>
    /// <param name="calculator">Maps pixels to the plane.</param>

    public FractalRenderer(IPalette palette, IViewportCalculator calculator)
    {
        ArgumentNullException.ThrowIfNull(palette);
        ArgumentNullException.ThrowIfNull(calculator);

        _palette = palette;
        _calculator = calculator;
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public int IterationsFor(Viewport view)
    {
        var depth = Math.Max(0.0, Math.Log10(3.0 / view.Span));

        return Math.Min(MaxIterations, BaseIterations + (int)(200.0 * depth));
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public int[] Render(IFractalEquation equation, Viewport view, int width, int height, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(equation);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        var limit = IterationsFor(view);
        var retVal = new int[width * height];
        var options = new ParallelOptions { CancellationToken = token };

        Parallel.For(0, height, options, row =>
        {
            for(var column = 0; column < width; column++)
            {
                var point = _calculator.ToPlane(view, column + 0.5, row + 0.5, width, height);
                retVal[row * width + column] = _palette.ColorFor(equation.Evaluate(point.X, point.Y, limit));
            }
        });

        return retVal;
    }
}
