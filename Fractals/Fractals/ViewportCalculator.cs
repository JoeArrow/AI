#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>View arithmetic for zooming and panning.</summary>

public class ViewportCalculator : IViewportCalculator
{
    public const double MinSpan = 1e-13;
    public const double MaxSpan = 16.0;

    // ----------------------------------------------------
    /// <inheritdoc />

    public (double X, double Y) ToPlane(Viewport view, double px, double py, double width, double height)
    {
        ThrowIfEmpty(width, height);

        var scale = view.Span / Math.Min(width, height);

        return (view.CenterX + (px - width / 2.0) * scale, view.CenterY - (py - height / 2.0) * scale);
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public Viewport Zoom(Viewport view, double factor, double px, double py, double width, double height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(factor);

        var anchor = ToPlane(view, px, py, width, height);
        var span = Math.Clamp(view.Span / factor, MinSpan, MaxSpan);
        var ratio = span / view.Span;

        return new Viewport(anchor.X + (view.CenterX - anchor.X) * ratio, anchor.Y + (view.CenterY - anchor.Y) * ratio, span);
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public Viewport Pan(Viewport view, double dx, double dy, double width, double height)
    {
        ThrowIfEmpty(width, height);

        var scale = view.Span / Math.Min(width, height);

        return view with { CenterX = view.CenterX - dx * scale, CenterY = view.CenterY + dy * scale };
    }

    // ----------------------------------------------------

    private static void ThrowIfEmpty(double width, double height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
    }
}
