#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>Converts between image positions and the plane.</summary>

public interface IViewportCalculator
{
    // ----------------------------------------------------
    /// <summary>Gets the plane coordinates of an image position.</summary>

    (double X, double Y) ToPlane(Viewport view, double px, double py, double width, double height);

    // ----------------------------------------------------
    /// <summary>Zooms about an image position; a factor above 1 zooms in.</summary>

    Viewport Zoom(Viewport view, double factor, double px, double py, double width, double height);

    // ----------------------------------------------------
    /// <summary>Moves the view by the distance the image was dragged.</summary>

    Viewport Pan(Viewport view, double dx, double dy, double width, double height);
}
