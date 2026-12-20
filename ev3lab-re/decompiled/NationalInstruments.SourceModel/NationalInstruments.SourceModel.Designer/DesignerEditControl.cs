using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Divelements.SandDock.Primitives;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.SourceModel.Designer;

[ContentProperty("EditPanel")]
[TemplatePart(Name = "PART_contentRoot", Type = typeof(Grid))]
[TemplatePart(Name = "PART_designtimeCanvas", Type = typeof(DesigntimeCanvas))]
[TemplatePart(Name = "PART_gridCanvas", Type = typeof(GridCanvas))]
[TemplatePart(Name = "PART_toolContainer", Type = typeof(Grid))]
[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
[TemplatePart(Name = "PART_layoutTransformControl", Type = typeof(LayoutTransformControl))]
[TemplatePart(Name = "PART_editCanvasScrollViewer", Type = typeof(ScrollViewer))]
[TemplatePart(Name = "PART_designerDecorator", Type = typeof(AdornerDecorator))]
public class DesignerEditControl : Control, INotifyPropertyChanged, ISearchablePresentation
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public const string DesignIDDataFormat = "DesignerID";

	public const string ShowMessageAdornersName = "ShowMessageAdorners";

	private LayoutTransformControl _layoutTransformControl;

	private GridCanvas _gridCanvas;

	public static readonly DependencyProperty DesignerProperty = DependencyProperty.RegisterAttached("Designer", typeof(DesignerEditControl), typeof(DesignerEditControl), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.None));

	public static readonly DependencyProperty ActiveToolProperty = DependencyProperty.Register("ActiveTool", typeof(Control), typeof(DesignerEditControl), new PropertyMetadata((PropertyChangedCallback)ActiveToolPropertyChanged));

	public static readonly DependencyProperty ControlZoomValueProperty = DependencyProperty.RegisterAttached("ControlZoomValue", typeof(double), typeof(DesignerEditControl), new PropertyMetadata((PropertyChangedCallback)OnZoomChanged));

	public static readonly DependencyProperty PaletteBaseNameProperty = DependencyProperty.RegisterAttached("PaletteBaseName", typeof(string), typeof(DesignerEditControl), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty PaletteNameProperty = DependencyProperty.RegisterAttached("PaletteName", typeof(string), typeof(DesignerEditControl), new PropertyMetadata((PropertyChangedCallback)null));

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Scrollbar", Justification = "TODO")]
	public static readonly DependencyProperty VerticalScrollbarMarginProperty = DependencyProperty.Register("VerticalScrollbarMargin", typeof(double), typeof(DesignerEditControl), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnVerticalScrollbarMarginChanged));

	private static readonly DependencyProperty _sourceFileMessagesProperty = DependencyProperty.Register("SourceFileMessages", typeof(MessageGroup), typeof(DesignerEditControl), (PropertyMetadata)(object)new FrameworkPropertyMetadata(OnSourceFileMessagesChanged));

	public static readonly DependencyProperty ShowMessageAdornersProperty = DependencyProperty.Register("ShowMessageAdorners", typeof(bool), typeof(DesignerEditControl), new PropertyMetadata((object)false, (PropertyChangedCallback)ShowMessageAdornersChanged));

	public static readonly RoutedEvent ModelVisualAddedEvent = EventManager.RegisterRoutedEvent("ModelVisualAdded", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DesignerEditControl));

	public static readonly RoutedEvent ModelVisualRemovingEvent = EventManager.RegisterRoutedEvent("ModelVisualRemoved", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DesignerEditControl));

	public static readonly RoutedEvent SelectedMouseButtonDownEvent = EventManager.RegisterRoutedEvent("SelectedMouseButtonDown", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DesignerEditControl));

	public static readonly RoutedEvent SelectedMouseButtonUpEvent = EventManager.RegisterRoutedEvent("SelectedMouseButtonUp", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DesignerEditControl));

	private ScrollViewer _editCanvasScrollViewer;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private AdornerDecorator _designerDecorator;

	private Grid _toolContainer;

	private Grid _contentRoot;

	private DesigntimeCanvas _designtimeCanvas;

	private Panel _editPanel;

	private ZoomAdorner _zoomAdorner;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Control _nonRuntimeTool;

	private AdornerManager _adornerManager = new AdornerManager();

	private Dictionary<Element, FrameworkElement> _modelVisuals;

	private Dictionary<Element, MessageAdorner> _messageAdorners;

	private bool _isRoot;

	private MessageGroup _allMessages;

	private int _isTrackingUser;

	private SourceFile _sourceFile;

	private ICompositionHost _host;

	private string _uid = Guid.NewGuid().ToString();

	private bool _zoomToFit;

	private double _latchedZoom;

	private DocumentEditControl _documentEditor;

	private List<Message> _pendingMessages = new List<Message>();

	private Storyboard _animationStoryBoard;

	private Storyboard _oldAnimationStoryboard;

	private bool _animationStoryBoardStarted;

	private bool _adornersHidden;

	private IDisposable _hideSelectionAdornerLock;

	public static bool RequireCtrlForZoom
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(DesignerEditControl), "CtrlForZoom", defaultValue: true);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(DesignerEditControl), "CtrlForZoom", value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Designtime", Justification = "TODO")]
	public DesigntimeCanvas DesigntimeCanvas => _designtimeCanvas;

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Scrollbar", Justification = "TODO")]
	public double VerticalScrollbarMargin
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(VerticalScrollbarMarginProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VerticalScrollbarMarginProperty, (object)value);
		}
	}

	public bool ShowMessageAdorners
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowMessageAdornersProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowMessageAdornersProperty, (object)value);
		}
	}

	public string UniqueId => _uid;

	public bool IsActivated { get; private set; }

	public bool IsReadOnly
	{
		get
		{
			if (ActiveTool != null)
			{
				if (ActiveTool is IDesignerTool designerTool)
				{
					return !designerTool.IsEditTool;
				}
				return false;
			}
			return true;
		}
	}

	public IEnumerable<IDesignerItem> SelectedItems
	{
		get
		{
			SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
			if (selectionTool != null)
			{
				return selectionTool.SelectedItems;
			}
			return Enumerable.Empty<IDesignerItem>();
		}
	}

	public double LatchedZoom
	{
		get
		{
			return _latchedZoom;
		}
		set
		{
			_latchedZoom = value;
			NotifyPropertyChanged("LatchedZoom");
		}
	}

	public AdornerManager AdornerManager => _adornerManager;

	public SourceFile SourceFile
	{
		get
		{
			if (_sourceFile == null && Document.GetDocument((DependencyObject)(object)this) is SourceFileDocument sourceFileDocument)
			{
				_sourceFile = sourceFileDocument.SourceFile;
			}
			return _sourceFile;
		}
	}

	public DocumentEditControl DocumentEditor
	{
		get
		{
			if (_documentEditor == null)
			{
				_documentEditor = DocumentEditControl.GetDocumentEditControl((DependencyObject)(object)this);
			}
			return _documentEditor;
		}
	}

	public Panel EditPanel
	{
		get
		{
			return _editPanel;
		}
		set
		{
			_editPanel = value;
			UpdateEditPanelAndTools();
		}
	}

	public Panel ToolPanel => (Panel)(object)_toolContainer;

	public ScrollViewer ScrollViewer => _editCanvasScrollViewer;

	public double ControlZoomValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ControlZoomValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ControlZoomValueProperty, (object)value);
		}
	}

	public Control ActiveTool
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(ActiveToolProperty);
			return (Control)((value is Control) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(ActiveToolProperty, (object)value);
		}
	}

	public string PaletteName
	{
		get
		{
			return (string)((DependencyObject)(object)this).GetInheritedValue(PaletteNameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PaletteNameProperty, (object)value);
		}
	}

	public string PaletteBaseName
	{
		get
		{
			return (string)((DependencyObject)(object)this).GetInheritedValue(PaletteBaseNameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PaletteBaseNameProperty, (object)value);
		}
	}

	public bool IsTrackingUser
	{
		get
		{
			if (SourceFile.TransactionManager.IsTransactionStarted)
			{
				return true;
			}
			return _isTrackingUser != 0;
		}
	}

	public ICompositionHost Host
	{
		get
		{
			if (_host == null && !DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
				if (editSite != null)
				{
					_host = editSite.Host;
				}
			}
			if (_host == null || _host.IsDisposed)
			{
				return null;
			}
			return _host;
		}
		set
		{
			_host = value;
		}
	}

	public IEnumerable<DesignerItem> ModelVisuals => _modelVisuals.Select((KeyValuePair<Element, FrameworkElement> pair) => new DesignerItem(pair.Key, pair.Value));

	public bool IsAnimatingAtomicAction => _animationStoryBoard != null;

	public bool IgnoreMouseWheel { get; set; }

	private MessageGroup AllMessages
	{
		get
		{
			return _allMessages;
		}
		set
		{
			if (_allMessages != value)
			{
				if (_allMessages != null)
				{
					_allMessages.CollectionChanged -= SourceFileMessagesChanged;
				}
				_allMessages = value;
				if (_allMessages != null)
				{
					_allMessages.CollectionChanged += SourceFileMessagesChanged;
				}
				if (_allMessages == null)
				{
					DeleteAllMessageAdorners();
				}
				else if (ShowMessageAdorners)
				{
					AddAllMessageAdorners();
				}
			}
		}
	}

	private Size AutoZoomViewportSize
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Invalid comparison between Unknown and I4
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			Size result = default;
			if ((int)ScrollViewer.HorizontalScrollBarVisibility == 3 || EditPanel is IPanningDiagram)
			{
				result.Height = ScrollViewer.ViewportHeight;
			}
			else
			{
				result.Height = ((FrameworkElement)ScrollViewer).ActualHeight;
			}
			if ((int)ScrollViewer.VerticalScrollBarVisibility == 3 || EditPanel is IPanningDiagram)
			{
				result.Width = ScrollViewer.ViewportWidth;
			}
			else
			{
				result.Width = ((FrameworkElement)ScrollViewer).ActualWidth;
			}
			return result;
		}
	}

	public event EventHandler<EventArgs> Activated;

	public event EventHandler<EventArgs> EditPanelChanged;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler AtomicAnimationComplete;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	private void InitHandlers()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		((FrameworkElement)this).Resources.Add("rootEditor", (object)new BindingHelper());
		((BindingHelper)((FrameworkElement)(object)this).FindResource("rootEditor")).Value = this;
		((UIElement)this).KeyDown += OnPreviewKeyDown;
		((UIElement)this).KeyUp += OnPreviewKeyUp;
		((UIElement)this).TextInput += HandleTextInput;
	}

	private void PlatformOnApplyTemplate()
	{
		_gridCanvas = (GridCanvas)(object)base.GetTemplateChild("PART_gridCanvas");
		_layoutTransformControl = (LayoutTransformControl)(object)base.GetTemplateChild("PART_layoutTransformControl");
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "editControl", Justification = "TODO")]
	private static bool IsRoot(DesignerEditControl editControl)
	{
		return true;
	}

	public static void AddModelVisualAddedHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.AddHandler(ModelVisualAddedEvent, handler);
		}
	}

	public static void RemoveModelVisualAddedHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.RemoveHandler(ModelVisualAddedEvent, handler);
		}
	}

	public static void AddModelVisualRemovingHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.AddHandler(ModelVisualRemovingEvent, handler);
		}
	}

	public static void RemoveModelVisualRemovingHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.RemoveHandler(ModelVisualRemovingEvent, handler);
		}
	}

	public static void AddSelectedMouseButtonDownHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.AddHandler(SelectedMouseButtonDownEvent, handler);
		}
	}

	public static void RemoveSelectedMouseButtonDownHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.RemoveHandler(SelectedMouseButtonDownEvent, handler);
		}
	}

	public static void AddSelectedMouseButtonUpHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.AddHandler(SelectedMouseButtonUpEvent, handler);
		}
	}

	public static void RemoveSelectedMouseButtonUpHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.RemoveHandler(SelectedMouseButtonUpEvent, handler);
		}
	}

	public static DesignerEditControl GetDesigner(DependencyObject source)
	{
		if (source != null)
		{
			return source.GetPseudoInheritedValue(DesignerProperty) as DesignerEditControl;
		}
		return null;
	}

	public static DesignerEditControl GetActiveDesigner(ICompositionHost host)
	{
		if (host != null)
		{
			IUserInterface exportedValue = host.CompositionContainer.GetExportedValue<IUserInterface>();
			if (exportedValue.ActiveDocumentEditor != null)
			{
				return exportedValue.ActiveDocumentEditor.Designer;
			}
		}
		return null;
	}

	public static DesignerEditControl GetActiveDesigner(DependencyObject visual)
	{
		ICompositionHost host = visual.GetHost();
		return GetActiveDesigner(host);
	}

	public static void InitializeShowMessageAdorners()
	{
		if (!Application.Current.Resources.Contains((object)"ShowMessageAdorners"))
		{
			BindingHelper bindingHelper = new BindingHelper();
			bindingHelper.Value = false;
			Application.Current.Resources.Add("ShowMessageAdorners", (object)bindingHelper);
		}
	}

	public DesignerEditControl()
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(DesignerEditControl);
		((DependencyObject)this).SetValue(DesignerProperty, (object)this);
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.ShowGridlines, OnShowGridlines, OnUpdateShowGridlines));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.ShowSnaplines, OnShowSnaplines, OnUpdateShowSnaplines));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.SnapToGrid, OnSnapToGrid, OnUpdateSnapToGrid));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.SnapToObjects, OnSnapToObjects, OnUpdateSnapToObjects));
		_modelVisuals = new Dictionary<Element, FrameworkElement>();
		_messageAdorners = new Dictionary<Element, MessageAdorner>();
		DesignerSurfaceProperties.AddDesignerSurfacePropertyChangedHandler((DependencyObject)(object)this, OnDesignerSurfacePropertyChanged);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		InitializeShowMessageAdorners();
		Binding val = new Binding("Value");
		val.Source = Application.Current.Resources[(object)"ShowMessageAdorners"];
		val.Mode = (BindingMode)3;
		((FrameworkElement)this).SetBinding(ShowMessageAdornersProperty, val);
	}

	public void ZoomToFit()
	{
		_zoomToFit = true;
		double autoZoomScale = GetAutoZoomScale();
		DocumentEditControl documentEditControl = DocumentEditControl.GetDocumentEditControl((DependencyObject)(object)this);
		if (documentEditControl != null)
		{
			documentEditControl.WindowZoom = autoZoomScale;
		}
		((UIElement)this).UpdateLayout();
		_zoomToFit = false;
	}

	public void Initialize()
	{
		BindToModel(SourceFile);
		if (IsActivated)
		{
			NotifyEditorActivated(force: false);
		}
	}

	public void AddInputBindings(IDesignerTool tool, InputBindingCollection bindings)
	{
		CommandHelpers.ConnectToUIElement((UIElement)(object)this, null, bindings);
		if (ActiveTool != tool)
		{
			CommandHelpers.ConnectToUIElement((UIElement)(object)ActiveTool, null, bindings);
		}
	}

	public void RemoveInputBindings(InputBindingCollection bindings)
	{
		CommandHelpers.DisconnectFromUIElement((UIElement)(object)this, null, bindings);
	}

	public void AddToAtomicAnimation(Timeline animation)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		if (animation != null)
		{
			if (_animationStoryBoardStarted && _animationStoryBoard != null)
			{
				_oldAnimationStoryboard = _animationStoryBoard;
				_animationStoryBoardStarted = false;
				_animationStoryBoard = null;
			}
			if (_animationStoryBoard == null)
			{
				_animationStoryBoard = new Storyboard();
				((Timeline)_animationStoryBoard).Completed += AtomicAnimationStoryBoardCompleted;
				SourceFile.TransactionManager.AtomicActionComplete += AtomicActionComplete;
			}
			((PresentationFrameworkCollection<Timeline>)(object)_animationStoryBoard.Children).Add(animation);
		}
	}

	private void AtomicAnimationStoryBoardCompleted(object sender, EventArgs e)
	{
		if (_animationStoryBoard == sender)
		{
			_animationStoryBoard.Stop();
			_animationStoryBoard = null;
			_animationStoryBoardStarted = false;
		}
		SourceFile.TransactionManager.AtomicActionComplete -= AtomicActionComplete;
		if (AtomicAnimationComplete != null)
		{
			AtomicAnimationComplete(sender, e);
		}
		if (_adornersHidden)
		{
			_adornersHidden = false;
			AdornerManager.RestoreHiddenAdorners(this);
			SelectionTool.GetSelectionTool((DependencyObject)(object)this);
			if (_hideSelectionAdornerLock != null)
			{
				_hideSelectionAdornerLock.Dispose();
			}
		}
	}

	private void AtomicActionComplete(object sender, AtomicActionCompleteEventArgs e)
	{
		if (e.Pass < 2)
		{
			e.NeedsAnotherPass = true;
		}
		else
		{
			if (e.Pass != 2)
			{
				return;
			}
			if (_oldAnimationStoryboard != null)
			{
				_oldAnimationStoryboard.Stop();
				_oldAnimationStoryboard = null;
			}
			if (_animationStoryBoard == null)
			{
				return;
			}
			if (!_adornersHidden)
			{
				_adornersHidden = true;
				SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
				if (selectionTool != null)
				{
					_hideSelectionAdornerLock = selectionTool.HideSelectionAdorner();
				}
				AdornerManager.HideAllAdorners(this, null);
			}
			_animationStoryBoardStarted = true;
			try
			{
				_animationStoryBoard.Begin();
			}
			catch (InvalidOperationException)
			{
				AtomicAnimationStoryBoardCompleted(_animationStoryBoard, null);
			}
		}
	}

	public void Activate()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		IsActivated = true;
		if (_contentRoot != null)
		{
			_isRoot = IsRoot(this);
			DocumentEditControl documentEditControl = DocumentEditControl.GetDocumentEditControl((DependencyObject)(object)this);
			if (documentEditControl != null && _isRoot)
			{
				Binding val = new Binding("WindowZoom");
				val.Source = documentEditControl;
				val.Mode = (BindingMode)1;
				((FrameworkElement)this).SetBinding(ControlZoomValueProperty, val);
			}
			if (ActiveTool is IDesignerTool designerTool)
			{
				designerTool.Activate(this, EditPanel, isAggregate: false);
				NotifyPropertyChanged("ActiveTool");
			}
			NotifyEditorActivated(force: false);
			OnActivated();
			DependencyObject source = (DependencyObject)(object)this;
			SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
			if (selectionTool != null)
			{
				source = (DependencyObject)(object)selectionTool;
			}
			((UIElement)this).RaiseEvent(new RoutedEventArgs(DocumentEditControl.SelectionChangedEvent, source));
		}
	}

	public void Deactivate()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		IsActivated = false;
		if (ActiveTool is IDesignerTool designerTool)
		{
			designerTool.Deactivate(this, designerDeactivate: true, null);
		}
		DocumentEditControl documentEditControl = DocumentEditControl.GetDocumentEditControl((DependencyObject)(object)this);
		if (documentEditControl != null)
		{
			LatchedZoom = documentEditControl.WindowZoom;
			Binding val = new Binding("LatchedZoom");
			val.Source = this;
			val.Mode = (BindingMode)1;
			((FrameworkElement)this).SetBinding(ControlZoomValueProperty, val);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public void BindToModel(SourceFile sourceFile)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		if (_editPanel is IElementPresentation elementPresentation)
		{
			elementPresentation.BindToElement(this, sourceFile);
		}
		if (EditPanel != null)
		{
			Binding val = new Binding("AllMessages");
			val.Source = sourceFile;
			((FrameworkElement)this).SetBinding(_sourceFileMessagesProperty, val);
		}
		UpdateScrollbarMargin();
	}

	public FrameworkElement TryGetVisualForModel(Element modelElement)
	{
		if (modelElement is Content { State: not ContentState.Attached })
		{
			return null;
		}
		FrameworkElement result = null;
		if (modelElement == null)
		{
			return result;
		}
		if (_modelVisuals.ContainsKey(modelElement))
		{
			result = _modelVisuals[modelElement];
		}
		else
		{
			Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)EditPanel);
			if (modelElement == modelForVisual)
			{
				result = (FrameworkElement)(object)EditPanel;
			}
		}
		return result;
	}

	public IDisposable BeginUserTracking()
	{
		_isTrackingUser++;
		return new UserTrackingLock(this);
	}

	public void FinishUserTracking()
	{
		_isTrackingUser--;
	}

	public void MoveModelPositionToUIPosition(Point modelPosition, Element modelReference, UIPosition targetPosition)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)EditPanel);
		if (modelReference != modelForVisual)
		{
			IViewElement thisViewModel = (IViewElement)modelReference;
			modelPosition = thisViewModel.TransformPoint(modelPosition, (IViewElement)modelForVisual);
		}
		UIPosition sourcePosition = DesignerSurfaceProperties.TranslateToUIPosition(EditPanel, modelPosition);
		MoveUIPositionToUIPosition(sourcePosition, targetPosition);
	}

	[Todo("Chris Cifra", "Commented code seems to make things worse, but zooming uses it. Need to investigate.")]
	public void MoveUIPositionToUIPosition(UIPosition sourcePosition, UIPosition targetPosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		Point position = sourcePosition.GetPosition((UIElement)(object)this);
		Point position2 = targetPosition.GetPosition((UIElement)(object)this);
		Point val = new Point(position.X - position2.X, position.Y - position2.Y);
		Point val2 = new Point(0.0, 0.0);
		OffsetCanvas offsetCanvas = EditPanel as OffsetCanvas;
		Point val3 = val;
		double num = ScrollViewer.HorizontalOffset + val3.X;
		double num2 = ScrollViewer.VerticalOffset + val3.Y;
		if (num > 0.0)
		{
			ScrollViewer.ScrollToHorizontalOffset(Math.Round(num));
		}
		else
		{
			ScrollViewer.ScrollToHorizontalOffset(0.0);
			val2.X = 0.0 - num;
		}
		if (num2 > 0.0)
		{
			ScrollViewer.ScrollToVerticalOffset(Math.Round(num2));
		}
		else
		{
			ScrollViewer.ScrollToVerticalOffset(0.0);
			val2.Y = 0.0 - num2;
		}
		if (val2.X != 0.0 || val2.Y != 0.0)
		{
			val2 = TransformOffset(val2);
			offsetCanvas?.AddOffset(val2);
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_editCanvasScrollViewer = (ScrollViewer)base.GetTemplateChild("PART_editCanvasScrollViewer");
		_designerDecorator = (AdornerDecorator)(object)base.GetTemplateChild("PART_designerDecorator");
		_toolContainer = (Grid)base.GetTemplateChild("PART_toolContainer");
		_contentRoot = (Grid)base.GetTemplateChild("PART_contentRoot");
		_designtimeCanvas = (DesigntimeCanvas)(object)base.GetTemplateChild("PART_designtimeCanvas");
		PlatformOnApplyTemplate();
		if (EditPanel != null)
		{
			UpdateEditPanelAndTools();
		}
		if (ActiveTool != null)
		{
			ActivateTool(ActiveTool, null);
		}
		InitHandlers();
		DesigntimeCanvas.SetEventRoot((UIElement)(object)_toolContainer);
		DesigntimeCanvas.AddPreviewMouseMove((DependencyObject)(object)_toolContainer, OnPreviewMouseMove);
		((Control)this).IsTabStop = true;
		((UIElement)DesigntimeCanvas).MouseWheel += OnGridMouseWheel;
		((UIElement)ScrollViewer).MouseWheel += OnGridMouseWheel;
		((Control)ScrollViewer).IsTabStop = false;
		((Control)_designerDecorator).IsTabStop = false;
		((Control)_layoutTransformControl).IsTabStop = false;
		AddModelVisualAddedHandler((DependencyObject)(object)this, OnModelVisualAdded);
		AddModelVisualRemovingHandler((DependencyObject)(object)this, OnModelVisualRemoving);
		if (IsActivated)
		{
			Activate();
		}
	}

	public bool CancelPendingOperation()
	{
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)EditPanel);
		if (modelForVisual.TransactionManager.ActiveTransactionOwner != null)
		{
			modelForVisual.TransactionManager.CancelAsyncTransactions();
			return true;
		}
		if (ActiveTool is IDesignerTool designerTool)
		{
			designerTool.CancelPendingOperations();
		}
		return false;
	}

	internal bool ProcessGridMouseWheel(int delta, bool isShiftKeyDown)
	{
		bool result = false;
		DocumentEditControl documentEditControl = DocumentEditControl.GetDocumentEditControl((DependencyObject)(object)this);
		if (EditPanel != null && _isRoot && documentEditControl != null)
		{
			result = true;
			double windowZoom = documentEditControl.WindowZoom;
			double num = windowZoom;
			if (isShiftKeyDown)
			{
				if (delta <= 0)
				{
					ZoomToFit();
					return result;
				}
				num = 1.0;
			}
			else
			{
				if (delta > 0)
				{
					num = windowZoom * 1.1;
					if (num > 2.0 && num < 2.2)
					{
						num = 2.0;
					}
				}
				else
				{
					num = windowZoom / 1.1;
				}
				num = Math.Min(10.0, num);
				num = Math.Max(0.1, num);
			}
			documentEditControl.WindowZoom = num;
		}
		return result;
	}

	internal void ProcessZoom()
	{
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
		if (adornerLayer != null)
		{
			if (_zoomAdorner != null)
			{
				adornerLayer.Remove(_zoomAdorner);
				_zoomAdorner = null;
			}
			else if (_editPanel != null)
			{
				_zoomAdorner = new ZoomAdorner((UIElement)(object)this);
				adornerLayer.Add(_zoomAdorner);
			}
		}
	}

	internal void ProcessMagnify()
	{
		if (_zoomAdorner != null)
		{
			MagnifyOff();
		}
		else
		{
			MagnifyOn();
		}
	}

	internal bool ProcessPreviewKeyDown(Key key)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if ((int)key == 61)
		{
			MagnifyOn();
			CommandManager.InvalidateRequerySuggested();
		}
		else if ((int)key == 57)
		{
			Point modelPosition = DesignerSurfaceProperties.TranslateToModelPosition(EditPanel, Mouse.GetPosition((UIElement)(object)EditPanel));
			UIPosition targetPosition = new UIPosition((UIElement)(object)this, new Point(((FrameworkElement)this).ActualWidth / 2.0, ((FrameworkElement)this).ActualHeight / 2.0));
			Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)EditPanel);
			MoveModelPositionToUIPosition(modelPosition, modelForVisual, targetPosition);
		}
		else if ((int)key == 8)
		{
			return CancelPendingOperation();
		}
		return false;
	}

	internal void ProcessPreviewKeyUp(Key key)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		if ((int)key == 61)
		{
			MagnifyOff();
			CommandManager.InvalidateRequerySuggested();
		}
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		if (SourceFile != null)
		{
			AllMessages = SourceFile.AllMessages;
		}
		if (EditPanel != null)
		{
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)EditPanel);
			if (adornerLayer != null)
			{
				((UIElement)adornerLayer).MouseWheel -= OnGridMouseWheel;
				((UIElement)adornerLayer).MouseWheel += OnGridMouseWheel;
			}
		}
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		AllMessages = null;
		if (EditPanel != null)
		{
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)EditPanel);
			if (adornerLayer != null)
			{
				((UIElement)adornerLayer).MouseWheel -= OnGridMouseWheel;
			}
		}
	}

	private void OnDesignerSurfacePropertyChanged(object sender, RoutedEventArgs e)
	{
		DesignerSurfacePropertiesChangedEventArgs e2 = (DesignerSurfacePropertiesChangedEventArgs)(object)e;
		if (e2.Property == "ShowGridlines")
		{
			UpdateGridlines();
		}
	}

	private void OnGridMouseWheel(object sender, MouseWheelEventArgs args)
	{
		if (IgnoreMouseWheel)
		{
			args.Handled = true;
		}
		else if (KeyboardHelpers.IsCtrlKeyDown() == RequireCtrlForZoom)
		{
			args.Handled = ProcessGridMouseWheel(args.Delta, KeyboardHelpers.IsShiftKeyDown());
		}
	}

	private void SourceFileMessagesChanged(DependencyPropertyChangedEventArgs e)
	{
		AllMessages = (MessageGroup)e.NewValue;
	}

	private void SourceFileMessagesChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			if (e.NewItems == null || !ShowMessageAdorners)
			{
				break;
			}
			{
				foreach (object newItem in e.NewItems)
				{
					Message message2 = (Message)newItem;
					AddMessageAdorner(message2);
				}
				break;
			}
		case NotifyCollectionChangedAction.Remove:
			if (e.OldItems == null || !ShowMessageAdorners)
			{
				break;
			}
			{
				foreach (object oldItem in e.OldItems)
				{
					Message message = (Message)oldItem;
					RemoveMessageAdorner(message);
					if (_pendingMessages.Contains(message))
					{
						_pendingMessages.Remove(message);
					}
				}
				break;
			}
		case NotifyCollectionChangedAction.Reset:
		{
			if (!ShowMessageAdorners)
			{
				break;
			}
			_pendingMessages.Clear();
			List<KeyValuePair<Element, MessageAdorner>> list = _messageAdorners.ToList();
			foreach (KeyValuePair<Element, MessageAdorner> item in list)
			{
				DeleteMessageAdorner(item.Value);
			}
			AddAllMessageAdorners();
			break;
		}
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	private void OnModelVisualAdded(object sender, RoutedEventArgs e)
	{
		ModelVisualAddedEventArgs e2 = (ModelVisualAddedEventArgs)(object)e;
		object originalSource = e.GetOriginalSource();
		FrameworkElement val = (FrameworkElement)((originalSource is FrameworkElement) ? originalSource : null);
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val);
		if (e2.ReboundFrom != null)
		{
			_modelVisuals.Remove(e2.ReboundFrom);
		}
		FrameworkElement value = null;
		if (_modelVisuals.TryGetValue(modelForVisual, out value))
		{
			if (value != val)
			{
				_modelVisuals.Remove(modelForVisual);
				_modelVisuals.Add(modelForVisual, val);
			}
		}
		else
		{
			_modelVisuals.Add(modelForVisual, val);
		}
		if (!ShowMessageAdorners)
		{
			return;
		}
		Message[] array = _pendingMessages.ToArray();
		foreach (Message message in array)
		{
			if (message.ReportingElement == modelForVisual || message.ReportingElement.Parent == modelForVisual)
			{
				AddMessageAdorner(message);
				_pendingMessages.Remove(message);
			}
		}
	}

	private void OnModelVisualRemoving(object sender, RoutedEventArgs e)
	{
		object originalSource = e.GetOriginalSource();
		FrameworkElement val = (FrameworkElement)((originalSource is FrameworkElement) ? originalSource : null);
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val);
		FrameworkElement value = null;
		if (_modelVisuals.TryGetValue(modelForVisual, out value) && value == val)
		{
			_modelVisuals.Remove(modelForVisual);
		}
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
		if (selectionTool == null)
		{
			AdornerManager.RemoveItemAdorners(val);
		}
		if (modelForVisual.Parent == null || !ShowMessageAdorners)
		{
			return;
		}
		if (_messageAdorners.ContainsKey(modelForVisual))
		{
			_messageAdorners.Remove(modelForVisual);
		}
		foreach (Message message in modelForVisual.Messages)
		{
			_pendingMessages.Add(message);
		}
		foreach (Element item in modelForVisual.Children.Where((Element c) => !(c is Connectable)))
		{
			if (_messageAdorners.ContainsKey(item))
			{
				_messageAdorners.Remove(item);
			}
			foreach (Message message2 in item.Messages)
			{
				_pendingMessages.Add(message2);
			}
		}
	}

	private void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		NotifyEditorActivated(force: false);
	}

	private void OnPreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		NotifyEditorActivated(force: false);
	}

	private void OnPreviewMouseMove(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite == null)
		{
			return;
		}
		Point pos = default;
		if (EditPanel != null)
		{
			e.TryGetPosition((UIElement)(object)EditPanel, out pos);
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect((FrameworkElement)(object)EditPanel, (FrameworkElement)(object)EditPanel);
			if (!visualBoundingRect.Contains(pos))
			{
				pos = default;
			}
			else
			{
				FrameworkElement rootElement = DesignerNodeHelpers.GetRootElement((DependencyObject)(object)EditPanel);
				Panel val = (Panel)(object)((rootElement is Panel) ? rootElement : null);
				if (val != null)
				{
					e.TryGetPosition((UIElement)(object)val, out pos);
					pos = DesignerSurfaceProperties.TranslateToModelPosition(val, pos);
				}
			}
		}
		pos.X = Math.Round(pos.X, 2);
		pos.Y = Math.Round(pos.Y, 2);
		DocumentEditSite.SetDocumentMousePosition(editSite.DocumentEditor, pos);
	}

	private void OnZoom(object sender, RoutedEventArgs e)
	{
		ProcessZoom();
	}

	private void OnCanMagnify(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			bool isChecked = _zoomAdorner != null;
			checkableCommandParameter.IsChecked = isChecked;
		}
	}

	private void OnMagnify(object sender, ExecutedRoutedEventArgs e)
	{
		ProcessMagnify();
	}

	private void HandleTextInput(object sender, TextCompositionEventArgs e)
	{
		DesigntimeCanvas.ProcessTextEvent(this, e, DesigntimeCanvas.PreviewTextInputProperty, DesigntimeCanvas.TextInputProperty);
	}

	private void OnPreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		e.Handled = ProcessPreviewKeyDown(e.Key);
		if ((int)e.Key == 2)
		{
			e.Handled = true;
		}
		if (!e.Handled)
		{
			DesigntimeCanvas.ProcessKeyEvent(this, e, DesigntimeCanvas.PreviewKeyDownProperty, DesigntimeCanvas.KeyDownProperty);
		}
	}

	private void OnPreviewKeyUp(object sender, KeyEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		ProcessPreviewKeyUp(e.Key);
		if ((int)e.Key == 2)
		{
			e.Handled = true;
		}
		if (!e.Handled)
		{
			DesigntimeCanvas.ProcessKeyEvent(this, e, DesigntimeCanvas.PreviewKeyUpProperty, DesigntimeCanvas.KeyUpProperty);
		}
	}

	private static void OnVerticalScrollbarMarginChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((DesignerEditControl)(object)d).UpdateScrollbarMargin();
	}

	private static void OnSourceFileMessagesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((DesignerEditControl)(object)d).SourceFileMessagesChanged(e);
	}

	private static void ShowMessageAdornersChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		DesignerEditControl designerEditControl = (DesignerEditControl)(object)obj;
		bool flag = (bool)args.NewValue;
		if (designerEditControl != null)
		{
			if (flag)
			{
				designerEditControl.AddAllMessageAdorners();
			}
			else
			{
				designerEditControl.DeleteAllMessageAdorners();
			}
		}
	}

	private static void ActiveToolPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DesignerEditControl designerEditControl = (DesignerEditControl)(object)d;
		object newValue = e.NewValue;
		object newTool = ((newValue is Control) ? newValue : null);
		object oldValue = e.OldValue;
		designerEditControl.ActiveToolChanged((Control)newTool, (Control)((oldValue is Control) ? oldValue : null));
	}

	private void OnShowGridlines(object sender, ExecutedRoutedEventArgs e)
	{
		ToggleGridLines();
		e.Handled = true;
	}

	private void OnUpdateShowGridlines(object sender, CanExecuteRoutedEventArgs e)
	{
		e.Handled = true;
		bool isChecked = false;
		if (EditPanel == null)
		{
			e.CanExecute = false;
		}
		else if (!DesignerSurfaceProperties.GetCanSnapToGrid((DependencyObject)(object)EditPanel))
		{
			e.CanExecute = false;
		}
		else
		{
			e.CanExecute = true;
			isChecked = DesignerSurfaceProperties.GetShowGridlines((DependencyObject)(object)EditPanel);
		}
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = isChecked;
		}
	}

	private void OnShowSnaplines(object sender, ExecutedRoutedEventArgs e)
	{
		ToggleSnapLines();
		e.Handled = true;
	}

	internal void ToggleGridLines()
	{
		if (EditPanel != null)
		{
			bool showGridlines = DesignerSurfaceProperties.GetShowGridlines((DependencyObject)(object)EditPanel);
			DesignerSurfaceProperties.SetShowGridlines((DependencyObject)(object)EditPanel, !showGridlines);
		}
	}

	internal void ToggleSnapLines()
	{
		if (EditPanel != null)
		{
			bool showSnaplines = DesignerSurfaceProperties.GetShowSnaplines((DependencyObject)(object)EditPanel);
			DesignerSurfaceProperties.SetShowSnaplines((DependencyObject)(object)EditPanel, !showSnaplines);
		}
	}

	internal void ToggleSnapToGrid()
	{
		if (EditPanel != null)
		{
			bool flag = !DesignerSurfaceProperties.GetSnapToGrid((DependencyObject)(object)EditPanel);
			DesignerSurfaceProperties.SetSnapToGrid((DependencyObject)(object)EditPanel, flag);
			if (flag)
			{
				DesignerSurfaceProperties.SetSnapToObjects((DependencyObject)(object)EditPanel, snap: false);
			}
		}
	}

	internal void ToggleSnapToObjects()
	{
		if (EditPanel != null)
		{
			bool flag = !DesignerSurfaceProperties.GetSnapToObjects((DependencyObject)(object)EditPanel);
			DesignerSurfaceProperties.SetSnapToObjects((DependencyObject)(object)EditPanel, flag);
			if (flag)
			{
				DesignerSurfaceProperties.SetSnapToGrid((DependencyObject)(object)EditPanel, snapToGrid: false);
			}
		}
	}

	private void OnUpdateShowSnaplines(object sender, CanExecuteRoutedEventArgs e)
	{
		e.Handled = true;
		e.Handled = true;
		bool isChecked = false;
		if (EditPanel == null)
		{
			e.CanExecute = false;
		}
		else if (!DesignerSurfaceProperties.GetCanSnapToObjects((DependencyObject)(object)EditPanel))
		{
			e.CanExecute = false;
		}
		else
		{
			e.CanExecute = true;
			isChecked = DesignerSurfaceProperties.GetShowSnaplines((DependencyObject)(object)EditPanel);
		}
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = isChecked;
		}
	}

	private void OnSnapToGrid(object sender, ExecutedRoutedEventArgs e)
	{
		ToggleSnapToGrid();
		e.Handled = true;
	}

	private void OnUpdateSnapToGrid(object sender, CanExecuteRoutedEventArgs e)
	{
		e.Handled = true;
		bool isChecked = false;
		if (EditPanel == null)
		{
			e.CanExecute = false;
		}
		else if (!DesignerSurfaceProperties.GetCanSnapToGrid((DependencyObject)(object)EditPanel))
		{
			e.CanExecute = false;
		}
		else
		{
			e.CanExecute = true;
			isChecked = DesignerSurfaceProperties.GetSnapToGrid((DependencyObject)(object)EditPanel);
		}
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = isChecked;
		}
	}

	private void OnSnapToObjects(object sender, ExecutedRoutedEventArgs e)
	{
		ToggleSnapToObjects();
		e.Handled = true;
	}

	private void OnUpdateSnapToObjects(object sender, CanExecuteRoutedEventArgs e)
	{
		e.Handled = true;
		bool isChecked = false;
		if (EditPanel == null)
		{
			e.CanExecute = false;
		}
		else if (!DesignerSurfaceProperties.GetCanSnapToObjects((DependencyObject)(object)EditPanel))
		{
			e.CanExecute = false;
		}
		else
		{
			e.CanExecute = true;
			isChecked = DesignerSurfaceProperties.GetSnapToObjects((DependencyObject)(object)EditPanel);
		}
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = isChecked;
		}
	}

	protected virtual void OnActivated()
	{
		if (Activated != null)
		{
			Activated(this, EventArgs.Empty);
		}
	}

	protected virtual void OnEditPanelChanged()
	{
		if (EditPanelChanged != null)
		{
			EditPanelChanged(this, new EventArgs());
		}
	}

	private void UpdateEditPanelAndTools()
	{
		UpdateEditPanel();
		if (DesignerSurfaceProperties.GetRuntimeView((DependencyObject)(object)this))
		{
			_nonRuntimeTool = ActiveTool;
			ActiveTool = (Control)(object)new OperateTool();
		}
	}

	private void UpdateEditPanel()
	{
		if (_contentRoot != null && !((PresentationFrameworkCollection<UIElement>)(object)((Panel)_contentRoot).Children).Contains((UIElement)(object)_editPanel))
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_contentRoot).Children).Add((UIElement)(object)_editPanel);
			UpdateGridlines();
			NotifyPropertyChanged("EditPanel");
			OnEditPanelChanged();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void UpdateGridlines()
	{
		if (_editPanel != null && !DesignerSurfaceProperties.GetShowGridlines((DependencyObject)(object)_editPanel))
		{
			((UIElement)_gridCanvas).Visibility = (Visibility)1;
			if (DesignerSurfaceProperties.GetCanSnapToGrid((DependencyObject)(object)_editPanel))
			{
				((Panel)_contentRoot).Background = (Brush)(object)Brushes.White;
			}
			else
			{
				((Panel)_contentRoot).Background = (Brush)(object)Brushes.Transparent;
			}
		}
		else
		{
			((UIElement)_gridCanvas).Visibility = (Visibility)0;
			((Panel)_contentRoot).Background = (Brush)(object)Brushes.Transparent;
		}
	}

	private void UpdateScrollbarMargin()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (ScrollViewer != null && VisualTreeHelper.GetChildrenCount((DependencyObject)(object)ScrollViewer) > 0)
		{
			string text = "VerticalScrollBar";
			object obj = ((FrameworkElement)VisualTreeHelper.GetChild((DependencyObject)(object)ScrollViewer, 0)).FindName(text);
			ScrollBar val = (ScrollBar)((obj is ScrollBar) ? obj : null);
			if (val != null)
			{
				((FrameworkElement)val).Margin = new Thickness(0.0, VerticalScrollbarMargin, 0.0, 0.0);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Element GetMessageNode(Message message)
	{
		Element reportingElement = message.ReportingElement;
		if (reportingElement != null && !(reportingElement is Connectable))
		{
			return reportingElement = reportingElement.Parent;
		}
		return reportingElement;
	}

	private void AddMessageAdorner(Message message)
	{
		Element messageNode = GetMessageNode(message);
		if (messageNode == null)
		{
			return;
		}
		FrameworkElement val = TryGetVisualForModel(messageNode);
		if (val != null)
		{
			MessageAdorner value = null;
			_messageAdorners.TryGetValue(messageNode, out value);
			if (value == null)
			{
				value = new MessageAdorner(val, messageNode);
				value.AddMessage(message);
				_messageAdorners.Add(messageNode, value);
				AdornerManager.AddActiveAdorner(this, val, value);
			}
			else
			{
				value.AddMessage(message);
			}
		}
		else
		{
			_pendingMessages.Add(message);
		}
	}

	private void AddAllMessageAdorners()
	{
		if (AllMessages == null)
		{
			return;
		}
		foreach (Message allMessage in AllMessages)
		{
			AddMessageAdorner(allMessage);
		}
	}

	private void RemoveMessageAdorner(Message message)
	{
		foreach (KeyValuePair<Element, MessageAdorner> messageAdorner in _messageAdorners)
		{
			if (messageAdorner.Value.RemoveMessage(message))
			{
				if (!messageAdorner.Value.HasMessages())
				{
					DeleteMessageAdorner(messageAdorner.Value);
				}
				break;
			}
		}
	}

	private void DeleteMessageAdorner(MessageAdorner adorner)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if (_messageAdorners.ContainsValue(adorner))
		{
			FrameworkElement val = (FrameworkElement)adorner.AdornedElement;
			if (val != null)
			{
				_messageAdorners.Remove(adorner.MessageElement);
				AdornerManager.RemoveAdorner(this, val, adorner);
			}
		}
	}

	private void DeleteAllMessageAdorners()
	{
		_pendingMessages.Clear();
		List<KeyValuePair<Element, MessageAdorner>> list = _messageAdorners.ToList();
		foreach (KeyValuePair<Element, MessageAdorner> item in list)
		{
			DeleteMessageAdorner(item.Value);
		}
	}

	private Point TransformOffset(Point delta)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Rect val = new Rect(0.0, 0.0, delta.X, delta.Y);
		GeneralTransform val2 = ((UIElement)(object)ScrollViewer).TransformToDescendant((UIElement)(object)EditPanel);
		val = val2.TransformBounds(val);
		delta.X = val.Width;
		delta.Y = val.Height;
		return delta;
	}

	private void NotifyEditorActivated(bool force)
	{
		IUserInterface userInterface = ((DependencyObject)(object)this).GetUserInterface();
		DocumentEditControl documentEditControl = DocumentEditControl.GetDocumentEditControl((DependencyObject)(object)this);
		if (documentEditControl != null && userInterface != null && (force || userInterface.ActiveDocumentEditor != documentEditControl))
		{
			DocumentEditControlActivatedEventArgs args = new DocumentEditControlActivatedEventArgs(DocumentEditControl.DocumentEditControlActivatedEvent, documentEditControl);
			((UIElement)this).RaiseEvent(args);
		}
	}

	private void ActiveToolChanged(Control newTool, Control oldTool)
	{
		if (!DesignerSurfaceProperties.GetRuntimeView((DependencyObject)(object)this) || newTool is OperateTool)
		{
			ActivateTool(newTool, oldTool);
		}
		NotifyPropertyChanged("ActiveTool");
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void ActivateTool(Control newTool, Control oldTool)
	{
		if (_contentRoot == null)
		{
			return;
		}
		if (oldTool is IDesignerTool designerTool)
		{
			designerTool.Deactivate(this, designerDeactivate: false, newTool as IDesignerTool);
			designerTool.Child = null;
		}
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)_contentRoot);
		Grid val = (Grid)(object)((parent is Grid) ? parent : null);
		if (val != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Remove((UIElement)(object)_contentRoot);
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_toolContainer).Children).Remove((UIElement)(object)oldTool);
		if (newTool != null)
		{
			newTool.IsTabStop = true;
			newTool.TabNavigation = (KeyboardNavigationMode)2;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_toolContainer).Children).Add((UIElement)(object)newTool);
			bool enableEventRouting = true;
			if (newTool is IDesignerTool designerTool2)
			{
				designerTool2.Child = (FrameworkElement)(object)_contentRoot;
				if (IsActivated)
				{
					designerTool2.Activate(this, _editPanel, isAggregate: false);
				}
				enableEventRouting = designerTool2.UseCustomEventRouting;
			}
			DesigntimeCanvas.EnableEventRouting = enableEventRouting;
		}
		else
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_toolContainer).Children).Add((UIElement)(object)_contentRoot);
		}
		((UIElement)this).UpdateLayout();
	}

	private void MagnifyOff()
	{
		if (_zoomAdorner != null)
		{
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
			if (adornerLayer != null)
			{
				adornerLayer.Remove(_zoomAdorner);
				_zoomAdorner = null;
			}
		}
	}

	private void MagnifyOn()
	{
		if (_zoomAdorner == null)
		{
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
			if (adornerLayer != null)
			{
				_zoomAdorner = new ZoomAdorner((UIElement)(object)this);
				adornerLayer.Add(_zoomAdorner);
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void OnZoomChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		DesignerEditControl designerEditControl = (DesignerEditControl)(object)d;
		designerEditControl.ZoomChanged(e);
	}

	private void ZoomChanged(DependencyPropertyChangedEventArgs e)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsActivated)
		{
			return;
		}
		bool flag = EditPanel != null && UIHelpers.IsRooted((DependencyObject)(object)EditPanel);
		OffsetCanvas offsetCanvas = null;
		IPanningDiagram panningDiagram = null;
		if (flag)
		{
			offsetCanvas = EditPanel as OffsetCanvas;
			panningDiagram = EditPanel as IPanningDiagram;
		}
		offsetCanvas?.ProcessPendingOffsetChanges();
		((UIElement)this).UpdateLayout();
		Point modelPosition = default;
		bool flag2 = false;
		if (flag)
		{
			Point position = Mouse.GetPosition((UIElement)(object)this);
			Rect val = new Rect(0.0, 0.0, ((FrameworkElement)this).ActualWidth, ((FrameworkElement)this).ActualHeight);
			flag2 = val.Contains(position);
			if (panningDiagram != null && _zoomToFit)
			{
				flag2 = false;
				modelPosition = default;
				Rect modelBoundingRect = panningDiagram.ModelBoundingRect;
				modelPosition.X = modelBoundingRect.Left + modelBoundingRect.Width / 2.0;
				modelPosition.Y = modelBoundingRect.Top + modelBoundingRect.Height / 2.0;
			}
			else if (flag2)
			{
				modelPosition = new UIPosition((UIElement)(object)_contentRoot, Mouse.GetPosition((UIElement)(object)EditPanel)).GetAsModelPosition((FrameworkElement)(object)EditPanel);
			}
			else
			{
				Size autoZoomViewportSize = AutoZoomViewportSize;
				modelPosition = new UIPosition((UIElement)(object)ScrollViewer, new Point(autoZoomViewportSize.Width / 2.0, autoZoomViewportSize.Height / 2.0)).GetAsModelPosition((FrameworkElement)(object)EditPanel);
			}
		}
		double num = (double)e.NewValue;
		_ = (double)e.OldValue;
		NotifyPropertyChanged("ControlZoomValue");
		offsetCanvas?.ResetMeasuredOffset();
		if (num != 0.0)
		{
			ScaleTransform val2 = new ScaleTransform();
			val2.ScaleX = num;
			val2.ScaleY = num;
			if (_layoutTransformControl != null)
			{
				_layoutTransformControl.Transform = (Transform)(object)val2;
			}
			if (EditPanel != null && flag)
			{
				((UIElement)EditPanel).InvalidateMeasure();
				((UIElement)EditPanel).InvalidateArrange();
			}
			((UIElement)this).InvalidateMeasure();
			((UIElement)this).InvalidateArrange();
			((UIElement)this).UpdateLayout();
			if (offsetCanvas != null)
			{
				offsetCanvas.ProcessPendingOffsetChanges();
				((UIElement)this).UpdateLayout();
			}
		}
		if (flag)
		{
			Point position2 = Mouse.GetPosition((UIElement)(object)this);
			UIPosition uIPosition = null;
			if (flag2)
			{
				uIPosition = new UIPosition((UIElement)(object)this, position2);
			}
			else
			{
				Size autoZoomViewportSize2 = AutoZoomViewportSize;
				uIPosition = new UIPosition((UIElement)(object)ScrollViewer, new Point(autoZoomViewportSize2.Width / 2.0, autoZoomViewportSize2.Height / 2.0));
			}
			MoveModelPositionToUIPosition(modelPosition, DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)EditPanel), uIPosition);
		}
	}

	private double GetAutoZoomScale()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (EditPanel == null)
		{
			return 1.0;
		}
		double val = 1.0;
		Size autoZoomViewportSize = AutoZoomViewportSize;
		Rect rect = DesignerSurfaceProperties.GetNeededBounds((DependencyObject)(object)EditPanel);
		if (rect.Width == 0.0)
		{
			Size desiredSize = ((UIElement)EditPanel).DesiredSize;
			rect.Width = desiredSize.Width;
		}
		if (rect.Height == 0.0)
		{
			Size desiredSize2 = ((UIElement)EditPanel).DesiredSize;
			rect.Height = desiredSize2.Height;
		}
		if (rect.Width > autoZoomViewportSize.Width || rect.Height > autoZoomViewportSize.Height)
		{
			if ((object)EditPanel == DesignerNodeHelpers.GetRootElement((DependencyObject)(object)EditPanel))
			{
				rect = rect.Inflated(32.0, 32.0);
			}
			val = Math.Min(autoZoomViewportSize.Width / rect.Width, autoZoomViewportSize.Height / rect.Height);
		}
		return Math.Max(0.1, val);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SelectVisualElement(FrameworkElement visualElement)
	{
		SelectionTool.GetSelectionTool((DependencyObject)(object)visualElement)?.SelectItem(visualElement, deselectOthers: false);
	}

	private void CompleteFindFrameworkElementForModelElement(Element modelElement, bool select, bool highlight, Action<FrameworkElement> findComplete)
	{
		FrameworkElement visualElement = TryGetVisualForModel(modelElement);
		if (visualElement == null)
		{
			IEnumerable<Element> ancestors = modelElement.GetAncestors();
			foreach (Element item in ancestors)
			{
				visualElement = TryGetVisualForModel(item);
				if (visualElement != null)
				{
					break;
				}
			}
		}
		findComplete?.Invoke(visualElement);
		if (visualElement == null || !select)
		{
			return;
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect(visualElement, (FrameworkElement)(object)this);
			Rect rect = new Rect(0.0, 0.0, ((FrameworkElement)this).ActualWidth, ((FrameworkElement)this).ActualHeight);
			if (!rect.Contains(visualBoundingRect))
			{
				UIPosition sourcePosition = new UIPosition((UIElement)(object)visualElement, new Point(visualBoundingRect.Width / 2.0, visualBoundingRect.Height / 2.0));
				UIPosition targetPosition = new UIPosition((UIElement)(object)this, new Point(((FrameworkElement)this).ActualWidth / 2.0, ((FrameworkElement)this).ActualHeight / 2.0));
				MoveUIPositionToUIPosition(sourcePosition, targetPosition);
			}
			if (highlight)
			{
				DesignerNodeHelpers.FlashFrameworkElement(visualElement, () =>
				{
					SelectVisualElement(visualElement);
				});
			}
			else
			{
				SelectVisualElement(visualElement);
			}
		}));
	}

	public bool EditsModelElement(Element modelElement)
	{
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)EditPanel);
		if (modelForVisual != null)
		{
			if (modelElement != modelForVisual)
			{
				return modelForVisual.IsAncestorOf(modelElement);
			}
			return true;
		}
		return false;
	}

	public void FindFrameworkElementForModelElement(Element modelElement, bool select, bool clearSelectionFirst, bool highlight, Action<FrameworkElement> findComplete)
	{
		FrameworkElement val = TryGetVisualForModel(modelElement);
		if (clearSelectionFirst)
		{
			SelectionTool.GetSelectionTool((DependencyObject)(object)this)?.DeselectAll(null, notify: false);
		}
		if (val != null)
		{
			CompleteFindFrameworkElementForModelElement(modelElement, select, highlight, findComplete);
			return;
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			FrameworkElement lastParent = null;
			IEnumerable<Element> ancestors = modelElement.GetAncestors();
			FrameworkElement parentElement = null;
			foreach (Element item in ancestors)
			{
				parentElement = TryGetVisualForModel(item);
				if (parentElement != null && !((DependencyObject)(object)this).IsAncestorOf((DependencyObject)(object)parentElement))
				{
					parentElement = null;
				}
				if (parentElement != null)
				{
					break;
				}
			}
			lastParent = parentElement;
			if (parentElement is ISearchablePresentation searchablePresentation)
			{
				Action<FrameworkElement> findComplete2 = (FrameworkElement found) =>
				{
					bool flag = true;
					if (found == null)
					{
						foreach (Element item2 in ancestors)
						{
							parentElement = TryGetVisualForModel(item2);
							if (parentElement != null && !((DependencyObject)(object)this).IsAncestorOf((DependencyObject)(object)parentElement))
							{
								parentElement = null;
							}
							if (parentElement != null)
							{
								break;
							}
						}
						if (lastParent == parentElement)
						{
							flag = false;
							CompleteFindFrameworkElementForModelElement(modelElement, select, highlight, findComplete);
						}
					}
					if (flag)
					{
						FindFrameworkElementForModelElement(modelElement, select, clearSelectionFirst, highlight, findComplete);
					}
				};
				searchablePresentation.FindFrameworkElementForModelElement(modelElement, select, clearSelectionFirst, highlight, findComplete2);
			}
			else
			{
				CompleteFindFrameworkElementForModelElement(modelElement, select, highlight, findComplete);
			}
		}));
	}

	private void NotifyPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	static DesignerEditControl()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected Obj, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
	}
}
