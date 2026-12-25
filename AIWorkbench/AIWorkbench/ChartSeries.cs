#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench
{
    // ------------------------------------------------
    /// <summary>
    ///     One line on a chart: a name, a colour and a list of values drawn left to right.
    /// </summary>

    public class ChartSeries
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates the series.
        /// </summary>
        /// <param name="name">
        ///     The name shown in the legend.
        /// </param>
        /// <param name="color">
        ///     The colour of the line.
        /// </param>
        /// <param name="values">
        ///     The values, one for each point along the bottom of the chart.
        /// </param>
        /// <param name="dashed">
        ///     True to draw the line dashed, for a reference line.
        /// </param>

        public ChartSeries(string name, Color color, IReadOnlyList<double> values, bool dashed = false)
        {
            ArgumentNullException.ThrowIfNull(name);
            ArgumentNullException.ThrowIfNull(values);

            Name = name;
            Color = color;
            Values = values;
            Dashed = dashed;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the name shown in the legend.
        /// </summary>

        public string Name { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the colour of the line.
        /// </summary>

        public Color Color { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the values, one for each point along the bottom of the chart.
        /// </summary>

        public IReadOnlyList<double> Values { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets whether the line is drawn dashed.
        /// </summary>

        public bool Dashed { get; }
    }
}
