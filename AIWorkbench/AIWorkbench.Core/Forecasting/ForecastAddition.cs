#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     What happened when a new trading day was added: how many lessons
    ///     it completed, how wrong the model had been about them before
    ///     learning them, and how the learning went.
    /// </summary>
    /// <param name="Date">
    ///     The day that was added.
    /// </param>
    /// <param name="LessonsLearned">
    ///     How many lessons the day completed and the model learned. A day
    ///     completes the lesson from one horizon earlier, whose answer is now
    ///     known. 
    /// </param>
    /// <param name="ErrorBefore">
    ///     The mean absolute error, in log-return units, of the model's
    ///     predictions for those lessons before it learned them. This is an
    ///     honest out-of-sample miss. It is 0 when there were no lessons.
    /// </param>
    /// <param name="Training">
    ///     How the learning went, or null if there was nothing to learn.
    /// </param>

    public readonly record struct ForecastAddition(DateOnly Date, int LessonsLearned, double ErrorBefore, TrainingResult? Training);
 }