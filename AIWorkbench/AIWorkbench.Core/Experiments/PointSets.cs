#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Experiments
{
    // ----------------------------------------------------
    /// <summary>
    ///     The example points used by the point experiment. A point (x, y)
    ///     lies on a six by six grid. Points with x + y above zero belong to
    ///     the second category and the rest to the first. A corner of the
    ///     grid (x - y above one) is held back to become a third category
    ///     that is taught later.
    /// </summary>

    public static class PointSets
    {
        private static readonly double[] _coordinates = [-0.9, -0.6, -0.3, 0.2, 0.5, 0.8];

        // ------------------------------------------------
        /// <summary>
        ///     Reports whether a point lies in the corner reserved
        ///     for the third category.
        /// </summary>
        /// <param name="x">
        ///     The horizontal position, from -1 to 1.
        /// </param>
        /// <param name="y">
        ///     The vertical position, from -1 to 1.
        /// </param>
        /// <returns>
        ///     True when the point is in the corner.
        /// </returns>

        public static bool IsInCorner(double x, double y)
        {
            return x - y > 1.0;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Builds the first task: every grid point outside the corner,
        ///     labelled with one of two categories.
        /// </summary>
        /// <returns>
        ///     The training samples, each with two targets.
        /// </returns>

        public static List<TrainingSample> BuildOriginalSamples()
        {
            var retVal = new List<TrainingSample>();

            foreach(var x in _coordinates)
            {
                foreach(var y in _coordinates)
                {
                    if(!IsInCorner(x, y))
                    {
                        retVal.Add(TrainingSample.ForClass([x, y], x + y > 0.0 ? 1 : 0, 2));
                    }
                }
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Builds the third category: every grid point in the corner.
        /// </summary>
        /// <returns>
        ///     The training samples, each with three targets.
        /// </returns>

        public static List<TrainingSample> BuildCornerSamples()
        {
            var retVal = new List<TrainingSample>();

            foreach(var x in _coordinates)
            {
                foreach(var y in _coordinates)
                {
                    if(IsInCorner(x, y))
                    {
                        retVal.Add(TrainingSample.ForClass([x, y], 2, 3));
                    }
                }
            }

            return retVal;
        }
    }
}
