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
/// <summary>Keeps the positions of a drag in progress.</summary>

public class DragTracker : IDragTracker
{
    private Point _last;
    private Point _shown;
    private bool _moved;
    private Point _applied;

    // ----------------------------------------------------
    /// <inheritdoc />

    public bool IsDragging { get; private set; }

    // ----------------------------------------------------
    /// <inheritdoc />

    public bool HasMoved => IsDragging && _moved;

    // ----------------------------------------------------
    /// <inheritdoc />

    public Vector Offset => IsDragging ? _last - _shown : new Vector();

    // ----------------------------------------------------
    /// <inheritdoc />

    public void Begin(Point position)
    {
        _last = position;
        _shown = position;
        _moved = false;
        _applied = position;
        IsDragging = true;
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public void MoveTo(Point position)
    {
        _last = position;
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public Vector TakeStep()
    {
        if(!IsDragging)
        {
            return new Vector();
        }

        var retVal = _last - _applied;
        _applied = _last;
        _moved = _moved || retVal.Length > 0;

        return retVal;
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public void MarkShown()
    {
        _shown = _applied;
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public void End()
    {
        IsDragging = false;
    }
}
