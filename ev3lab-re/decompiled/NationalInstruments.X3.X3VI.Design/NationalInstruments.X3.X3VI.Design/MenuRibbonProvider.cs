using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Composition;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.ActivityEditor.Design.View;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.CompilerAutomatedTest;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.DataLogExperiment.Views.Design;
using NationalInstruments.X3.LauncherShared;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.PluginInterfaces;
using NationalInstruments.X3.X3VI.Design.View;
using NationalInstruments.X3.X3VI.Design.View.BlockImportExport;
using NationalInstruments.X3.X3VI.Design.View.DeviceManager;
using NationalInstruments.X3.X3VI.Design.View.ImportBrickProgram;
using NationalInstruments.X3.X3VI.Design.View.PluginWrapper;
using NationalInstruments.X3.X3VI.Design.View.RemoveDatasets;
using NationalInstruments.X3.X3VI.Design.View.Wireless;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design;

[Export(typeof(IPushRibbonContent))]
public class MenuRibbonProvider : IPushRibbonContent
{
	private CommandBindingCollection _commandBindings;

	private InputBindingCollection _inputBindings;

	public static readonly RibbonCommand NewExperimentCommand = CreateCommand("New Experiment");

	public static readonly RibbonCommand NewProgramCommand = CreateCommand("New Program");

	public static readonly RibbonCommand SaveProjectToZipCommand = CreateCommand("Save Project");

	public static readonly RibbonCommand SaveProjectAsToZipCommand = CreateCommand("Save Project As");

	public static readonly RibbonCommand PrintDiagramCommand = CreateCommand("Print");

	public static readonly RibbonCommand ToggleActivityEditMode = CreateCommand("Toggle Activity Edit Mode");

	public static readonly RibbonCommand OpenSoundEditor = CreateCommand("Open Sound Editor");

	public static readonly RibbonCommand OpenImageEditor = CreateCommand("Open Image Editor");

	public static readonly RibbonCommand CreateSubVIFromSelectionCommand = CreateCommand("Create Sub VI From Selection");

	public static readonly RibbonCommand ShowMemoryBrowserCommand = CreateCommand("Show Memory Browser");

	public static readonly RibbonCommand ImportOnBrickProgramCommand = CreateCommand("Import On Brick Program");

	public static readonly RibbonCommand DownloadAsAppCommand = CreateCommand("Download as app");

	public static readonly RibbonCommand ShowDataLogFileManager = CreateCommand("Show Data Log File Manager");

	public static readonly RibbonCommand ShowWirelessSetup = CreateCommand("Show Wireless Setup");

	public static readonly RibbonCommand ShowBlockImportExportWizard = CreateCommand("Show Block Import Export Wizard");

	public static readonly RibbonCommand ExportDataSet = CreateCommand("Export Data Set");

	public static readonly RibbonCommand RemoveValuesFromDataset = CreateCommand("Remove Values From Dataset");

	public static readonly RibbonCommand CreateDataLoggingProgram = CreateCommand("Create Data Logging Program");

	public static readonly RibbonCommand PresentPortView = CreateCommand("Present Port View");

	public static readonly RibbonCommand RunAutomatedCompilerTestsCommand = CreateCommand("Run Automated Compiler Tests");

	public static readonly RibbonCommand NewDeveloperProjectCommand = CreateCommand("New Developer Project");

	public static readonly RibbonCommand ShowRibbonCommand = CreateCommand("Show Ribbon");

	public static readonly RibbonCommand HideRibbonCommand = CreateCommand("Hide Ribbon");

	public static readonly RibbonCommand ImportLVPaletteCommand = CreateCommand("Import LV Palette");

	public static readonly RibbonCommand ImportPaletteX3Command = CreateCommand("Import Palette X3");

	public static readonly RibbonCommand ViewCurrentActivityAsTeacherCommand = CreateCommand("View current activity as teacher");

	public static readonly RibbonCommand ViewCurrentActivityAsStudentCommand = CreateCommand("View current activity as student");

	public static readonly RibbonCommand NewVICommand = CreateCommand("New VI");

