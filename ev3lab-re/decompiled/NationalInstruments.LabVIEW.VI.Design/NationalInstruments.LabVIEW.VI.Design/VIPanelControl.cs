using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices.Automation;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Printing;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.Design.CommandBar;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.SourceModel.Data;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class VIPanelControl : VIXamlDocumentEditControl, IProvideRibbonContent, IWeakEventListener
{
	public override DesignerEditControl Designer => _designer;

	public static readonly RibbonCommand FixedSizeCommand = DocumentCommands.CreateRibbonCommand("Fixed Size", typeof(VIPanelControl), null, null);

	public static readonly RibbonCommand SizeToFitCommand = DocumentCommands.CreateRibbonCommand("Size To Fit", typeof(VIPanelControl), null, null);

	public static readonly RibbonCommand ScaleToFitCommand = DocumentCommands.CreateRibbonCommand("Scale To Fit", typeof(VIPanelControl), null, null);

	public static readonly RibbonCommand EnableSizeCommand = DocumentCommands.CreateRibbonCommand("_", typeof(VIPanelControl), null, null);

	public static readonly RibbonCommand EditPanelCommand = DocumentCommands.CreateRibbonCommand("Edit", typeof(VIPanelControl), "Designer/CommandBar/images/EditPanel_32x32.png", "Designer/CommandBar/images/EditPanel_16x16.png");

	public static readonly RibbonCommand EditValuesCommand = DocumentCommands.CreateRibbonCommand("Operate", typeof(VIPanelControl), "Designer/CommandBar/images/ChangeValues_32x32.png", "Designer/CommandBar/images/ChangeValues_16x16.png");

	public static readonly RibbonCommand ToggleEditPanelCommand = DocumentCommands.CreateRibbonCommand("Edit", typeof(VIPanelControl), "Designer/CommandBar/images/EditPanel_32x32.png", "Designer/CommandBar/images/EditPanel_16x16.png");

	public static readonly RibbonCommand SaveAsDefaultsCommand = DocumentCommands.CreateRibbonCommand("Make Default", typeof(VIPanelControl), "Designer/CommandBar/images/SaveAsDefaults_32x32.png", "Designer/CommandBar/images/SaveAsDefaults_16x16.png");

	public static readonly RibbonCommand RevertToDefaultsCommand = DocumentCommands.CreateRibbonCommand("Load Default", typeof(VIPanelControl), "Designer/CommandBar/images/RevertToDefaults_32x32.png", "Designer/CommandBar/images/RevertToDefaults_16x16.png");

	public static readonly RibbonCommand ExportDataCommand = DocumentCommands.CreateRibbonCommand("Export", typeof(VIDocument), "Designer/CommandBar/images/export.png", "Designer/CommandBar/images/export.png");

	public static readonly RibbonCommand ExportDataToExcelCommand = DocumentCommands.CreateRibbonCommand("Export To Excel", typeof(VIDocument), "Designer/CommandBar/images/exportToExcel.png", "Designer/CommandBar/images/exportToExcel.png");

	public static readonly RibbonCommand CopyPanelValuesCommand = DocumentCommands.CreateRibbonCommand("Copy Panel Values", typeof(VIDocument), "Designer/CommandBar/images/Copy_16x16.png", "Designer/CommandBar/images/Copy_16x16.png");

	public static readonly RibbonCommand PrintPanelCommand = DocumentCommands.CreateRibbonCommand("Print Panel", typeof(VIDocument), "Designer/CommandBar/images/Printer_48x48.png", "Designer/CommandBar/images/Printer_48x48.png");

	public static readonly DependencyProperty FrontPanelCanvasProperty = DependencyProperty.Register("FrontPanelCanvas", typeof(FrontPanelCanvas), typeof(VIPanelControl), new PropertyMetadata((PropertyChangedCallback)null));

	private FrontPanelHelpers _frontPanelHelper;

	private Control _editTool;

	private bool _shouldShowEditPanel = true;

	private int _panelUpdatedIndex;

	private IDataContext _viDataContext;

	private bool _editDataContextChanged = true;

	private bool _runDataContextChanged = true;

	private bool _defaultValuesCache = true;

	private INotifyPropertyChanged _watchedCompilerService;

	private ITransactionManager _watchedTransactionManager;








	[Import]
	public ICompositionHost Host { get; set; }

	public FrontPanel FrontPanel => ((VirtualInstrument)VIDocument.SourceFile.MainDefinition).FrontPanel;

	public FrontPanelCanvas FrontPanelCanvas
	{
		get
		{
			return ((DependencyObject)this).GetValue(FrontPanelCanvasProperty) as FrontPanelCanvas;
		}
		set
		{
			((DependencyObject)this).SetValue(FrontPanelCanvasProperty, (object)value);
		}
	}

	public VIDocument VIDocument => (VIDocument)EditorInfo.Document;

	private bool IsRunning
	{
		get
		{
			if (VIDocument != null && VIDocument.CompilerService != null && VIDocument.CompilerService.ExecutionVI != null)
			{
				return VIDocument.CompilerService.ExecutionVI.IsRunning;
			}
			return false;
		}
	}

	private bool IsSelfOrCallerRunning
	{
		get
		{
			if (!IsRunning)
			{
				return AnyCallerRunning(VIDocument.VirtualInstrument);
			}
			return true;
		}
	}


	public FrontPanelBindingHelper BindingHelper { get; private set; }

	private ITransactionManager WatchedTransactionManager
	{
		set
		{
			if (_watchedTransactionManager != null)
			{
				WeakEventManagerBase<ITransactionManager, TransactionStateChangedEventManager>.RemoveListener(_watchedTransactionManager, this);
			}
			_watchedTransactionManager = value;
			if (_watchedTransactionManager != null)
			{
				WeakEventManagerBase<ITransactionManager, TransactionStateChangedEventManager>.AddListener(_watchedTransactionManager, this);
			}
		}
	}

	private INotifyPropertyChanged WatchedCompilerService
	{
		set
		{
			if (_watchedCompilerService != null)
			{
				PropertyChangedEventManager.RemoveListener(_watchedCompilerService, this, string.Empty);
			}
			_watchedCompilerService = value;
			if (_watchedCompilerService != null)
			{
				PropertyChangedEventManager.AddListener(_watchedCompilerService, this, string.Empty);
			}
		}
	}

	private bool ShowingEditPanel
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)((UIElement)_frontPanelGrid).Visibility == 0;
		}
	}

	private IEditDataContext CurrentDataSet
	{
		get
		{
			if (_shouldShowEditPanel)
			{
				return VIDocument.VirtualInstrument.GetCurrentDataSet();
			}
			if (VIDocument.CompilerService.VIDataContext == null)
			{
				return null;
			}
			return VIDocument.CompilerService.VIDataContext.ToEditDataContext();
		}
	}

	private IDataContext VIDataContext
	{
		get
		{
			return _viDataContext;
		}
		set
		{
			if (_viDataContext is INotifyPropertyChanged sender)
			{
				PropertyChangedEventManager.RemoveListener(sender, this, string.Empty);
			}
			_viDataContext = value;
			if (_viDataContext is INotifyPropertyChanged sender2)
			{
				PropertyChangedEventManager.AddListener(sender2, this, string.Empty);
			}
		}
	}

	private bool COMAvailable => AutomationFactory.IsAvailable;

	private bool AnyCallerRunning(VirtualInstrument vi)
	{
		RootScope rootScope = vi.File.RootScope;
		List<VirtualInstrument> list = new List<VirtualInstrument>();
		list.Add(vi);
		for (int i = 0; i < list.Count; i++)
		{
			foreach (IQualifiedDependency dependencySource in rootScope.GetDependencySources(vi))
			{
				VirtualInstrument firstAncestorOfType = ((Element)dependencySource.Dependent).GetFirstAncestorOfType<VirtualInstrument>();
				if (firstAncestorOfType != null && !list.Contains(firstAncestorOfType))
				{
					IVICompilerService compilerService = VICompilerServiceHelper.GetCompilerService(firstAncestorOfType.File);
					if (compilerService != null && compilerService.ExecutionVI != null && compilerService.ExecutionVI.IsRunning)
					{
						return true;
					}
					list.Add(firstAncestorOfType);
				}
			}
		}
		return false;
	}

	public VIPanelControl()
	{
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Expected Obj, but got Unknown
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Expected Obj, but got Unknown
		((UIElement)(object)this).SetFocusable(focusable: true);
		_frontPanelHelper = new FrontPanelHelpers();
		_frontPanelHelper.EditControl = this;
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(FixedSizeCommand, OnFixedSize, OnUpdateFixedSize));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(SizeToFitCommand, OnSizeToFit, OnUpdateSizeToFit));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ScaleToFitCommand, OnScaleToFit, OnUpdateScaleToFit));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.Group, _frontPanelHelper.OnGroup, _frontPanelHelper.OnUpdateGroup));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.Ungroup, _frontPanelHelper.OnUngroup, _frontPanelHelper.OnUpdateUngroup));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(FrontPanelHelpers.LockLabel, _frontPanelHelper.OnLockLabel));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(FrontPanelHelpers.UnlockLabel, _frontPanelHelper.OnUnlockLabel));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(FrontPanelHelpers.ShowLabel, _frontPanelHelper.OnShowLabel));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(FrontPanelHelpers.HideLabel, _frontPanelHelper.OnHideLabel));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(FrontPanelHelpers.SwitchControlToIndicatorCommand, _frontPanelHelper.SwitchControlToIndicator, _frontPanelHelper.OnUpdateSwitchControlToIndicator));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(FrontPanelHelpers.SwitchIndicatorToControlCommand, _frontPanelHelper.SwitchIndicatorToControl, _frontPanelHelper.OnUpdateSwitchIndicatorToControl));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.MoveToFront, _frontPanelHelper.OnMoveToFront, _frontPanelHelper.OnUpdateMoveToFront));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.BringForward, _frontPanelHelper.OnBringForward, _frontPanelHelper.OnUpdateBringForward));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.MoveToBack, _frontPanelHelper.OnMoveToBack, _frontPanelHelper.OnUpdateMoveToBack));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.SendBackwards, _frontPanelHelper.OnSendBackwards, _frontPanelHelper.OnUpdateSendBackwards));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(EnableSizeCommand, OnEnableSize));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ToggleEditPanelCommand, OnToggleEditPanel, OnUpdateToggleEditPanel));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(EditPanelCommand, OnEditPanel, OnUpdateEditPanel));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(EditValuesCommand, OnChangeValues, OnUpdateChangeValues));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(SaveAsDefaultsCommand, OnSaveAsDefaults, OnUpdateSaveAsDefaults));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(RevertToDefaultsCommand, OnRevertToDefaults, OnUpdateRevertToDefaults));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(PrintPanelCommand, OnPrintPanel, OnUpdatePrintPanel));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(CopyPanelValuesCommand, OnCopyValues));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ExportDataCommand, OnExportValues));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ExportDataToExcelCommand, OnExportToExcel, CanExportToExcel));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(ToggleEditPanelCommand, new KeyGesture(Key.M, ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(ToggleEditPanelCommand, new KeyGesture(Key.M, ModifierKeys.Windows)));
		InitializeComponent();
		DesignerSurfaceProperties.SetAllowContentControlReplacementProperty((DependencyObject)(object)Designer, allowContentControlReplacement: true);
		SelectionTool.SetClickSelectionThreshold((DependencyObject)(object)this, 0.5);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		((Control)this).IsTabStop = false;
	}

	protected override void Initialize()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		base.Initialize();
		Binding val = new Binding("VIDataContext");
		val.Source = VIDocument.CompilerService;
		((FrameworkElement)_runPanelGrid).SetBinding(FrameworkElement.DataContextProperty, val);
		BindingHelper = new FrontPanelBindingHelper(FrontPanel);
		DesignerNodeProperties.SetModelElement((DependencyObject)(object)this, FrontPanel);
		((FrameworkElement)this).DataContext = FrontPanel;
		FrontPanelCanvas frontPanelCanvas = InitFrontPanelCanvas();
		FrontPanelMarginGrid frontPanelMarginGrid = new FrontPanelMarginGrid();
		((FrameworkElement)frontPanelMarginGrid).DataContext = FrontPanel;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)frontPanelMarginGrid._frontPanelGrid).Children).Insert(0, (UIElement)(object)frontPanelCanvas);
		DesignerNodeProperties.SetLocalModelElement((DependencyObject)(object)frontPanelMarginGrid, FrontPanel);
		Designer.EditPanel = (Panel)(object)frontPanelMarginGrid;
	}

	protected override Control CreateDefaultTool()
	{
		AutoTool autoTool = new AutoTool();
		Collection<IDesignerTool> collection = new Collection<IDesignerTool>();
		collection.Add(new PlacementTool());
		collection.Add(new TextTool());
		collection.Add(new SelectionTool());
		collection.Add(new FrontPanelTool());
		autoTool.Tools = collection;
		return (Control)(object)autoTool;
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		WatchedTransactionManager = null;
		WatchedCompilerService = null;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		if (VIDocument != null)
		{
			WatchedCompilerService = VIDocument.CompilerService;
			if (VIDocument.SourceFile != null)
			{
				WatchedTransactionManager = VIDocument.SourceFile.TransactionManager;
			}
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			if (IsRunning && ShowingEditPanel)
			{
				PreparePanelForExecution();
			}
		}));
	}

	protected override void Dispose(bool disposing)
	{
		if (FrontPanelCanvas != null)
		{
			DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)FrontPanelCanvas);
			Panel val = (Panel)(object)((parent is Panel) ? parent : null);
			FrontPanel frontPanel = FrontPanel;
			DependencyObject parent2 = VisualTreeWalker.GetParent((DependencyObject)(object)FrontPanelCanvas);
			frontPanel.RemoveView((parent2 is Panel) ? parent2 : null);
			((PresentationFrameworkCollection<UIElement>)(object)val.Children).Remove((UIElement)(object)FrontPanelCanvas);
		}
		WatchedTransactionManager = null;
		WatchedCompilerService = null;
		base.Dispose(disposing);
	}

	private FrontPanelCanvas InitFrontPanelCanvas()
	{
		FrontPanel frontPanel = VIDocument.VirtualInstrument.FrontPanel;
		FrontPanelCanvas frontPanelCanvas;
		using (IActiveTransaction activeTransaction = frontPanel.TransactionManager.BeginTransaction("Create FrontPanel UI", TransactionPurpose.NonUser))
		{
			frontPanelCanvas = Designer.TryGetVisualForModel(FrontPanel) as FrontPanelCanvas;
			if (frontPanelCanvas == null)
			{
				frontPanelCanvas = frontPanel.AddProxiedObject().EditingElement as FrontPanelCanvas;
				((UIElement)(object)Designer).RaiseEvent(new ModelVisualAddedEventArgs((DependencyObject)(object)frontPanelCanvas, null));
			}
			activeTransaction.Commit();
		}
		UIHelpers.SetClipToBounds((DependencyObject)(object)frontPanelCanvas, clipToBounds: false);
		_frontPanelHelper.EditCanvas = (Panel)(object)frontPanelCanvas;
		FrontPanelCanvas = frontPanelCanvas;
		frontPanel.OnPropertyChanged("FrontPanelCanvas");
		return frontPanelCanvas;
	}

	public override ICollection<Control> CreateRibbonBars()
	{
		List<Control> list = new List<Control>();
		list.Add((Control)(object)new FrontPanelModeRibbonGroup());
		FrontPanelAppearanceRibbonBar frontPanelAppearanceRibbonBar = new FrontPanelAppearanceRibbonBar(this, _frontPanelGrid);
		Host.CompositionContainer.SatisfyImportsOnce(frontPanelAppearanceRibbonBar);
		list.Add((Control)(object)frontPanelAppearanceRibbonBar);
		return list;
	}

	public void ShowUnplacedItem(DataItem forWho)
	{
		_unplacedItems.ShowUnplacedItem(forWho);
	}

	private void ExecutionStoppedCallback(object sender, ExecutionStoppedEventArgs e)
	{
		IExecutionVI executionVI = sender as IExecutionVI;
		executionVI.ExecutionStopped -= ExecutionStoppedCallback;
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			ShowPanel(forceRunPanel: false, copyValues: false);
			ZoomEnabled = true;
		}));
	}

	public void PreparePanelForExecution()
	{
		ZoomEnabled = false;
		ShowPanel(forceRunPanel: true, copyValues: true);
		VIDocument.CompilerService.ExecutionVI.ExecutionStopped += ExecutionStoppedCallback;
	}

	private void ShowPanel(bool forceRunPanel, bool copyValues)
	{
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		bool flag = _shouldShowEditPanel && !forceRunPanel;
		bool showingEditPanel = ShowingEditPanel;
		if (flag)
		{
			if (!showingEditPanel)
			{
				VIDocument.VirtualInstrument.IsReserved = false;
				if (copyValues && VIDocument.CompilerService.VIDataContext != null)
				{
					using IActiveTransaction activeTransaction = VIDocument.VirtualInstrument.TransactionManager.BeginTransaction("Copy values from run mode", TransactionPurpose.UserNonDirtying);
					VIDocument.VirtualInstrument.GetCurrentDataSet().CopyMatchingFrom(VIDocument.CompilerService.VIDataContext);
					activeTransaction.Commit();
				}
				Designer.ActiveTool = _editTool;
			}
		}
		else
		{
			if (showingEditPanel)
			{
				_editTool = Designer.ActiveTool;
				Designer.ActiveTool = (Control)(object)new OperateTool();
			}
			if (_panelUpdatedIndex != VIDocument.CompilerService.CompileCounter)
			{
				FrameworkElement val = ((IEnumerable)((Panel)_runPanelGrid).Children).OfType<FrameworkElement>().FirstOrDefault();
				if (val != null)
				{
					val.DataContext = null;
				}
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_runPanelGrid).Children).Clear();
				if (IsRunning)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)_runPanelGrid).Children).Add((UIElement)(object)VIDocument.CompilerService.ExecutionVI.Panel);
				}
				else
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)_runPanelGrid).Children).Add((UIElement)(object)VIDocument.CompilerService.Panel);
				}
				_panelUpdatedIndex = VIDocument.CompilerService.CompileCounter;
			}
			if (copyValues && showingEditPanel && !IsSelfOrCallerRunning)
			{
				VIDocument.CompilerService.VIDataContext.CopyMatchingFrom(VIDocument.VirtualInstrument.GetCurrentDataSet());
			}
			VIDocument.VirtualInstrument.IsReserved = true;
		}
		Visibility visibility = (!flag ? Visibility.Collapsed : Visibility.Visible);
		Visibility visibility2 = (flag ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)_frontPanelGrid).Visibility = visibility;
		((UIElement)_collapsableContent).Visibility = visibility;
		((UIElement)_runPanelGrid).Visibility = visibility2;
		if ((int)((UIElement)_runPanelGrid).Visibility == 0)
		{
			((Control)this).TabNavigation = (KeyboardNavigationMode)1;
		}
		else
		{
			((Control)this).TabNavigation = (KeyboardNavigationMode)0;
		}
		if ((int)((UIElement)_runPanelGrid).Visibility == 0)
		{
			UIElement val2 = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_runPanelGrid).Children)[0];
			Control val3 = (Control)(object)((val2 is Control) ? val2 : null);
			if (val3 != null && val3.IsTabStop)
			{
				val3.Focus();
			}
		}
	}

	public bool CommitRunPanelEdits()
	{
		object focusedElement = KeyboardHelpers.FocusedElement;
		DependencyObject val = (DependencyObject)((focusedElement is DependencyObject) ? focusedElement : null);
		UIElement val2 = ((((PresentationFrameworkCollection<UIElement>)(object)((Panel)_runPanelGrid).Children).Count == 1) ? ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_runPanelGrid).Children)[0] : null);
		if (val != null && val2 != null && ((DependencyObject)(object)val2).IsAncestorOf(val))
		{
			((Control)this).Focus();
			((UIElement)this).UpdateLayout();
			return true;
		}
		return false;
	}

	private void HandleCompilerPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "VIDataContext")
		{
			VIDataContext = ((IVICompilerService)sender).VIDataContext;
		}
	}

	private void HandleRunDataChanged(object sender, PropertyChangedEventArgs e)
	{
		CommandManager.InvalidateRequerySuggested();
		_runDataContextChanged = true;
	}

	private void TransactionCompleted(object sender, TransactionEventArgs e)
	{
		_editDataContextChanged = true;
	}

	private bool HasDefaultValues()
	{
		bool flag;
		if (_shouldShowEditPanel)
		{
			flag = _editDataContextChanged;
			_editDataContextChanged = false;
		}
		else
		{
			flag = _runDataContextChanged;
			_runDataContextChanged = false;
		}
		if (flag)
		{
			_defaultValuesCache = ValuesMatch(VIDocument.VirtualInstrument, CurrentDataSet);
		}
		return _defaultValuesCache;
	}

	private bool ValuesMatch(IEditDataContext reference, IEditDataContext current)
	{
		bool flag = true;
		if (reference != null && current != null)
		{
			IEnumerable<string> propertyNames = current.PropertyNames;
			foreach (string propertyName in reference.PropertyNames)
			{
				if (propertyNames.Contains(propertyName))
				{
					object propertyValue = reference.GetPropertyValue(propertyName);
					object propertyValue2 = current.GetPropertyValue(propertyName);
					flag = AreEqual(propertyValue, propertyValue2);
					if (!flag)
					{
						break;
					}
				}
			}
		}
		return flag;
	}

	private bool AreEqual(object alice, object bob)
	{
		bool flag = false;
		if (alice == null || bob == null)
		{
			if (alice == null)
			{
				return bob == null;
			}
			return false;
		}
		IDataType dataType = alice.GetDataType();
		IDataType dataType2 = bob.GetDataType();
		if (dataType.Equals(dataType2))
		{
			if (dataType.IsArray)
			{
				Array array = (Array)alice;
				Array array2 = (Array)bob;
				if (array.Rank == array2.Rank && array.Length == array2.Length)
				{
					flag = true;
					IEnumerator enumerator = array.GetEnumerator();
					IEnumerator enumerator2 = array2.GetEnumerator();
					while (enumerator.MoveNext() && enumerator2.MoveNext())
					{
						flag = AreEqual(enumerator.Current, enumerator2.Current);
						if (!flag)
						{
							break;
						}
					}
				}
			}
			else
			{
				flag = alice.Equals(bob);
			}
		}
		return flag;
	}

	public new IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> originalSelection)
	{
		List<Control> list = new List<Control>();
		FrameworkElement[] array = originalSelection.Select((IDesignerItem item) => item.View).ToArray();
		if (array.Count() == 1)
		{
			FrameworkElement val = array.Single();
			AddShowHideRibbonContent(list, new FrameworkElement[1] { val });
			AddFrontPanelLabelRibbonContent(list, new FrameworkElement[1] { val });
			AddStyleRibbonContent(list, new FrameworkElement[1] { val });
			AddDataItemInputOutputRibbonContent(list, new FrameworkElement[1] { val });
			AddCustomRibbonContent(list, val);
			AddArrangementRibbonContent(list, setForPrimaryTab: true);
			AddTabStopRibbonContent(list, new FrameworkElement[1] { val }, usePrimaryTab: false);
			AddAdvancedPropertiesRibbonContent(list);
		}
		else
		{
			AddShowHideRibbonContent(list, array);
			AddFrontPanelLabelRibbonContent(list, array);
			AddStyleRibbonContent(list, array);
			AddDataItemInputOutputRibbonContent(list, array);
			AddCandidatePathRibbonContent(list, array);
			AddFilteredCustomRibbonContent(list, array);
			AddArrangementRibbonContent(list, setForPrimaryTab: false);
			AddTabStopRibbonContent(list, array, usePrimaryTab: true);
			AddAdvancedPropertiesRibbonContent(list);
		}
		return list;
	}

	private void OnEnableSize(object sender, ExecutedRoutedEventArgs e)
	{
	}

	private void OnFixedSize(object sender, ExecutedRoutedEventArgs e)
	{
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)FrontPanelCanvas);
		using IActiveTransaction activeTransaction = xamlElement.TransactionManager.BeginTransaction("Set Fixed Size", TransactionPurpose.User);
		xamlElement.SetValueProperty(new PropertyIdentifier("FrontPanelResizeMode"), FrontPanelResizeMode.FixedSize, useTransactions: true);
		activeTransaction.Commit();
	}

	private void OnUpdateFixedSize(object sender, CanExecuteRoutedEventArgs e)
	{
		if (FrontPanelCanvas == null)
		{
			e.CanExecute = false;
			return;
		}
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = FrontPanelCanvas.FrontPanelResizeMode == FrontPanelResizeMode.FixedSize;
		}
	}

	private void OnSizeToFit(object sender, ExecutedRoutedEventArgs e)
	{
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)FrontPanelCanvas);
		using IActiveTransaction activeTransaction = xamlElement.TransactionManager.BeginTransaction("Set Size To Fit", TransactionPurpose.User);
		xamlElement.SetValueProperty(new PropertyIdentifier("FrontPanelResizeMode"), FrontPanelResizeMode.ResizeToParent, useTransactions: true);
		activeTransaction.Commit();
	}

	private void OnUpdateSizeToFit(object sender, CanExecuteRoutedEventArgs e)
	{
		if (FrontPanelCanvas == null)
		{
			e.CanExecute = false;
			return;
		}
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = FrontPanelCanvas.FrontPanelResizeMode == FrontPanelResizeMode.ResizeToParent;
		}
	}

	private void OnScaleToFit(object sender, ExecutedRoutedEventArgs e)
	{
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)FrontPanelCanvas);
		using IActiveTransaction activeTransaction = xamlElement.TransactionManager.BeginTransaction("Set Scale To Fit", TransactionPurpose.User);
		xamlElement.SetValueProperty(new PropertyIdentifier("FrontPanelResizeMode"), FrontPanelResizeMode.ScaleToFit, useTransactions: true);
		activeTransaction.Commit();
	}

	private void OnUpdateScaleToFit(object sender, CanExecuteRoutedEventArgs e)
	{
		if (FrontPanelCanvas == null)
		{
			e.CanExecute = false;
			return;
		}
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = FrontPanelCanvas.FrontPanelResizeMode == FrontPanelResizeMode.ScaleToFit;
		}
	}

	private void OnUpdateToggleEditPanel(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = !IsRunning;
	}

	private void OnToggleEditPanel(object sender, ExecutedRoutedEventArgs e)
	{
		if (CommitRunPanelEdits())
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)SwitchModes);
		}
		else
		{
			SwitchModes();
		}
	}

	private void OnEditPanel(object sender, ExecutedRoutedEventArgs e)
	{
		if (!_shouldShowEditPanel)
		{
			if (CommitRunPanelEdits())
			{
				((DependencyObject)this).Dispatcher.BeginInvoke((Action)SwitchModes);
			}
			else
			{
				SwitchModes();
			}
		}
	}

	private void OnUpdateEditPanel(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = !IsRunning;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = _shouldShowEditPanel;
		}
	}

	private void OnChangeValues(object sender, ExecutedRoutedEventArgs e)
	{
		if (_shouldShowEditPanel)
		{
			if (CommitRunPanelEdits())
			{
				((DependencyObject)this).Dispatcher.BeginInvoke((Action)SwitchModes);
			}
			else
			{
				SwitchModes();
			}
		}
	}

	private void SwitchModes()
	{
		_shouldShowEditPanel = !_shouldShowEditPanel;
		ShowPanel(forceRunPanel: false, copyValues: true);
	}

	private void OnUpdateChangeValues(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = !IsRunning;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = !_shouldShowEditPanel;
		}
	}

	private void OnSaveAsDefaults(object sender, ExecutedRoutedEventArgs e)
	{
		using IActiveTransaction activeTransaction = VIDocument.VirtualInstrument.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User);
		VIDocument.VirtualInstrument.CopyMatchingFrom(CurrentDataSet);
		activeTransaction.Commit();
	}

	private void OnUpdateSaveAsDefaults(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = !IsRunning && !HasDefaultValues();
	}

	private void OnRevertToDefaults(object sender, ExecutedRoutedEventArgs e)
	{
		using IActiveTransaction activeTransaction = VIDocument.VirtualInstrument.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser);
		if (CurrentDataSet != null)
		{
			CurrentDataSet.CopyMatchingFrom(VIDocument.VirtualInstrument);
		}
		activeTransaction.Commit();
	}

	private void OnUpdateRevertToDefaults(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = !IsRunning && !HasDefaultValues();
	}

	private void OnUpdatePrintPanel(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = Application.Current.IsRunningOutOfBrowser;
	}

	private void OnPrintPanel(object sender, ExecutedRoutedEventArgs e)
	{
		PrintPanel();
	}

	private void OnExportValues(object sender, ExecutedRoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		SaveFileDialog val = new SaveFileDialog();
		val.Filter = "Text Files | *.txt || ";
		val.DefaultExt = ".txt";
		bool? flag = val.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		string dataValuesString = GetDataValuesString();
		if (string.IsNullOrEmpty(dataValuesString))
		{
			NIMessageBox.Show("There is no data to export");
			return;
		}
		using Stream stream = val.OpenFile();
		byte[] bytes = Encoding.UTF8.GetBytes(dataValuesString);
		stream.Write(bytes, 0, bytes.Length);
	}

	private void OnCopyValues(object sender, ExecutedRoutedEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		string dataValuesString = GetDataValuesString();
		if (string.IsNullOrEmpty(dataValuesString))
		{
			NIMessageBox.Show("There is no data to copy");
		}
		else
		{
			Clipboard.SetText(dataValuesString);
		}
	}

	private void CanExportToExcel(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = Application.Current.IsRunningOutOfBrowser && AutomationFactory.IsAvailable;
	}

	private void OnExportToExcel(object sender, ExecutedRoutedEventArgs e)
	{
		ExportDataToExcel();
	}

	private Tuple<IDataContext, IEnumerable<PropertyInfo>> GetDataItemsToExport()
	{
		IDataContext vIDataContext = VIDocument.CompilerService.VIDataContext;
		if (vIDataContext == null)
		{
			VIDocument.CompilerService.Compile();
			vIDataContext = VIDocument.CompilerService.VIDataContext;
		}
		if (vIDataContext == null)
		{
			return null;
		}
		PropertyInfo[] properties = vIDataContext.GetType().GetProperties();
		IEnumerable<PropertyInfo> item = properties.Where((PropertyInfo data) => data.CanRead && data.Name != "Name");
		return new Tuple<IDataContext, IEnumerable<PropertyInfo>>(vIDataContext, item);
	}

	private string GetDataValuesString()
	{
		string text = string.Empty;
		Tuple<IDataContext, IEnumerable<PropertyInfo>> dataItemsToExport = GetDataItemsToExport();
		if (dataItemsToExport == null)
		{
			return text;
		}
		foreach (PropertyInfo item in dataItemsToExport.Item2)
		{
			object value = item.GetValue(dataItemsToExport.Item1, null);
			if (value == null)
			{
				continue;
			}
			string text2 = string.Empty;
			if (value.GetType().IsArray || value.GetType() is IEnumerable)
			{
				IEnumerable enumerable = (value.GetType() as IEnumerable) ?? ((Array)value);
				foreach (object item2 in enumerable)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						text2 += ", ";
					}
					string text3 = item2.ToString();
					text2 += text3;
				}
			}
			else
			{
				text2 = value.ToString();
			}
			if (!string.IsNullOrEmpty(text2))
			{
				if (!string.IsNullOrEmpty(text))
				{
					text += "\r\n";
				}
				text = text + item.Name + "\t";
				text += text2;
			}
		}
		return text;
	}

	private dynamic CreateComObject(string name)
	{
		return AutomationFactory.CreateObject(name);
	}

	private void ExportDataToExcel()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!COMAvailable)
		{
			NIMessageBox.Show("Unable to open Excel");
			return;
		}
		dynamic val = null;
		try
		{
			val = CreateComObject("Excel.Application");
		}
		catch (Exception)
		{
			NIMessageBox.Show("Excel is not installed");
			return;
		}
		Tuple<IDataContext, IEnumerable<PropertyInfo>> dataItemsToExport = GetDataItemsToExport();
		if (dataItemsToExport == null)
		{
			NIMessageBox.Show("No data to export");
		}
		val.Visible = true;
		dynamic val2 = val.Workbooks;
		val2.Add(-4167);
		dynamic val3 = val.ActiveSheet.ChartObjects(Type.Missing);
		dynamic val4 = val3.Add(200, 10, 500, 250);
		dynamic val5 = val4.Chart;
		val5.ChartType = 4;
		dynamic val6 = val.Range("A1");
		val6.Value2 = VIDocument.DocumentName;
		val6.Font.Bold = true;
		val6.Font.Size = 24;
		int num = 65;
		int num2 = 0;
		foreach (PropertyInfo item in dataItemsToExport.Item2)
		{
			char c = (char)(num + num2);
			val6 = val.Range(c + "3");
			val6.Value2 = item.Name;
			val6.Font.Bold = true;
			val6.Font.Size = 14;
			val6.ColumnWidth = 25;
			object value = item.GetValue(dataItemsToExport.Item1, null);
			if (value == null)
			{
				continue;
			}
			if (value.GetType().IsArray)
			{
				IEnumerable enumerable = (Array)value;
				int num3 = 0;
				foreach (object item2 in enumerable)
				{
					c = (char)(num + num2);
					int num4 = 4 + num3;
					num3++;
					val6 = val.Range(c + num4.ToString(CultureInfo.InvariantCulture));
					val6.Value2 = item2;
				}
				num2++;
				val6 = val.Range(c + "3");
				val6 = val6.Resize(num3 + 1, 1);
				val5.SetSourceData(val6, 2);
			}
			else
			{
				c = (char)(num + num2);
				val6 = val.Range(c + "4");
				val6.Value2 = value;
				num2++;
			}
		}
	}

	private void PrintPanel()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		PrintDocument val = new PrintDocument();
		val.PrintPage += HandlePrintPage;
		val.Print("Print " + VIDocument.DocumentName + " Panel");
	}

	private void HandlePrintPage(object sender, PrintPageEventArgs e)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		FrameworkElement panel = VIDocument.CompilerService.Panel;
		panel.DataContext = ((FrameworkElement)_runPanelGrid).DataContext;
		FrontPanelCanvas frontPanelCanvas = VisualTreeWalker.FindVisualChild<FrontPanelCanvas>((DependencyObject)(object)panel);
		if (frontPanelCanvas != null)
		{
			DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)frontPanelCanvas);
			Panel val = (Panel)(object)((parent is Panel) ? parent : null);
			if (val != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)val.Children).Remove((UIElement)(object)frontPanelCanvas);
			}
			else
			{
				ContentControl val2 = (ContentControl)VisualTreeWalker.GetParent((DependencyObject)(object)frontPanelCanvas);
				val2.Content = null;
			}
			((FrameworkElement)frontPanelCanvas).HorizontalAlignment = (HorizontalAlignment)1;
			((FrameworkElement)frontPanelCanvas).VerticalAlignment = (VerticalAlignment)0;
			Size printableArea = e.PrintableArea;
			if (!(printableArea.Width < ((FrameworkElement)frontPanelCanvas).Width))
			{
				Size printableArea2 = e.PrintableArea;
				if (!(printableArea2.Height < ((FrameworkElement)frontPanelCanvas).Height))
				{
					Grid val3 = new Grid();
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)val3).Children).Add((UIElement)(object)frontPanelCanvas);
					e.PageVisual = (UIElement)(object)val3;
					goto IL_00d9;
				}
			}
			Viewbox val4 = new Viewbox();
			val4.Stretch = (Stretch)2;
			val4.Child = (UIElement)(object)frontPanelCanvas;
			e.PageVisual = (UIElement)(object)val4;
		}
		goto IL_00d9;
		IL_00d9:
		e.HasMorePages = false;
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			IVICompilerService iVICompilerService = sender as IVICompilerService;
			IDataContext dataContext = sender as IDataContext;
			if (iVICompilerService != null)
			{
				HandleCompilerPropertyChanged(sender, (PropertyChangedEventArgs)e);
				return true;
			}
			if (dataContext != null)
			{
				HandleRunDataChanged(sender, (PropertyChangedEventArgs)e);
				return true;
			}
			return true;
		}
		if ((object)managerType == typeof(TransactionStateChangedEventManager))
		{
			TransactionCompleted(sender, (TransactionEventArgs)e);
			return true;
		}
		return false;
	}

	[DebuggerNonUserCode]
	static VIPanelControl()
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected Obj, but got Unknown
	}
}
