#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text.Json;

using AIWorkbench.Core.Images;
using AIWorkbench.Core.Training;

namespace AIWorkbench
{
    // ----------------------------------------------------
    /// <summary>
    ///     A window for teaching a network to sort pictures. Teach it some
    ///     categories, ask it about a picture, and when it is wrong, tell it
    ///     the right answer. It learns from that one correction without
    ///     starting over, and new categories can be added at any time.
    /// </summary>

    public partial class ImageLabForm : Form
    {
        private const int GridSize = 4;
        private const int HiddenCount = 16;
        private const string SessionFilter = "Image lab session (*.json)|*.json";
        private const string PictureFilter = "Pictures|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files|*.*";
        private IImageClassifier? _classifier;
        private RawImage? _asked;
        private string _guess = "";

        // ------------------------------------------------
        /// <summary>
        ///     Creates the window.
        /// </summary>

        public ImageLabForm()
        {
            InitializeComponent();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Centres the window on its parent, and keeps it on the screen.
        ///     Windows' own "centre on parent" setting is not reliable for a
        ///     window shown with Show, so the position is worked out here.
        /// </summary>
        /// <param name="e">
        ///     Not used.
        /// </param>

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if(Owner is null)
            {
                return;
            }

            var area = Screen.FromControl(Owner).WorkingArea;
            var x = Owner.Left + (Owner.Width - Width) / 2;
            var y = Owner.Top + (Owner.Height - Height) / 2;

            Location = new Point(Math.Max(area.Left, Math.Min(x, area.Right - Width)), Math.Max(area.Top, Math.Min(y, area.Bottom - Height)));
        }

        // ------------------------------------------------
        /// <summary>
        ///     Creates the classifier from the two names typed in.
        /// </summary>

        private void OnStart(object? sender, EventArgs e)
        {
            try
            {
                var names = new[] { _firstBox.Text.Trim(), _secondBox.Text.Trim() };

                _classifier = new ImageClassifier(new PixelGridFeatureExtractor(GridSize), names, Environment.TickCount, HiddenCount);
            }
            catch(ArgumentException ex)
            {
                Report($"Cannot start: {ex.Message}");

                return;
            }

            ShowStarted();

            Report("Started. Teach some pictures of each category, then ask about a new picture.");
        }

        // ------------------------------------------------
        /// <summary>
        ///     Saves the whole session: the categories, the model and the
        ///     remembered examples.
        /// </summary>

