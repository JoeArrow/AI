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
    ///     The saved form of a network together with the samples it
    ///     remembers for replay.
    /// </summary>

    public class SessionData
    {
        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets the saved network, in the form the model
        ///     serializer writes it.
        /// </summary>

        public JsonElement Model { get; set; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets the remembered samples.
        /// </summary>

        public SampleData[] Samples { get; set; } = [];
    }
}
