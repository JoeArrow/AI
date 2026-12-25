#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>The Mandelbrot set.</summary>

public class MandelbrotEquation : EscapeTimeEquation
{
    // ----------------------------------------------------
    /// <inheritdoc />

    public override string Name => "Mandelbrot";

    // ----------------------------------------------------
    /// <inheritdoc />

    public override string Formula => "z = z² + c";

    // ----------------------------------------------------
    /// <inheritdoc />

    public override Viewport Home => new(-0.6, 0.0, 2.8);

    // ----------------------------------------------------
    /// <inheritdoc />

    protected override void Step(ref double zr, ref double zi, double cr, double ci)
    {
        var next = zr * zr - zi * zi + cr;
        zi = 2.0 * zr * zi + ci;
        zr = next;
    }
}
