using System.Windows;

using Vintasoft.Imaging;
using Vintasoft.Imaging.Office.DocumentEditor.UI;
using Vintasoft.Imaging.Wpf;

namespace WpfDocumentEditorDemo
{
    /// <summary>
    /// A window that allows to view and change the settings of the document visual editor.
    /// </summary>
    public partial class DocumentVisualEditorSettingsWindow : Window
    {

        #region Fields

        /// <summary>
        /// The document visual editor.
        /// </summary>
        DocumentVisualEditor _visualEditor;

        #endregion



        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentVisualEditorSettingsWindow"/> class.
        /// </summary>
        public DocumentVisualEditorSettingsWindow()
        {
            InitializeComponent();

            defaultUnitsComboBox.Items.Add(UnitOfMeasure.Centimeters);
            defaultUnitsComboBox.Items.Add(UnitOfMeasure.Millimeters);
            defaultUnitsComboBox.Items.Add(UnitOfMeasure.Inches);
        }

        #endregion



        #region Methods

        /// <summary>
        /// Shows this window with current settings of document visual editor.
        /// </summary>
        /// <param name="visualEditor">The document visual editor.</param>
        public static bool? ShowDialog(DocumentVisualEditor visualEditor)
        {
            DocumentVisualEditorSettingsWindow window = new DocumentVisualEditorSettingsWindow();
            window.Owner = Application.Current.MainWindow;
            window.SetVisualEditor(visualEditor);
            return window.ShowDialog();
        }


        /// <summary>
        /// Sets the visual editor settings to this window UI.
        /// </summary>
        /// <param name="visualEditor">The document visual editor.</param>
        private void SetVisualEditor(DocumentVisualEditor visualEditor)
        {
            _visualEditor = visualEditor;
            UpdateUI();
        }

        /// <summary>
        /// Updates the user interface.
        /// </summary>
        private void UpdateUI()
        {
            asyncModeCheckBox.IsChecked = _visualEditor.AsyncEdit;
            textSelectionColorPanelControl.Color = VintasoftWpfConverter.Convert(_visualEditor.ContentSelectionColor);
            backgroundColorPanelControl.Color = VintasoftWpfConverter.Convert(_visualEditor.BackColor);
            showInvisibleTableBordersCheckBox.IsChecked = _visualEditor.ShowInvisibleTableBorders;
            defaultUnitsComboBox.SelectedItem = _visualEditor.UnitsConverter.DefaultUnits;
        }

        /// <summary>
        /// Sets the settings.
        /// </summary>
        private void SetSettings()
        {
            _visualEditor.AsyncEdit = asyncModeCheckBox.IsChecked == true;
            _visualEditor.ContentSelectionColor = VintasoftWpfConverter.Convert(textSelectionColorPanelControl.Color);
            _visualEditor.BackColor = VintasoftWpfConverter.Convert(backgroundColorPanelControl.Color);
            _visualEditor.ShowInvisibleTableBorders = showInvisibleTableBordersCheckBox.IsChecked == true;
            _visualEditor.UnitsConverter.DefaultUnits = (UnitOfMeasure)defaultUnitsComboBox.SelectedItem;
        }

        /// <summary>
        /// Handles the Click event of buttonOk object.
        /// </summary>
        private void buttonOk_Click(object sender, RoutedEventArgs e)
        {
            SetSettings();
            DialogResult = true;
        }

        #endregion

    }
}