	public static readonly RibbonCommand InstallLocallyCommand = CreateCommand("Install Locally");

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "RXE", Justification = "TODO")]
	public static readonly RibbonCommand ShowRXEViewerCommand = CreateCommand("RXE Viewer");

	public static readonly RibbonCommand ShowPBrickViewerCommand = CreateCommand("PBrick Viewer");

	public static readonly RibbonCommand ShowProjectWindowCommand = CreateCommand("Project");

	public static readonly RibbonCommand ShowVIDataWindowCommand = CreateCommand("VI Data");

	public static readonly RibbonCommand ShowPaletteWindowCommand = CreateCommand("Palette");

	public static readonly RibbonCommand ShowErrorsAndWarningsWindowCommand = CreateCommand("Errors & Warnings");

	public static readonly RibbonCommand ShowOutputWindowCommand = CreateCommand("Output");

	public static readonly RibbonCommand ShowPropertiesWindowCommand = CreateCommand("Properties");

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "x", Justification = "TODO")]
	public static readonly RibbonCommand SetResolutionTo1024x600 = CreateCommand("Set Resolution to 1024x600");

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "x", Justification = "TODO")]
	public static readonly RibbonCommand SetResolutionTo1024x768 = CreateCommand("Set Resolution to 1024x768");

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "x", Justification = "TODO")]
	public static readonly RibbonCommand SetResolutionTo1280x960 = CreateCommand("Set Resolution to 1280x960");

	public static readonly RibbonCommand SignCurrentSlideCommand = CreateCommand("Sign Current Slide");

	public static readonly RibbonCommand SignAllSlidesCommand = CreateCommand("Sign All Slides");

	public static readonly RibbonCommand RemoveCurrentSignatureCommand = CreateCommand("Remove Current Signature");

	public static readonly RibbonCommand RemoveAllSignatures = CreateCommand("Remove All Signatures");

	public static readonly RibbonCommand HighlightBlockInPaletteCommand = CreateCommand("Highlight block in palette");

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public CurrentProjectSupport CurrentProjectSupport { get; set; }

	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public PaletteModel PaletteModel { get; set; }

	[Import]
	public IX3Editor X3Editor { get; set; }

	[Import]
	public PrintDialogProvider PrintDialogProvider { get; set; }

	[Import]
	public StudioWindowModel StudioWindowModel { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public PreferencesManager PreferencesManager { get; set; }

	[Import]
	public DeviceViewModel DeviceViewModel { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public ImportOnBrickProgramHelper ImportOnBrickProgramHelper { get; set; }

	[Import]
	public IUserInterface UserInterface { get; set; }

	[Import]
	public CreateMyBlockFromSelection CreateMyBlockFromSelection { get; set; }

	[Import]
	public AdobeAnalyticsLogger Logger { get; set; }

	public CommandBindingCollection CommandBindings => _commandBindings;

	public InputBindingCollection InputBindings => _inputBindings;

	public MenuRibbonProvider()
	{
		_commandBindings = new CommandBindingCollection();
		_inputBindings = new InputBindingCollection();
		AddCommandBindings();
	}

	private void AddCommandBindings()
	{
		_commandBindings.Add(new CommandBinding(NewExperimentCommand, OnNewExperiment));
		_commandBindings.Add(new CommandBinding(NewProgramCommand, OnNewProgram));
		_commandBindings.Add(new CommandBinding(SaveProjectToZipCommand, OnSaveProject, OnUpdateSaveProject));
		_commandBindings.Add(new CommandBinding(SaveProjectAsToZipCommand, OnSaveProjectAsToZip, OnUpdateSaveProjectAsToZip));
		_commandBindings.Add(new CommandBinding(PrintDiagramCommand, OnPrintDiagram, OnUpdatePrintDiagram));
		_commandBindings.Add(new CommandBinding(ToggleActivityEditMode, OnToggleActivityEditMode));
		_commandBindings.Add(new CommandBinding(OpenSoundEditor, OnOpenSoundEditor));
		_commandBindings.Add(new CommandBinding(OpenImageEditor, OnOpenImageEditor));
		_commandBindings.Add(new CommandBinding(CreateSubVIFromSelectionCommand, OnCreateSubVIFromSelection, OnUpdateCreateSubVIFromSelection));
		_commandBindings.Add(new CommandBinding(ShowMemoryBrowserCommand, OnShowMemoryBrowser, CanShowMemoryBrowser));
		_commandBindings.Add(new CommandBinding(ImportOnBrickProgramCommand, OnImportOnBrickProgram));
		_commandBindings.Add(new CommandBinding(DownloadAsAppCommand, OnDownloadAsAppCommand, OnUpdateDownloadAsAppCommand));
		_commandBindings.Add(new CommandBinding(ShowDataLogFileManager, OnDataLogFileManager, OnUpdateDataLogFileManager));
		_commandBindings.Add(new CommandBinding(ShowWirelessSetup, OnShowWirelessSetup, CanShowWirelessSetup));
		_commandBindings.Add(new CommandBinding(ShowBlockImportExportWizard, OnShowBlockImportExportWizard));
		_commandBindings.Add(new CommandBinding(ExportDataSet, OnExportDataSet, CanPerformDataLoggingOperation));
		_commandBindings.Add(new CommandBinding(CreateDataLoggingProgram, OnCreateDataLoggingProgram, CanPerformDataLoggingOperation));
		_commandBindings.Add(new CommandBinding(RemoveValuesFromDataset, OnRemoveValuesFromDataset, CanPerformDataSetOperation));
		_commandBindings.Add(new CommandBinding(PresentPortView, OnPresentPortView, CanPresentPortView));
		_commandBindings.Add(new CommandBinding(RunAutomatedCompilerTestsCommand, OnRunAutomatedCompilerTests));
		_commandBindings.Add(new CommandBinding(NewDeveloperProjectCommand, OnNewDeveloperProject));
		_commandBindings.Add(new CommandBinding(ShowRibbonCommand, OnShowRibbon));
		_commandBindings.Add(new CommandBinding(HideRibbonCommand, OnHideRibbon));
		_commandBindings.Add(new CommandBinding(ImportLVPaletteCommand, OnImportLVPalette));
		_commandBindings.Add(new CommandBinding(ImportPaletteX3Command, OnImportPaletteX3));
		_commandBindings.Add(new CommandBinding(ViewCurrentActivityAsTeacherCommand, OnViewCurrentActivityAsTeacher));
		_commandBindings.Add(new CommandBinding(ViewCurrentActivityAsStudentCommand, OnViewCurrentActivityAsStudent));
		_commandBindings.Add(new CommandBinding(NewVICommand, OnNewVI));
		_commandBindings.Add(new CommandBinding(InstallLocallyCommand, OnInstallLocally));
		_commandBindings.Add(new CommandBinding(ShowRXEViewerCommand, OnRXEViewer));
		_commandBindings.Add(new CommandBinding(ShowPBrickViewerCommand, OnPBrickViewer));
		_commandBindings.Add(new CommandBinding(ShowProjectWindowCommand, OnProjectWindow));
		_commandBindings.Add(new CommandBinding(ShowVIDataWindowCommand, OnVIDataWindow));
		_commandBindings.Add(new CommandBinding(ShowPaletteWindowCommand, OnPaletteWindow));
		_commandBindings.Add(new CommandBinding(ShowErrorsAndWarningsWindowCommand, OnErrorsAndWarningsWindow));
		_commandBindings.Add(new CommandBinding(ShowOutputWindowCommand, OnOutputWindow));
		_commandBindings.Add(new CommandBinding(ShowPropertiesWindowCommand, OnPropertiesWindow));
		_commandBindings.Add(new CommandBinding(SetResolutionTo1024x600, OnSetResolutionTo1024x600));
		_commandBindings.Add(new CommandBinding(SetResolutionTo1024x768, OnSetResolutionTo1024x768));
		_commandBindings.Add(new CommandBinding(SetResolutionTo1280x960, OnSetResolutionTo1280x960));
		_commandBindings.Add(new CommandBinding(SignCurrentSlideCommand, OnSignCurrentSlide));
		_commandBindings.Add(new CommandBinding(SignAllSlidesCommand, OnSignAllSlides));
		_commandBindings.Add(new CommandBinding(RemoveCurrentSignatureCommand, OnRemoveCurrentSignature));
		_commandBindings.Add(new CommandBinding(RemoveAllSignatures, OnRemoveAllSignatures));
		_commandBindings.Add(new CommandBinding(HighlightBlockInPaletteCommand, OnHighlightBlockInPalette));
		// OpenSilver/WASM port: register standard File menu keyboard accelerators formerly provided by native desktop menu
		_inputBindings.Add(new InputBinding(SaveProjectToZipCommand, new KeyGesture(System.Windows.Input.Key.S, System.Windows.Input.ModifierKeys.Control)));
		_inputBindings.Add(new InputBinding(SaveProjectAsToZipCommand, new KeyGesture(System.Windows.Input.Key.S, System.Windows.Input.ModifierKeys.Control | System.Windows.Input.ModifierKeys.Shift)));
		_inputBindings.Add(new InputBinding(NewProgramCommand, new KeyGesture(System.Windows.Input.Key.N, System.Windows.Input.ModifierKeys.Control)));
		_inputBindings.Add(new InputBinding(NewExperimentCommand, new KeyGesture(System.Windows.Input.Key.E, System.Windows.Input.ModifierKeys.Control)));
		_inputBindings.Add(new InputBinding(NationalInstruments.Shell.ShellCommands.Close, new KeyGesture(System.Windows.Input.Key.W, System.Windows.Input.ModifierKeys.Control)));
	}

	private static RibbonCommand CreateCommand(string label)
	{
		return DocumentCommands.CreateRibbonCommand(label, typeof(MenuRibbonProvider), string.Empty, string.Empty);
	}

	private void SetResolution(int width, int height)
	{
		int num = 40;
		Client.IssueRequest(new ChangeResolutionRequest
		{
			Width = width,
			Height = height - num
		}, null);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ShowToolWindow(string window)
	{
		DocumentEditSite.GetEditSite((DependencyObject)(object)Application.Current.RootVisual)?.ShowToolWindow(new Guid(window), activate: false);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private GuidedHelpViewModel GetGuidedHelpViewModel()
	{
		if (DocumentManager != null && DocumentManager.OpenDocuments != null)
		{
			foreach (Document openDocument in DocumentManager.OpenDocuments)
			{
				if (!(openDocument is ActivityDocument))
				{
					continue;
				}
				foreach (DocumentEditControl editor in openDocument.Editors)
				{
					if (editor is ActivityDocumentEditControl)
					{
						return (GuidedHelpViewModel)((FrameworkElement)(ActivityDocumentEditControl)editor).DataContext;
					}
				}
			}
		}
		return null;
	}

	private DataLogExperimentViewModel GetDataLogExperimentViewModel()
	{
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)Application.Current.RootVisual))
		{
			return null;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)Application.Current.RootVisual);
		Document activeDocument = editSite.UserInterface.ActiveDocument;
		if (activeDocument is DataLogExperimentDocument)
		{
			foreach (DocumentEditControl editor in activeDocument.Editors)
			{
				if (editor is DataLogExperimentDocumentEditControl)
				{
					return (DataLogExperimentViewModel)((FrameworkElement)(DataLogExperimentDocumentEditControl)editor).DataContext;
				}
			}
		}
		return null;
	}

	private void OnNewExperiment(object sender, ExecutedRoutedEventArgs e)
	{
		NewDocumentHelper.CreateAndEdit(DocumentManager, "NationalInstruments.X3.DataLogExperiment.DataServices.DataLogExperiment", null, Host);
	}

	private void OnNewProgram(object sender, ExecutedRoutedEventArgs e)
	{
		NewDocumentHelper.CreateAndEdit(DocumentManager, "X3VIDocument", null, Host);
	}

	private void OnSaveProject(object sender, ExecutedRoutedEventArgs e)
	{
		CurrentProjectSupport.Save(promptForNewPath: false, null);
	}

	private void OnUpdateSaveProject(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
	}

	private void OnSaveProjectAsToZip(object sender, ExecutedRoutedEventArgs e)
	{
		CurrentProjectSupport.Save(promptForNewPath: true, null);
	}

	private void OnUpdateSaveProjectAsToZip(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
	}

	private void OnPrintDiagram(object sender, ExecutedRoutedEventArgs e)
	{
		PrintDialogProvider.ShowPrintDialog();
	}

	private void OnUpdatePrintDiagram(object sender, CanExecuteRoutedEventArgs e)
	{
		DocumentEditControl activeDocumentEditor = Host.CompositionContainer.GetExportedValue<IUserInterface>().ActiveDocumentEditor;
		if (activeDocumentEditor != null)
		{
			e.CanExecute = true;
		}
		else
		{
			e.CanExecute = false;
		}
	}

	private void OnToggleActivityEditMode(object sender, ExecutedRoutedEventArgs e)
	{
		GuidedHelpViewModel guidedHelpViewModel = GetGuidedHelpViewModel();
		if (guidedHelpViewModel != null)
		{
			guidedHelpViewModel.EditMode = !guidedHelpViewModel.EditMode;
		}
	}

	public void OnOpenImageEditor(object sender, ExecutedRoutedEventArgs e)
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		PluginWrapperControl content = new PluginWrapperControl("ImageEditor");
		toolChildWindow.ShowAndInitWindow(content);
	}

	public void OnOpenSoundEditor(object sender, ExecutedRoutedEventArgs e)
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		PluginWrapperControl content = new PluginWrapperControl("SoundEditor");
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void OnCreateSubVIFromSelection(object sender, ExecutedRoutedEventArgs e)
	{
		CreateMyBlockFromSelection.Create();
	}

	private void OnUpdateCreateSubVIFromSelection(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
	}

	private void OnShowMemoryBrowser(object sender, ExecutedRoutedEventArgs e)
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		MemoryBrowserChildWindow content = new MemoryBrowserChildWindow();
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void CanShowMemoryBrowser(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = !DeviceViewModel.LockUI;
	}

	private void OnImportOnBrickProgram(object sender, ExecutedRoutedEventArgs e)
	{
		if (DeviceModel.RuntimeType == "NXT")
		{
			MessageDialog.ShowError(MessagesWarningsErrors.ToolNotSupportedOnNXT);
			return;
		}
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		ImportBrickProgramControl content = new ImportBrickProgramControl();
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void OnDownloadAsAppCommand(object sender, ExecutedRoutedEventArgs e)
	{
		if (!DeviceModel.IsDeviceSelected)
		{
			MessageDialog.ShowError(MessagesWarningsErrors.TooltipDeviceManagerNoBrick);
		}
		else if (DeviceModel.RuntimeType == "NXT")
		{
			MessageDialog.ShowError(MessagesWarningsErrors.ToolNotSupportedOnNXT);
		}
		else
		{
			DeviceModel.DownloadAsApp();
		}
	}

	private void OnUpdateDownloadAsAppCommand(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = !DeviceViewModel.LockUI && UserInterface.ActiveDocument != null;
	}

	private void OnDataLogFileManager(object sender, ExecutedRoutedEventArgs e)
	{
		if (DeviceModel.RuntimeType == "NXT")
		{
			MessageDialog.ShowError(MessagesWarningsErrors.ToolNotSupportedOnNXT);
			return;
		}
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		DataLogUploaderChildWindow content = new DataLogUploaderChildWindow();
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void OnUpdateDataLogFileManager(object sender, CanExecuteRoutedEventArgs e)
	{
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		e.CanExecute = dataLogExperimentViewModel != null && !DeviceViewModel.LockUI;
	}

	private void OnShowWirelessSetup(object sender, ExecutedRoutedEventArgs e)
	{
		if (!DeviceModel.IsDeviceSelected)
		{
			MessageDialog.ShowError(MessagesWarningsErrors.TooltipDeviceManagerNoBrick);
			return;
		}
		if (DeviceModel.RuntimeType == "NXT")
		{
			MessageDialog.ShowError(MessagesWarningsErrors.ToolNotSupportedOnNXT);
			return;
		}
		if (DeviceModel.ConnectedTransport != "USB" && DeviceModel.ConnectedTransport != "BTH")
		{
			MessageDialog.ShowError(FakeEmpire.WirelessToolUSBOnlyError);
			return;
		}
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		WirelessSetup content = new WirelessSetup();
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void CanShowWirelessSetup(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = !DeviceViewModel.LockUI;
	}

	private void OnShowBlockImportExportWizard(object sender, ExecutedRoutedEventArgs e)
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		BlockImportExportWizard content = new BlockImportExportWizard();
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void OnExportDataSet(object sender, ExecutedRoutedEventArgs e)
	{
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		string fileString = DataSetExportHelper.ExportDataSets(dataLogExperimentViewModel.DataService);
		if (fileString == null)
		{
			MessageDialog.ShowError(MessagesWarningsErrors.DataSetExportNoDataSetsError);
			return;
		}
		X3SaveFileDialog sfd = new X3SaveFileDialog(Client);
		sfd.DefaultFileName = Path.GetFileNameWithoutExtension(dataLogExperimentViewModel.DataService.File.Envoy.Name.ToString()) + ".csv";
		sfd.Filter = FileFilters.DataSetExport;
		sfd.ShowDialog((bool result) =>
		{
			if (result)
			{
				try
				{
					using Stream stream = sfd.OpenFile();
					using StreamWriter streamWriter = new StreamWriter(stream);
					streamWriter.Write(fileString);
				}
				catch (IOException)
				{
					MessageDialog.ShowError(MessagesWarningsErrors.ErrorSavingFileFailed);
				}
			}
		});
	}

	private void CanPerformDataSetOperation(object sender, CanExecuteRoutedEventArgs e)
	{
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		e.CanExecute = dataLogExperimentViewModel != null && dataLogExperimentViewModel.SelectedDataSet != null;
	}

	private void OnRemoveValuesFromDataset(object sender, ExecutedRoutedEventArgs e)
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		RemoveDatasetsControl content = new RemoveDatasetsControl();
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void OnCreateDataLoggingProgram(object sender, ExecutedRoutedEventArgs e)
	{
		if (DeviceModel.RuntimeType == "NXT")
		{
			MessageDialog.ShowError(MessagesWarningsErrors.ToolNotSupportedOnNXT);
			return;
		}
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		if (dataLogExperimentViewModel == null)
		{
			return;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)Application.Current.RootVisual);
		Document activeDocument = editSite.UserInterface.ActiveDocument;
		string[] array = activeDocument.DocumentName.Split(new char[1] { '.' });
		if (!string.IsNullOrEmpty(array[0]))
		{
			string fileName = "DL_" + array[0];
			Document document = NewDocumentHelper.CreateAndName(DocumentManager, "X3VIDocument", ref fileName, null, Host, persistent: true);
			dataLogExperimentViewModel.DataService.CreateDataLoggingProgram(((VIDocument)document).VirtualInstrument.BlockDiagram);
			if (document != null)
			{
				document.DocumentManager.EditDocument(document, activateExisting: true);
				ImportOnBrickProgramHelper.RetractAllWires(((X3VIDocument)document).VirtualInstrument.BlockDiagram);
			}
		}
	}

	private void CanPerformDataLoggingOperation(object sender, CanExecuteRoutedEventArgs e)
	{
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		e.CanExecute = dataLogExperimentViewModel != null && !DeviceViewModel.LockUI;
	}

	public void OnPresentPortView(object sender, ExecutedRoutedEventArgs e)
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		PortViewChildWindow content = new PortViewChildWindow();
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void CanPresentPortView(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = !DeviceViewModel.LockUI;
	}

	private void OnRunAutomatedCompilerTests(object sender, ExecutedRoutedEventArgs e)
	{
		AutomatedTest automatedTest = Host.CreateInstance<AutomatedTest>();
		automatedTest.RunCompilerTests();
	}

	private void OnNewDeveloperProject(object sender, ExecutedRoutedEventArgs e)
	{
		X3Editor.CreateNewProgrammingProject();
	}

	private void OnShowRibbon(object sender, ExecutedRoutedEventArgs e)
	{
		StudioWindowModel.RibbonState = RibbonState.RibbonState_Visible;
	}

	private void OnHideRibbon(object sender, ExecutedRoutedEventArgs e)
	{
		StudioWindowModel.RibbonState = RibbonState.RibbonState_Hidden;
	}

	private void OnImportLVPalette(object sender, ExecutedRoutedEventArgs e)
	{
	}

	private void OnImportPaletteX3(object sender, ExecutedRoutedEventArgs e)
	{
	}

	private void OnViewCurrentActivityAsTeacher(object sender, ExecutedRoutedEventArgs e)
	{
		if (ConfigTokens.TeacherVersion)
		{
			GuidedHelpViewModel guidedHelpViewModel = GetGuidedHelpViewModel();
			if (guidedHelpViewModel != null)
			{
				guidedHelpViewModel.TeacherVersion = true;
			}
		}
	}

	private void OnViewCurrentActivityAsStudent(object sender, ExecutedRoutedEventArgs e)
	{
		GuidedHelpViewModel guidedHelpViewModel = GetGuidedHelpViewModel();
		if (guidedHelpViewModel != null)
		{
			guidedHelpViewModel.TeacherVersion = false;
		}
	}

	private void OnNewVI(object sender, ExecutedRoutedEventArgs e)
	{
		NewDocumentHelper.CreateAndEdit(DocumentManager, "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument", null, null);
	}

	private void OnInstallLocally(object sender, ExecutedRoutedEventArgs e)
	{
		Application.Current.Install();
	}

	private void OnRXEViewer(object sender, ExecutedRoutedEventArgs e)
	{
		ShowToolWindow("{BD4709B6-D2E4-4926-81F5-FF2EFBF0AFB6}");
	}

	private void OnPBrickViewer(object sender, ExecutedRoutedEventArgs e)
	{
		ShowToolWindow("{658190E3-007E-47FF-9226-9206294768DE}");
	}

	private void OnProjectWindow(object sender, ExecutedRoutedEventArgs e)
	{
		ShowToolWindow("{F90D16E4-A3E1-451D-8B65-BAD963DB9E26}");
	}

	private void OnVIDataWindow(object sender, ExecutedRoutedEventArgs e)
	{
		ShowToolWindow("{40799628-A321-4BFB-AE40-19E2B8F0AD6C}");
	}

	private void OnPaletteWindow(object sender, ExecutedRoutedEventArgs e)
	{
		ShowToolWindow("{CA8AB5D8-ECD0-4362-9B4D-74AE018E0E40}");
	}

	private void OnErrorsAndWarningsWindow(object sender, ExecutedRoutedEventArgs e)
	{
		ShowToolWindow("{8A701AFA-BE17-4099-81E7-58FF8548D3B9}");
	}

	private void OnOutputWindow(object sender, ExecutedRoutedEventArgs e)
	{
		ShowToolWindow("{AE0A038B-306A-4FA0-A032-4D2452F4E00D}");
	}

	private void OnPropertiesWindow(object sender, ExecutedRoutedEventArgs e)
	{
		ShowToolWindow("{0399FA8C-D9E6-4F22-AC7F-FA39E2E7368B}");
	}

	private void OnSetResolutionTo1024x600(object sender, ExecutedRoutedEventArgs e)
	{
		SetResolution(1024, 600);
	}

	private void OnSetResolutionTo1024x768(object sender, ExecutedRoutedEventArgs e)
	{
		SetResolution(1024, 768);
	}

	private void OnSetResolutionTo1280x960(object sender, ExecutedRoutedEventArgs e)
	{
		SetResolution(1280, 960);
	}

	private void OnSignCurrentSlide(object sender, ExecutedRoutedEventArgs e)
	{
		GetGuidedHelpViewModel()?.SignCurrentSlide();
	}

	private void OnSignAllSlides(object sender, ExecutedRoutedEventArgs e)
	{
		GetGuidedHelpViewModel()?.SignAllSlides();
	}

	private void OnRemoveCurrentSignature(object sender, ExecutedRoutedEventArgs e)
	{
		GetGuidedHelpViewModel()?.RemoveCurrentSlideSignature();
	}

	private void OnRemoveAllSignatures(object sender, ExecutedRoutedEventArgs e)
	{
		GetGuidedHelpViewModel()?.RemoveAllSlidesSignatures();
	}

	private void OnHighlightBlockInPalette(object sender, ExecutedRoutedEventArgs e)
	{
		string paletteItemName = e.Parameter as string;
		PaletteModel.OnGoToPaletteEvent(paletteItemName);
	}

	public IEnumerable<Control> CreateProjectRibbonContent()
	{
		return null;
	}

	public IEnumerable<Control> CreateViewRibbonContent()
	{
		return null;
	}

	public IEnumerable<Control> CreateRibbonContentForDocument(Document document)
	{
		return null;
	}

	public IEnumerable<Control> CreateRibbonContentForElement(FrameworkElement element)
	{
		return null;
	}

	public IEnumerable<Control> CreateRibbonContentForSelection(IEnumerable<IDesignerItem> selection)
	{
		return null;
	}

	public IEnumerable<Control> CreateRibbonContentForToolWindow(Guid toolWindowType, Control toolWindow)
	{
		return null;
	}
}
