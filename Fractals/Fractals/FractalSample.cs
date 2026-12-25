#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>The result of evaluating an equation at one point.</summary>
/// <param name="Value">Smoothed iteration count; negative when the point is inside the set.</param>
/// <param name="Band">Which color family to use (the root number for Newton).</param>

public readonly record struct FractalSample(double Value, int Band);
