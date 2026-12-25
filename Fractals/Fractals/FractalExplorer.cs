#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace Fractals;

// --------------------------------------------------------
/// <summary>The state behind the main window.</summary>

public class FractalExplorer : IFractalExplorer
{
    private readonly IFractalRenderer _renderer;
    private readonly IViewportCalculator _calculator;

    // ----------------------------------------------------
    /// <summary>Creates an explorer with the first equation selected.</summary>
    /// <param name="catalog">The known equations.</param>
    /// <param name="calculator">View arithmetic.</param>
    /// <param name="renderer">Builds images.</param>

    public FractalExplorer(IFractalCatalog catalog, IViewportCalculator calculator, IFractalRenderer renderer)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(renderer);
        ArgumentNullException.ThrowIfNull(calculator);

        _renderer = renderer;
        _calculator = calculator;
        Equations = catalog.Equations;
        Selected = Equations[0];
        View = Selected.Home;
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public IReadOnlyList<IFractalEquation> Equations { get; }

    // ----------------------------------------------------
    /// <inheritdoc />

    public IFractalEquation Selected { get; private set; }

    // ----------------------------------------------------
    /// <inheritdoc />

    public Viewport View { get; private set; }

    // ----------------------------------------------------
    /// <inheritdoc />

    public double Magnification => Selected.Home.Span / View.Span;

    // ----------------------------------------------------
    /// <inheritdoc />

    public int Iterations => _renderer.IterationsFor(View);

    // ----------------------------------------------------
    /// <inheritdoc />

    public void Select(IFractalEquation equation)
    {
        ArgumentNullException.ThrowIfNull(equation);

        Selected = equation;
        Reset();
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public void Reset()
    {
        View = Selected.Home;
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public void Zoom(double factor, double px, double py, double width, double height)
    {
        View = _calculator.Zoom(View, factor, px, py, width, height);
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public void Pan(double dx, double dy, double width, double height)
    {
        View = _calculator.Pan(View, dx, dy, width, height);
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public int[] Render(int width, int height, CancellationToken token)
    {
        return _renderer.Render(Selected, View, width, height, token);
    }
}
