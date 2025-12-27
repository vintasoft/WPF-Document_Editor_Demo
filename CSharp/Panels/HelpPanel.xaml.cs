using System.Text;
using System.Windows;
using System.Windows.Controls;

using WpfDemosCommonCode;

namespace WpfDocumentEditorDemo
{
    /// <summary>
    /// Provides the "Help" panel.
    /// </summary>
    public partial class HelpPanel : UserControl
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HelpPanel"/> class.
        /// </summary>
        public HelpPanel()
        {
            InitializeComponent();
        }

        #endregion



        #region Methods   

        #region PUBLIC

        /// <summary>
        /// Shows the about dialog.
        /// </summary>
        public void ShowAboutDialog()
        {
            StringBuilder description = new StringBuilder();

            description.AppendLine("This project demonstrates the following SDK capabilities:");
            description.AppendLine();
            description.AppendLine("- Create a new or open an existing DOCX document.");
            description.AppendLine();
            description.AppendLine("- Display and print document.");
            description.AppendLine();
            description.AppendLine("- Add/change/delete text content in document.");
            description.AppendLine();
            description.AppendLine("- Change text properties (font, font size, bold, italic, text color, ...) in a document.");
            description.AppendLine();
            description.AppendLine("- Change paragraph properties (style, text alignment, text indent, list style, ...) in a document.");
            description.AppendLine();
            description.AppendLine("- Insert/delete page break.");
            description.AppendLine();
            description.AppendLine("- Add/edit/delete header or footer.");
            description.AppendLine();
            description.AppendLine("- Change page settings.");
            description.AppendLine();
            description.AppendLine("- Change settings of page columns.");
            description.AppendLine();
            description.AppendLine("- Save changes in DOCX document.");
            description.AppendLine();
            description.AppendLine("- Export DOCX document to a PDF format.");
            description.AppendLine();
            description.AppendLine();
            description.AppendLine();
            description.AppendLine("The project is available in C# and VB.NET for Visual Studio .NET.");


            WpfAboutBoxBaseWindow dlg = new WpfAboutBoxBaseWindow("vsoffice-dotnet");
            dlg.Description = description.ToString();
            dlg.Owner = Application.Current.MainWindow;
            dlg.ShowDialog();
        }

        #endregion


        #region PRIVATE

        /// <summary>
        /// Handles the Click event of aboutButton object.
        /// </summary>
        private void aboutButton_Click(object sender, RoutedEventArgs e)
        {
            ShowAboutDialog();
        }

        #endregion

        #endregion

    }
}
