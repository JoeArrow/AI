#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>Base for equations that iterate until the value escapes.</summary>

public abstract class EscapeTimeEquation : IFractalEquation
{
    private const double BailoutSquared = 65536.0;

    // ----------------------------------------------------
    /// <inheritdoc />

    public abstract string Name { get; }

    // ----------------------------------------------------
    /// <inheritdoc />

    public abstract string Formula { get; }

    // ----------------------------------------------------
    /// <inheritdoc />

    public abstract Viewport Home { get; }

    // ----------------------------------------------------
    /// <summary>The power of z, used to smooth the colors.</summary>

    protected virtual double Power => 2.0;

    // ----------------------------------------------------
    /// <inheritdoc />

    public FractalSample Evaluate(double x, double y, int maxIterations)
    {
        Start(x, y, out var zr, out var zi, out var cr, out var ci);

        for(var i = 0; i < maxIterations; i++)
        {
            Step(ref zr, ref zi, cr, ci);
            var magnitude = zr * zr + zi * zi;

            if(magnitude > BailoutSquared)
            {
                var overshoot = Math.Log(magnitude) / Math.Log(BailoutSquared);
                var smooth = i + 1 - Math.Log(overshoot) / Math.Log(Power);

                return new FractalSample(Math.Max(0.0, smooth), 0);
            }
        }

        return new FractalSample(-1.0, 0);
    }

    // ----------------------------------------------------
    /// <summary>Sets the starting z and the constant c for a point. By default z is 0 and c is the point.</summary>

    protected virtual void Start(double x, double y, out double zr, out double zi, out double cr, out double ci)
    {
        zr = 0.0;
        zi = 0.0;
        cr = x;
        ci = y;
    }

    // ----------------------------------------------------
    /// <summary>Applies the equation once.</summary>

    protected abstract void Step(ref double zr, ref double zi, double cr, double ci);
}
