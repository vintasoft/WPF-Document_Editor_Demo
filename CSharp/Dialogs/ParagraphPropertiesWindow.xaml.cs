using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

using Vintasoft.Imaging;
using Vintasoft.Imaging.Office.DocumentEditor.UI;
using Vintasoft.Imaging.Office.Vmf;

using WpfDemosCommonCode;

namespace WpfDocumentEditorDemo
{
    /// <summary>
    /// A window that allows to view and change the paragraph properties.
    /// </summary>
    public partial class ParagraphPropertiesWindow : Window
    {

        #region Constants

        /// <summary>
        /// The value units.
        /// </summary>
        const UnitOfMeasure VALUE_UNITS = UnitOfMeasure.Points;

        #endregion



        #region Fields

        /// <summary>
        /// The document visual editor.
        /// </summary>
        DocumentVisualEditor _visualEditor;

        #endregion



        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ParagraphPropertiesWindow"/> class.
        /// </summary>
        public ParagraphPropertiesWindow()
        {
            InitializeComponent();

            foreach (VmfHorizontalAlignmentType alignmentType in Enum.GetValues(typeof(VmfHorizontalAlignmentType)))
                alignmentComboBox.Items.Add(alignmentType);

            foreach (VmfParagraphLineSpacingRule spacingRule in Enum.GetValues(typeof(VmfParagraphLineSpacingRule)))
                lineSpacingTypeComboBox.Items.Add(spacingRule);
        }

        #endregion



        #region Methods

        #region PUBLIC, STATIC

        /// <summary>
        /// Shows this window with current settings of the document visual editor.
        /// </summary>
        /// <param name="visualEditor">The document visual editor.</param>
        public static bool? ShowDialog(DocumentVisualEditor visualEditor)
        {
            ParagraphPropertiesWindow window = new ParagraphPropertiesWindow();
            window.Owner = Application.Current.MainWindow;
            window.SetVisualEditor(visualEditor);
            return window.ShowDialog();
        }


        #endregion


        #region PRIVATE

        /// <summary>
        /// Handles the Click event of buttonOk object.
        /// </summary>
        private void buttonOk_Click(object sender, RoutedEventArgs e)
        {
            if (SetSettings())
                DialogResult = true;
        }

        /// <summary>
        /// Handles the CheckedChanged event of spacingBeforeAutoCheckBox object.
        /// </summary>
        private void spacingBeforeAutoCheckBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            UpdateUI();
        }

