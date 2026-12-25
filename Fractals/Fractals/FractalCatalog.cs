#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>The list of well known equations.</summary>

public class FractalCatalog : IFractalCatalog
{
    // ----------------------------------------------------
    /// <inheritdoc />

    public IReadOnlyList<IFractalEquation> Equations { get; } =
    [
        new MandelbrotEquation(),
        new JuliaEquation("Dendrite", 0.0,    1.0),
        new JuliaEquation("Spiral",   -0.8,   0.156),
        new JuliaEquation("Rabbit",   -0.123, 0.745),
        new BurningShipEquation(),
        new TricornEquation(),
        new MultibrotEquation(),
        new NewtonEquation()
    ];
}
