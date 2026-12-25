#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>Chooses how coarse to draw during a drag so the image keeps up.</summary>

public interface IDragQuality
{
    // ----------------------------------------------------
    /// <summary>The number to divide the image width and height by.</summary>

    int Divisor { get; }

    // ----------------------------------------------------
    /// <summary>Adjusts the divisor using the time the last frame took.</summary>

    void Report(TimeSpan frameTime);
}
