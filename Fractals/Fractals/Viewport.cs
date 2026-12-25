#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>The part of the plane being displayed.</summary>
/// <param name="CenterX">Real value at the middle of the image.</param>
/// <param name="CenterY">Imaginary value at the middle of the image.</param>
/// <param name="Span">Distance covered by the shorter side of the image.</param>

public readonly record struct Viewport(double CenterX, double CenterY, double Span);
