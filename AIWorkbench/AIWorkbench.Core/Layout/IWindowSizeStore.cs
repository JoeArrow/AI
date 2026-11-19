#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Layout
{
    // ----------------------------------------------------
    /// <summary>
    ///     Remembers how big the user made each window, so it can open at
    ///     that size next time. Each window has a name (its "key"). The sizes
    ///     can be written to a stream and read back, so they last from one
    ///     run of the program to the next.
    /// </summary>

    public interface IWindowSizeStore
    {
        // ------------------------------------------------
        /// <summary>
        ///     Looks up the remembered size of a window.
        /// </summary>
        /// <param name="key">
        ///     The window's name.
        /// </param>
        /// <param name="width">
        ///     The remembered width, when there is one.
        /// </param>
        /// <param name="height">
        ///     The remembered height, when there is one.
        /// </param>
        /// <returns>
        ///     True when a size was remembered for the window.
        /// </returns>

        bool TryGetSize(string key, out int width, out int height);

        // ------------------------------------------------
        /// <summary>
        ///     Remembers the size of a window, replacing any earlier one.
        /// </summary>
        /// <param name="key">
        ///     The window's name. Must not be blank.
        /// </param>
        /// <param name="width">
        ///     The width. Must be at least 1.
        /// </param>
        /// <param name="height">
        ///     The height. Must be at least 1.
        /// </param>

        void SetSize(string key, int width, int height);

        // ------------------------------------------------
        /// <summary>
        ///     Writes every remembered size to a stream.
        /// </summary>
        /// <param name="stream">
        ///     The stream to write to.
        /// </param>

        void Save(Stream stream);

        // ------------------------------------------------
        /// <summary>
        ///     Replaces the remembered sizes with those read from a stream.
        /// </summary>
        /// <param name="stream">
        ///     The stream to read.
        /// </param>
        /// <exception cref="InvalidDataException">
        ///     The stream does not hold saved window sizes.
        /// </exception>

        void Load(Stream stream);
    }
}
