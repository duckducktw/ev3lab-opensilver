using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using Divelements.SandDock;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.Shell;

[TemplatePart(Name = "Part_ribbon", Type = typeof(Ribbon))]
[TemplatePart(Name = "Part_dockSite", Type = typeof(DockSite))]
[Export(typeof(StudioWindow))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[TemplatePart(Name = "Part_layoutRoot", Type = typeof(Grid))]
[TemplatePart(Name = "Part_popupOverlay", Type = typeof(PopupOverlay))]
[TemplatePart(Name = "Part_contentOverlayHost", Type = typeof(ContentOverlayHost))]
[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "Work in Progress")]
public class StudioWindow : Control, IPartImportsSatisfiedNotification, INotifyPropertyChanged, IDebugHost
{
	private class WindowCommand : RibbonCommand
	{
		public Guid WindowID { get; set; }
	}

	internal class RibbonContextSet
	{
		internal RibbonContextualTabGroup EditingContext { get; private set; }

		internal List<RibbonTab> Tabs { get; private set; }

		internal string Name { get; private set; }

		internal HashSet<string> WhenActiveAliases { get; private set; }

		internal double Weight { get; private set; }

		internal RibbonContextSet(IContextualRibbonTabGroup group, string name, double weight, IEnumerable<string> whenActiveAliases)
		{
			Name = name;
			Weight = weight;
			EditingContext = group.CreateEditingContext();
			Tabs = new List<RibbonTab>();
			Tabs.AddRange(group.CreateTabs());
			WhenActiveAliases = new HashSet<string>();
			if (whenActiveAliases != null)
			{
				WhenActiveAliases.AddRange(whenActiveAliases);
			}
		}

		internal void AddToRibbon(Ribbon ribbon)
		{
			bool isMinimized = ribbon.IsMinimized;
			ribbon.EditingContexts.Add(EditingContext);
			foreach (RibbonTab tab in Tabs)
			{
				tab.EditingContextReference = Name;
				ribbon.Tabs.Add(tab);
			}
			if (isMinimized)
			{
				ribbon.SelectedTab = null;
			}
		}
	}

	internal class RibbonContextSelection
	{
		internal RibbonContextSet ContextSet { get; set; }

		internal RibbonTab SelectedTab { get; set; }

		internal DocumentEditor Editor { get; set; }

		internal RibbonContextSelection(DocumentEditor editor)
		{
			Editor = editor;
		}

		public override bool Equals(object obj)
		{
			if (!(obj is RibbonContextSelection ribbonContextSelection))
			{
				return false;
			}
			if (ribbonContextSelection.SelectedTab == SelectedTab)
			{
				return ribbonContextSelection.ContextSet == ContextSet;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}

	public static readonly DependencyProperty ActiveDocumentProperty = DependencyProperty.Register("ActiveDocument", typeof(Document), typeof(StudioWindow), (PropertyMetadata)null);

	public static readonly DependencyProperty ActiveEditorProperty = DependencyProperty.Register("ActiveEditor", typeof(DocumentEditor), typeof(StudioWindow), (PropertyMetadata)null);

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ADE", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ADE", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	public static readonly DependencyProperty ADEScaleProperty = DependencyProperty.Register("ADEScale", typeof(double), typeof(StudioWindow), (PropertyMetadata)(object)new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.None));

	public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(FrameworkElement), typeof(StudioWindow), (PropertyMetadata)null);

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private bool _hasSelectedRibbonContent;

	private bool _updatingSelectedItemRibbonTab;

	private RibbonContextSelection _lastActiveContextSelection;

	private bool _routingToSelection;

	private PluginToolWindowWrapper _activeToolWindow;

	private readonly StudioWindowEditSite _rootEditSite;

	private HashSet<string> _initializedToolWindowsFor = new HashSet<string>();

	private Dictionary<Guid, ICommand> _windowCommands;

	private bool _hostedShell;

	private bool _attachedToRootVisual;

	private bool _isDisposed;

	private List<IHostedDocumentEditor> _hostedDocumentEditors = new List<IHostedDocumentEditor>();

	private Dictionary<string, RibbonContextSet> _createdContextualGroups = new Dictionary<string, RibbonContextSet>();

	private List<RibbonContextSet> _activeContextualGroups = new List<RibbonContextSet>();

	public static readonly DependencyProperty DynamicRibbonGroupProperty = DependencyProperty.RegisterAttached("DynamicRibbonGroup", typeof(bool), typeof(StudioWindow), new PropertyMetadata((object)false));

	private int _busyCount;

	private bool _forceClose;

	private HomeRibbonTab _homeRibbonTab;

	private ViewRibbonTab _viewRibbonTab;

	private RibbonTab _activeDocumentRibbonTab;

	private ProjectRibbonTab _projectRibbonTab;

	private bool _hasFocusWithin;

	private DragDropOverlay _dragDropOverlay;

	private Grid _layoutRoot;

	private Ribbon _ribbon;

	private DockSite _dockSite;

	private ContentOverlayHost _contentOverlayHost;

	private PopupOverlay _popupOverlay;

	public static bool TabbedInterface
	{
		get
		{
			return PreferencesHelper.GetPreference(null, "TabbedInterface", defaultValue: true);
		}
		set
		{
			PreferencesHelper.SetPreference(null, "TabbedInterface", value);
		}
	}

	public static double DefaultScale
	{
		get
		{
			return PreferencesHelper.GetPreference(null, "DefaultScale", 1.0);
		}
		set
		{
			PreferencesHelper.SetPreference(null, "DefaultScale", value);
		}
	}

	public static Guid Theme { get; set; }

	[Import(AllowDefault = true)]
	public IApplicationFeatureSet FeatureSet { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IUserInterface UserInterface { get; set; }

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IToolWindowType, IToolWindowTypeInfo>> ToolWindowTypes { get; set; }

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IPushRibbonContent>> RibbonContentProviders { get; set; }

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IShellWindowInitializer>> Initializers { get; set; }

	internal DocumentManager ShellDocumentManager { get; set; }

	public bool HostedShell
	{
		get
		{
			return _hostedShell;
		}
		set
		{
			if (_hostedShell != value)
			{
				_hostedShell = value;
				if (_hostedShell)
				{
					SetToHostedShell();
				}
				else
				{
					SetToUnhostedShell();
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public bool IsSearchEnabled => false;

	public Ribbon Ribbon => _ribbon;

	public RibbonTab DocumentRibbonTab => _activeDocumentRibbonTab;

	public RibbonTab HomeRibbonTab => _homeRibbonTab;

	public RibbonTab ProjectRibbonTab => _projectRibbonTab;

	public RibbonTab ViewRibbonTab => _viewRibbonTab;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ADE", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ADE", Justification = "TODO")]
	public double ADEScale
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ADEScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ADEScaleProperty, (object)value);
		}
	}

	public Document ActiveDocument
	{
		get
		{
			return ((DependencyObject)this).GetValue(ActiveDocumentProperty) as Document;
		}
		internal set
		{
			((DependencyObject)this).SetValue(ActiveDocumentProperty, (object)value);
			NotifyPropertyChanged("ActiveDocument");
		}
	}

	public DocumentEditor ActiveEditor
	{
		get
		{
			return ((DependencyObject)this).GetValue(ActiveEditorProperty) as DocumentEditor;
		}
		internal set
		{
			if (ActiveEditor != value)
			{
				DocumentEditor activeEditor = ActiveEditor;
				ActiveEditorChanged(value, activeEditor);
			}
		}
	}

