#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>The Burning Ship, drawn with the imaginary axis flipped so the ship is upright.</summary>

public class BurningShipEquation : EscapeTimeEquation
{
    // ----------------------------------------------------
    /// <inheritdoc />

    public override string Name => "Burning Ship";

    // ----------------------------------------------------
    /// <inheritdoc />

    public override string Formula => "z = (|Re z| + i|Im z|)² + c";

    // ----------------------------------------------------
    /// <inheritdoc />

    public override Viewport Home => new(-0.45, 0.5, 3.0);

    // ----------------------------------------------------
    /// <inheritdoc />

    protected override void Start(double x, double y, out double zr, out double zi, out double cr, out double ci)
    {
        zr = 0.0;
        zi = 0.0;
        cr = x;
        ci = -y;
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    protected override void Step(ref double zr, ref double zi, double cr, double ci)
    {
        var next = zr * zr - zi * zi + cr;
        zi = 2.0 * Math.Abs(zr * zi) + ci;
        zr = next;
    }
}
