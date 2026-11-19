#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text.Json;

namespace AIWorkbench.Core.Layout
{
    // ----------------------------------------------------
    /// <summary>
    ///     Keeps window sizes in memory, and writes them as JSON: a list of
    ///     window names, each with a width and a height.
    /// </summary>

    public class WindowSizeStore : IWindowSizeStore
    {
        private Dictionary<string, int[]> _sizes = new Dictionary<string, int[]>();

        // ------------------------------------------------
        /// <summary>
        ///     Looks up the remembered size of a window.
        /// </summary>

        public bool TryGetSize(string key, out int width, out int height)
        {
            ArgumentNullException.ThrowIfNull(key);

            if(_sizes.TryGetValue(key, out var size))
            {
                width = size[0];
                height = size[1];

                return true;
            }

            width = 0;
            height = 0;

            return false;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Remembers the size of a window.
        /// </summary>

        public void SetSize(string key, int width, int height)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key);
            ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);

            _sizes[key] = [width, height];
        }

        // ------------------------------------------------
        /// <summary>
        ///     Writes every remembered size to a stream.
        /// </summary>

        public void Save(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            JsonSerializer.Serialize(stream, _sizes);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Replaces the remembered sizes with those read from a stream.
        ///     If the stream is not valid, the sizes already held are kept.
        /// </summary>

        public void Load(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            var loaded = JsonSerializer.Deserialize<Dictionary<string, int[]>>(stream);

            if(loaded == null)
            {
                throw new InvalidDataException("The stream does not contain saved window sizes.");
            }

            foreach(var entry in loaded)
            {
                if(string.IsNullOrWhiteSpace(entry.Key) || entry.Value == null || entry.Value.Length != 2 || entry.Value[0] < 1 || entry.Value[1] < 1)
                {
                    throw new InvalidDataException("The saved window sizes contain an entry that is not a width and a height.");
                }
            }

            _sizes = loaded;
        }
    }
}