	public FrameworkElement SelectedItem
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(SelectedItemProperty);
			return (FrameworkElement)((value is FrameworkElement) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedItemProperty, (object)value);
			NotifyPropertyChanged("SelectedItem");
		}
	}

	public bool DefaultRibbonMinimized
	{
		get
		{
			bool result = false;
			if (FeatureSet != null)
			{
				result = FeatureSet.StartRibbonMinimized;
			}
			return result;
		}
	}

	public bool StartRibbonMinimized
	{
		get
		{
			bool defaultValue = false;
			if (FeatureSet != null)
			{
				defaultValue = FeatureSet.StartRibbonMinimized;
			}
			return PreferencesHelper.GetPreference(null, "MinimizeRibbon", defaultValue);
		}
	}

	protected virtual DockingRules DockingRules => new DockingRules();

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IContextualRibbonTabGroup, IContextualRibbonTabGroupInfo>> AvailableContextualGroups { get; set; }

	public bool IsBusy => _busyCount > 0;

	[Import(AllowDefault = true)]
	public IProvideLinks LinkProvider { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private DependencyObject CurrentlyFocusedObject
	{
		get
		{
			object focusedElement = FocusManager.GetFocusedElement();
			return (DependencyObject)((focusedElement is DependencyObject) ? focusedElement : null);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal UIElement RootVisual => Application.Current.RootVisual;

	internal bool HasHomeTab => ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).Contains((object)_homeRibbonTab);

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler ModalWindowOpenedEvent;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler ModalWindowClosedEvent;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler Initialized;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public void OnModalWindowOpened()
	{
		ModalWindowOpenedEvent?.Invoke(null, null);
	}

	public void OnModalWindowClosed()
	{
		ModalWindowClosedEvent?.Invoke(null, null);
	}

	public StudioWindow()
	{
		base.DefaultStyleKey = typeof(StudioWindow);
		_rootEditSite = new StudioWindowEditSite(null, this);
		DebugSupport.Reporter = AppErrorReportDialog.AppErrorReporter;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		PlatformOnApplyTemplate();
		((DependencyObject)this).SetValue(DragDropOverlay.DragDropOverlayProperty, (object)_dragDropOverlay);
		DoImportsSatisfied();
		if (Initialized != null)
		{
			Initialized(this, EventArgs.Empty);
		}
	}

	internal void DisposeCore()
	{
		_isDisposed = true;
	}

	public virtual void OnImportsSatisfied()
	{
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "Work in Progress")]
	private void DoImportsSatisfied()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		ShellDocumentManager = (DocumentManager)DocumentManager;
		DocumentEditSite.SetEditSite((DependencyObject)(object)this, _rootEditSite);
		DocumentEditControl.AddSelectionChangedHandler((DependencyObject)(object)this, OnSelectionChanged);
		DocumentEditControl.AddDocumentEditControlActivatedHandler((DependencyObject)(object)this, HandleDocumentEditControlActivated);
		DocumentEditControl.AddNewObjectAddedHandler((DependencyObject)(object)this, OnPlacementRelease);
		RootVisual.GetCommandBindings();
		if (!HostedShell)
		{
			AttachToRootVisual();
		}
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.ShowProperties, OnShowProperties));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ShellCommands.Options, OnOptions));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding((ICommand)ShellCommands.Exit, (System.Windows.Input.ExecutedRoutedEventHandler)OnExit));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ShellCommands.Close, OnCloseDocument, OnUpdateButtonThatRequiresActiveDocument));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ShellCommands.CloseAll, OnCloseAllDocuments, OnUpdateButtonThatRequiresActiveDocument));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ShellCommands.CloseAllButCurrent, OnCloseAllButCurrentDocument, OnUpdateButtonThatRequiresActiveDocument));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ShellCommands.Open, OnOpen));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(System.Windows.Input.ApplicationCommands.Open, OnOpen));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding((ICommand)ShellCommands.Help, (System.Windows.Input.ExecutedRoutedEventHandler)OnHelp));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ShellCommands.FloatActiveEditor, OnFloat, OnUpdateButtonThatRequiresActiveDocument));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ShellCommands.SplitTab, OnSplit, OnUpdateButtonThatRequiresActiveDocument));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ShellCommands.SwitchToDocument, OnSwitchToDocument));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ShellCommands.ResetWorkspace, OnResetWorkspace));
		CreateWindowCommands();
		PlatformInit();
		SettingsInit();
		foreach (Lazy<IPushRibbonContent> ribbonContentProvider in RibbonContentProviders)
		{
			CommandBindingCollection commandBindings = ribbonContentProvider.Value.CommandBindings;
			InputBindingCollection inputBindings = ribbonContentProvider.Value.InputBindings;
			if (commandBindings != null)
			{
				CommandHelpers.ConnectToUIElement((UIElement)(object)this, commandBindings, inputBindings);
			}
		}
		DocumentManager documentManager = (DocumentManager)DocumentManager;
		if (documentManager != null)
		{
			documentManager.ActiveAde = this;
			documentManager.ConnectCommands((UIElement)(object)this);
		}
		InitializeWelcomeHomeRibbon();
		InitializeStaticPushRibbonContent();
		UpdateAppActiveEditorReference();
		if (FeatureSet != null)
		{
			FeatureSet.InitializeApplicationWindow((FrameworkElement)(object)this);
			IEnumerable<RibbonTab> enumerable = FeatureSet.CreateCustomRibbonTabs();
			if (enumerable != null)
			{
				foreach (RibbonTab item in enumerable)
				{
					InsertTabUsingOrdering(item);
				}
			}
			AddWelcomeDocumentTab();
			NotifyPropertyChanged("DocumentManager");
			NotifyPropertyChanged("ShellDocumentManager");
			Host.CompositionContainer.SatisfyImportsOnce(_viewRibbonTab);
		}
		SetupTitle();
		if (Initializers == null)
		{
			return;
		}
		foreach (Lazy<IShellWindowInitializer> initializer in Initializers)
		{
			initializer.Value.InitializeShellWindow((FrameworkElement)(object)this);
		}
	}

	private void AddWelcomeDocumentTab()
	{
		WelcomeRootWindow welcomeRootWindow = _dockSite.GetAllWindows().OfType<WelcomeRootWindow>().FirstOrDefault();
		if (welcomeRootWindow != null)
		{
			welcomeRootWindow.Open();
		}
		else if (FeatureSet != null)
		{
			FrameworkElement welcomeWindowContent = FeatureSet.GetWelcomeWindowContent();
			if (welcomeWindowContent != null)
			{
				_dockSite.DocumentContainer.WindowOpenPosition = DocumentContainerWindowOpenPosition.First;
				WelcomeRootWindow welcomeRootWindow2 = new WelcomeRootWindow(_dockSite, welcomeWindowContent);
				welcomeRootWindow2.DockingRules = DockingRules;
				welcomeRootWindow2.Open();
				_dockSite.DocumentContainer.WindowOpenPosition = DocumentContainerWindowOpenPosition.Last;
			}
		}
	}

	private void UpdateAppActiveEditorReference()
	{
		if (!Application.Current.Resources.Contains((object)"ActiveEditorReference"))
		{
			Application.Current.Resources.Add("ActiveEditorReference", ((FrameworkElement)(object)_layoutRoot).FindResource("ActiveEditorReference"));
			return;
		}
		Application.Current.Resources.Remove("ActiveEditorReference");
		Application.Current.Resources.Add("ActiveEditorReference", ((FrameworkElement)(object)_layoutRoot).FindResource("ActiveEditorReference"));
	}

	internal Control ShowToolWindow(Guid toolWindowID, bool activate)
	{
		Lazy<IToolWindowType, IToolWindowTypeInfo> lazy = ToolWindowTypes.FirstOrDefault((Lazy<IToolWindowType, IToolWindowTypeInfo> toolWindowType) => new Guid(toolWindowType.Metadata.UniqueID) == toolWindowID);
		if (lazy != null)
		{
			if (FeatureSet != null && !FeatureSet.AllowToolWindow(lazy.Metadata))
			{
				return null;
			}
			return ShowToolWindow(lazy, activate);
		}
		return null;
	}

	public DocumentEditor EditDocument(Document doc, bool activateExisting, ActivationFocusMode focusMode)
	{
		return EditDocument(doc, null, activateExisting, focusMode);
	}

	public DocumentEditor EditDocument(Document doc, Type editorType, bool activateExisting, ActivationFocusMode focusMode)
	{
		if (doc == null)
		{
			return null;
		}
		DocumentEditor documentEditor = null;
		if (activateExisting)
		{
			documentEditor = ActivateExistingEditor(doc, focusMode);
			if (documentEditor != null)
			{
				return documentEditor;
			}
		}
		InitializeComponentToolWindows(doc);
		DocumentEditor documentEditor2 = null;
		if (FeatureSet != null && FeatureSet.SingleDocumentEditor)
		{
			documentEditor2 = new DocumentEditor(this);
			documentEditor2.EditDocument(doc, editorType, usePrimaryEditor: true, hosted: false);
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_dockSite).Items).Add((object)documentEditor2);
		}
		else
		{
			DocumentRootWindow documentRootWindow = CreateDocumentWindow(doc, editorType, usePrimaryEditor: true);
			documentEditor2 = documentRootWindow.Editor;
			documentRootWindow.Open();
		}
		((UIElement)this).UpdateLayout();
		return documentEditor2;
	}

	private DocumentRootWindow CreateDocumentWindow(Document document)
	{
		return CreateDocumentWindow(document, null, usePrimaryEditor: true);
	}

	internal void RegisterHostedDocumentEditor(IHostedDocumentEditor editor)
	{
		_hostedDocumentEditors.Add(editor);
	}

	internal void UnRegisterHostedDocumentEditor(IHostedDocumentEditor editor)
	{
		_hostedDocumentEditors.Remove(editor);
	}

	private DocumentRootWindow CreateDocumentWindow(Document document, Type editorType, bool usePrimaryEditor)
	{
		DocumentEditor documentEditor = new DocumentEditor(this);
		documentEditor.EditDocument(document, editorType, usePrimaryEditor, hosted: false);
		DocumentRootWindow documentRootWindow = new DocumentRootWindow(this, _dockSite);
		documentRootWindow.DockingRules = DockingRules;
		documentRootWindow.Editor = documentEditor;
		return documentRootWindow;
	}

	internal void UpdateToolWindowRibbonGroup()
	{
		List<Control> list = new List<Control>();
		if (_activeToolWindow != null)
		{
			IEnumerable<Control> enumerable = _activeToolWindow.CreateRibbonContent();
			if (enumerable != null)
			{
				list.AddRange(enumerable);
			}
			foreach (Lazy<IPushRibbonContent> ribbonContentProvider in RibbonContentProviders)
			{
				IEnumerable<Control> enumerable2 = ribbonContentProvider.Value.CreateRibbonContentForToolWindow(_activeToolWindow.UniqueID, _activeToolWindow.ToolWindow);
				if (enumerable2 != null)
				{
					list.AddRange(enumerable2);
				}
			}
		}
		if (list.Count != 0)
		{
			if (_activeToolWindow != null)
			{
				_ = _activeToolWindow.Title;
			}
			else
			{
				_ = string.Empty;
			}
			AddContentToRibbon(null, list, clearContent: true, _lastActiveContextSelection != null);
		}
	}

	public ICommand GetCommandForWindow(Guid toolID)
	{
		if (_windowCommands != null && _windowCommands.ContainsKey(toolID))
		{
			return _windowCommands[toolID];
		}
		return null;
	}

	internal void CloseDocument(Document document, bool promptToSave, Action<bool> closeComplete)
	{
		if (promptToSave)
		{
			DocumentManager.PromptToSaveOnClose(document, prompt: true, (bool success, Exception e) =>
			{
				FinishCloseDocument(document, success, e, closeComplete);
			});
		}
		else
		{
			FinishCloseDocument(document, success: true, null, closeComplete);
		}
	}

	internal PopupOverlay ShowPopup(UIElement popup, UIElement relativeTo, Placement preferredPlacement)
	{
		_popupOverlay.ShowPopup(popup, relativeTo, preferredPlacement);
		return _popupOverlay;
	}

	internal void ClosePopup()
	{
		_popupOverlay.ClosePopup();
	}

	internal void OverlayWindowContent(FrameworkElement overlay)
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_contentOverlayHost.ContentOverlay).Children).Add((UIElement)(object)overlay);
		((UIElement)_contentOverlayHost).IsHitTestVisible = true;
		((UIElement)_contentOverlayHost).Visibility = (Visibility)0;
	}

	internal void CloseWindowContentOverlay()
	{
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)_contentOverlayHost.ContentOverlay).Children).Count > 0)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_contentOverlayHost.ContentOverlay).Children).Remove(((PresentationFrameworkCollection<UIElement>)(object)((Panel)_contentOverlayHost.ContentOverlay).Children)[0]);
		}
		((UIElement)_contentOverlayHost).IsHitTestVisible = false;
		((UIElement)_contentOverlayHost).Visibility = (Visibility)1;
	}

	internal void SplitTab()
	{
		if (ActiveDocument != null)
		{
			DocumentRootWindow rootWindow = GetRootWindow(ActiveEditor);
			DocumentRootWindow documentRootWindow = null;
			if (rootWindow != null)
			{
				documentRootWindow = GetRootWindowFromAnotherGroup(rootWindow);
			}
			DocumentRootWindow documentRootWindow2 = CreateDocumentWindow(ActiveDocument, null, usePrimaryEditor: false);
			if (documentRootWindow != null)
			{
				documentRootWindow2.OpenWith(WindowOpenMethod.OpenSelectActivate, documentRootWindow);
				return;
			}
			DocumentWindow rootWindow2 = GetRootWindow(ActiveEditor);
			documentRootWindow2.OpenBeside(WindowOpenMethod.OpenSelectActivate, rootWindow2, DockSide.Bottom);
		}
	}

	internal void SwitchToDocument(Document document)
	{
		if (document != null)
		{
			ActivateExistingEditor(document, ActivationFocusMode.AlwaysFocus);
		}
	}

	internal void CloseActiveDocument()
	{
		if (ActiveEditor != null)
		{
			GetRootWindow(ActiveEditor)?.Close();
		}
	}

	private void CreateWindowCommands()
	{
		_windowCommands = new Dictionary<Guid, ICommand>();
		foreach (Lazy<IToolWindowType, IToolWindowTypeInfo> toolWindowType in ToolWindowTypes)
		{
			WindowCommand windowCommand = new WindowCommand();
			windowCommand.WindowID = new Guid(toolWindowType.Metadata.UniqueID);
			((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(windowCommand, OnShowToolWindow));
			_windowCommands.Add(windowCommand.WindowID, windowCommand);
		}
		WindowCommand windowCommand2 = new WindowCommand();
		windowCommand2.WindowID = WelcomeRootWindow.WelcomeWindowID;
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(windowCommand2, OnShowWelcomeWindow));
		_windowCommands.Add(windowCommand2.WindowID, windowCommand2);
	}

	private Control ShowToolWindow(Lazy<IToolWindowType, IToolWindowTypeInfo> toolWindowInfo, bool activate)
	{
		PluginToolWindowWrapper pluginToolWindowWrapper = FindToolWindow(new Guid(toolWindowInfo.Metadata.UniqueID));
		if (pluginToolWindowWrapper != null)
		{
			if (activate)
			{
				pluginToolWindowWrapper.Open();
				if (toolWindowInfo.Metadata.ForceOpenPinned)
				{
					pluginToolWindowWrapper.IsPinned = true;
				}
			}
			return pluginToolWindowWrapper.ToolWindow;
		}
		PluginToolWindowWrapper pluginToolWindowWrapper2 = null;
		try
		{
			pluginToolWindowWrapper2 = CreateToolWindow(toolWindowInfo);
			bool pinned = toolWindowInfo.Metadata.DefaultCreationMode == ToolWindowCreationMode.Pinned;
			switch (toolWindowInfo.Metadata.DefaultLocation)
			{
			case ToolWindowLocation.TopLeftDock:
				GetTopLeftWindowGroup(pinned).Windows.Add(pluginToolWindowWrapper2);
				break;
			case ToolWindowLocation.TopRightDock:
			case ToolWindowLocation.BottomRightDock:
				GetRightWindowGroup().Windows.Add(pluginToolWindowWrapper2);
				break;
			case ToolWindowLocation.BottomLeftDock:
				GetBottomLeftWindowGroup(pinned).Windows.Add(pluginToolWindowWrapper2);
				break;
			case ToolWindowLocation.Bottom:
				GetBottomWindowGroup().Windows.Add(pluginToolWindowWrapper2);
				break;
			}
			if (activate)
			{
				pluginToolWindowWrapper2.Open();
				if (toolWindowInfo.Metadata.ForceOpenPinned)
				{
					pluginToolWindowWrapper2.IsPinned = true;
				}
			}
		}
		catch (ArgumentException)
		{
		}
		return pluginToolWindowWrapper2.ToolWindow;
	}

	private PluginToolWindowWrapper CreateToolWindow(Lazy<IToolWindowType, IToolWindowTypeInfo> toolWindowInfo)
	{
		Control val = toolWindowInfo.Value.CreateToolWindow();
		PluginToolWindowWrapper pluginToolWindowWrapper = new PluginToolWindowWrapper(toolWindowInfo.Metadata, _dockSite, toolWindowInfo.Metadata.Name);
		StudioWindowToolEditSite site = new StudioWindowToolEditSite(pluginToolWindowWrapper, this);
		ToolWindowEditSite.SetEditSite((DependencyObject)(object)val, site);
		((FrameworkElement)val).DataContext = ((FrameworkElement)(object)_layoutRoot).FindResource("StudioWindowReference");
		pluginToolWindowWrapper.InitializeImage(toolWindowInfo.Metadata.SmallImagePath, Host);
		pluginToolWindowWrapper.ToolWindow = val;
		pluginToolWindowWrapper.UniqueID = new Guid(toolWindowInfo.Metadata.UniqueID);
		return pluginToolWindowWrapper;
	}

	private void ShowDefaultToolWindows()
	{
		foreach (Lazy<IToolWindowType, IToolWindowTypeInfo> toolWindowType in ToolWindowTypes)
		{
			if ((FeatureSet == null || FeatureSet.AllowToolWindow(toolWindowType.Metadata)) && toolWindowType.Metadata.DefaultCreationTime == ToolWindowCreationTime.Startup)
			{
				ShowToolWindow(toolWindowType, activate: false);
			}
		}
	}

	private void InitializeComponentToolWindows(Document document)
	{
		string documentTypeIdentifier = document.Envoy.DocumentTypeIdentifier;
		if (_initializedToolWindowsFor.Contains(documentTypeIdentifier))
		{
			return;
		}
		_initializedToolWindowsFor.Add(documentTypeIdentifier);
		foreach (Lazy<IToolWindowType, IToolWindowTypeInfo> toolWindowType in ToolWindowTypes)
		{
			if ((FeatureSet == null || FeatureSet.AllowToolWindow(toolWindowType.Metadata)) && toolWindowType.Metadata.DefaultCreationTime == ToolWindowCreationTime.AssociatedDocumentTypeCreation && toolWindowType.Metadata.AssociatedDocumentType == documentTypeIdentifier)
			{
				ShowToolWindow(toolWindowType, activate: false);
			}
		}
	}

	private PluginToolWindowWrapper FindToolWindow(Guid toolWindowID)
	{
		IEnumerable<ToolWindow> allWindows = _dockSite.GetAllWindows();
		foreach (ToolWindow item in allWindows)
		{
			if (item is PluginToolWindowWrapper pluginToolWindowWrapper && pluginToolWindowWrapper.UniqueID == toolWindowID)
			{
				return pluginToolWindowWrapper;
			}
		}
		return null;
	}

	private void OnUpdateButtonThatRequiresActiveDocument(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = ActiveDocument != null;
	}

	private void OnShowProperties(object sender, ExecutedRoutedEventArgs e)
	{
		ShowToolWindow(StandardToolWindowIDs.PropertiesWindowID, activate: true);
	}

	private void OnOptions(object sender, ExecutedRoutedEventArgs e)
	{
		UserPreferencesDialog userPreferencesDialog = new UserPreferencesDialog(this);
		userPreferencesDialog.ShowModal((DependencyObject)(object)this, null, null);
	}

	private void OnResetWorkspace(object sender, ExecutedRoutedEventArgs e)
	{
		foreach (PluginToolWindowWrapper item in _dockSite.GetAllWindows().OfType<PluginToolWindowWrapper>())
		{
			item.Close();
		}
		ShowDefaultToolWindows();
		AddWelcomeDocumentTab();
	}

	private void OnShowToolWindow(object sender, ExecutedRoutedEventArgs e)
	{
		if (e.Command is WindowCommand windowCommand)
		{
			ShowToolWindow(windowCommand.WindowID, activate: true);
		}
	}

	private void OnShowWelcomeWindow(object sender, ExecutedRoutedEventArgs e)
	{
		if (e.Command is RibbonCommand)
		{
			AddWelcomeDocumentTab();
		}
	}

	private void OnOpen(object sender, ExecutedRoutedEventArgs e)
	{
		if (FeatureSet == null || !FeatureSet.SingleDocumentEditor)
		{
			DocumentManager documentManager = (DocumentManager)DocumentManager;
			IStorageType value = documentManager.StorageTypes.Where((Lazy<IStorageType, IStorageTypeInfo> type) => type.Metadata.UniqueID == "{D0DB184B-DE37-4616-8C10-8FCB5D0F5665}").First().Value;
			(DocumentManager as DocumentManager).OpenAndEditDocument(string.Empty, prompt: true, value);
		}
	}

	private void OnFloat(object sender, ExecutedRoutedEventArgs e)
	{
		if (ActiveEditor != null)
		{
			GetRootWindow(ActiveEditor)?.Float(WindowOpenMethod.OpenSelectActivate);
		}
	}

	private void OnSplit(object sender, ExecutedRoutedEventArgs e)
	{
		SplitTab();
	}

	private void OnSwitchToDocument(object sender, ExecutedRoutedEventArgs e)
	{
		SwitchToDocument(e.Parameter as Document);
	}

	private void OnCloseDocument(object sender, ExecutedRoutedEventArgs e)
	{
		CloseActiveDocument();
	}

	private void OnCloseAllDocuments(object sender, ExecutedRoutedEventArgs e)
	{
		CloseAllDocuments(promptToSave: true, null);
	}

	private void OnCloseAllButCurrentDocument(object sender, ExecutedRoutedEventArgs e)
	{
		CloseAllDocuments(promptToSave: true, (bool success) =>
		{
			if (success)
			{
				CloseNonActiveTabs();
			}
		}, ActiveDocument);
	}

	private void CloseNonActiveTabs()
	{
		IEnumerable<DocumentRootWindow> source = _dockSite.GetAllWindows().OfType<DocumentRootWindow>();
		IEnumerable<WindowGroup> source2 = source.Select((DocumentRootWindow w) => w.WindowGroup).Distinct();
		WindowGroup windowGroup = source2.Where((WindowGroup w) => w.IsFocusWithin).FirstOrDefault();
		if (windowGroup == null)
		{
			windowGroup = source2.FirstOrDefault();
		}
		if (windowGroup == null)
		{
			return;
		}
		ToolWindow activeTab = windowGroup.SelectedWindow;
		foreach (DocumentRootWindow item in source.Where((DocumentRootWindow w) => w != activeTab))
		{
			item.SilentClose = true;
			item.Close();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private DocumentRootWindow GetRootWindow(DocumentEditor editor)
	{
		DocumentRootWindow documentRootWindow = null;
		DependencyObject val = (DependencyObject)(object)editor;
		do
		{
			val = VisualTreeWalker.GetParent(val);
			documentRootWindow = val as DocumentRootWindow;
		}
		while (val != null && documentRootWindow == null);
		return documentRootWindow;
	}

	private DocumentRootWindow GetRootWindowFromAnotherGroup(DocumentRootWindow rootWindow)
	{
		foreach (DocumentRootWindow item in _dockSite.GetAllWindows().OfType<DocumentRootWindow>())
		{
			if (item != rootWindow && item.WindowGroup != rootWindow.WindowGroup)
			{
				return item;
			}
		}
		return null;
	}

	internal void CloseProjectItems(bool promptToSave, IEnumerable<IReferencedFileProjectItem> itemsToClose, bool checkProjectDirtyState, Action<bool> closeComplete)
	{
		if (FeatureSet != null && !FeatureSet.ShowProjectRibbonTab)
		{
			checkProjectDirtyState = false;
		}
		List<IReferencedFileProjectItem> list = itemsToClose.Where((IReferencedFileProjectItem item) => item.Persistent && item.IsDirty).ToList();
		if (promptToSave && (list.Count > 0 || (checkProjectDirtyState && DocumentManager.ActiveProject.TransactionManager.IsDirty)))
		{
			if (FeatureSet != null && FeatureSet.SingleDocumentEditor)
			{
				Document document = DocumentManager.OpenDocuments.First();
				DocumentCloseEditorState documentCloseEditorState = document.CanCloseEditors(new List<DocumentEditControl> { ActiveEditor.ActiveDocumentEditControl }, (bool b, Exception e) =>
				{
					closeComplete(b);
				});
				if (documentCloseEditorState == DocumentCloseEditorState.PromptUser)
				{
					DocumentRootWindow.CanCloseEditorDefaultSave(((DependencyObject)this).Dispatcher, DocumentManager, document, (bool delegateResponse, Exception e) =>
					{
						closeComplete(delegateResponse);
					});
				}
			}
			else
			{
				MultipleSaveDirtyDialog multipleSaveDirtyDialog = new MultipleSaveDirtyDialog(DocumentManager.ActiveProject, list, Host);
				multipleSaveDirtyDialog.ShowModal((DependencyObject)(object)this, (BaseWindow who, object userState) =>
				{
					FinishCloseItems(who, userState, itemsToClose, closeComplete);
				}, null);
			}
		}
		else
		{
			FinishCloseItems(null, null, itemsToClose, closeComplete);
		}
	}

	internal void CloseAllDocuments(bool promptToSave, Action<bool> closeAllComplete)
	{
		IEnumerable<IReferencedFileProjectItem> itemsToClose = DocumentManager.ActiveProject.GetDescendantsDepthFirst(null).OfType<IReferencedFileProjectItem>();
		CloseProjectItems(promptToSave, itemsToClose, checkProjectDirtyState: true, closeAllComplete);
	}

	internal void CloseAllDocuments(bool promptToSave, Action<bool> closeComplete, Document documentToKeepOpen)
	{
		IReferencedFileProjectItem projectItemToKeepOpen = null;
		if (documentToKeepOpen != null)
		{
			projectItemToKeepOpen = documentToKeepOpen.Envoy as IReferencedFileProjectItem;
		}
		IEnumerable<IReferencedFileProjectItem> itemsToClose = from item in DocumentManager.ActiveProject.GetDescendantsDepthFirst(null).OfType<IReferencedFileProjectItem>()
			where projectItemToKeepOpen != item
			select item;
		CloseProjectItems(promptToSave, itemsToClose, checkProjectDirtyState: false, closeComplete);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "userState", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "userState", Justification = "TODO")]
	private void FinishCloseItems(BaseWindow who, object userState, IEnumerable<IReferencedFileProjectItem> itemsToClose, Action<bool> closeComplete)
	{
		if (who != null && ((MultipleSaveDirtyDialog)who).Canceled)
		{
			closeComplete?.Invoke(obj: false);
			return;
		}
		HashSet<IReferencedFileProjectItem> hashSet = new HashSet<IReferencedFileProjectItem>(itemsToClose);
		foreach (Document item2 in DocumentManager.OpenDocuments.ToList())
		{
			IReferencedFileProjectItem item = item2.Envoy as IReferencedFileProjectItem;
			if (hashSet.Contains(item))
			{
				CloseDocument(item2, promptToSave: false, null);
			}
		}
		closeComplete?.Invoke(obj: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "errorInfo", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "errorInfo", Justification = "TODO")]
	private void FinishCloseDocument(Document document, bool success, Exception errorInfo, Action<bool> closeComplete)
	{
		if (success)
		{
			if (FeatureSet != null && FeatureSet.SingleDocumentEditor)
			{
				if (((IEnumerable<object>)((ItemsControl)_dockSite).Items).FirstOrDefault() is DocumentEditor documentEditor)
				{
					documentEditor.Close();
				}
				return;
			}
			IEnumerable<DocumentRootWindow> enumerable = from window in _dockSite.GetAllWindows().OfType<DocumentRootWindow>()
				where window.Document == document
				select window;
			IEnumerable<IHostedDocumentEditor> enumerable2 = _hostedDocumentEditors.Where((IHostedDocumentEditor window) => window.Document == document);
			if ((enumerable == null || enumerable.Count() == 0) && (enumerable2 == null || enumerable2.Count() == 0))
			{
				if (document.Editors.Count > 0)
				{
					throw new InvalidOperationException("Document editors not removed properly.");
				}
				DocumentManager.CloseDocument(document, promptToSave: false, closeComplete);
				return;
			}
			foreach (DocumentRootWindow item in enumerable)
			{
				item.SilentClose = true;
				item.Close();
			}
			foreach (IHostedDocumentEditor item2 in enumerable2)
			{
				item2.SilentClose = true;
				item2.Close();
			}
			closeComplete?.Invoke(obj: true);
		}
		else
		{
			closeComplete?.Invoke(obj: false);
		}
	}

	internal void OnPlacementRelease(object sender, RoutedEventArgs e)
	{
		NewItemAddedEventArgs e2 = (NewItemAddedEventArgs)(object)e;
		if (_ribbon.IsMinimized)
		{
			return;
		}
		List<IDesignerItem> list = e2.NewItems.ToList();
		if (list.Count != 1 || UserInterface.ActiveSelection == null)
		{
			return;
		}
		FrameworkElement element = list.First().View;
		if (element != null && UserInterface.ActiveSelection.Any((IDesignerItem item) => item.View == element) && _activeContextualGroups != null && Enumerable.Count(_activeContextualGroups) > 0)
		{
			if (_lastActiveContextSelection != null && _activeContextualGroups.Contains(_lastActiveContextSelection.ContextSet))
			{
				_lastActiveContextSelection.ContextSet.EditingContext.SwitchToContext(_lastActiveContextSelection.SelectedTab);
			}
			else
			{
				_activeContextualGroups[0].EditingContext.SwitchToContext(_activeContextualGroups[0].Tabs[0]);
			}
		}
	}

	internal void OnSelectionChanged(object sender, RoutedEventArgs e)
	{
		RoutedUIEventArgs e2 = e as RoutedUIEventArgs;
		ISelectionManager selectionManager = null;
		if (e2 != null)
		{
			selectionManager = e2.Source as ISelectionManager;
		}
		DoSelectionChanged((selectionManager != null) ? selectionManager.SelectedItems : Enumerable.Empty<IDesignerItem>());
	}

	private void DoSelectionChanged(IEnumerable<IDesignerItem> selectedItems)
	{
		if (UserInterface is ShellInstance shellInstance)
		{
			shellInstance.ActiveSelection = selectedItems;
		}
		UpdateSelectionRibbonTab(selectedItems);
	}

	private void SettingsInit()
	{
		ADEScale = DefaultScale;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldEditor", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldEditor", Justification = "TODO")]
	private void ActiveEditorChanged(DocumentEditor newEditor, DocumentEditor oldEditor)
	{
		oldEditor?.Deactivate();
		((DependencyObject)this).SetValue(ActiveEditorProperty, (object)newEditor);
		(((FrameworkElement)(object)_layoutRoot).FindResource("ActiveEditorReference") as BindingHelper).Value = newEditor;
		if (newEditor != null)
		{
			ShowHomeRibbonTab(show: true);
			newEditor.Activate();
			newEditor.UpdateDocumentRibbon();
		}
		else
		{
			if (_projectRibbonTab != null && !_ribbon.IsMinimized)
			{
				_ribbon.SelectedTab = _projectRibbonTab;
			}
			DocumentRibbonTab.ClearGroups();
			ShowHomeRibbonTab(show: false);
			HomeRibbonTab.ClearGroups();
			ShowDocumentRibbonTab(show: false);
			DocumentEditControlActivated(null);
		}
		NotifyPropertyChanged("ActiveEditor");
		if (newEditor != null)
		{
			((Control)newEditor).Focus();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static bool GetDynamicRibbonGroup(DependencyObject d)
	{
		return (bool)d.GetValue(DynamicRibbonGroupProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetDynamicRibbonGroup(DependencyObject d, bool dynamicRibbonGroup)
	{
		d.SetValue(DynamicRibbonGroupProperty, (object)dynamicRibbonGroup);
	}

	private RibbonContextSet GetContextSet(string name)
	{
		foreach (RibbonContextSet activeContextualGroup in _activeContextualGroups)
		{
			if (activeContextualGroup.Name == name)
			{
				return activeContextualGroup;
			}
			if (activeContextualGroup.WhenActiveAliases.Contains(name))
			{
				return activeContextualGroup;
			}
		}
		if (_createdContextualGroups.ContainsKey(name))
		{
			return _createdContextualGroups[name];
		}
		foreach (Lazy<IContextualRibbonTabGroup, IContextualRibbonTabGroupInfo> availableContextualGroup in AvailableContextualGroups)
		{
			bool flag = false;
			if (availableContextualGroup.Metadata.ContextName == name)
			{
				flag = true;
			}
			if (!flag && availableContextualGroup.Metadata.AliasName != null)
			{
				foreach (string item in availableContextualGroup.Metadata.AliasName)
				{
					flag = item == name;
					if (flag)
					{
						break;
					}
				}
			}
			if (!flag)
			{
				continue;
			}
			RibbonContextSet ribbonContextSet = new RibbonContextSet(availableContextualGroup.Value, name, availableContextualGroup.Value.ContextWeight, availableContextualGroup.Metadata.WhenActiveAliasName);
			ribbonContextSet.AddToRibbon(_ribbon);
			_createdContextualGroups.Add(name, ribbonContextSet);
			if (availableContextualGroup.Metadata.AliasName != null)
			{
				foreach (string item2 in availableContextualGroup.Metadata.AliasName)
				{
					_createdContextualGroups.Add(item2, ribbonContextSet);
				}
			}
			return ribbonContextSet;
		}
		return null;
	}

	private void InitializeStaticPushRibbonContent()
	{
		if (FeatureSet == null || FeatureSet.ShowProjectRibbonTab)
		{
			List<Control> list = new List<Control>();
			if (RibbonContentProviders != null)
			{
				foreach (Lazy<IPushRibbonContent> ribbonContentProvider in RibbonContentProviders)
				{
					IEnumerable<Control> enumerable = ribbonContentProvider.Value.CreateProjectRibbonContent();
					if (enumerable != null)
					{
						list.AddRange(enumerable);
					}
				}
			}
			AddContentToRibbon(new List<RibbonTab> { _projectRibbonTab }, null, list, clearContent: false, switchToContext: false);
		}
		if (FeatureSet != null && !FeatureSet.ShowViewRibbonTab)
		{
			return;
		}
		List<Control> list2 = new List<Control>();
		if (RibbonContentProviders != null)
		{
			foreach (Lazy<IPushRibbonContent> ribbonContentProvider2 in RibbonContentProviders)
			{
				IEnumerable<Control> enumerable2 = ribbonContentProvider2.Value.CreateViewRibbonContent();
				if (enumerable2 != null)
				{
					list2.AddRange(enumerable2);
				}
			}
		}
		AddContentToRibbon(new List<RibbonTab> { _viewRibbonTab }, null, list2, clearContent: false, switchToContext: false);
	}

	private void UpdateSelectionRibbonTab(IEnumerable<IDesignerItem> sourceSelectionList)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		FrameworkElement val = sourceSelectionList.Select((IDesignerItem item) => item.View).FirstOrDefault();
		List<Control> list = new List<Control>();
		List<string> editingContexts = new List<string>();
		if (val != null)
		{
			for (DependencyObject val2 = (DependencyObject)(object)val; val2 != null; val2 = VisualTreeWalker.GetParent(val2))
			{
				DesignerItem designerItem = new DesignerItem((FrameworkElement)val2);
				IProvideRibbonContent contentProvider = designerItem.QueryService<IProvideRibbonContent>();
				AddProvidedRibbonContent(sourceSelectionList, list, editingContexts, contentProvider);
			}
			if (ActiveDocument is IProvideRibbonContent provideRibbonContent)
			{
				IEnumerable<Control> enumerable = provideRibbonContent.CreateRibbonContent(sourceSelectionList);
				if (enumerable != null)
				{
					list.AddRange(enumerable);
				}
			}
			if (RibbonContentProviders != null)
			{
				foreach (Lazy<IPushRibbonContent> ribbonContentProvider in RibbonContentProviders)
				{
					IEnumerable<Control> enumerable2 = null;
					enumerable2 = ((sourceSelectionList.Count() <= 1) ? ribbonContentProvider.Value.CreateRibbonContentForElement(val) : ribbonContentProvider.Value.CreateRibbonContentForSelection(sourceSelectionList));
					if (enumerable2 != null)
					{
						list.AddRange(enumerable2);
					}
				}
			}
		}
		_hasSelectedRibbonContent = AddContentToRibbon(editingContexts, list, clearContent: true, _lastActiveContextSelection != null);
	}

	private static void AddProvidedRibbonContent(IEnumerable<IDesignerItem> selectionList, List<Control> ribbonContent, List<string> editingContexts, IProvideRibbonContent contentProvider)
	{
		if (contentProvider != null)
		{
			IEnumerable<Control> enumerable = null;
			IEnumerable<string> enumerable2 = null;
			enumerable = contentProvider.CreateRibbonContent(selectionList);
			enumerable2 = contentProvider.GetEditingContexts(selectionList);
			if (enumerable != null)
			{
				ribbonContent.AddRange(enumerable);
			}
			if (enumerable2 != null)
			{
				editingContexts.AddRange(enumerable2);
			}
		}
	}

	private bool AddContentToRibbon(IEnumerable<string> editingContexts, IEnumerable<Control> content, bool clearContent, bool switchToContext)
	{
		return AddContentToRibbon(null, editingContexts, content, clearContent, switchToContext);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	private bool AddContentToRibbon(List<RibbonTab> contextTabs, IEnumerable<string> editingContexts, IEnumerable<Control> content, bool clearContent, bool switchToContext)
	{
		_updatingSelectedItemRibbonTab = true;
		bool result = true;
		bool flag = false;
		List<RibbonTab> first = _activeContextualGroups.SelectMany((RibbonContextSet g) => g.Tabs).ToList();
		if (clearContent)
		{
			result = false;
			foreach (RibbonContextSet activeContextualGroup in _activeContextualGroups)
			{
				flag = CurrentlyFocusedObject == null || flag || activeContextualGroup.Tabs.Any((RibbonTab tab) => ((DependencyObject)(object)tab).IsAncestorOf(CurrentlyFocusedObject));
				foreach (RibbonTab tab in activeContextualGroup.Tabs)
				{
					List<RibbonGroup> list = new List<RibbonGroup>();
					foreach (object item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)tab).Items)
					{
						RibbonGroup ribbonGroup = item as RibbonGroup;
						if (ribbonGroup == null || GetDynamicRibbonGroup((DependencyObject)(object)ribbonGroup))
						{
							list.Add(ribbonGroup);
						}
					}
					foreach (RibbonGroup item2 in list)
					{
						tab.RemoveGroup(item2);
					}
				}
				activeContextualGroup.EditingContext.ActivateContext(activate: false, switchTo: false);
			}
			_activeContextualGroups.Clear();
		}
		if (flag)
		{
			TakeFocus();
		}
		if (editingContexts != null)
		{
			foreach (string editingContext in editingContexts)
			{
				RibbonContextSet contextSet = GetContextSet(editingContext);
				if (!_activeContextualGroups.Contains(contextSet))
				{
					_activeContextualGroups.Add(contextSet);
				}
			}
			RibbonContextSet[] array = _activeContextualGroups.ToArray();
			foreach (RibbonContextSet ribbonContextSet in array)
			{
				foreach (string alias in ribbonContextSet.WhenActiveAliases)
				{
					List<RibbonContextSet> activeContextualGroups = _activeContextualGroups;
					Func<RibbonContextSet, bool> predicate = (RibbonContextSet set) => set.Name == alias;
					RibbonContextSet ribbonContextSet2 = activeContextualGroups.FirstOrDefault(predicate);
					if (ribbonContextSet2 != null)
					{
						_activeContextualGroups.Remove(ribbonContextSet2);
					}
				}
			}
		}
		if (content != null && content.Count() > 0)
		{
			result = true;
			foreach (Control item3 in content)
			{
				if (item3 is RibbonGroup ribbonGroup2)
				{
					int contextualTabIndex = RibbonPlacementProperties.GetContextualTabIndex((DependencyObject)(object)ribbonGroup2);
					double ribbonGroupWeight = RibbonPlacementProperties.GetRibbonGroupWeight((DependencyObject)(object)ribbonGroup2);
					RibbonContextSet ribbonContextSet3 = null;
					List<RibbonTab> list2 = contextTabs;
					if (contextTabs == null)
					{
						string contextualTabName = RibbonPlacementProperties.GetContextualTabName((DependencyObject)(object)ribbonGroup2);
						if (string.IsNullOrEmpty(contextualTabName))
						{
							continue;
						}
						ribbonContextSet3 = GetContextSet(contextualTabName);
						if (ribbonContextSet3 == null)
						{
							continue;
						}
						list2 = ribbonContextSet3.Tabs;
					}
					if (contextualTabIndex >= list2.Count)
					{
						continue;
					}
					SetDynamicRibbonGroup((DependencyObject)(object)ribbonGroup2, dynamicRibbonGroup: true);
					RibbonTab ribbonTab = list2[contextualTabIndex];
					int num2 = 0;
					foreach (RibbonGroup item4 in (PresentationFrameworkCollection<object>)(object)((ItemsControl)ribbonTab).Items)
					{
						if (!(RibbonPlacementProperties.GetRibbonGroupWeight((DependencyObject)(object)item4) > ribbonGroupWeight))
						{
							num2++;
							continue;
						}
						break;
					}
					ribbonTab.InsertGroup(num2, ribbonGroup2);
					if (ribbonContextSet3 != null && !_activeContextualGroups.Contains(ribbonContextSet3))
					{
						_activeContextualGroups.Add(ribbonContextSet3);
					}
				}
				else if (item3 is RibbonTab ribbonTab2)
				{
					if (contextTabs != null)
					{
						_ribbon.Tabs.Insert(_ribbon.Tabs.IndexOf(contextTabs.Last()) + 1, ribbonTab2);
					}
					else
					{
						InsertTabUsingOrdering(ribbonTab2);
					}
				}
			}
		}
		_activeContextualGroups.Sort((RibbonContextSet a, RibbonContextSet b) => (int)(a.Weight - b.Weight));
		bool flag2 = false;
		if (_ribbon.IsMinimized)
		{
			switchToContext = false;
		}
		if (switchToContext && _lastActiveContextSelection != null)
		{
			if (_activeContextualGroups.Contains(_lastActiveContextSelection.ContextSet))
			{
				flag2 = true;
			}
			else
			{
				string tabName = _lastActiveContextSelection.SelectedTab.Header;
				foreach (RibbonContextSet activeContextualGroup2 in _activeContextualGroups)
				{
					RibbonTab ribbonTab3 = activeContextualGroup2.Tabs.Where((RibbonTab tab) => tabName.Equals(tab.Header)).FirstOrDefault();
					if (ribbonTab3 != null)
					{
						_lastActiveContextSelection = new RibbonContextSelection(ActiveEditor)
						{
							ContextSet = activeContextualGroup2,
							SelectedTab = ribbonTab3
						};
						flag2 = true;
					}
				}
			}
		}
		foreach (RibbonContextSet activeContextualGroup3 in _activeContextualGroups)
		{
			activeContextualGroup3.EditingContext.ActivateContext(activate: true, switchToContext && !flag2);
			if (switchToContext && !flag2)
			{
				_lastActiveContextSelection = new RibbonContextSelection(ActiveEditor)
				{
					ContextSet = activeContextualGroup3,
					SelectedTab = activeContextualGroup3.Tabs[0]
				};
			}
			switchToContext = false;
		}
		IEnumerable<RibbonTab> enumerable = _activeContextualGroups.SelectMany((RibbonContextSet g) => g.Tabs);
		IEnumerable<RibbonTab> source = first.Except(enumerable);
		foreach (IRibbonSelectionChanged item5 in source.OfType<IRibbonSelectionChanged>())
		{
			item5.Detach();
		}
		foreach (IRibbonSelectionChanged item6 in source.SelectMany((RibbonTab tab) => ((IEnumerable)((ItemsControl)tab).Items).OfType<IRibbonSelectionChanged>()))
		{
			item6.Detach();
		}
		IUserInterface exportedValue = Host.CompositionContainer.GetExportedValue<IUserInterface>();
		foreach (IRibbonSelectionChanged item7 in enumerable.OfType<IRibbonSelectionChanged>())
		{
			item7.SelectionChanged(exportedValue.ActiveSelection);
		}
		foreach (IRibbonSelectionChanged item8 in enumerable.SelectMany((RibbonTab tab) => ((IEnumerable)((ItemsControl)tab).Items).OfType<IRibbonSelectionChanged>()))
		{
			item8.SelectionChanged(exportedValue.ActiveSelection);
		}
		if (flag2)
		{
			_lastActiveContextSelection.ContextSet.EditingContext.SwitchToContext(_lastActiveContextSelection.SelectedTab);
		}
		else if (_activeContextualGroups.Count == 0 && _lastActiveContextSelection != null && _lastActiveContextSelection.Editor != ActiveEditor)
		{
			_lastActiveContextSelection = null;
		}
		_updatingSelectedItemRibbonTab = false;
		CommandManager.InvalidateRequerySuggested();
		return result;
	}

	private RibbonContextSelection ContextSelectionFromTab(RibbonTab tab)
	{
		if (tab == null)
		{
			return null;
		}
		foreach (RibbonContextSet activeContextualGroup in _activeContextualGroups)
		{
			foreach (RibbonTab tab2 in activeContextualGroup.Tabs)
			{
				if (tab2 == tab)
				{
					RibbonContextSelection ribbonContextSelection = new RibbonContextSelection(ActiveEditor);
					ribbonContextSelection.ContextSet = activeContextualGroup;
					ribbonContextSelection.SelectedTab = tab;
					return ribbonContextSelection;
				}
			}
		}
		return null;
	}

	private void OnActiveWindowChanged(object sender, EventArgs e)
	{
		if (FeatureSet != null && FeatureSet.SingleDocumentEditor)
		{
			return;
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			if (!_isDisposed)
			{
				bool force = false;
				PluginToolWindowWrapper pluginToolWindowWrapper = ((DockSite)sender).LastActiveWindow as PluginToolWindowWrapper;
				if (pluginToolWindowWrapper != null && !((DependencyObject)(object)this).IsAncestorOf((DependencyObject)(object)pluginToolWindowWrapper))
				{
					pluginToolWindowWrapper = null;
				}
				if (pluginToolWindowWrapper != _activeToolWindow)
				{
					force = true;
					_activeToolWindow = pluginToolWindowWrapper;
					UpdateToolWindowRibbonGroup();
				}
				DocumentWindow documentWindow = ((DockSite)sender).LastActiveWindow as DocumentWindow;
				if (documentWindow != null)
				{
					UpdateActiveDocumentWindow(documentWindow as DocumentRootWindow, force);
				}
				else
				{
					IEnumerable<ToolWindow> allWindows = _dockSite.GetAllWindows();
					if (!(from window in allWindows.OfType<DocumentRootWindow>()
						select window.Editor into documentEditor
						where documentEditor != null
						select documentEditor).Any((DocumentEditor documentEditor) => object.ReferenceEquals(documentEditor, ActiveEditor)))
					{
						if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)_dockSite.DocumentContainer).Items).Count > 0)
						{
							documentWindow = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_dockSite.DocumentContainer).Items)[0] as DocumentRootWindow;
						}
						UpdateActiveDocumentWindow(documentWindow as DocumentRootWindow, force: false);
					}
				}
			}
		}));
	}

	internal bool SwitchToPreviousEditor(DocumentRootWindow except)
	{
		return _dockSite.GetAllWindows().OfType<DocumentRootWindow>().Where((DocumentRootWindow a, int _) => a != except)
			.FirstOrDefault()?.Open() ?? false;
	}

	private void UpdateActiveDocumentWindow(DocumentRootWindow documentWindow, bool force)
	{
		DocumentEditor editor = null;
		if (documentWindow != null)
		{
			editor = documentWindow.Editor;
		}
		UpdateActiveEditor(editor, force);
	}

	internal void HandleDocumentEditControlActivated(object sender, RoutedEventArgs e)
	{
		DocumentEditControlActivated(((DocumentEditControlActivatedEventArgs)(object)e).EditControl);
	}

	internal void DocumentEditControlActivated(DocumentEditControl newEditControl)
	{
		ShellInstance shellInstance = UserInterface as ShellInstance;
		DocumentEditControl documentEditControl = null;
		if (ActiveEditor != null)
		{
			documentEditControl = ActiveEditor.ActiveDocumentEditControl;
		}
		if (newEditControl == null || documentEditControl == null || (object)newEditControl.EditorInfo.EditorType != documentEditControl.EditorInfo.EditorType)
		{
			_lastActiveContextSelection = null;
		}
		if (newEditControl != null)
		{
			DocumentEditor parentOfType = UIHelpers.GetParentOfType<DocumentEditor>((DependencyObject)(object)newEditControl, (DependencyObject)(object)this);
			if (parentOfType != null)
			{
				UpdateActiveEditor(parentOfType, force: false);
			}
		}
		if (shellInstance != null)
		{
			shellInstance.ActiveDocumentEditor = newEditControl;
		}
	}

	internal void UpdateActiveEditor(DocumentEditor editor, bool force)
	{
		if (ActiveEditor == editor)
		{
			if (force && UserInterface.ActiveSelection != null)
			{
				DoSelectionChanged(UserInterface.ActiveSelection.ToArray());
			}
		}
		else
		{
			((UIElement)this).UpdateLayout();
			AsyncUpdateActiveEditor(editor);
		}
	}

	private void AsyncUpdateActiveEditor(DocumentEditor editor)
	{
		if (editor != null && !((DependencyObject)(object)this).IsAncestorOf((DependencyObject)(object)editor))
		{
			((UIElement)this).UpdateLayout();
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				UpdateActiveEditor(editor, force: false);
			}));
		}
		else
		{
			if (ActiveEditor == editor)
			{
				return;
			}
			ActiveEditor = editor;
			ShellInstance shellInstance = UserInterface as ShellInstance;
			Document document = null;
			DocumentEditControl activeDocumentEditor = null;
			if (ActiveEditor != null)
			{
				document = ActiveEditor.Document;
				activeDocumentEditor = ActiveEditor.ActiveDocumentEditControl;
			}
			if (ActiveDocument != document)
			{
				if (ActiveDocument != null)
				{
					if (FeatureSet != null && FeatureSet.SingleDocumentEditor)
					{
						ActiveDocument.DisconnectCommands((UIElement)(object)this);
					}
					else
					{
						ActiveDocument.DisconnectInputBindings((UIElement)(object)this);
					}
				}
				ActiveDocument = document;
				if (document != null)
				{
					if (FeatureSet != null && FeatureSet.SingleDocumentEditor)
					{
						document.ConnectCommands((UIElement)(object)this);
					}
					else
					{
						document.ConnectInputBindings((UIElement)(object)this);
					}
				}
				if (shellInstance != null)
				{
					shellInstance.ActiveDocument = document;
				}
			}
			if (shellInstance != null)
			{
				shellInstance.ActiveDocumentEditor = activeDocumentEditor;
			}
			if (ActiveEditor == null)
			{
				OnSelectionChanged(null, null);
			}
		}
	}

	internal IDisposable SetBusy()
	{
		_busyCount++;
		if (_busyCount == 1)
		{
			NotifyPropertyChanged("IsBusy");
		}
		return new SetBusyLock(this);
	}

	internal void UnsetBusy()
	{
		_busyCount--;
		if (_busyCount == 0)
		{
			NotifyPropertyChanged("IsBusy");
		}
	}

	private void NotifyPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	private void PreviewCanExecute(object sender, CanExecuteRoutedEventArgs e)
	{
		if (FeatureSet != null)
		{
			FeatureSet.PreviewCanExecute(sender, e);
		}
	}

	private void PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
	{
		if (FeatureSet != null)
		{
			FeatureSet.PreviewExecuted(sender, e);
		}
	}

	private void ToSelectionCanExecuteRoutedEventHandler(object sender, CanExecuteRoutedEventArgs e)
	{
		if (!e.CanExecute)
		{
			RouteToSelection((RoutedEventArgs)(object)e);
		}
	}

	private void ToSelectionExecutedRoutedEventHandler(object sender, ExecutedRoutedEventArgs e)
	{
		RouteToSelection((RoutedEventArgs)(object)e);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Reporting all exceptions to user")]
	private void RouteToSelection(RoutedEventArgs args)
	{
		if (_isDisposed)
		{
			return;
		}
		// OpenSilver port: CanExecuteRoutedEventArgs/ExecutedRoutedEventArgs inherit RoutedEventArgs directly (not RoutedUIEventArgs)
		RoutedEventArgs e = args;
		if (e.Handled || _routingToSelection)
		{
			return;
		}
		_routingToSelection = true;
		try
		{
			if (!e.Handled)
			{
				object focusedElement = FocusManager.GetFocusedElement();
				FrameworkElement val = (FrameworkElement)((focusedElement is FrameworkElement) ? focusedElement : null);
				if (val != null)
				{
					((UIElement)(object)val).RaiseEvent(e);
				}
			}
			if (!e.Handled && _dockSite != null && _dockSite.LastActiveWindow != null && _dockSite.LastActiveWindow is PluginToolWindowWrapper pluginToolWindowWrapper)
			{
				((UIElement)pluginToolWindowWrapper.ToolWindow).RaiseEvent(e);
			}
			if (!e.Handled)
			{
				FrameworkElement val2 = UserInterface.ActiveSelection.Select((IDesignerItem item) => item.View).FirstOrDefault();
				if (val2 != null)
				{
					((UIElement)(object)val2).RaiseEvent(e);
				}
			}
			if (!e.Handled && ActiveEditor != null && ActiveEditor.ActiveItem != null && ActiveEditor.Document.Editors.Contains(ActiveEditor.ActiveItem.EditControl))
			{
				if (ActiveEditor.ActiveDocumentEditControl != null)
				{
					ActiveEditor.ActiveDocumentEditControl.RouteToSelection(args);
				}
				else
				{
					((UIElement)(object)ActiveEditor).RaiseEvent(e);
				}
			}
			if (!e.Handled && _dockSite != null && _dockSite.LastActiveWindow != null)
			{
				((UIElement)_dockSite.LastActiveWindow).RaiseEvent(e);
			}
			if (!e.Handled)
			{
				((UIElement)(object)this).RaiseEvent(e);
			}
		}
		finally
		{
			_routingToSelection = false;
		}
	}

	private void HandleDockSiteLoadWindow(object sender, LoadWindowEventArgs e)
	{
		Lazy<IToolWindowType, IToolWindowTypeInfo> lazy = ToolWindowTypes.Where((Lazy<IToolWindowType, IToolWindowTypeInfo> info) => e.Guid == new Guid(info.Metadata.UniqueID)).FirstOrDefault();
		if (lazy != null && (FeatureSet == null || FeatureSet.AllowToolWindow(lazy.Metadata)))
		{
			e.Window = CreateToolWindow(lazy);
		}
	}

	private WindowGroup GetBottomLeftWindowGroup(bool pinned)
	{
		Dock[] array = new Dock[1];
		Dock[] insertAfter = array;
		Dock[] insertBefore = new Dock[3]
		{
			Dock.Right,
			Dock.Bottom,
			Dock.Top
		};
		return GetWindowGroup(primary: false, Dock.Left, insertAfter, insertBefore, pinned, matchPinned: true);
	}

	private WindowGroup GetTopLeftWindowGroup(bool pinned)
	{
		Dock[] insertBefore = new Dock[3]
		{
			Dock.Right,
			Dock.Bottom,
			Dock.Top
		};
		return GetWindowGroup(primary: true, Dock.Left, null, insertBefore, pinned, matchPinned: true);
	}

	private WindowGroup GetBottomWindowGroup()
	{
		Dock[] insertAfter = new Dock[2]
		{
			Dock.Left,
			Dock.Right
		};
		Dock[] insertBefore = new Dock[1] { Dock.Top };
		return GetWindowGroup(primary: true, Dock.Bottom, insertAfter, insertBefore, pinned: false, matchPinned: false);
	}

	private WindowGroup GetRightWindowGroup()
	{
		Dock[] array = new Dock[1];
		Dock[] insertAfter = array;
		Dock[] insertBefore = new Dock[2]
		{
			Dock.Bottom,
			Dock.Top
		};
		return GetWindowGroup(primary: true, Dock.Right, insertAfter, insertBefore, pinned: false, matchPinned: false);
	}

	public void LogMessage(string message)
	{
		((OutputWindowControl)(object)ShowToolWindow(StandardToolWindowIDs.OutputWindowID, activate: false))?.AddMessage(message);
	}

	public void DisplayDebugAssert(string message, Action<DebugAssertResult> displayComplete)
	{
		AssertionFailedDialog assertionFailedDialog = new AssertionFailedDialog(message, displayComplete);
		assertionFailedDialog.ShowModal((DependencyObject)(object)this);
	}

	private bool HandleClosing()
	{
		if (!_forceClose)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				((DocumentManager)DocumentManager).CloseProjectWithoutNew(promptToSave: true, FinishClosing);
			}));
			return true;
		}
		return false;
	}

	private void FinishClosing(bool success)
	{
		if (success)
		{
			_forceClose = true;
			Close();
		}
	}

	private void InsertTabUsingOrdering(RibbonTab tabToInsert)
	{
		double ribbonTabWeight = RibbonPlacementProperties.GetRibbonTabWeight((DependencyObject)(object)tabToInsert);
		RibbonTab ribbonTab = null;
		foreach (RibbonTab tab in _ribbon.Tabs)
		{
			double ribbonTabWeight2 = RibbonPlacementProperties.GetRibbonTabWeight((DependencyObject)(object)tab);
			if (ribbonTabWeight > ribbonTabWeight2)
			{
				ribbonTab = tab;
				break;
			}
		}
		if (ribbonTab == null)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).Insert(((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).Count, (object)tabToInsert);
		}
		else
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).Insert(((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).IndexOf((object)ribbonTab), (object)tabToInsert);
		}
	}

	private void SetupDefaultRibbonTabProperties()
	{
		if (_homeRibbonTab != null)
		{
			RibbonPlacementProperties.SetRibbonTabWeight((DependencyObject)(object)_homeRibbonTab, 0.7);
			AutomationProperties.SetAutomationId((DependencyObject)(object)_homeRibbonTab, "3B44D126-92BB-4A6F-BBEA-887929367D2C");
		}
		if (_projectRibbonTab != null)
		{
			RibbonPlacementProperties.SetRibbonTabWeight((DependencyObject)(object)_projectRibbonTab, 0.6);
			AutomationProperties.SetAutomationId((DependencyObject)(object)_projectRibbonTab, "FC76B44B-BC21-4270-A83F-0BB821D8D3BD");
		}
		if (_viewRibbonTab != null)
		{
			RibbonPlacementProperties.SetRibbonTabWeight((DependencyObject)(object)_viewRibbonTab, 0.4);
			AutomationProperties.SetAutomationId((DependencyObject)(object)_viewRibbonTab, "F832195A-87F6-4FF0-8DFF-BF87891E3EBB");
		}
		if (_activeDocumentRibbonTab != null)
		{
			RibbonPlacementProperties.SetRibbonTabWeight((DependencyObject)(object)_activeDocumentRibbonTab, 0.3);
			AutomationProperties.SetAutomationId((DependencyObject)(object)_activeDocumentRibbonTab, "D60133F6-86EF-4134-BB63-C1B27E4DFBF2");
		}
	}

	public void HostedClose()
	{
		ShutdownProject();
		Dispose();
	}

	public void PlatformOnApplyTemplate()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		_layoutRoot = (Grid)base.GetTemplateChild("Part_layoutRoot");
		_ribbon = (Ribbon)(object)base.GetTemplateChild("Part_ribbon");
		_dockSite = (DockSite)(object)base.GetTemplateChild("Part_dockSite");
		_contentOverlayHost = (ContentOverlayHost)(object)base.GetTemplateChild("Part_contentOverlayHost");
		_popupOverlay = (PopupOverlay)(object)base.GetTemplateChild("Part_popupOverlay");
		_dragDropOverlay = (DragDropOverlay)(object)base.GetTemplateChild("Part_dragDropOverlay");
		_ribbon.SelectedTabChanged += OnRibbonTabChanged;
		_dockSite.LoadWindow += HandleDockSiteLoadWindow;
		_dockSite.LastActiveWindowChanged += OnActiveWindowChanged;
		((FrameworkElement)_dockSite).Loaded += HandleDockSiteLoaded;
		_ribbon.HelpRequested += OnHelp;
	}

	internal void Dispose()
	{
		DisposeCore();
		// Mouse.Reset() removed
		DragDrop.Reset();
		PlatformSupport.Reset();
		if (_ribbon != null)
		{
			_ribbon.SelectedTabChanged -= OnRibbonTabChanged;
			_ribbon.HelpRequested -= OnHelp;
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).Clear();
			_ribbon.ToolBar = null;
			_ribbon.ApplicationPopup = null;
			_ribbon.SelectedTab = null;
			DependencyObject parent = ((FrameworkElement)_ribbon).Parent;
			Grid val = (Grid)(object)((parent is Grid) ? parent : null);
			if (val != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Remove((UIElement)(object)_ribbon);
			}
		}
		HostedShell = true;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "OK to fail and go on")]
	private void PlatformInit()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected Obj, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected Obj, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected Obj, but got Unknown
		((UIElement)this).AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyMouseLeftButtonDown), true);
		((UIElement)this).AddHandler(UIElement.MouseLeftButtonUpEvent, (Delegate)new MouseButtonEventHandler(OnAnyMouseLeftButtonUp), true);
		((UIElement)this).MouseLeave += HandleMouseLeave;
		((UIElement)this).MouseWheel += HandleMouseWheel;
		(((FrameworkElement)(object)_layoutRoot).FindResource("StudioWindowReference") as BindingHelper).Value = this;
		_homeRibbonTab = new HomeRibbonTab();
		((FrameworkElement)_homeRibbonTab).DataContext = ((FrameworkElement)(object)_layoutRoot).FindResource("StudioWindowReference");
		_activeDocumentRibbonTab = new ActiveDocumentRibbonTab();
		_viewRibbonTab = new ViewRibbonTab();
		((FrameworkElement)_viewRibbonTab).DataContext = ((FrameworkElement)(object)_layoutRoot).FindResource("StudioWindowReference");
		Host.CompositionContainer.SatisfyImportsOnce(_viewRibbonTab);
		_projectRibbonTab = new ProjectRibbonTab();
		SetupDefaultRibbonTabProperties();
		if (FeatureSet != null)
		{
			FeatureSet.CustomizeDefaultRibbonTabs(new List<RibbonTab> { _homeRibbonTab, _projectRibbonTab, _viewRibbonTab, _activeDocumentRibbonTab });
		}
		InsertTabUsingOrdering(_viewRibbonTab);
		InsertTabUsingOrdering(_projectRibbonTab);
		if (StartRibbonMinimized)
		{
			_ribbon.SelectedTab = null;
		}
		else
		{
			_ribbon.SelectedTab = _projectRibbonTab;
		}
		if (_hostedShell)
		{
			SetToHostedShell();
		}
		else
		{
			SetToUnhostedShell();
		}
		((UIElement)this).MouseLeftButtonDown += HandleMouseLeftButtonDown;
		((UIElement)this).MouseRightButtonDown += HandleMouseRightButtonDown;
		((UIElement)this).MouseRightButtonUp += HandleMouseRightButtonUp;
		((UIElement)this).GotFocus += HandleGotFocus;
		((UIElement)this).LostFocus += HandleLostFocus;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "OK to fail and go on")]
	private void SetToUnhostedShell()
	{
		Application.Current.Exit += OnExit;
		if (!Application.Current.IsRunningOutOfBrowser)
		{
			return;
		}
		try
		{
			System.Windows.Window mainWindow = Application.Current.MainWindow;
			if (mainWindow != null)
			{
				mainWindow.Closing += HandleMainWindowClosing;
			}
		}
		catch (Exception)
		{
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "OK to fail and go on")]
	private void SetToHostedShell()
	{
		Application.Current.Exit -= OnExit;
		if (!Application.Current.IsRunningOutOfBrowser)
		{
			return;
		}
		try
		{
			System.Windows.Window mainWindow = Application.Current.MainWindow;
			if (mainWindow != null)
			{
				mainWindow.Closing -= HandleMainWindowClosing;
			}
		}
		catch (Exception)
		{
		}
	}

	private void HandleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		FrameworkElement val = (FrameworkElement)((originalSource is FrameworkElement) ? originalSource : null);
		if (!_hasFocusWithin || (val != null && ((DependencyObject)(object)_ribbon).IsAncestorOf((DependencyObject)(object)val)))
		{
			TakeFocus();
		}
	}

	internal void TakeFocus()
	{
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			bool flag = false;
			DocumentRootWindow documentRootWindow = _dockSite.GetAllWindows().OfType<DocumentRootWindow>().FirstOrDefault();
			if (documentRootWindow != null)
			{
				((Control)documentRootWindow.Editor).Focus();
				flag = true;
			}
			if (!flag)
			{
				DocumentWindow documentWindow = _dockSite.GetAllWindows().OfType<DocumentWindow>().FirstOrDefault();
				if (documentWindow != null)
				{
					((Control)documentWindow).Focus();
				}
				else
				{
					ToolWindow toolWindow = (from t in _dockSite.GetAllWindows().OfType<ToolWindow>()
						where t.IsPinned && VisualTreeWalker.GetParent((DependencyObject)(object)t) != null
						select t).FirstOrDefault();
					if (toolWindow != null)
					{
						((Control)toolWindow).Focus();
					}
					else
					{
						((Control)_dockSite).Focus();
					}
				}
			}
		}));
	}

	private void HandleLostFocus(object sender, RoutedEventArgs e)
	{
		if (_hasFocusWithin)
		{
			_hasFocusWithin = false;
			object focusedElement = FocusManager.GetFocusedElement();
			FrameworkElement val = (FrameworkElement)((focusedElement is FrameworkElement) ? focusedElement : null);
			if (val != null && !((DependencyObject)(object)this).IsAncestorOf((DependencyObject)(object)val) && HostedShell)
			{
				RevokeRootVisualAttachment();
			}
		}
	}

	private void HandleGotFocus(object sender, RoutedEventArgs e)
	{
		if (!_hasFocusWithin)
		{
			_hasFocusWithin = true;
			if (HostedShell)
			{
				AttachToRootVisual();
			}
		}
	}

	public void AttachToRootVisual()
	{
		if (!_attachedToRootVisual)
		{
			_attachedToRootVisual = true;
			if (RootVisual != null)
			{
				CommandManager.AddPreviewCanExecuteHandler(RootVisual, PreviewCanExecute);
				CommandManager.AddPreviewExecutedHandler(RootVisual, PreviewExecuted);
				CommandManager.AddCanExecuteHandler(RootVisual, ToSelectionCanExecuteRoutedEventHandler);
				CommandManager.AddExecutedHandler(RootVisual, ToSelectionExecutedRoutedEventHandler);
				DocumentEditSite.SetEditSite((DependencyObject)(object)RootVisual, _rootEditSite);
			}
			if (RootVisual != null)
			{
				DebugHostSupport.SetDebugHost((DependencyObject)(object)RootVisual, this);
			}
		}
	}

	public void RevokeRootVisualAttachment()
	{
		if (_attachedToRootVisual)
		{
			_attachedToRootVisual = false;
			CommandManager.RemovePreviewCanExecuteHandler(RootVisual, PreviewCanExecute);
			CommandManager.RemovePreviewExecutedHandler(RootVisual, PreviewExecuted);
			CommandManager.RemoveCanExecuteHandler(RootVisual, ToSelectionCanExecuteRoutedEventHandler);
			CommandManager.RemoveExecutedHandler(RootVisual, ToSelectionExecutedRoutedEventHandler);
			if (DocumentEditSite.GetEditSite((DependencyObject)(object)Application.Current.RootVisual) == _rootEditSite)
			{
				DocumentEditSite.SetEditSite((DependencyObject)(object)Application.Current.RootVisual, null);
			}
			if (DebugHostSupport.GetDebugHost((DependencyObject)(object)Application.Current.RootVisual) == this)
			{
				DebugHostSupport.SetDebugHost((DependencyObject)(object)Application.Current.RootVisual, null);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SetupTitle()
	{
	}

	private void HandleNativeDrop(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		if (e.Data.GetData(System.Windows.DataFormats.FileDrop) is FileInfo[] array)
		{
			Dictionary<string, Stream> dictionary = new Dictionary<string, Stream>();
			FileInfo[] array2 = array;
			foreach (FileInfo fileInfo in array2)
			{
				FileStream value = fileInfo.OpenRead();
				dictionary.Add(fileInfo.Name, value);
			}
			((DocumentManager)DocumentManager).ImportFiles(dictionary);
		}
	}

	private void HandleNativeDragLeave(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
	}

	private void HandleNativeDragOver(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
	}

	private void HandleNativeDragEnter(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "OKtofailandgoon")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void Close()
	{
		try
		{
			Application.Current.MainWindow.Close();
		}
		catch (Exception)
		{
		}
	}

	private void HandleMainWindowClosing(object sender, System.ComponentModel.CancelEventArgs e)
	{
		if (!DebugSupport.HasReportedInternalErrorToUser)
		{
			((System.ComponentModel.CancelEventArgs)(object)e).Cancel = HandleClosing();
		}
	}

	private void HandleMouseWheel(object sender, MouseWheelEventArgs e)
	{
		e.Handled = true;
	}

	private void HandleMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void HandleMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void HandleMouseLeave(object sender, MouseEventArgs e)
	{
		// Mouse.LeftButton setter removed
	}

	private static void OnAnyMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		// Mouse.LeftButton setter removed
		PlatformSupport.MouseLeftButtonDownPosition = new UIPosition((FrameworkElement)Application.Current.RootVisual, (MouseEventArgs)(object)e);
	}

	private static void OnAnyMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		// Mouse.LeftButton setter removed
	}

	internal void ShowDocumentRibbonTab(bool show)
	{
		bool isMinimized = _ribbon.IsMinimized;
		if (show)
		{
			if (!((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).Contains((object)_activeDocumentRibbonTab))
			{
				InsertTabUsingOrdering(_activeDocumentRibbonTab);
				if (isMinimized)
				{
					_ribbon.SelectedTab = null;
				}
			}
		}
		else if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).Contains((object)_activeDocumentRibbonTab))
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).Remove((object)_activeDocumentRibbonTab);
		}
	}

	internal void ShowHomeRibbonTab(bool show)
	{
		bool isMinimized = _ribbon.IsMinimized;
		if (show)
		{
			if (!((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).Contains((object)_homeRibbonTab))
			{
				InsertTabUsingOrdering(_homeRibbonTab);
				if (isMinimized)
				{
					_ribbon.SelectedTab = null;
				}
				else
				{
					_ribbon.SelectedTab = _homeRibbonTab;
				}
			}
		}
		else if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).Contains((object)_homeRibbonTab))
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_ribbon).Items).Remove((object)_homeRibbonTab);
		}
	}

	private void InitializeWelcomeHomeRibbon()
	{
		AddCreateDocumentButtons(_projectRibbonTab.NewItemRibbonGroup);
	}

	internal void AddCreateDocumentButtons(RibbonGroup group)
	{
		if (group == null)
		{
			return;
		}
		DocumentManager documentManager = (DocumentManager)DocumentManager;
		foreach (DocumentManager.CreateNewRibbonCommand item in documentManager.CreateNewCommands.Reverse())
		{
			RibbonItemSize size = RibbonItemSize.Large;
			if (item.DocumentTypeInfo.RelativeImportance > 0.5)
			{
				size = RibbonItemSize.Medium;
			}
			RibbonButton ribbonButton = RibbonButton.Create(size, item);
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)group).Items).Insert(0, (object)ribbonButton);
		}
	}

	private DocumentEditor ActivateExistingEditor(Document doc, ActivationFocusMode focusMode)
	{
		if (ActiveEditor != null && ActiveEditor.Document == doc)
		{
			if (focusMode == ActivationFocusMode.AlwaysFocus)
			{
				FocusEditor(ActiveEditor);
			}
			return ActiveEditor;
		}
		foreach (ToolWindow allWindow in _dockSite.GetAllWindows())
		{
			if (allWindow is DocumentWindow documentWindow && ((ContentControl)documentWindow).Content is DocumentEditor documentEditor && documentEditor.Document == doc)
			{
				documentWindow.Open(WindowOpenMethod.OpenSelectActivate);
				if (focusMode != ActivationFocusMode.NeverFocus)
				{
					FocusEditor(documentEditor);
				}
				return documentEditor;
			}
		}
		return null;
	}

	private void FocusEditor(DocumentEditor editor)
	{
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			((Control)editor).Focus();
		}));
	}

	private void OnHelp(object sender, EventArgs e)
	{
		if (LinkProvider != null)
		{
			Uri helpLink = LinkProvider.HelpLink;
			if (helpLink != null)
			{
				PlatformSupport.NavigateToUri(helpLink);
			}
		}
	}

	private void OnLoad(object sender, ExecutedRoutedEventArgs e)
	{
		OpenDataDialog openDataDialog = new OpenDataDialog();
		openDataDialog.ShowModal((DependencyObject)(object)this, FinishLoad, null);
	}

	private void FinishLoad(BaseWindow who, object userState)
	{
		OpenDataDialog openDataDialog = (OpenDataDialog)who;
		string text = openDataDialog.xmlText.Text;
		if (!string.IsNullOrEmpty(text))
		{
			SourceFileReference sourceFileReference = Host.CreateInstance<SourceFileReference>();
			SourceFile file = sourceFileReference.File;
			using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(text)))
			{
				file.Load(stream);
			}
			sourceFileReference.Name = new QualifiedName("temp");
			((DocumentManager)DocumentManager).Project.Children[0].Children.Add(sourceFileReference);
			Document document = DocumentManager.BindDocument(sourceFileReference);
			if (document != null)
			{
				EditDocument(document, activateExisting: true, ActivationFocusMode.AlwaysFocus);
			}
		}
	}

	private void OnExit(object sender, EventArgs e)
	{
		ShutdownProject();
		SavePreferences();
	}

	private void ShutdownProject()
	{
		DocumentManager.ActiveProject.IsClosed = true;
		CloseAllDocuments(promptToSave: false, null);
	}

	public void SavePreferences()
	{
		if (_dockSite != null)
		{
			string serializableParameter = LayoutSerialization.SaveLayout(_dockSite, includeDocuments: false);
			PreferencesHelper.SetPreference(((object)this).GetType(), "DockWindowLayout", serializableParameter);
			if (_ribbon.IsMinimized != StartRibbonMinimized || _ribbon.IsMinimized != DefaultRibbonMinimized)
			{
				PreferencesHelper.SetPreference(null, "MinimizeRibbon", _ribbon.IsMinimized);
			}
		}
	}

	private void HandleDockSiteLoaded(object sender, RoutedEventArgs e)
	{
		string preference = PreferencesHelper.GetPreference<string>(((object)this).GetType(), "DockWindowLayout", null);
		if (!string.IsNullOrEmpty(preference))
		{
			LayoutSerialization.LoadLayout(_dockSite, preference);
		}
		else
		{
			ShowDefaultToolWindows();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private DockSide DockToDockSide(Dock dock)
	{
		return dock switch
		{
			Dock.Top => DockSide.Top, 
			Dock.Right => DockSide.Right, 
			Dock.Bottom => DockSide.Bottom, 
			_ => DockSide.Left, 
		};
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private WindowGroup GetWindowGroup(bool primary, Dock dockLocation, IEnumerable<Dock> insertAfter, IEnumerable<Dock> insertBefore, bool pinned, bool matchPinned)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		foreach (DockedSplitContainer item in ((IEnumerable)((ItemsControl)_dockSite).Items).OfType<DockedSplitContainer>())
		{
			if (item.Dock != DockToDockSide(dockLocation))
			{
				continue;
			}
			foreach (object item2 in (PresentationFrameworkCollection<object>)(object)((ItemsControl)item).Items)
			{
				if (item2 is WindowGroup windowGroup && (!matchPinned || windowGroup.IsPinned == pinned) && (primary || flag))
				{
					flag = true;
					return windowGroup;
				}
			}
			WindowGroup windowGroup2 = new WindowGroup();
			windowGroup2.WorkingSize = new Size(100.0, 70.0);
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)item).Items).Add((object)windowGroup2);
			windowGroup2.IsPinned = pinned;
			return windowGroup2;
		}
		WindowGroup windowGroup3 = null;
		DockedSplitContainer dockedSplitContainer = null;
		if (!primary)
		{
			windowGroup3 = GetWindowGroup(primary: true, dockLocation, insertAfter, insertBefore, pinned, matchPinned);
		}
		if (windowGroup3 != null)
		{
			dockedSplitContainer = FindContainer(windowGroup3);
		}
		if (dockedSplitContainer == null)
		{
			dockedSplitContainer = new DockedSplitContainer();
			dockedSplitContainer.Dock = DockToDockSide(dockLocation);
			SplitContainer splitContainer = null;
			SplitContainer splitContainer2 = null;
			if (insertAfter != null)
			{
				foreach (Dock item3 in insertAfter)
				{
					splitContainer = FindContainer(item3);
					if (insertAfter != null)
					{
						break;
					}
				}
			}
			if (insertBefore != null)
			{
				foreach (Dock item4 in insertBefore)
				{
					splitContainer2 = FindContainer(item4);
					if (splitContainer2 != null)
					{
						break;
					}
				}
			}
			if (splitContainer != null)
			{
				int num = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_dockSite).Items).IndexOf((object)splitContainer) + 1;
				if (num != ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_dockSite).Items).Count)
				{
					((PresentationFrameworkCollection<object>)(object)((ItemsControl)_dockSite).Items).Insert(num, (object)dockedSplitContainer);
				}
				else
				{
					((PresentationFrameworkCollection<object>)(object)((ItemsControl)_dockSite).Items).Add((object)dockedSplitContainer);
				}
			}
			else if (splitContainer2 != null)
			{
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)_dockSite).Items).Insert(((PresentationFrameworkCollection<object>)(object)((ItemsControl)_dockSite).Items).IndexOf((object)splitContainer2), (object)dockedSplitContainer);
			}
			else
			{
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)_dockSite).Items).Add((object)dockedSplitContainer);
			}
		}
		WindowGroup windowGroup4 = new WindowGroup();
		if (primary)
		{
			windowGroup4.WorkingSize = new Size(100.0, 70.0);
		}
		else
		{
			windowGroup4.WorkingSize = new Size(70.0, 50.0);
		}
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)dockedSplitContainer).Items).Add((object)windowGroup4);
		windowGroup4.IsPinned = pinned;
		return windowGroup4;
	}

	private DockedSplitContainer FindContainer(WindowGroup windowGroup)
	{
		return (from container in ((IEnumerable)((ItemsControl)_dockSite).Items).OfType<DockedSplitContainer>()
			where ((PresentationFrameworkCollection<object>)(object)((ItemsControl)container).Items).Contains((object)windowGroup)
			select container).FirstOrDefault();
	}

	private DockedSplitContainer FindContainer(Dock dockLocation)
	{
		return (from container in ((IEnumerable)((ItemsControl)_dockSite).Items).OfType<DockedSplitContainer>()
			where container.Dock == DockToDockSide(dockLocation)
			select container).FirstOrDefault();
	}

	private void OnRibbonTabChanged(object sender, EventArgs e)
	{
		RibbonTab ribbonTab = _ribbon.SelectedTab as RibbonTab;
		if (!_updatingSelectedItemRibbonTab && ribbonTab != null)
		{
			_lastActiveContextSelection = ContextSelectionFromTab(ribbonTab);
		}
	}

	static StudioWindow()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
	}
}
