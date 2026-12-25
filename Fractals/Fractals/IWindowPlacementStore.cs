#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>Saves and restores the window size and position.</summary>

public interface IWindowPlacementStore
{
    // ----------------------------------------------------
    /// <summary>Reads the saved placement, or null when there is none that can be read.</summary>

    WindowPlacement? Load();

    // ----------------------------------------------------
    /// <summary>Writes the placement.</summary>

    void Save(WindowPlacement placement);

    // ----------------------------------------------------
    /// <summary>True when part of the window would be visible on the desktop.</summary>

    bool IsOnScreen(WindowPlacement placement, double left, double top, double width, double height);
}
