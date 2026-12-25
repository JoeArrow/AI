#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Windows;

namespace Fractals;

// --------------------------------------------------------
/// <summary>Displays the help text.</summary>

public partial class HelpWindow : Window
{
    // ----------------------------------------------------
    /// <summary>Creates the help window.</summary>
    /// <param name="text">The help to show.</param>

    public HelpWindow(string text)
    {
        InitializeComponent();
        HelpText.Text = text;
    }
}
