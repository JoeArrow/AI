#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>Turns samples into colors.</summary>

public interface IPalette
{
    // ----------------------------------------------------
    /// <summary>Gets the color of a sample as a 32-bit BGRA value.</summary>

    int ColorFor(FractalSample sample);
}
