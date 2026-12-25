#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>Tracks which fractal is shown and which part of it.</summary>

public interface IFractalExplorer
{
    // ----------------------------------------------------
    /// <summary>The equations the user can pick from.</summary>

    IReadOnlyList<IFractalEquation> Equations { get; }

    // ----------------------------------------------------
    /// <summary>The selected equation.</summary>

    IFractalEquation Selected { get; }

    // ----------------------------------------------------
    /// <summary>The current view.</summary>

    Viewport View { get; }

    // ----------------------------------------------------
    /// <summary>Current magnification compared with the whole fractal.</summary>

    double Magnification { get; }

    // ----------------------------------------------------
    /// <summary>Iteration limit for the current view.</summary>

    int Iterations { get; }

    // ----------------------------------------------------
    /// <summary>Selects an equation and shows all of it.</summary>

    void Select(IFractalEquation equation);

    // ----------------------------------------------------
    /// <summary>Returns to the whole fractal.</summary>

    void Reset();

    // ----------------------------------------------------
    /// <summary>Zooms about an image position.</summary>

    void Zoom(double factor, double px, double py, double width, double height);

    // ----------------------------------------------------
    /// <summary>Moves the view by a drag distance.</summary>

    void Pan(double dx, double dy, double width, double height);

    // ----------------------------------------------------
    /// <summary>Builds the current image.</summary>

    int[] Render(int width, int height, CancellationToken token);
}
