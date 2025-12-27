using System.Windows;

using Vintasoft.Imaging.Office.DocumentEditor.UI;
using Vintasoft.Imaging.Office.Vmf.UI;

namespace WpfDocumentEditorDemo
{
    /// <summary>
    /// A window that allows to manipulate the document bookmarks.
    /// </summary>
    public partial class BookmarksWindow : Window
    {

        #region Fields

        /// <summary>
        /// The visual editor.
        /// </summary>
        DocumentVisualEditor _visualEditor;

        /// <summary>
        /// The document bookmarks.
        /// </summary>
        VmfContentBookmarkInfo[] _bookmarks;

        #endregion



        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BookmarksWindow"/> class.
        /// </summary>
        public BookmarksWindow()
        {
            InitializeComponent();
        }

        #endregion



        #region Methods

        /// <summary>
        /// Shows this window with current document visual editor settings.
        /// </summary>
        /// <param name="visualEditor">The document visual editor.</param>
        public static bool? ShowDialog(DocumentVisualEditor visualEditor)
        {
            BookmarksWindow window = new BookmarksWindow();
            window.Owner = Application.Current.MainWindow;
            window.SetVisualEditor(visualEditor);
            return window.ShowDialog();
        }


        /// <summary>
        /// Sets the document visual editor settings to this window UI.
        /// </summary>
        /// <param name="visualEditor">The document visual editor.</param>
        private void SetVisualEditor(DocumentVisualEditor visualEditor)
        {
            _visualEditor = visualEditor;
            UpdateBookmarkList();
        }

        /// <summary>
        /// Updates the bookmark list.
        /// </summary>
        private void UpdateBookmarkList()
        {
            _bookmarks = _visualEditor.GetBookmarks();

            bookmarksListBox.Items.Clear();
            foreach (VmfContentBookmarkInfo bookmark in _bookmarks)
            {
                bookmarksListBox.Items.Add(bookmark);
            }
        }

        /// <summary>
        /// Handles the Click event of buttonClose object.
        /// </summary>
        private void buttonClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Handles the Click event of buttonGoTo object.
        /// </summary>
        private void buttonGoTo_Click(object sender, RoutedEventArgs e)
        {
            if (bookmarksListBox.SelectedItem != null)
                _visualEditor.SelectFragment((VmfContentBookmarkInfo)(bookmarksListBox.SelectedItem));
        }

        #endregion

    }
}