        private void OnSaveSession(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog { Filter = SessionFilter, DefaultExt = "json", Title = "Save image lab session" };

            if(_classifier is null || dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                using var stream = File.Create(dialog.FileName);

                _classifier.Save(stream);

                Report($"Saved the session to {Path.GetFileName(dialog.FileName)}.");
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
            {
                Report($"Could not save: {ex.Message}");
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Opens a saved session and carries on from it.
        /// </summary>

        private void OnOpenSession(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = SessionFilter, Title = "Open image lab session" };

            if(dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                using var stream = File.OpenRead(dialog.FileName);

                _classifier = ImageClassifier.Load(stream, new PixelGridFeatureExtractor(GridSize), Environment.TickCount);
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
            {
                Report($"Could not open {Path.GetFileName(dialog.FileName)}: {ex.Message}");

                return;
            }

            _asked = null;
            _guess = "";
            _actualCombo.Enabled = false;
            _fixButton.Enabled = false;
            _answerLabel.Text = "Choose a picture to ask the model about it.";

            ShowStarted();

            Report($"Opened {Path.GetFileName(dialog.FileName)}: {_classifier.Categories.Count} categories, {_classifier.MemoryCount} remembered examples.");
        }

        // ------------------------------------------------
        /// <summary>
        ///     Switches the window from "set up" to "ready to teach".
        /// </summary>

        private void ShowStarted()
        {
            _setupGroup.Enabled = false;
            _teachGroup.Enabled = true;
            _newGroup.Enabled = true;
            _askGroup.Enabled = true;
            _saveButton.Enabled = true;

            RefreshCategories();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Teaches the chosen pictures as the chosen category.
        /// </summary>

        private void OnTeach(object? sender, EventArgs e)
        {
            if(_classifier is null || _teachCombo.SelectedItem is not string category)
            {
                return;
            }

            var images = ChooseAndLoadPictures();

            if(images.Count == 0)
            {
                return;
            }

            var examples = images.Select(i => new LabelledImage(i, category)).ToList();

            Learn($"Taught {examples.Count} picture(s) as '{category}'", () => _classifier!.Teach(examples, (int)_replayBox.Value, Options()));
        }

        // ------------------------------------------------
        /// <summary>
        ///     Adds a new category from the chosen pictures.
        /// </summary>

        private void OnNewCategory(object? sender, EventArgs e)
        {
            var name = _newBox.Text.Trim();

            if(_classifier is null)
            {
                return;
            }

            if(name.Length == 0)
            {
                Report("Type a name for the new category first.");

                return;
            }

            if(_classifier.Categories.Contains(name, StringComparer.OrdinalIgnoreCase))
            {
                Report($"There is already a category called '{name}'.");

                return;
            }

            var images = ChooseAndLoadPictures();

            if(images.Count == 0)
            {
                return;
            }

            if(Learn($"Added category '{name}' from {images.Count} picture(s)", () => _classifier!.AddCategory(name, images, (int)_replayBox.Value, Options())))
            {
                _newBox.Clear();

                RefreshCategories();
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Shows a picture and the model's answer for it.
        /// </summary>

        private void OnAsk(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = PictureFilter, Title = "Choose a picture to classify" };

            if(_classifier is null || dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _asked = BitmapConverter.Load(dialog.FileName);

                var old = _picture.Image;

                _picture.Image = BitmapConverter.LoadForDisplay(dialog.FileName);
                old?.Dispose();
            }
            catch(Exception ex) when(IsPictureError(ex))
            {
                Report($"Could not read {Path.GetFileName(dialog.FileName)}: {ex.Message}");

                return;
            }

            ShowAnswer();

            _actualCombo.Enabled = true;
            _fixButton.Enabled = true;
            _actualCombo.SelectedItem = _guess;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Teaches the picture on screen as the category the user chose.
        /// </summary>

        private void OnFix(object? sender, EventArgs e)
        {
            if(_classifier is null || _asked is null || _actualCombo.SelectedItem is not string actual)
            {
                return;
            }

            if(string.Equals(actual, _guess, StringComparison.OrdinalIgnoreCase))
            {
                Report($"The model already says '{actual}' for this picture. Choose the right answer if it is wrong.");

                return;
            }

            var example = new LabelledImage(_asked, actual);

            if(Learn($"Corrected: the picture is '{actual}', not '{_guess}'", () => _classifier!.Teach([example], (int)_replayBox.Value, Options())))
            {
                ShowAnswer();
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Writes the model's guess and its score for each category.
        /// </summary>

        private void ShowAnswer()
        {
            var scores = _classifier!.Score(_asked!);
            var lines = new List<string>();

            _guess = _classifier.Classify(_asked!);

            lines.Add($"The model says: {_guess}");
            lines.Add("");
            lines.Add("Its score for each category (0 = no, 1 = yes):");

            for(var i = 0; i < scores.Length; i++)
            {
                lines.Add($"  {_classifier.Categories[i]}: {scores[i]:0.000}");
            }

            _answerLabel.Text = string.Join(Environment.NewLine, lines);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Lets the user pick picture files and reads them. A file that
        ///     cannot be read is reported and skipped.
        /// </summary>

        private List<RawImage> ChooseAndLoadPictures()
        {
            var retVal = new List<RawImage>();

            using var dialog = new OpenFileDialog { Filter = PictureFilter, Multiselect = true, Title = "Choose pictures" };

            if(dialog.ShowDialog(this) != DialogResult.OK)
            {
                return retVal;
            }

            foreach(var path in dialog.FileNames)
            {
                try
                {
                    retVal.Add(BitmapConverter.Load(path));
                }
                catch(Exception ex) when(IsPictureError(ex))
                {
                    Report($"Skipped {Path.GetFileName(path)}: {ex.Message}");
                }
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Runs a lesson and reports the outcome. Returns false when it fails.
        /// </summary>

        private bool Learn(string what, Func<TrainingResult> lesson)
        {
            UseWaitCursor = true;

            try
            {
                var result = lesson();

                Report($"{what}: {result.EpochsRun} rounds, final loss {result.FinalLoss:0.0000}.");

                return true;
            }
            catch(ArgumentException ex)
            {
                Report($"Could not learn: {ex.Message}");

                return false;
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Fills the category lists from the classifier.
        /// </summary>

        private void RefreshCategories()
        {
            var categories = _classifier!.Categories.Cast<object>().ToArray();

            foreach(var box in new[] { _teachCombo, _actualCombo })
            {
                box.Items.Clear();
                box.Items.AddRange(categories);
                box.SelectedIndex = 0;
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     How each lesson is trained.
        /// </summary>

        private static TrainingOptions Options()
        {
            return new TrainingOptions { Epochs = 2000, TargetLoss = 0.02 };
        }

        // ------------------------------------------------
        /// <summary>
        ///     True for the errors a bad or unreadable picture file causes.
        /// </summary>

        private static bool IsPictureError(Exception ex)
        {
            return ex is IOException or UnauthorizedAccessException or ArgumentException or OutOfMemoryException;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Adds a line to the log.
        /// </summary>

        private void Report(string text)
        {
            _log.AppendText(text + Environment.NewLine);
        }
    }
}
