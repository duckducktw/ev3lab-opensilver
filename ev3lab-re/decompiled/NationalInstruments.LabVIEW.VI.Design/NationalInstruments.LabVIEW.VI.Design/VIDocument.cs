using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.Design.CommandBar;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.SourceModel.Data;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(VIDocument))]
public class VIDocument : SourceFileDocument, ISearchablePresentation, ISkinUpdater
{
	protected enum ArrowDirection
	{
		Left,
		Right,
		Up,
		Down
	}

	public const string DefaultDocumentName = "Untitled.vix";

	public static readonly RibbonCommand AutoCloseCommand = DocumentCommands.CreateRibbonCommand("Auto Close", typeof(VIDocument), "Designer/CommandBar/images/bp_autoclosepanel_16x16.png", "Designer/CommandBar/images/bp_autoclosepanel_16x16.png");

	public static readonly RibbonCommand RunCommand = DocumentCommands.CreateRibbonCommand("Run", typeof(VIDocument), "Designer/CommandBar/images/Run_32x32.png", "Designer/CommandBar/images/Run_16x16.png");

	public static readonly RibbonCommand BrokenRunCommand = DocumentCommands.CreateRibbonCommand("Run", typeof(VIDocument), "Designer/CommandBar/images/Broken_run_32x32.png", "Designer/CommandBar/images/Broken_run_32x32.png");

	public static readonly RibbonCommand AbortCommand = DocumentCommands.CreateRibbonCommand("Abort", typeof(VIDocument), "Designer/CommandBar/images/Abort_32x32.png", "Designer/CommandBar/images/Abort_16x16.png");

	public static readonly RibbonCommand StartDebuggingCommand = DocumentCommands.CreateRibbonCommand("Start Debugging", typeof(VIDocument), "Designer/CommandBar/images/bp_startdebugging_16x16.png", "Designer/CommandBar/images/bp_startdebugging_16x16.png");

	public static readonly RibbonCommand HighlightExecutionCommand = DocumentCommands.CreateRibbonCommand("Highlight Execution", typeof(VIDocument), "Designer/CommandBar/images/bp_highlightexecution_16x16.png", "Designer/CommandBar/images/bp_highlightexecution_16x16.png");

	public static readonly RibbonCommand WindowedCommand = DocumentCommands.CreateRibbonCommand("Windowed", typeof(VIDocument), "Designer/CommandBar/images/window.png", "Designer/CommandBar/images/window.png");

	public static readonly RibbonCommand ShowPanelWhenRunCommand = DocumentCommands.CreateRibbonCommand("Show Panel When Run", typeof(VIDocument), "Designer/CommandBar/images/DesignPanel_32x32.png", "Designer/CommandBar/images/DesignPanel_24x24.png");

	public static readonly RibbonCommand TopLevelCommand = DocumentCommands.CreateRibbonCommand("Top Level", typeof(VIDocument), "Designer/CommandBar/images/window.png", "Designer/CommandBar/images/window.png");

	public static readonly RibbonCommand ReentrantExecutionCommand = DocumentCommands.CreateRibbonCommand("Reentrant", typeof(VIDocument), "Designer/CommandBar/images/bp_reentrant execution_32x32.png", "Designer/CommandBar/images/bp_reentrant execution_32x32.png");

	public static readonly RibbonCommand MakeDataDefaultCommand = DocumentCommands.CreateRibbonCommand("Make Values Default", typeof(VIDocument), "Designer/CommandBar/images/makeValuesDefault.png", "Designer/CommandBar/images/makeValuesDefault.png");

	public static readonly RibbonCommand ResetDataToDefaltCommand = DocumentCommands.CreateRibbonCommand("Reset Values", typeof(VIDocument), "Designer/CommandBar/images/refreshValues.png", "Designer/CommandBar/images/refreshValues.png");

	public static readonly RibbonCommand SavePanelCommand = DocumentCommands.CreateRibbonCommand("Save Panel", typeof(VIDocument), "Designer/CommandBar/images/autoRefresh.png", "Designer/CommandBar/images/autoRefresh.png");

