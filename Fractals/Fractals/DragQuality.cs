#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>Full detail when frames are fast, coarser when they are slow.</summary>

public class DragQuality : IDragQuality
{
    public const int MaxDivisor = 4;

    private static readonly TimeSpan Fast = TimeSpan.FromMilliseconds(12);
    private static readonly TimeSpan Slow = TimeSpan.FromMilliseconds(50);

    // ----------------------------------------------------
    /// <inheritdoc />

    public int Divisor { get; private set; } = 1;

    // ----------------------------------------------------
    /// <inheritdoc />

    public void Report(TimeSpan frameTime)
    {
        if(frameTime > Slow)
        {
            Divisor = Math.Min(MaxDivisor, Divisor * 2);
        }
        else if(frameTime < Fast)
        {
            Divisor = Math.Max(1, Divisor / 2);
        }
    }
}
