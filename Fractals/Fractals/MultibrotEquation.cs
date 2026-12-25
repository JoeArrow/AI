#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>The third-power Multibrot set.</summary>

public class MultibrotEquation : EscapeTimeEquation
{
    // ----------------------------------------------------
    /// <inheritdoc />

    public override string Name => "Multibrot (cubic)";

    // ----------------------------------------------------
    /// <inheritdoc />

    public override string Formula => "z = z³ + c";

    // ----------------------------------------------------
    /// <inheritdoc />

    public override Viewport Home => new(0.0, 0.0, 2.8);

    // ----------------------------------------------------
    /// <inheritdoc />

    protected override double Power => 3.0;

    // ----------------------------------------------------
    /// <inheritdoc />

    protected override void Step(ref double zr, ref double zi, double cr, double ci)
    {
        var next = zr * (zr * zr - 3.0 * zi * zi) + cr;
        zi = zi * (3.0 * zr * zr - zi * zi) + ci;
        zr = next;
    }
}
