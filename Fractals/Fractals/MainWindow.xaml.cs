#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.IO;
using System.Windows;
using System.Diagnostics;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Fractals;

// --------------------------------------------------------
/// <summary>Shows the equation list and the fractal image.</summary>

public partial class MainWindow : Window
{
    private const int PreviewDivisor = 4;
    private const double ZoomPerNotch = 1.25;

    private readonly IFractalExplorer _explorer;
    private readonly IWindowPlacementStore _store;

    private readonly IDragTracker _drag = new DragTracker();
    private readonly IDragQuality _quality = new DragQuality();

    private bool _drawingDrag;
    private CancellationTokenSource? _render;

    // ----------------------------------------------------
    /// <summary>Creates the main window.</summary>

    public MainWindow()
    {
        InitializeComponent();

        var calculator = new ViewportCalculator();
        var renderer = new FractalRenderer(new Palette(), calculator);
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        _store = new WindowPlacementStore(Path.Combine(folder, "JoeWare", "Fractals", "window.json"));
        _explorer = new FractalExplorer(new FractalCatalog(), calculator, renderer);

        RestorePlacement();

        EquationList.ItemsSource = _explorer.Equations;
        EquationList.SelectedItem = _explorer.Selected;
        FormulaText.Text = _explorer.Selected.Formula;
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        var bounds = WindowState == WindowState.Normal ? new Rect(Left, Top, ActualWidth, ActualHeight) : RestoreBounds;
        var maximized = WindowState == WindowState.Maximized;

        try
        {
            _store.Save(new WindowPlacement(bounds.Left, bounds.Top, bounds.Width, bounds.Height, maximized));
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
        {
            Debug.WriteLine($"Window placement not saved: {ex.Message}");
        }

        _render?.Cancel();
        base.OnClosing(e);
    }

    // ----------------------------------------------------

    private void RestorePlacement()
    {
        var saved = _store.Load();
        var left = SystemParameters.VirtualScreenLeft;
        var top = SystemParameters.VirtualScreenTop;

        if(saved is null || !_store.IsOnScreen(saved, left, top, SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight))
        {
            return;
        }

        WindowStartupLocation = WindowStartupLocation.Manual;
        Top = saved.Top;
        Left = saved.Left;
        Width = saved.Width;
        Height = saved.Height;
        WindowState = saved.Maximized ? WindowState.Maximized : WindowState.Normal;
    }

    // ----------------------------------------------------

    private async void Redraw()
    {
        _render?.Cancel();

        if(Surface.ActualWidth < 1 || Surface.ActualHeight < 1)
        {
            return;
        }

        var source = new CancellationTokenSource();
        _render = source;

        var (width, height) = PixelSize();

        try
        {
            StatusText.Text = "Drawing...";
            var timer = Stopwatch.StartNew();

            await Draw(Math.Max(1, width / PreviewDivisor), Math.Max(1, height / PreviewDivisor), source.Token);
            await Draw(width, height, source.Token);

            StatusText.Text = $"Magnification: {_explorer.Magnification:G4}x    Iterations: {_explorer.Iterations}    "
                            + $"Time: {timer.Elapsed.TotalSeconds:F2} s    Wheel zooms, drag moves";
        }
        catch(OperationCanceledException)
        {
            // A newer drawing replaced this one.
        }
    }

    // ----------------------------------------------------

    private async Task Draw(int width, int height, CancellationToken token)
    {
        var pixels = await Task.Run(() => _explorer.Render(width, height, token), token);
        token.ThrowIfCancellationRequested();

        var bitmap = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, null, pixels, width * sizeof(int));

        FractalImage.Source = bitmap;
        _drag.MarkShown();
        ShiftImage();
    }

    // ----------------------------------------------------

    private (int Width, int Height) PixelSize()
    {
        var dpi = VisualTreeHelper.GetDpi(Surface);

        return (Math.Max(1, (int)(Surface.ActualWidth * dpi.DpiScaleX)), Math.Max(1, (int)(Surface.ActualHeight * dpi.DpiScaleY)));
    }

