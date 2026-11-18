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
    ///     The saved form of one training sample.
    /// </summary>

    public class SampleData
    {
        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets what was fed to the network.
        /// </summary>

        public double[] Inputs { get; set; } = [];

        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets the answer the network should give.
        /// </summary>

        public double[] Targets { get; set; } = [];
    }
}
