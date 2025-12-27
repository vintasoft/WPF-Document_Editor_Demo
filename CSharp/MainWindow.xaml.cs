using System;
using System.IO;
using System.Windows;
using System.Windows.Input;

using Microsoft.Win32;

using Vintasoft.Imaging;
using Vintasoft.Imaging.Codecs.Decoders;
using Vintasoft.Imaging.Office.DocumentEditor.UI;
using Vintasoft.Imaging.Office.OpenXml;
using Vintasoft.Imaging.Office.Vmf.UI;
using Vintasoft.Imaging.Office.Wpf.UI;
using Vintasoft.Imaging.Wpf.Print;

using WpfDemosCommonCode;
using WpfDemosCommonCode.CustomControls;
using WpfDemosCommonCode.Imaging;
using WpfDemosCommonCode.Imaging.Codecs;

namespace WpfDocumentEditorDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        #region Fields

        /// <summary>
        /// The document converter.
        /// </summary>
        DocumentConverter _documentConverter;

        /// <summary>
        /// The document layout settings manager.
        /// </summary>
        ImageCollectionDocxLayoutSettingsManager _layoutSettingsManager;

        /// <summary>
        /// A value indicating whether the layout settings are initialized.
        /// </summary>
        bool _isLayoutSettingsInitialized = true;

        /// <summary> 
        /// The export file dialog.
        /// </summary>
        SaveFileDialog _exportFileDialog = new SaveFileDialog();

        /// <summary> 
        /// The open document file dialog.
        /// </summary>
        OpenFileDialog _openDocumentFileDialog = new OpenFileDialog();

        /// <summary> 
        /// The save document file dialog.
        /// </summary>
        SaveFileDialog _saveDocumentFileDialog = new SaveFileDialog();

        /// <summary> 
        /// The print manager.
        /// </summary>
        WpfImagePrintManager _imagePrintManager = new WpfImagePrintManager();

        /// <summary>
        /// Help panel.
        /// </summary>
        HelpPanel _helpPanel;

        #endregion



        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// </summary>
        public MainWindow()
        {
            // set CustomFontProgramsController for all opened documents
            CustomFontProgramsController.SetDefaultFontProgramsController();

            InitializeComponent();

            Title = "VintaSoft WPF Document Editor Demo v" + ImagingGlobalSettings.ProductVersion;

            // set current user name
            DocumentVisualEditor.CurrentUserName = Environment.UserName;

            _documentConverter = new DocumentConverter();
            _layoutSettingsManager = new ImageCollectionDocxLayoutSettingsManager(_documentConverter.Images);
            _layoutSettingsManager.LayoutSettings = new DocxDocumentLayoutSettings();

            // set file filter for file dialog
            CodecsFileFilters.SetFilters(_exportFileDialog, false);
            _exportFileDialog.Filter += "|HTML files|*.html";

            string[] filters = _exportFileDialog.Filter.Split('|');
            // for each file filter
            for (int i = 1; i < filters.Length; i++)
            {
                // if filter represents PDF encoder
                if (filters[i].ToUpperInvariant().Contains("PDF"))
                    // specify that PDF format must be used as the default export format
                    _exportFileDialog.FilterIndex = i / 2 + 1;
            }

            // set folder with test files as initial folder for the file dialog
            DemosTools.SetTestFilesFolder(_openDocumentFileDialog);

            _openDocumentFileDialog.Filter = "DOCX files|*.docx";
            _saveDocumentFileDialog.Filter = "DOCX files|*.docx";

            // subscribe to the DocumentVisualEditor events
            VisualEditor.NeedLayoutChanged += VisualEditor_NeedLayoutChanged;
            VisualEditor.DocumentChanged += VisualEditor_DocumentChanged;
            VisualEditor.UriOpen += VisualEditor_UriOpen;
            VisualEditor.FocusedHyperlinkChanged += VisualEditor_FocusedHyperlinkChanged;
            VisualEditor.InitializationStarted += VisualEditor_Initialization;
            VisualEditor.InitializationFinished += VisualEditor_Initialization;
            VisualEditor.SynchronizationException += VisualEditor_SynchronizationException;

            // set default page print settings
            _imagePrintManager.PrintScaleMode = Vintasoft.Imaging.Print.PrintScaleMode.BestFit;

            // add custom panels to the MainMenuPanel
            AddCustomPanels();
        }

  
        #endregion



        #region Properties

        /// <summary>
        /// Gets the document visual editor.
        /// </summary>
        internal DocumentVisualEditor VisualEditor
        {
            get
            {
                return documentEditor1.VisualEditor;
            }
        }

        #endregion



        #region Methods

        #region Document Visual Editor

        /// <summary>
        /// Handles the SynchronizationException event of the VisualEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExceptionEventArgs"/> instance containing the event data.</param>
        private void VisualEditor_SynchronizationException(object sender, ExceptionEventArgs e)
        {
            DemosTools.ShowErrorMessage(e.Exception);
        }

        /// <summary>
        /// Handles the UriOpen event of the VisualEditor.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DocumentUriEventArgs"/> instance containing the event data.</param>
        private void VisualEditor_UriOpen(object sender, DocumentUriEventArgs e)
        {
            try
            {
                Uri uri = new Uri(e.Uri);
                DemosTools.OpenBrowser(uri.AbsoluteUri);
            }
            catch
            {
                DemosTools.ShowWarningMessage("The URI is not valid: " + e.Uri);
            }
        }

        /// <summary>
        /// Handles the Initialization event of the VisualEditor.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void VisualEditor_Initialization(object sender, EventArgs e)
        {
            UpdateVisualEditorStatus();
        }

        /// <summary>
        /// Handles the NeedLayoutChanged event of the VisualEditor.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void VisualEditor_NeedLayoutChanged(object sender, EventArgs e)
        {
            UpdateVisualEditorStatus();
        }

        /// <summary>
        /// Handles the FocusedHyperlinkChanged event of the VisualEditor.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="Vintasoft.Imaging.PropertyChangedEventArgs{VmfContentHyperlinkInfo}"/> instance containing the event data.</param>
        private void VisualEditor_FocusedHyperlinkChanged(object sender, Vintasoft.Imaging.PropertyChangedEventArgs<VmfContentHyperlinkInfo> e)
        {
            UpdateVisualEditorStatus();
        }

        /// <summary>
        /// Handles the DocumentChanged event of the VisualEditor.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void VisualEditor_DocumentChanged(object sender, EventArgs e)
        {
            UpdateFileInfoUI();
        }

        /// <summary>
        /// Updates the user interface with file information.
        /// </summary>
        private void UpdateFileInfoUI()
        {
            string fileName = documentEditor1.MainMenuPanel.FilePanel.Filename;
            Title = "VintaSoft WPF Document Editor Demo v" + ImagingGlobalSettings.ProductVersion;
            if (fileName != null)
                Title = Title + " - " + fileName;
            if (VisualEditor.IsDocumentChanged)
                Title = Title + "*";
        }

        /// <summary>
        /// Updates the status of document visual editor.
        /// </summary>
        private void UpdateVisualEditorStatus()
        {
            if (VisualEditor.EditorSource == null)
                viewerStatusLabel.Content = "";
            else if (VisualEditor.IsInitializing)
                viewerStatusLabel.Content = "Initializing...";
            else if (VisualEditor.FocusedHyperlink != null)
                viewerStatusLabel.Content = "Link: " + VisualEditor.FocusedHyperlink.Uri;
            else if (VisualEditor.NeedLayout)
                viewerStatusLabel.Content = "Processing...";
            else
                viewerStatusLabel.Content = "Ready";
        }

        #endregion


        #region Document Editor Control

        /// <summary>
        /// Handles the ExportFile event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ExportFile(object sender, EventArgs e)
        {
            _exportFileDialog.FileName = Path.GetFileNameWithoutExtension(documentEditor1.MainMenuPanel.FilePanel.Filename);
            if (_exportFileDialog.ShowDialog() == true)
            {
                try
                {
                    string extension = Path.GetExtension(_exportFileDialog.FileName);

                    if (!InitLayoutSettings())
                        return;

                    // create a temporary stream
                    using (MemoryStream tempStream = new MemoryStream())
                    {
                        // save DOCX file to a temporary stream
                        VisualEditor.SaveDocumentTo(tempStream);

                        // if document must be exported to the HTML format
                        if (Path.GetExtension(_exportFileDialog.FileName).ToUpperInvariant().StartsWith(".HTM"))
                        {
                            // convert document to the HTML format
                            using (Stream outputStream = File.Create(_exportFileDialog.FileName))
                            {
                                HtmlConverterSettings htmlSettings = new HtmlConverterSettings();
                                htmlSettings.EmbedResources = true;
                                OpenXmlDocumentConverter.ConvertDocxToHtml(tempStream, outputStream, htmlSettings);
                            }
                        }
                        else
                        {
                            // add DOCX file to the image collection of document converter
                            _documentConverter.Images.Add(tempStream);

                            // create dialog that displays progress for document conversion process
                            ActionProgressWindow dlg = new ActionProgressWindow(ExportDocument, 1, "Export document");
                            // specify that dialog should be closed when conversion is finished
                            dlg.CloseAfterComplete = true;
                            // show dialog and run conversion process
                            dlg.RunAndShowDialog(this);

                            // clear image collection of document converter
                            _documentConverter.Images.ClearAndDisposeItems();
                        }
                    }

                }
                catch (Exception ex)
                {
                    DemosTools.ShowErrorMessage(ex);
                }
            }
        }

        /// <summary>
        /// Handles the VisualEditorError event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="Vintasoft.Imaging.ExceptionEventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_VisualEditorError(object sender, Vintasoft.Imaging.ExceptionEventArgs e)
        {
            DemosTools.ShowErrorMessage(e.Exception);
        }

        /// <summary>
        /// Handles the SaveChangesRequest event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ActionRequestEventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_SaveChangesRequest(object sender, ActionRequestEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Current document is changed. Do you want to save changes?",
                "New Document",
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question,
                MessageBoxResult.Cancel);
            switch (result)
            {
                case MessageBoxResult.Yes:
                    e.AllowAction = true;
                    break;

                case MessageBoxResult.No:
                    break;

                case MessageBoxResult.Cancel:
                    e.Cancel = true;
                    break;
            }
        }

        /// <summary>
        /// Handles the SaveAsRequest event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FilenameEventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_SaveAsRequest(object sender, FilenameEventArgs e)
        {
            _saveDocumentFileDialog.FileName = documentEditor1.MainMenuPanel.FilePanel.Filename;
            if (_saveDocumentFileDialog.ShowDialog() == true)
            {
                e.Filename = _saveDocumentFileDialog.FileName;
                e.AllowAction = true;
            }
            else
            {
                e.Filename = null;
                e.AllowAction = false;
            }
        }

        /// <summary>
        /// Handles the OpenFileRequest event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="Vintasoft.Imaging.Office.UI.FilenameEventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_OpenFileRequest(object sender, FilenameEventArgs e)
        {
            e.Filename = null;
            e.AllowAction = false;

            // show dialog for opening the DOCX file
            if (_openDocumentFileDialog.ShowDialog() == true)
            {
                // get file path from open dialog
                string filename = _openDocumentFileDialog.FileName;

                e.Filename = filename;
                e.AllowAction = true;
            }
        }

        /// <summary>
        /// Handles the FilenameChanged event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_FilenameChanged(object sender, EventArgs e)
        {
            UpdateFileInfoUI();
        }

        /// <summary>
        /// Handles the ShowVisualEditorOptions event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ShowVisualEditorOptions(object sender, EventArgs e)
        {
            DocumentVisualEditorSettingsWindow.ShowDialog(VisualEditor);
        }

        /// <summary>
        /// Handles the ShowBookmarkDialog event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ShowBookmarkDialog(object sender, EventArgs e)
        {
            BookmarksWindow.ShowDialog(VisualEditor);
        }

        /// <summary>
        /// Handles the ColorRequest event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ColorEventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ColorRequest(object sender, ColorEventArgs e)
        {
            ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
            colorPickerDialog.StartingColor = e.Color;
            colorPickerDialog.CanEditAlphaChannel = false;
            if (colorPickerDialog.ShowDialog() == true)
            {
                e.Color = colorPickerDialog.SelectedColor;
                e.AllowAction = true;
            }
        }

        /// <summary>
        /// Handles the TextPropertiesRequest event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_TextPropertiesRequest(object sender, EventArgs e)
        {
            TextPropertiesWindow.ShowDialog(VisualEditor);
        }

        /// <summary>
        /// Handles the ParagraphPropertiesRequest event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ParagraphPropertiesRequest(object sender, EventArgs e)
        {
            ParagraphPropertiesWindow.ShowDialog(VisualEditor);
        }

        /// <summary>
        /// Handles the ViewPropertiesRequest event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ViewPropertiesRequest(object sender, EventArgs e)
        {
            DocumentVisualEditorViewPropertiesWindow.ShowDialog(VisualEditor);
        }

        /// <summary>
        /// Handles the ShowDocumentInfo event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ShowDocumentInfo(object sender, EventArgs e)
        {
            DocumentInfoWindow.ShowDialog(VisualEditor);
        }

        /// <summary>
        /// Handles the ShowPageSettingsOptions event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ShowPageSettingsOptions(object sender, EventArgs e)
        {
            PageSettingsWindow.ShowDialog(VisualEditor);
        }

        /// <summary>
        /// Handles the ShowColumnsSettingsOptions event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ShowColumnsSettingsOptions(object sender, EventArgs e)
        {
            PageColumnsSettingsWindow.ShowDialog(VisualEditor);
        }

        /// <summary>
        /// Handles the ShowPrintLayoutSettings event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ShowPrintLayoutSettings(object sender, EventArgs e)
        {
            if (_layoutSettingsManager.EditLayoutSettingsUseDialog(this))
                _isLayoutSettingsInitialized = true;
        }

        /// <summary>
        /// Handles the ShowPrintPageSettings event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ShowPrintPageSettings(object sender, EventArgs e)
        {
            // show dialog with page setup setings

            WpfDemosCommonCode.Imaging.PageSettingsWindow pageSettingsWindow = new WpfDemosCommonCode.Imaging.PageSettingsWindow(
                _imagePrintManager, _imagePrintManager.PagePadding, _imagePrintManager.ImagePadding);
            pageSettingsWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            pageSettingsWindow.Owner = Application.Current.MainWindow;
            if (pageSettingsWindow.ShowDialog() == true)
            {
                _imagePrintManager.PagePadding = pageSettingsWindow.PagePadding;
                _imagePrintManager.ImagePadding = pageSettingsWindow.ImagePadding;
            }
        }

        /// <summary>
        /// Handles the ShowPrintPreview event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_ShowPrintPreview(object sender, EventArgs e)
        {
            try
            {
                // if layout settings are not initialized
                if (!_isLayoutSettingsInitialized)
                {
                    // set layout settings
                    if (_layoutSettingsManager.EditLayoutSettingsUseDialog(Application.Current.MainWindow))
                        _isLayoutSettingsInitialized = true;
                    else
                        return;
                }

                // create a temporary stream
                using (MemoryStream tempStream = new MemoryStream())
                {
                    // save DOCX file to a temporary stream
                    VisualEditor.SaveDocumentTo(tempStream);

                    // create a dialog that allows to preview and print DOCX document
                    PrintPreviewWindow window = new PrintPreviewWindow(tempStream);
                    window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    window.Owner = Application.Current.MainWindow;
                    // show the dialog
                    window.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                // show error message
                DemosTools.ShowErrorMessage(ex);
            }
        }

        /// <summary>
        /// Handles the PrintDocument event of the DocumentEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocumentEditor_PrintDocument(object sender, EventArgs e)
        {
            PrintDocument();
        }

        /// <summary>
        /// Prints the  document.
        /// </summary>
        private bool PrintDocument()
        {
            if (VisualEditor.EditorSource == null)
                return false;
            try
            {
                // if layout settings are not initialized
                if (!_isLayoutSettingsInitialized)
                {
                    // set layout settings
                    if (_layoutSettingsManager.EditLayoutSettingsUseDialog(Application.Current.MainWindow))
                        _isLayoutSettingsInitialized = true;
                    else
                        return true;
                }

                // create a temporary stream
                using (MemoryStream tempStream = new MemoryStream())
                {
                    // save DOCX file to a temporary stream
                    VisualEditor.SaveDocumentTo(tempStream);

                    using (ImageCollection images = new ImageCollection())
                    {
                        images.Add(tempStream);
                        try
                        {
                            _imagePrintManager.Images = images;
                            _imagePrintManager.PrintDialog.MinPage = 1;
                            _imagePrintManager.PrintDialog.MaxPage = (uint)images.Count;

                            if (_imagePrintManager.PrintDialog.ShowDialog() == true)
                                // print DOCX document
                                _imagePrintManager.Print("DOCX document");
                        }
                        finally
                        {
                            _imagePrintManager.Images = null;
                            images.ClearAndDisposeItems();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // show error message
                DemosTools.ShowErrorMessage(ex);
            }
            return true;
        }

        #endregion


        #region Common

        /// <summary>
        /// Adds custom panels to the <see cref="MainMenuPanel"/>.
        /// </summary>
        private void AddCustomPanels()
        {
            // add "Help" tab to the MainMenuPanel
            documentEditor1.MainMenuPanel.AddTab("Help", "Help");

            // create "Help" panel
            _helpPanel = new HelpPanel();
            // add "Help" panel to the "Help" tab of MainMenuPanel
            documentEditor1.MainMenuPanel.AddTabItem("Help", _helpPanel);
        }

        /// <summary>
        /// Exports the document.
        /// </summary>
        /// <param name="progressController">Progress controller.</param>
        private void ExportDocument(Vintasoft.Imaging.Utils.IActionProgressController progressController)
        {
            // set progress controller for document converter
            _documentConverter.ProgressController = progressController;

            // convert document to the selected format            
            _documentConverter.Convert(_exportFileDialog.FileName);
        }


        /// <summary>
        /// Initializes the layout settings of DOCX document.
        /// </summary>
        private bool InitLayoutSettings()
        {
            // if layout settings are not initialized
            if (!_isLayoutSettingsInitialized)
            {
                // set layout settings
                if (_layoutSettingsManager.EditLayoutSettingsUseDialog(this))
                    _isLayoutSettingsInitialized = true;
                else
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Handles the KeyDown event of the MainForm control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="KeyEventArgs"/> instance containing the event data.</param>
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                bool isControlKeyPressed = e.KeyboardDevice.IsKeyDown(Key.LeftCtrl) || e.KeyboardDevice.IsKeyDown(Key.RightCtrl);
                bool isShiftKeyPressed = e.KeyboardDevice.IsKeyDown(Key.LeftShift) || e.KeyboardDevice.IsKeyDown(Key.RightShift);

                // Ctrl+O
                if (isControlKeyPressed && e.Key == Key.O)
                {
                    documentEditor1.MainMenuPanel.FilePanel.OpenDocument();
                    e.Handled = true;
                }

                // Ctrl+N
                if (isControlKeyPressed && e.Key == Key.N)
                {
                    documentEditor1.MainMenuPanel.FilePanel.NewDocument();
                    e.Handled = true;
                }

                // Ctrl+S
                if (isControlKeyPressed && e.Key == Key.S)
                {
                    documentEditor1.MainMenuPanel.FilePanel.SaveDocumentChanges();
                    e.Handled = true;
                }

                // Ctrl+Shift+S
                if (isControlKeyPressed && isShiftKeyPressed && e.Key == Key.S)
                {
                    if (documentEditor1.MainMenuPanel.FilePanel.SaveDocumentAs())
                        e.Handled = true;
                }

                // Ctrl+P
                if (isControlKeyPressed && e.Key == Key.P)
                {
                    if (PrintDocument())
                        e.Handled = true;
                }

                // F1
                if (e.Key == Key.F1)
                {
                    _helpPanel.ShowAboutDialog();
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                DemosTools.ShowErrorMessage(ex);
                e.Handled = true;
            }
        }

        /// <summary>
        /// Handles the Loaded event of Window object.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string[] appArgs = Environment.GetCommandLineArgs();

            if (appArgs.Length == 2)
            {
                try
                {
                    documentEditor1.MainMenuPanel.FilePanel.OpenDocument(appArgs[1]);
                }
                catch (Exception ex)
                {
                    DemosTools.ShowErrorMessage(ex);
                }
            }
        }

        #endregion

        #endregion

    }
}
