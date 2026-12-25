#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.IO;
using System.Text.Json;

namespace Fractals;

// --------------------------------------------------------
/// <summary>Keeps the window placement in a JSON file.</summary>

public class WindowPlacementStore : IWindowPlacementStore
{
    private readonly string _path;

    // ----------------------------------------------------
    /// <summary>Creates a store.</summary>
    /// <param name="path">File that holds the placement.</param>

    public WindowPlacementStore(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        _path = path;
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public WindowPlacement? Load()
    {
        try
        {
            return JsonSerializer.Deserialize<WindowPlacement>(File.ReadAllText(_path));
        }
        catch(Exception ex) when(ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public void Save(WindowPlacement placement)
    {
        ArgumentNullException.ThrowIfNull(placement);

        var folder = Path.GetDirectoryName(Path.GetFullPath(_path));
        Directory.CreateDirectory(folder!);
        File.WriteAllText(_path, JsonSerializer.Serialize(placement));
    }

    // ----------------------------------------------------
    /// <inheritdoc />

    public bool IsOnScreen(WindowPlacement placement, double left, double top, double width, double height)
    {
        ArgumentNullException.ThrowIfNull(placement);

        return placement.Width > 0
            && placement.Height > 0
            && placement.Left < left + width
            && placement.Top < top + height
            && placement.Left + placement.Width > left
            && placement.Top + placement.Height > top;
    }
}
