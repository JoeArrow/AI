#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text.Json;

namespace AIWorkbench.Core.Persistence
{
    // ----------------------------------------------------
    /// <summary>
    ///     The shape of a saved image-lab session in its JSON file: the
    ///     category names, plus the ordinary saved session (the model and the
    ///     remembered examples) nested inside.
    /// </summary>

    public class ImageSessionData
    {
        // ------------------------------------------------
        /// <summary>
        ///     The category names, in the network's output order.
        /// </summary>

        public string[] Categories { get; set; } = [];

        // ------------------------------------------------
        /// <summary>
        ///     The saved model and remembered examples.
        /// </summary>

        public JsonElement Session { get; set; }
    }
}
