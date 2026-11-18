#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Tests.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     Builds the 2D point examples used by the training tests. A point
    ///     (x, y) belongs to category 1 when x + y is above zero and to
    ///     category 0 otherwise. The coordinates are chosen so that no
    ///     point sits exactly on the dividing line.
    /// </summary>

    public static class PointSamples
    {
        private static readonly double[] _coordinates = [-0.9, -0.6, -0.3, 0.2, 0.5, 0.8];

        // ------------------------------------------------
        /// <summary>
        ///     Builds a six by six grid of labelled points.
        /// </summary>
        /// <returns>
        ///     The training samples.
        /// </returns>

        public static List<TrainingSample> BuildGrid()
        {
            var retVal = new List<TrainingSample>();

            foreach(var x in _coordinates)
            {
                foreach(var y in _coordinates)
                {
                    retVal.Add(TrainingSample.ForClass([x, y], x + y > 0.0 ? 1 : 0, 2));
                }
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Reports whether a point lies in the corner that a third
        ///     category will later claim (x - y above one).
        /// </summary>

        public static bool IsInNewRegion(double x, double y)
        {
            return x - y > 1.0;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Builds the original two-category examples: every grid point
        ///     outside the new region.
        /// </summary>
        /// <returns>
        ///     The training samples.
        /// </returns>

        public static List<TrainingSample> BuildOriginalSamples()
        {
            var retVal = new List<TrainingSample>();

            foreach(var x in _coordinates)
            {
                foreach(var y in _coordinates)
                {
                    if(!IsInNewRegion(x, y))
                    {
                        retVal.Add(TrainingSample.ForClass([x, y], x + y > 0.0 ? 1 : 0, 2));
                    }
                }
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Builds the examples of the third category: every grid point
        ///     in the new region. Their targets have three values.
        /// </summary>
        /// <returns>
        ///     The training samples.
        /// </returns>

        public static List<TrainingSample> BuildNewRegionSamples()
        {
            var retVal = new List<TrainingSample>();

            foreach(var x in _coordinates)
            {
                foreach(var y in _coordinates)
                {
                    if(IsInNewRegion(x, y))
                    {
                        retVal.Add(TrainingSample.ForClass([x, y], 2, 3));
                    }
                }
            }

            return retVal;
        }
    }
}
