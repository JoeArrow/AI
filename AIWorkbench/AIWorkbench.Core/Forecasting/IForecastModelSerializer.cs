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
    ///     Saves and loads forecasting models.
    /// </summary>

    public interface IForecastModelSerializer
    {
        // ------------------------------------------------
        /// <summary>
        ///     Writes the model: its network, its scalers and its horizon.
        /// </summary>
        /// <param name="model">
        ///     The model to save.
        /// </param>
        /// <param name="stream">
        ///     Where to write it.
        /// </param>

        void Save(IForecastModel model, Stream stream);

        // ------------------------------------------------
        /// <summary>
        ///     Reads a model back.
        /// </summary>
        /// <param name="stream">
        ///     Where to read it from.
        /// </param>
        /// <returns>
        ///     The model.
        /// </returns>
        /// <exception cref="InvalidDataException">
        ///     The stream does not hold a saved model.
        /// </exception>

        IForecastModel Load(Stream stream);
    }
}
