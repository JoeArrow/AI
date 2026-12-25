#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Turns a score into plain sentences for the person reading it.
    /// </summary>

    public interface IForecastScoreDescriber
    {
        // ------------------------------------------------
        /// <summary>
        ///     Describes the score in a few short lines: how many days were
        ///     tested, the typical error next to the "no change" guess,
        ///     whether the model beats that guess, and how often it got up
        ///     or down right.
        /// </summary>
        /// <param name="score">
        ///     The score to describe.
        /// </param>
        /// <returns>
        ///     The lines, separated by line breaks.
        /// </returns>

        string Describe(ForecastScore score);
    }
}
