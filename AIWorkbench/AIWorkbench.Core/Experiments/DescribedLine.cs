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
    ///     One line of text about a point, with its tone.
    /// </summary>

    public class DescribedLine
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a line.
        /// </summary>
        /// <param name="text">
        ///     The text of the line.
        /// </param>
        /// <param name="tone">
        ///     How the line should be shown.
        /// </param>

        public DescribedLine(string text, LineTone tone)
        {
            ArgumentNullException.ThrowIfNull(text);

            Text = text;
            Tone = tone;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The text of the line.
        /// </summary>

        public string Text { get; }

        // ------------------------------------------------
        /// <summary>
        ///     How the line should be shown.
        /// </summary>

        public LineTone Tone { get; }
    }
}
