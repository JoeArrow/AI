#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Windows;

namespace Fractals;

// --------------------------------------------------------
/// <summary>Tracks a drag: where the pointer is, what the view includes and what is on screen.</summary>

public interface IDragTracker
{
    // ----------------------------------------------------
    /// <summary>True between Begin and End.</summary>

    bool IsDragging { get; }

    // ----------------------------------------------------
    /// <summary>True when the view has been moved away from where the drag began.</summary>

    bool HasMoved { get; }

    // ----------------------------------------------------
    /// <summary>How far to shift the displayed image so it stays under the pointer.</summary>

    Vector Offset { get; }

    // ----------------------------------------------------
    /// <summary>Starts a drag.</summary>

    void Begin(Point position);

    // ----------------------------------------------------
    /// <summary>Records the pointer position.</summary>

    void MoveTo(Point position);

    // ----------------------------------------------------
    /// <summary>Gets the movement not yet applied to the view, and marks it applied.</summary>

    Vector TakeStep();

    // ----------------------------------------------------
    /// <summary>Records that the image now on screen matches the view.</summary>

    void MarkShown();

    // ----------------------------------------------------
    /// <summary>Ends the drag.</summary>

    void End();
}
