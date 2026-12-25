#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>Builds a fractal image.</summary>

public interface IFractalRenderer
{
    // ----------------------------------------------------
    /// <summary>Gets the iteration limit for a view; deeper zooms need more.</summary>

    int IterationsFor(Viewport view);

    // ----------------------------------------------------
    /// <summary>Builds the image as rows of BGRA pixels.</summary>

    int[] Render(IFractalEquation equation, Viewport view, int width, int height, CancellationToken token);
}
