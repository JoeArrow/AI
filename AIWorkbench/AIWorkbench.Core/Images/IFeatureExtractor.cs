#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Images
{
    // ----------------------------------------------------
    /// <summary>
    ///     Turns a picture into a short list of numbers (its "features") that
    ///     a small network can learn from. A network cannot look at a million
    ///     pixels directly; the extractor boils the picture down first.
    ///     Different extractors can be swapped in, from a simple colour grid
    ///     to a large pretrained model, without changing the learning code.
    /// </summary>

    public interface IFeatureExtractor
    {
        // ------------------------------------------------
        /// <summary>
        ///     How many numbers Extract returns for every picture.
        /// </summary>

        int FeatureCount { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Boils a picture down to its features.
        /// </summary>
        /// <param name="image">
        ///     The picture.
        /// </param>
        /// <returns>
        ///     FeatureCount numbers, each between 0 and 1.
        /// </returns>

        double[] Extract(RawImage image);
    }
}
