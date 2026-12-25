#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Globalization;

namespace Fractals;

// --------------------------------------------------------
/// <summary>A Julia set for one constant.</summary>

public class JuliaEquation : EscapeTimeEquation
{
    private readonly double _real;
    private readonly double _imaginary;

    // ----------------------------------------------------
    /// <summary>Creates a Julia set.</summary>
    /// <param name="title">Short name of this constant.</param>
    /// <param name="real">Real part of c.</param>
    /// <param name="imaginary">Imaginary part of c.</param>

    public JuliaEquation(string title, double real, double imaginary)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        _real = real;
        _imaginary = imaginary;
        Name = $"Julia: {title}";
        Formula = string.Create(CultureInfo.InvariantCulture, $"z = z² + c,  c = {real} + {imaginary}i");
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public override string Name { get; }

    // ----------------------------------------------------
    /// <inheritdoc />

    public override string Formula { get; }

    // ----------------------------------------------------
    /// <inheritdoc />

    public override Viewport Home => new(0.0, 0.0, 3.0);

    // ----------------------------------------------------
    /// <inheritdoc />

    protected override void Start(double x, double y, out double zr, out double zi, out double cr, out double ci)
    {
        zr = x;
        zi = y;
        cr = _real;
        ci = _imaginary;
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    protected override void Step(ref double zr, ref double zi, double cr, double ci)
    {
        var next = zr * zr - zi * zi + cr;
        zi = 2.0 * zr * zi + ci;
        zr = next;
    }
}