	public static readonly RibbonCommand DeleteSelection = new RibbonCommand("DeleteSelection", typeof(VIDocument));

	public static readonly RibbonCommand SelectAll = new RibbonCommand("SelectAll", typeof(VIDocument));

	private bool _autoClose;

	private bool _windowedExecution;

	private bool _showPanelWhenRun;

	private VirtualInstrument _virtualInstrument;

	private IVICompilerService _compilerService;

	private IExecutionVI _watchedExecutionVI;

	private List<Type> _requiredSkinnableTypes = new List<Type>();

	private List<Uri> _oldSkins = new List<Uri>();

	private string _oldSkin;

	public static bool StartOnDiagram
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(VIDocument), "StartOnDiagram", defaultValue: false);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(VIDocument), "StartOnDiagram", value);
		}
	}

	public static bool RunVIInTab
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(VIDocument), "RunVIInTab", defaultValue: false);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(VIDocument), "RunVIInTab", value);
		}
	}

	public int PanelUpdatedIndex { get; set; }

	public IVICompilerService CompilerService => _compilerService;

	internal BlockDiagram BlockDiagram => ((VirtualInstrument)SourceFile.MainDefinition).BlockDiagram;

	public VirtualInstrument VirtualInstrument => _virtualInstrument;

	public override int InitialEditorIndex
	{
		get
		{
			if (StartOnDiagram)
			{
				return 1;
			}
			return 0;
		}
	}

	private IExecutionVI WatchedExecutionVI
	{
		set
		{
			if (_watchedExecutionVI != value)
			{
				if (_watchedExecutionVI != null)
				{
					_watchedExecutionVI.ExecutionStopped -= ExecutionStoppedCallback;
				}
				_watchedExecutionVI = value;
				if (_watchedExecutionVI != null)
				{
					_watchedExecutionVI.ExecutionStopped += ExecutionStoppedCallback;
				}
			}
		}
	}

	public VIDocument()
	{
		_showPanelWhenRun = true;
		CommandBindings.Add(new CommandBinding(WindowedCommand, OnWindowed, CanWindowed));
		CommandBindings.Add(new CommandBinding(AutoCloseCommand, OnAutoClose, CanAutoClose));
		CommandBindings.Add(new CommandBinding(RunCommand, OnRun, CanRun));
		CommandBindings.Add(new CommandBinding(DocumentCommands.RunDocument, OnRun, CanRun));
		CommandBindings.Add(new CommandBinding(AbortCommand, OnAbort, CanAbort));
		CommandBindings.Add(new CommandBinding(ShowPanelWhenRunCommand, OnShowPanelWhenRun, CanShowPanelWhenRun));
		CommandBindings.Add(new CommandBinding(TopLevelCommand, OnTopLevel, OnUpdateTopLevel));
		CommandBindings.Add(new CommandBinding(ReentrantExecutionCommand, OnReentrantExecution, OnUpdateReentrantExecution));
		CommandBindings.Add(new CommandBinding(DeleteSelection, OnDeleteSelection, CanDelete));
		InputBindings.Add(new InputBinding(DeleteSelection, new KeyGesture(Key.Delete, ModifierKeys.None)));
		InputBindings.Add(new InputBinding(DeleteSelection, new KeyGesture(Key.Back, ModifierKeys.None)));
		CommandBindings.Add(new CommandBinding(SelectAll, OnSelectAll));
		InputBindings.Add(new InputBinding(SelectAll, new KeyGesture(Key.A, ModifierKeys.Control)));
		InputBindings.Add(new InputBinding(SelectAll, new KeyGesture(Key.A, ModifierKeys.Windows)));
	}

	public override void InitializeToEnvoy(Envoy envoy)
	{
		base.InitializeToEnvoy(envoy);
		_virtualInstrument = (VirtualInstrument)SourceFile.MainDefinition;
		_compilerService = envoy.QueryService<IVICompilerService>().FirstOrDefault();
		_compilerService.EditorAttached();
	}

	internal void FrontPanelUpdated()
	{
		PanelUpdatedIndex++;
	}

	public override IEnumerable<Control> CreateRibbonContent()
	{
		List<Control> list = new List<Control>();
		list.Add((Control)(object)new RunCommandBar());
		list.Add((Control)(object)new FrontPanelValuesCommandBar());
		list.Add((Control)(object)new StandardEditRibbonBar());
		list.Add((Control)(object)new StandardArrangementRibbonGroup());
		list.Add((Control)(object)new VIHierarchyRibbonGroup());
		return list;
	}

	public override IEnumerable<IDocumentEditControlInfo> CreateDefaultEditControls()
	{
		List<IDocumentEditControlInfo> list = new List<IDocumentEditControlInfo>();
		DocumentEditControlInfo<VIPanelControl> item = new DocumentEditControlInfo<VIPanelControl>(this, VirtualInstrument.FrontPanel, "Front Panel", "Designer/CommandBar/images/DesignPanel_32x32.png", "Designer/CommandBar/images/DesignPanel_24x24.png", "Designer/CommandBar/images/DesignPanel_32x32.png");
		list.Add(item);
		DocumentEditControlInfo<VIDiagramControl> item2 = new DocumentEditControlInfo<VIDiagramControl>(this, VirtualInstrument.BlockDiagram, "Block Diagram", "Designer/CommandBar/images/BlockDiagram_32x32.png", "Designer/CommandBar/images/BlockDiagram_24x24.png", "Designer/CommandBar/images/BlockDiagram_32x32.png");
		list.Add(item2);
		DocumentEditControlInfo<VIIconEditorControl> documentEditControlInfo = new DocumentEditControlInfo<VIIconEditorControl>(this, VirtualInstrument.Icon, "SubVI Settings", "Designer/CommandBar/images/IconEditor_32x32.png", "Designer/CommandBar/images/IconEditor_16x16.png");
		documentEditControlInfo.PrincipalEditor = false;
		list.Add(documentEditControlInfo);
		return list;
	}

	public override IDocumentEditControlInfo CreatePrimaryEditControl()
	{
		return new DocumentEditControlInfo<VIDiagramControl>(this, VirtualInstrument.BlockDiagram, "Block Diagram", "Designer/CommandBar/images/BlockDiagram_32x32.png", "Designer/CommandBar/images/BlockDiagram_32x32.png");
	}

	public override void FinalizeClose()
	{
		base.FinalizeClose();
		_compilerService = null;
	}

	private void CanRun(object sender, CanExecuteRoutedEventArgs e)
	{
		if (CompilerService.ExecutionVI != null && CompilerService.ExecutionVI.IsRunning)
		{
			e.CanExecute = false;
		}
		else
		{
			e.CanExecute = true;
		}
		if (e.Parameter is IImageStateCommandParameter imageStateCommandParameter)
		{
			if (CompilerService.HasSourceErrors())
			{
				imageStateCommandParameter.LargeImage = BrokenRunCommand.LargeImageSource;
				imageStateCommandParameter.SmallImage = BrokenRunCommand.SmallImageSource;
			}
			else
			{
				imageStateCommandParameter.LargeImage = RunCommand.LargeImageSource;
				imageStateCommandParameter.SmallImage = RunCommand.SmallImageSource;
			}
		}
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = CompilerService.ExecutionVI != null && CompilerService.ExecutionVI.IsRunning;
		}
	}

	private void OnRun(object sender, ExecutedRoutedEventArgs e)
	{
		Run();
	}

	internal void Run()
	{
		if (!RunVIInTab)
		{
			if (CommitPanelEdits())
			{
				Host.Dispatcher.BeginInvoke((Action)(() =>
				{
					DoExecute();
				}));
			}
			else
			{
				DoExecute();
			}
		}
		else
		{
			DoExecute();
		}
	}

	public void DoExecute()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (CompilerService.ExecutionVI != null && CompilerService.ExecutionVI.IsRunning)
		{
			return;
		}
		bool flag = KeyboardHelpers.IsOptionKeyDown();
		if (flag)
		{
			TriggerRecompile();
		}
		CompilerService.Compile();
		if (CompilerService.HasSourceErrors())
		{
			DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(Host);
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)activeDesigner);
			editSite.ShowToolWindow(StandardToolWindowIDs.MessageWindowID, activate: true);
		}
		else
		{
			if (flag)
			{
				return;
			}
			if (!RunVIInTab)
			{
				PreparePanelForExecution();
			}
			try
			{
				WatchedExecutionVI = CompilerService.ExecutionVI;
				DebugHostSupport.LogMessage(MakeRunMessage("Started", DateTime.Now));
				if (_windowedExecution)
				{
					CompilerService.ShowRuntimePanelWindow();
					return;
				}
				ShowRuntimePanel();
				CompilerService.StartRun();
			}
			catch (Exception ex)
			{
				StringBuilder stringBuilder = new StringBuilder("Compile failed:");
				stringBuilder.AppendLine().Append(ex.Message);
				NIMessageBox.Show(stringBuilder.ToString());
			}
		}
	}

	private void ExecutionStoppedCallback(object sender, ExecutionStoppedEventArgs e)
	{
		DateTime time = DateTime.Now;
		Host.Dispatcher.BeginInvoke((Action)(() =>
		{
			if (CompilerService != null && CompilerService.VIDataContext != null)
			{
				using IActiveTransaction activeTransaction = VirtualInstrument.TransactionManager.BeginTransaction("Copy values from run mode", TransactionPurpose.UserNonDirtying);
				VirtualInstrument.GetCurrentDataSet().CopyMatchingFrom(CompilerService.VIDataContext);
				activeTransaction.Commit();
			}
			string action = ((e.ExecutionVI.Exception == null) ? "Completed" : "Aborted");
			DebugHostSupport.LogMessage(MakeRunMessage(action, time));
		}));
	}

	private string MakeRunMessage(string action, DateTime time)
	{
		return string.Format(CultureInfo.CurrentCulture, "{0}: {1} run at {2:T} {2:d}", new object[3] { DocumentName, action, time });
	}

	public void ShowRuntimePanel()
	{
		if (VirtualInstrument.FrontPanel.Children.OfType<FrontPanelModelElement>().Count() > 0)
		{
			GetActiveEditSite()?.SwitchToEditor(typeof(VIPanelControl));
		}
	}

	private DocumentEditSite GetActiveEditSite()
	{
		DocumentEditControl activeDocumentEditor = Host.CompositionContainer.GetExportedValue<IUserInterface>().ActiveDocumentEditor;
		if (activeDocumentEditor != null)
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)activeDocumentEditor);
			if (editSite != null)
			{
				return editSite;
			}
		}
		foreach (DocumentEditControl editor in Editors)
		{
			DocumentEditSite editSite2 = DocumentEditSite.GetEditSite((DependencyObject)(object)editor);
			if (editSite2 != null)
			{
				return editSite2;
			}
		}
		return null;
	}

	private void CanAbort(object sender, CanExecuteRoutedEventArgs e)
	{
		if (CompilerService.ExecutionVI != null)
		{
			e.CanExecute = CompilerService.ExecutionVI.IsRunning;
		}
		else
		{
			e.CanExecute = false;
		}
	}

	private void OnAbort(object sender, ExecutedRoutedEventArgs e)
	{
		Abort();
	}

	public void Abort()
	{
		CompilerService.ExecutionVI.Abort();
	}

	private void CanShowPanelWhenRun(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = _showPanelWhenRun;
		}
	}

	private void OnShowPanelWhenRun(object sender, ExecutedRoutedEventArgs e)
	{
		_showPanelWhenRun = !_showPanelWhenRun;
	}

	private void OnWindowed(object sender, ExecutedRoutedEventArgs e)
	{
		_windowedExecution = !_windowedExecution;
	}

	private void CanWindowed(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = _windowedExecution;
		}
	}

	private void OnAutoClose(object sender, ExecutedRoutedEventArgs e)
	{
		_autoClose = !_autoClose;
	}

	private void CanAutoClose(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = _autoClose;
		}
	}

	private void OnTopLevel(object sender, ExecutedRoutedEventArgs e)
	{
		using IActiveTransaction activeTransaction = VirtualInstrument.TransactionManager.BeginTransaction("Change Top Level", TransactionPurpose.User);
		VirtualInstrument.IsTopLevel = !VirtualInstrument.IsTopLevel;
		activeTransaction.Commit();
	}

	private void OnUpdateTopLevel(object sender, CanExecuteRoutedEventArgs e)
	{
		if (VirtualInstrument == null)
		{
			e.CanExecute = false;
			return;
		}
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = VirtualInstrument.IsTopLevel;
		}
	}

	private void OnReentrantExecution(object sender, ExecutedRoutedEventArgs e)
	{
		using IActiveTransaction activeTransaction = VirtualInstrument.TransactionManager.BeginTransaction("Change Reentrant Execution", TransactionPurpose.User);
		VirtualInstrument.IsReentrant = !VirtualInstrument.IsReentrant;
		activeTransaction.Commit();
	}

	private void OnUpdateReentrantExecution(object sender, CanExecuteRoutedEventArgs e)
	{
		if (VirtualInstrument == null)
		{
			e.CanExecute = false;
			return;
		}
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = VirtualInstrument.IsReentrant;
		}
	}

	protected void CanDelete(object sender, CanExecuteRoutedEventArgs e)
	{
		DesignerEditControl designer = ActiveEditControl.Designer;
		SelectionTool selectionTool = GetSelectionTool();
		e.CanExecute = selectionTool != null && selectionTool.SelectedItems.Any() && !designer.IsTrackingUser;
	}

	protected virtual void OnDeleteSelection(object sender, ExecutedRoutedEventArgs e)
	{
		GetSelectionTool()?.DeleteSelectedItems();
	}

	public void CanCut(object sender, CanExecuteRoutedEventArgs e)
	{
		if (ActiveEditControl != null)
		{
			_ = ActiveEditControl.Designer;
			SelectionTool selectionTool = GetSelectionTool();
			if (selectionTool != null)
			{
				selectionTool.CanCut(sender, e);
			}
			else
			{
				e.CanExecute = false;
			}
		}
		else
		{
			e.CanExecute = false;
		}
	}

	public virtual void CutSelection()
	{
		GetSelectionTool()?.Cut();
	}

	public void CanCopy(object sender, CanExecuteRoutedEventArgs e)
	{
		if (ActiveEditControl != null)
		{
			_ = ActiveEditControl.Designer;
			SelectionTool selectionTool = GetSelectionTool();
			if (selectionTool != null)
			{
				selectionTool.CanCopy(sender, e);
			}
			else
			{
				e.CanExecute = false;
			}
		}
		else
		{
			e.CanExecute = false;
		}
	}

	public void CopySelection()
	{
		GetSelectionTool()?.Copy();
	}

	public void CanPaste(object sender, CanExecuteRoutedEventArgs e)
	{
		if (ActiveEditControl != null)
		{
			_ = ActiveEditControl.Designer;
			SelectionTool selectionTool = GetSelectionTool();
			if (selectionTool != null)
			{
				selectionTool.CanPaste(sender, e);
			}
			else
			{
				e.CanExecute = false;
			}
		}
		else
		{
			e.CanExecute = false;
		}
	}

	public void PasteSelection()
	{
		GetSelectionTool()?.Paste();
	}

	protected void OnSelectAll(object sender, ExecutedRoutedEventArgs e)
	{
		GetSelectionTool()?.SelectAll();
	}

	protected virtual void ArrowPressed(ArrowDirection arrowDirection)
	{
		DesignerEditControl designer = ActiveEditControl.Designer;
		if (designer == null)
		{
			return;
		}
		SelectionTool selectionTool = GetSelectionTool();
		if (selectionTool != null && selectionTool.AreElementsSelected)
		{
			switch (arrowDirection)
			{
			case ArrowDirection.Left:
				selectionTool.MoveSelectedLeft();
				break;
			case ArrowDirection.Right:
				selectionTool.MoveSelectedRight();
				break;
			case ArrowDirection.Up:
				selectionTool.MoveSelectedUp();
				break;
			case ArrowDirection.Down:
				selectionTool.MoveSelectedDown();
				break;
			}
		}
		else
		{
			switch (arrowDirection)
			{
			case ArrowDirection.Left:
				designer.ScrollViewer.ScrollToHorizontalOffset(designer.ScrollViewer.HorizontalOffset - 20.0);
				break;
			case ArrowDirection.Right:
				designer.ScrollViewer.ScrollToHorizontalOffset(designer.ScrollViewer.HorizontalOffset + 20.0);
				break;
			case ArrowDirection.Up:
				designer.ScrollViewer.ScrollToVerticalOffset(designer.ScrollViewer.VerticalOffset - 20.0);
				break;
			case ArrowDirection.Down:
				designer.ScrollViewer.ScrollToVerticalOffset(designer.ScrollViewer.VerticalOffset + 20.0);
				break;
			}
		}
	}

	public void LeftArrowPressed()
	{
		ArrowPressed(ArrowDirection.Left);
	}

	public void RightArrowPressed()
	{
		ArrowPressed(ArrowDirection.Right);
	}

	public void UpArrowPressed()
	{
		ArrowPressed(ArrowDirection.Up);
	}

	public void DownArrowPressed()
	{
		ArrowPressed(ArrowDirection.Down);
	}

	protected SelectionTool GetSelectionTool()
	{
		DesignerEditControl designer = ActiveEditControl.Designer;
		if (designer != null)
		{
			if (designer.ActiveTool is AutoTool { Tools: var tools })
			{
				return tools.Where((IDesignerTool a) => a is SelectionTool).FirstOrDefault() as SelectionTool;
			}
			return designer.ActiveTool as SelectionTool;
		}
		return null;
	}

	public bool CommitPanelEdits()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		foreach (DocumentEditControl editor in Editors)
		{
			if (editor is VIPanelControl vIPanelControl)
			{
				flag = flag || vIPanelControl.CommitRunPanelEdits();
			}
		}
		DocumentEditSite activeEditSite = GetActiveEditSite();
		if (activeEditSite != null)
		{
			((Control)activeEditSite.UserInterface.ActiveRootVisual).Focus();
			flag = true;
		}
		IAsyncTransactionCreator activeTransactionOwner = VirtualInstrument.TransactionManager.ActiveTransactionOwner;
		if (activeTransactionOwner != null)
		{
			VirtualInstrument.TransactionManager.CommitAsyncTransactions();
			flag = true;
		}
		return flag;
	}

	public void PreparePanelForExecution()
	{
		foreach (DocumentEditControl editor in Editors)
		{
			if (editor is VIPanelControl vIPanelControl)
			{
				vIPanelControl.PreparePanelForExecution();
			}
		}
	}

	public virtual bool EditsModelElement(Element modelElement)
	{
		if (modelElement is DataItem item && VirtualInstrument.DataItems.Contains(item))
		{
			return true;
		}
		if (modelElement != VirtualInstrument)
		{
			return modelElement == VirtualInstrument.File;
		}
		return true;
	}

	public void FindFrameworkElementForModelElement(Element modelElement, bool select, bool clearSelectionFirst, bool highlight, Action<FrameworkElement> findComplete)
	{
		DocumentEditSite activeEditSite = GetActiveEditSite();
		if (modelElement is DataItem)
		{
			if (activeEditSite == null)
			{
				return;
			}
			DataItemsGrid connectorPane = activeEditSite.ShowToolWindow(DataItemsGrid.WindowID, activate: true) as DataItemsGrid;
			if (connectorPane != null)
			{
				((DependencyObject)connectorPane).Dispatcher.BeginInvoke((Action)(() =>
				{
					connectorPane.FindFrameworkElementForModelElement(modelElement, select, clearSelectionFirst, highlight, findComplete);
				}));
			}
		}
		else if (modelElement == VirtualInstrument || modelElement == VirtualInstrument.File)
		{
			activeEditSite?.SwitchToEditor(typeof(VIDiagramControl));
		}
	}

	private void UpdateFrontPanelSkins(string controlSkin)
	{
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		bool flag = false;
		bool flag2 = false;
		foreach (FrontPanelCanvas item in from editor in Editors.OfType<VIPanelControl>()
			select editor.FrontPanelCanvas into canvas
			where canvas != null
			select canvas)
		{
			if (controlSkin != _oldSkin)
			{
				foreach (Uri oldSkin in _oldSkins)
				{
					PresentationFrameworkCollection<ResourceDictionary> mergedDictionaries = ((FrameworkElement)item).Resources.MergedDictionaries;
					Func<ResourceDictionary, bool> predicate = (ResourceDictionary d) => string.Compare(d.Source.ToString(), oldSkin.ToString(), StringComparison.Ordinal) == 0;
					ResourceDictionary val = ((IEnumerable<ResourceDictionary>)mergedDictionaries).Where(predicate).FirstOrDefault();
					if (val != null)
					{
						((FrameworkElement)item).Resources.MergedDictionaries.Remove(val);
					}
				}
				_oldSkins.Clear();
				if (!string.IsNullOrEmpty(_oldSkin))
				{
					flag2 = true;
				}
				_oldSkin = controlSkin;
			}
			bool flag3 = false;
			flag3 = true;
			foreach (Type requiredSkinnableType in _requiredSkinnableTypes)
			{
				Uri skin = SkinHelpers.GetSkinUri(Host, controlSkin, flag3, requiredSkinnableType);
				if (skin != null && !((IEnumerable<ResourceDictionary>)((FrameworkElement)item).Resources.MergedDictionaries).Any((ResourceDictionary r) => r.Source != null && string.CompareOrdinal(r.Source.ToString(), skin.ToString()) == 0))
				{
					try
					{
						// OpenSilver port: load via compiled XAML factory since ResourceDictionary.Source is a no-op
						ResourceDictionary val2 = ResourceHelpers.LoadDictionary(skin) ?? new ResourceDictionary();
						val2.Source = skin;
						_oldSkins.Add(skin);
						((FrameworkElement)item).Resources.MergedDictionaries.Add(val2);
						flag = true;
					}
					catch (Exception)
					{
					}
				}
			}
		}
		if (flag && flag2)
		{
			TriggerRecompile();
		}
	}

	private void TriggerRecompile()
	{
		CompilerService.IncrementCompileCounter();
	}

	public void UpdateSkins(string controlSkin)
	{
		UpdateFrontPanelSkins(controlSkin);
	}

	public void AddRequiredSkin(Type t)
	{
		if (!_requiredSkinnableTypes.Contains(t))
		{
			_requiredSkinnableTypes.Add(t);
		}
	}

	public bool HasSkins(string controlSkin, bool forSilverlight)
	{
		foreach (Type requiredSkinnableType in _requiredSkinnableTypes)
		{
			Uri skinUri = SkinHelpers.GetSkinUri(Host, controlSkin, forSilverlight, requiredSkinnableType);
			if (skinUri != null)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<string> GetSkins(string controlSkin, bool forSilverlight)
	{
		List<string> list = new List<string>();
		foreach (Type requiredSkinnableType in _requiredSkinnableTypes)
		{
			string skinString = SkinHelpers.GetSkinString(Host, controlSkin, forSilverlight, requiredSkinnableType);
			if (!string.IsNullOrEmpty(skinString) && !list.Contains(skinString))
			{
				list.Add(skinString);
			}
		}
		return list;
	}
}
