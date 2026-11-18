#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Persistence
{
    // ----------------------------------------------------
    /// <summary>
    ///     The saved form of a whole network.
    /// </summary>

    public class ModelData
    {
        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets the layers, from input side to output side.
        /// </summary>

        public LayerData[] Layers { get; set; } = [];
    }
}
