#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Experiments
{
    // ----------------------------------------------------
    /// <summary>
    ///     How a line of described text should be shown: left as it is, or
    ///     marked as good news or bad news. The core only says which; the
    ///     window decides the actual colours.
    /// </summary>

    public enum LineTone
    {
        /// <summary>
        ///     An ordinary line.
        /// </summary>

        Normal,

        /// <summary>
        ///     Good news, such as the model being right.
        /// </summary>

        Good,

        /// <summary>
        ///     Bad news, such as the model being wrong.
        /// </summary>

        Bad
    }
}
