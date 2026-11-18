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
    ///     The saved form of one layer: its weights and biases.
    /// </summary>

    public class LayerData
    {
        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets the weights, indexed by neuron and then by input.
        /// </summary>

        public double[][] Weights { get; set; } = [];

        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets the bias of each neuron.
        /// </summary>

        public double[] Biases { get; set; } = [];
    }
}