    // ----------------------------------------------------

    private void ShiftImage()
    {
        FractalImage.RenderTransform = new TranslateTransform(_drag.Offset.X, _drag.Offset.Y);
    }

    // ----------------------------------------------------

    private void PanToPointer()
    {
        var step = _drag.TakeStep();
        _explorer.Pan(step.X, step.Y, Surface.ActualWidth, Surface.ActualHeight);
    }

    // ----------------------------------------------------

    private async void DrawDragFrames()
    {
        if(_drawingDrag)
        {
            return;
        }

        _render?.Cancel();

        var source = new CancellationTokenSource();
        _render = source;
        _drawingDrag = true;

        try
        {
            // One frame at a time; movement made while drawing goes into the next frame.

            while(_drag.IsDragging && _drag.Offset.Length > 0)
            {
                PanToPointer();

                var (width, height) = PixelSize();
                var timer = Stopwatch.StartNew();

                await Draw(Math.Max(1, width / _quality.Divisor), Math.Max(1, height / _quality.Divisor), source.Token);
                _quality.Report(timer.Elapsed);
            }
        }
        catch(OperationCanceledException)
        {
            // The drag ended and a full drawing replaced this one.
        }
        finally
        {
            _drawingDrag = false;
        }
    }

    // ----------------------------------------------------

    private void EndDrag()
    {
        PanToPointer();

        var moved = _drag.HasMoved;
        _drag.End();

        if(moved)
        {
            Redraw();
        }
    }

    // ----------------------------------------------------

    private void EquationList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if(EquationList.SelectedItem is IFractalEquation equation)
        {
            _explorer.Select(equation);
            FormulaText.Text = equation.Formula;
            Redraw();
        }
    }

    // ----------------------------------------------------

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        _explorer.Reset();
        Redraw();
    }

    // ----------------------------------------------------

    private void Surface_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        Redraw();
    }

    // ----------------------------------------------------

    private void Surface_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        if(_drag.IsDragging)
        {
            return;
        }

        var position = e.GetPosition(Surface);
        var factor = Math.Pow(ZoomPerNotch, e.Delta / (double)Mouse.MouseWheelDeltaForOneLine);

        _explorer.Zoom(factor, position.X, position.Y, Surface.ActualWidth, Surface.ActualHeight);
        e.Handled = true;
        Redraw();
    }

    // ----------------------------------------------------

    private void Surface_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _drag.Begin(e.GetPosition(Surface));
        Surface.CaptureMouse();
    }

    // ----------------------------------------------------

    private void Surface_MouseMove(object sender, MouseEventArgs e)
    {
        if(_drag.IsDragging)
        {
            _drag.MoveTo(e.GetPosition(Surface));
            ShiftImage();
            DrawDragFrames();
        }
    }

    // ----------------------------------------------------

    private void Surface_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if(_drag.IsDragging)
        {
            _drag.MoveTo(e.GetPosition(Surface));
            EndDrag();
            Surface.ReleaseMouseCapture();
        }
    }

    // ----------------------------------------------------

    private void Surface_LostMouseCapture(object sender, MouseEventArgs e)
    {
        if(_drag.IsDragging)
        {
            EndDrag();
        }
    }

    // ----------------------------------------------------

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    // ----------------------------------------------------

    private void ShowHelp_Click(object sender, RoutedEventArgs e)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Help.md");
        var text = File.Exists(path) ? File.ReadAllText(path) : $"Help file not found: {path}";

        new HelpWindow(text) { Owner = this }.ShowDialog();
    }

    // ----------------------------------------------------

    private void About_Click(object sender, RoutedEventArgs e)
    {
        var version = typeof(MainWindow).Assembly.GetName().Version?.ToString(3);

        MessageBox.Show(this, $"Fractals {version}\n© 2026 Joe Arrowood (JoeWare)", "About Fractals");
    }
}
