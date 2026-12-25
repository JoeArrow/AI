#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>A repeating color gradient; points inside the set are black.</summary>

public class Palette : IPalette
{
    public const int Inside = unchecked((int)0xFF000000);

    // ----------------------------------------------------
    /// <inheritdoc />

    public int ColorFor(FractalSample sample)
    {
        if(sample.Value < 0.0)
        {
            return Inside;
        }

        var phase = 0.15 * sample.Value + sample.Band * 2.0 * Math.PI / 3.0;

        var red = Channel(phase + 3.6);
        var green = Channel(phase + 4.3);
        var blue = Channel(phase + 5.2);

        return Inside | (red << 16) | (green << 8) | blue;
    }

    // ----------------------------------------------------

    private static int Channel(double angle)
    {
        return (int)Math.Round(127.5 + 127.5 * Math.Cos(angle));
    }
}
