#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     A chooser that is not curious: it practises every task in turn and ignores
    ///     the scores. It is the baseline that the curious chooser is compared with.
    /// </summary>

    public class RoundRobinChooser : ITaskChooser
    {
        private int _next;

        // ----------------------------------------------------
        public int Choose(IReadOnlyList<double> scores)
        {
            ArgumentNullException.ThrowIfNull(scores);

            if(scores.Count == 0)
            {
                throw new ArgumentException("At least one score is required.", nameof(scores));
            }

            var retVal = _next % scores.Count;

            _next = retVal + 1;

            return retVal;
        }
    }
}
