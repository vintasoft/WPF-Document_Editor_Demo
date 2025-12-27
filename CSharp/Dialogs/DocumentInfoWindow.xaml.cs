using System.Windows;

using Vintasoft.Imaging.Office.DocumentEditor.UI;

namespace WpfDocumentEditorDemo
{
    /// <summary>
    /// A window that allows to view and change the document information.
    /// </summary>
    public partial class DocumentInfoWindow : Window
    {

        #region Fields

        /// <summary>
        /// The document visual editor.
        /// </summary>
        DocumentVisualEditor _visualEditor;

        #endregion



        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentInfoWindow"/> class.
        /// </summary>
        public DocumentInfoWindow()
        {
            InitializeComponent();
        }

        #endregion



        #region Methods

        /// <summary>
        /// Shows this window with current document information.
        /// </summary>
        /// <param name="visualEditor">The document visual editor.</param>
        public static bool? ShowDialog(DocumentVisualEditor visualEditor)
        {
            DocumentInfoWindow window = new DocumentInfoWindow();
            window.Owner = Application.Current.MainWindow;
            window.SetVisualEditor(visualEditor);
            return window.ShowDialog();
        }


        /// <summary>
        /// Sets the document information properties to this window UI.
        /// </summary>
        /// <param name="visualEditor">The document visual editor.</param>
        private void SetVisualEditor(DocumentVisualEditor visualEditor)
        {
            _visualEditor = visualEditor;
            UpdateUI();
        }

        /// <summary>
        /// Updates the user interface of this window.
        /// </summary>
        private void UpdateUI()
        {
            DocumentInformationProperties info = _visualEditor.DocumentInformation;

            titleTextBox.Text = info.Title;
            subjectTextBox.Text = info.Subject;
            creatorTextBox.Text = info.Creator;
            categoryTextBox.Text = info.Category;
            keywordsTextBox.Text = info.Keywords;
            descriptionTextBox.Text = info.Description;
            createdTextBox.Text = info.CreatedDate.ToString();
            modifiedTextBox.Text = info.ModifiedDate.ToString();
            lastModifiedByTextBox.Text = info.LastModifiedBy;
            printedTextBox.Text = info.PrintedDate.ToString();
        }

        /// <summary>
        /// Handles the Click event of buttonOk object.
        /// </summary>
        private void buttonOk_Click(object sender, RoutedEventArgs e)
        {
            DocumentInformationProperties info = _visualEditor.DocumentInformation.Clone();

            info.Title = titleTextBox.Text;
            info.Subject = subjectTextBox.Text;
            info.Creator = creatorTextBox.Text;
            info.Description = descriptionTextBox.Text;
            info.Category = categoryTextBox.Text;
            info.Keywords = keywordsTextBox.Text;

            // if information is changed
            if (!Equals(info, _visualEditor.DocumentInformation))
                // set information to the document visual editor
                _visualEditor.DocumentInformation = info;

            DialogResult = true;
        }

        #endregion

    }
}
