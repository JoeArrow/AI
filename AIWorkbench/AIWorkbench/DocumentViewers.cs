#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text.Json;

using AIWorkbench.Core.Layout;

namespace AIWorkbench
{
    // ----------------------------------------------------
    /// <summary>
    ///     Opens the embedded help documents in viewer windows for a form.
    ///     A document that is already open is brought to the front. The
    ///     sizes the viewers were last given are remembered between runs,
    ///     and are shared by every form that opens documents.
    /// </summary>

    internal sealed class DocumentViewers
    {
        private static readonly string _sizesPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AIWorkbench", "window-sizes.json");
        private static readonly IWindowSizeStore _sizes = LoadSizes();
        private readonly Form _owner;
        private readonly Dictionary<string, MarkdownViewerForm> _viewers = new Dictionary<string, MarkdownViewerForm>();

        // ------------------------------------------------
        /// <summary>
        ///     Creates the opener for a form.
        /// </summary>
        /// <param name="owner">
        ///     The form the viewers belong to. They close with it and open
        ///     beside it.
        /// </param>

        public DocumentViewers(Form owner)
        {
            ArgumentNullException.ThrowIfNull(owner);

            _owner = owner;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Opens an embedded markdown document in a viewer window that
        ///     does not block the owner. A document that is already open is
        ///     brought to the front.
        /// </summary>
        /// <param name="title">
        ///     The viewer's title.
        /// </param>
        /// <param name="resourceName">
        ///     The name of the embedded document, such as Help.md.
        /// </param>

        public void Show(string title, string resourceName)
        {
            if(_viewers.TryGetValue(resourceName, out var existing))
            {
                existing.Activate();

                return;
            }

            using var stream = typeof(DocumentViewers).Assembly.GetManifestResourceStream(resourceName) ?? throw new FileNotFoundException("Missing resource.", resourceName);
            using var reader = new StreamReader(stream);

            var viewer = new MarkdownViewerForm(title, reader.ReadToEnd(), _sizes, resourceName);

            viewer.FormClosed += (sender, e) =>
            {
                _viewers.Remove(resourceName);

                SaveSizes();
            };

            _viewers[resourceName] = viewer;

            viewer.Show(_owner);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Reads the remembered viewer sizes, if there are any. A missing
        ///     or damaged file just means the windows open at their usual
        ///     size.
        /// </summary>

        private static WindowSizeStore LoadSizes()
        {
            var sizes = new WindowSizeStore();

            try
            {
                using var stream = File.OpenRead(_sizesPath);

                sizes.Load(stream);
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
            {
                // Nothing remembered yet, or the file cannot be used. Start fresh.
            }

            return sizes;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Writes the remembered viewer sizes. If the file cannot be
        ///     written, the sizes are simply not kept for next time.
        /// </summary>

        private static void SaveSizes()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_sizesPath)!);

                using var stream = File.Create(_sizesPath);

                _sizes.Save(stream);
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
            {
                // The sizes just will not be remembered next time.
            }
        }
    }
}
