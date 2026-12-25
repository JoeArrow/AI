#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>An equation that produces a fractal image.</summary>

public interface IFractalEquation
{
    // ----------------------------------------------------
    /// <summary>Display name.</summary>

    string Name { get; }

    // ----------------------------------------------------
    /// <summary>The equation, as shown to the user.</summary>

    string Formula { get; }

    // ----------------------------------------------------
    /// <summary>The view that shows the whole fractal.</summary>

    Viewport Home { get; }

    // ----------------------------------------------------
    /// <summary>Evaluates one point of the plane.</summary>
    /// <param name="x">Real coordinate.</param>
    /// <param name="y">Imaginary coordinate.</param>
    /// <param name="maxIterations">Iteration limit.</param>
    /// <returns>The sample for the point.</returns>

    FractalSample Evaluate(double x, double y, int maxIterations);
}
