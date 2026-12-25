#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Scaling;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     A network plus the scalers it was trained with.
    /// </summary>

    public class ForecastModel : IForecastModel
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a model.
        /// </summary>
        /// <param name="network">
        ///     The trained network. It must have one output.
        /// </param>
        /// <param name="inputScaler">
        ///     The scaler for the inputs. It must match the network's inputs.
        /// </param>
        /// <param name="targetScaler">
        ///     The scaler for the single target.
        /// </param>
        /// <param name="horizon">
        ///     How many trading days ahead the model looks. At least 1.
        /// </param>

        public ForecastModel(INeuralNetwork network, IStandardizer inputScaler, IStandardizer targetScaler, int horizon)
        {
            ArgumentNullException.ThrowIfNull(network);
            ArgumentNullException.ThrowIfNull(inputScaler);
            ArgumentNullException.ThrowIfNull(targetScaler);
            ArgumentOutOfRangeException.ThrowIfLessThan(horizon, 1);

            if(network.InputCount != inputScaler.Count)
            {
                throw new ArgumentException("The input scaler does not match the network's inputs.", nameof(inputScaler));
            }

            if(network.OutputCount != 1 || targetScaler.Count != 1)
            {
                throw new ArgumentException("A forecasting model has exactly one output, with a one-number target scaler.", nameof(targetScaler));
            }

            Network = network;
            InputScaler = inputScaler;
            TargetScaler = targetScaler;
            Horizon = horizon;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The network that does the predicting.
        /// </summary>

        public INeuralNetwork Network { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Scales the real inputs.
        /// </summary>

        public IStandardizer InputScaler { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Scales the target, and converts answers back.
        /// </summary>

        public IStandardizer TargetScaler { get; }

        // ------------------------------------------------
        /// <summary>
        ///     How many trading days ahead the model looks.
        /// </summary>

        public int Horizon { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Scales the inputs, asks the network, and converts its answer
        ///     back to a real log return.
        /// </summary>

        public double PredictReturn(double[] inputs)
        {
            ArgumentNullException.ThrowIfNull(inputs);

            var scaled = InputScaler.Transform(inputs);
            var answer = Network.Predict(scaled);

            return TargetScaler.Inverse(answer)[0];
        }

        // ------------------------------------------------
        /// <summary>
        ///     Turns the predicted log return into a predicted close.
        /// </summary>

        public double PredictClose(double[] inputs, double baseClose)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(baseClose, 0.0);

            return baseClose * Math.Exp(PredictReturn(inputs));
        }
    }
}
