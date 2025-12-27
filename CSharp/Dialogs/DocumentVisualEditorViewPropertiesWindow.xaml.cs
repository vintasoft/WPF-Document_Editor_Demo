using System.Windows;

using Vintasoft.Imaging.Office.DocumentEditor.UI;

namespace WpfDocumentEditorDemo
{
    /// <summary>
    /// A window that allows to view and change the page view settings of document editor.
    /// </summary>
    public partial class DocumentVisualEditorViewPropertiesWindow : Window
    {

        #region Fields

        /// <summary>
        /// The document visual editor.
        /// </summary>
        DocumentVisualEditor _visualEditor;

        #endregion



        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentVisualEditorViewPropertiesWindow"/> class.
        /// </summary>
        public DocumentVisualEditorViewPropertiesWindow()
        {
            InitializeComponent();

            viewModeComboBox.Items.Add(DocumentViewMode.Vertical);
            viewModeComboBox.Items.Add(DocumentViewMode.Horizontal);
        }

        #endregion



        #region Methods

        /// <summary>
        /// Shows this window with current settings of document visual editor.
        /// </summary>
        /// <param name="visualEditor">The document visual editor.</param>
        public static bool? ShowDialog(DocumentVisualEditor visualEditor)
        {
            DocumentVisualEditorViewPropertiesWindow window = new DocumentVisualEditorViewPropertiesWindow();
            window.Owner = Application.Current.MainWindow;
            window.SetVisualEditor(visualEditor);
            return window.ShowDialog();
        }


        /// <summary>
        /// Sets the settings of document visual editor to this window UI.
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
            viewModeComboBox.SelectedItem = _visualEditor.ViewMode;
            pagesNumericUpDown.Value = _visualEditor.PagesInLine;
            pagePaddingNumericUpDown.Value = _visualEditor.PagePadding;
        }

        /// <summary>
        /// Sets the settings.
        /// </summary>
        private void SetSettings()
        {
            _visualEditor.ViewMode = (DocumentViewMode)viewModeComboBox.SelectedItem;
            _visualEditor.PagesInLine = (int)pagesNumericUpDown.Value;
            _visualEditor.PagePadding = (int)pagePaddingNumericUpDown.Value;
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
