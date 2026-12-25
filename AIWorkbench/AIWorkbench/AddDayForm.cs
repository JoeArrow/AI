#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Market;

namespace AIWorkbench
{
    // ----------------------------------------------------
    /// <summary>
    ///     Asks for the numbers of one trading day, such as today's once the
    ///     market has closed.
    /// </summary>

    public partial class AddDayForm : Form
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates the dialog.
        /// </summary>
        /// <param name="lastDate">
        ///     The newest day already loaded. The date starts at the next
        ///     weekday after it.
        /// </param>
        /// <param name="lastClose">
        ///     That day's close. The four prices start there, so only the
        ///     ones that differ need typing.
        /// </param>

        public AddDayForm(DateOnly lastDate, double lastClose)
        {
            InitializeComponent();

            var next = lastDate.AddDays(1);

            while(next.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                next = next.AddDays(1);
            }

            _datePicker.Value = next.ToDateTime(TimeOnly.MinValue);

            var close = Math.Round((decimal)Math.Min(lastClose, (double)_closeBox.Maximum), 2);

            _openBox.Value = close;
            _highBox.Value = close;
            _lowBox.Value = close;
            _closeBox.Value = close;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The day that was entered, once the dialog has been accepted.
        /// </summary>

        public PriceBar? Bar { get; private set; }

        // ------------------------------------------------
        /// <summary>
        ///     Checks the numbers and closes the dialog, or says what is
        ///     wrong with them.
        /// </summary>

        private void OnAdd(object? sender, EventArgs e)
        {
            try
            {
                Bar = new PriceBar(DateOnly.FromDateTime(_datePicker.Value), (double)_openBox.Value, (double)_highBox.Value, (double)_lowBox.Value, (double)_closeBox.Value, (double)_volumeBox.Value);
            }
            catch(ArgumentException ex)
            {
                _messageLabel.Text = ex.Message;

                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}
