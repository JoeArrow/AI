#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>Newton's method applied to z³ - 1, colored by the root reached.</summary>

public class NewtonEquation : IFractalEquation
{
    private const double ToleranceSquared = 1e-12;

    private static readonly double[] RootX = [1.0, -0.5,                -0.5];
    private static readonly double[] RootY = [0.0,  0.8660254037844386, -0.8660254037844386];

    // ----------------------------------------------------
    /// <inheritdoc />

    public string Name => "Newton";

    // ----------------------------------------------------
    /// <inheritdoc />

    public string Formula => "z = z - (z³ - 1) / 3z²";

    // ----------------------------------------------------
    /// <inheritdoc />

    public Viewport Home => new(0.0, 0.0, 3.0);

    // ----------------------------------------------------
    /// <inheritdoc />

    public FractalSample Evaluate(double x, double y, int maxIterations)
    {
        var zr = x;
        var zi = y;

        for(var i = 0; i < maxIterations; i++)
        {
            for(var root = 0; root < RootX.Length; root++)
            {
                var dx = zr - RootX[root];
                var dy = zi - RootY[root];

                if(dx * dx + dy * dy < ToleranceSquared)
                {
                    return new FractalSample(i, root);
                }
            }

            var squareR = zr * zr - zi * zi;
            var squareI = 2.0 * zr * zi;
            var scale = 3.0 * (squareR * squareR + squareI * squareI);

            if(scale == 0.0)
            {
                break;
            }

            // 1/(3z²) is the conjugate of z² divided by 3|z²|².

            zr = 2.0 * zr / 3.0 + squareR / scale;
            zi = 2.0 * zi / 3.0 - squareI / scale;
        }

        return new FractalSample(-1.0, 0);
    }
}