        /// <summary>
        /// Handles the CheckedChanged event of spacingAfterAutoCheckBox object.
        /// </summary>
        private void spacingAfterAutoCheckBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            UpdateUI();
        }

        /// <summary>
        /// Handles the SelectionChanged event of lineSpacingTypeComboBox object.
        /// </summary>
        private void lineSpacingTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((VmfParagraphLineSpacingRule)lineSpacingTypeComboBox.SelectedItem == VmfParagraphLineSpacingRule.Scale)
                lineSpacingTextBox.Text = _visualEditor.UnitsConverter.NumberToString(1);
            else
                lineSpacingTextBox.Text = _visualEditor.UnitsConverter.DipNumberToString(16, VALUE_UNITS);
        }

        /// <summary>
        /// Handles the SelectionChanged event of specialIndentationComboBox object.
        /// </summary>
        private void specialIndentationComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateSpecialIndentationTextBox();

            UpdateUI();
        }

        /// <summary>
        /// Handles the SelectionChanged event of numberingComboBox object.
        /// </summary>
        private void numberingComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string[] descriptions = new string[0];
            string[] fonts = new string[0];

            ComboBoxItem item = (ComboBoxItem)numberingComboBox.SelectedItem;
            if (item != null)
            {
                DocumentParagraphNumbering numbering = (DocumentParagraphNumbering)item.Tag;
                if (numbering != null)
                {
                    descriptions = numbering.GetLevelNumberingDescription();
                    fonts = numbering.GetLevelFonts();
                }
            }

            SetNumberingDescription(numberingLevel0label, descriptions, fonts, 0);
            SetNumberingDescription(numberingLevel1label, descriptions, fonts, 1);
            SetNumberingDescription(numberingLevel2label, descriptions, fonts, 2);
            SetNumberingDescription(numberingLevel3label, descriptions, fonts, 3);
            SetNumberingDescription(numberingLevel4label, descriptions, fonts, 4);
            SetNumberingDescription(numberingLevel5label, descriptions, fonts, 5);
            SetNumberingDescription(numberingLevel6label, descriptions, fonts, 6);
            SetNumberingDescription(numberingLevel7label, descriptions, fonts, 7);
            SetNumberingDescription(numberingLevel8label, descriptions, fonts, 8);
        }

        /// <summary>
        /// Updates the user interface.
        /// </summary>
        private void UpdateUI()
        {
            spacingBeforeTextBox.IsEnabled = spacingBeforeAutoCheckBox.IsChecked != true;
            spacingAfterTextBox.IsEnabled = spacingAfterAutoCheckBox.IsChecked != true;
            specialIndentationTextBox.IsEnabled = specialIndentationComboBox.SelectedIndex > 0;
        }

        /// <summary>
        /// Sets the settings of document visual editor to this form UI.
        /// </summary>
        /// <param name="visualEditor">Spreadsheet visual editor.</param>
        private void SetVisualEditor(DocumentVisualEditor visualEditor)
        {
            _visualEditor = visualEditor;
            DocumentUnitsConverter unitsConverter = visualEditor.UnitsConverter;
            DocumentParagraphProperties paragraphProperties = visualEditor.ParagraphProperties;
            DocumentParagraphSpacingProperties paragraphSpacing = paragraphProperties.Spacing;

            alignmentComboBox.SelectedItem = paragraphProperties.HorizontalAlignment.Value;

            indentationLeftTextBox.Text = unitsConverter.DipNumberToString(paragraphProperties.Indentation.Left.Value, null);
            indentationRightTextBox.Text = unitsConverter.DipNumberToString(paragraphProperties.Indentation.Right.Value, null);

            if (paragraphProperties.Indentation.FirstLine > 0)
                specialIndentationComboBox.SelectedIndex = 1;
            else if (paragraphProperties.Indentation.Hanging > 0)
                specialIndentationComboBox.SelectedIndex = 2;
            else
                specialIndentationComboBox.SelectedIndex = 0;
            UpdateSpecialIndentationTextBox();

            spacingBeforeAutoCheckBox.IsChecked = paragraphSpacing.BeforeAutoSpacing.Value;
            spacingBeforeTextBox.Text = unitsConverter.DipNumberToString(paragraphSpacing.Before.Value, VALUE_UNITS);
            spacingAfterAutoCheckBox.IsChecked = paragraphSpacing.AfterAutoSpacing.Value;
            spacingAfterTextBox.Text = unitsConverter.DipNumberToString(paragraphSpacing.After.Value, VALUE_UNITS);
            lineSpacingTypeComboBox.SelectedItem = paragraphSpacing.LineRule.Value;
            if (paragraphSpacing.LineRule == VmfParagraphLineSpacingRule.Scale)
                lineSpacingTextBox.Text = unitsConverter.NumberToString(paragraphSpacing.Line.Value);
            else
                lineSpacingTextBox.Text = unitsConverter.DipNumberToString(paragraphSpacing.Line.Value, VALUE_UNITS);

            contextualSpacingCheckBox.IsChecked = paragraphProperties.ContextualSpacing.Value;

            windowControlCheckBox.IsChecked = paragraphProperties.WidowControl.Value;
            keepNextCheckBox.IsChecked = paragraphProperties.KeepNext.Value;
            keepLinesCheckBox.IsChecked = paragraphProperties.KeepLines.Value;
            pageBreakBeforeCheckBox.IsChecked = paragraphProperties.PageBreakBefore.Value;

            numberingComboBox.Items.Clear();
            ComboBoxItem unnumberedItem = new ComboBoxItem();
            unnumberedItem.Content = "(unnumbered)";
            numberingComboBox.Items.Add(unnumberedItem);
            foreach (DocumentParagraphNumbering numbering in visualEditor.GetNumberings())
            {
                ComboBoxItem item = new ComboBoxItem();
                item.Tag = numbering;

                string fontFamily = numbering.GetLevelFonts()[0];
                if (string.IsNullOrEmpty(fontFamily))
                    fontFamily = "Calibri";
                item.FontFamily = new FontFamily(fontFamily);

                item.Content = numbering.GetLevelsNumberingDescription(3, "  ");

                numberingComboBox.Items.Add(item);
            }

            numberingComboBox.SelectedIndex = 0;
            if (paragraphProperties.Numbering != null)
            {
                for (int i = 1; i < numberingComboBox.Items.Count; i++)
                {
                    ComboBoxItem item = (ComboBoxItem)numberingComboBox.Items[i];
                    DocumentParagraphNumbering numbering = (DocumentParagraphNumbering)item.Tag;

                    if (numbering.Id == paragraphProperties.Numbering.Id)
                    {
                        numberingComboBox.SelectedIndex = i;
                        break;
                    }
                }
            }

            UpdateUI();
        }

        /// <summary>
        /// Updates the special indentation text box.
        /// </summary>
        private void UpdateSpecialIndentationTextBox()
        {
            double? value = null;

            switch (specialIndentationComboBox.SelectedIndex)
            {
                case 1:
                    if (_visualEditor.ParagraphProperties.Indentation != null &&
                        _visualEditor.ParagraphProperties.Indentation.FirstLine != null)
                    {
                        value = _visualEditor.ParagraphProperties.Indentation.FirstLine;
                    }
                    else
                    {
                        value = 0;
                    }
                    break;

                case 2:
                    if (_visualEditor.ParagraphProperties.Indentation != null &&
                        _visualEditor.ParagraphProperties.Indentation.Hanging != null)
                    {
                        value = _visualEditor.ParagraphProperties.Indentation.Hanging;
                    }
                    else
                    {
                        value = 0;
                    }
                    break;

                default:
                    value = null;
                    break;
            }

            if (value == null)
            {
                specialIndentationTextBox.Text = string.Empty;
            }
            else
            {
                specialIndentationTextBox.Text = _visualEditor.UnitsConverter.DipNumberToString(
                   value.Value, VALUE_UNITS);
            }
        }

        /// <summary>
        /// Sets the settings to the document visual editor.
        /// </summary>
        private bool SetSettings()
        {
            try
            {
                DocumentUnitsConverter unitsConverter = _visualEditor.UnitsConverter;
                DocumentParagraphProperties paragraphProperties = new DocumentParagraphProperties();

                paragraphProperties.HorizontalAlignment = (VmfHorizontalAlignmentType)alignmentComboBox.SelectedItem;

                DocumentParagraphIndentationProperties indentation = new DocumentParagraphIndentationProperties();

                double indentationLeft;
                if (TryConvertNumberToDip(indentationLeftTextBox, out indentationLeft))
                    indentation.Left = indentationLeft;
                else
                    return false;

                double indentationRight;
                if (TryConvertNumberToDip(indentationRightTextBox, out indentationRight))
                    indentation.Right = indentationRight;
                else
                    return false;

                double value;
                if (specialIndentationComboBox.SelectedIndex == 1)
                {
                    if (TryConvertNumberToDip(specialIndentationTextBox, out value))
                        indentation.FirstLine = value;
                    else
                        return false;
                }
                else if (specialIndentationComboBox.SelectedIndex == 2)
                {
                    if (TryConvertNumberToDip(specialIndentationTextBox, out value))
                        indentation.Hanging = value;
                    else
                        return false;
                }
                paragraphProperties.Indentation = indentation;

                DocumentParagraphSpacingProperties paragraphSpacing = new DocumentParagraphSpacingProperties();

                paragraphSpacing.BeforeAutoSpacing = spacingBeforeAutoCheckBox.IsChecked;
                double spacingBefore;
                if (TryConvertNumberToDip(spacingBeforeTextBox, out spacingBefore))
                    paragraphSpacing.Before = spacingBefore;
                else
                    return false;

                paragraphSpacing.AfterAutoSpacing = spacingAfterAutoCheckBox.IsChecked;
                double spacingAfter;
                if (TryConvertNumberToDip(spacingAfterTextBox, out spacingAfter))
                    paragraphSpacing.After = spacingAfter;
                else
                    return false;

                paragraphSpacing.LineRule = (VmfParagraphLineSpacingRule)lineSpacingTypeComboBox.SelectedItem;
                double scale;
                if (paragraphSpacing.LineRule == VmfParagraphLineSpacingRule.Scale)
                {
                    if (TryConvertPositiveNumber(lineSpacingTextBox, out scale))
                        paragraphSpacing.Line = scale;
                    else
                        return false;
                }
                else
                {
                    double height;
                    if (TryConvertNumberToDip(lineSpacingTextBox, out height))
                        paragraphSpacing.Line = height;
                    else
                        return false;
                }
                paragraphProperties.Spacing = paragraphSpacing;

                paragraphProperties.ContextualSpacing = contextualSpacingCheckBox.IsChecked;

                paragraphProperties.WidowControl = windowControlCheckBox.IsChecked;
                paragraphProperties.KeepNext = keepNextCheckBox.IsChecked;
                paragraphProperties.KeepLines = keepLinesCheckBox.IsChecked;
                paragraphProperties.PageBreakBefore = pageBreakBeforeCheckBox.IsChecked;
                if (numberingComboBox.SelectedIndex > 0)
                {
                    ComboBoxItem item = (ComboBoxItem)numberingComboBox.SelectedItem;
                    DocumentParagraphNumbering numbering = (DocumentParagraphNumbering)item.Tag;

                    paragraphProperties.Numbering = _visualEditor.CreateParagraphNumberingProperties(numbering);
                }
                else
                {
                    paragraphProperties.Numbering = _visualEditor.CreateParagraphNumberingProperties(null);
                }

                _visualEditor.ParagraphProperties = paragraphProperties;
                return true;
            }
            catch (Exception ex)
            {
                DemosTools.ShowErrorMessage(ex);
                return false;
            }
        }

        /// <summary>
        /// Tries to convert number to the Device Independed Pixels (DIP).
        /// </summary>
        /// <param name="textBox">The text box that contains text to convert.</param>
        /// <param name="value">The converted value.</param>
        /// <returns><b>true</b> if text was converted successfully; otherwise, <b>false</b>.</returns>
        private bool TryConvertNumberToDip(TextBox textBox, out double value)
        {
            if (_visualEditor.UnitsConverter.TryConvertPosisiveNumberToDip(textBox.Text, out value))
            {
                return true;
            }
            else
            {
                DemosTools.ShowErrorMessage("Invalid value.");
                textBox.Focus();
                textBox.SelectAll();
                return false;
            }
        }

        /// <summary>
        /// Tries to convert string to a number.
        /// </summary>
        /// <param name="textBox">The text box that contains text to convert.</param>
        /// <param name="value">The converted value.</param>
        /// <returns><b>true</b> if text was converted successfully; otherwise, <b>false</b>.</returns>
        private bool TryConvertPositiveNumber(TextBox textBox, out double value)
        {
            if (_visualEditor.UnitsConverter.TryConvertNumber(textBox.Text, false, out value))
            {
                return true;
            }
            else
            {
                DemosTools.ShowErrorMessage("Invalid value.");
                textBox.SelectAll();
                return false;
            }
        }

        /// <summary>
        /// Sets the numbering description.
        /// </summary>
        /// <param name="label">The label.</param>
        /// <param name="descriptions">The descriptions.</param>
        /// <param name="fonts">The fonts.</param>
        /// <param name="index">The index.</param>
        private string SetNumberingDescription(Label label, string[] descriptions, string[] fonts, int index)
        {
            if (descriptions.Length > index)
                label.Content = descriptions[index];
            else
                label.Content = string.Empty;

            if (fonts.Length > index && !string.IsNullOrEmpty(fonts[index]))
                label.FontFamily = new FontFamily(fonts[index]);
            else
                label.FontFamily = new FontFamily("Calibri");

            return string.Empty;
        }

        #endregion

        #endregion

    }
}
