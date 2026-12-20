using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public partial class WiringTool : UserControl, IDesignerTool, IProvideRibbonContent, IAsyncTransactionCreator
{
	internal class NearestWire
	{
		public DiagramPoint BranchPoint => Model.Child.GetNearestBranchPoint(Model.Point);

		public NearWireChild Model { get; set; }

		public FrameworkElement Presentation { get; set; }
	}

	private const string AutoRoutingPreferenceName = "DiagramAutoRoutingEnabled";

	private const int WiringTermalDelay = 300;

	private FrameworkElement _beginElement;

	private WireableTerminal _beginTerminal;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private IDisposable _commandManagerLock;

	private bool _didLoadedInit;

	private IWirePathPresentation _endWirePresentation;

	private bool _ignoreNextLeftButtonDown;

	private bool _isAggregate;

	private ICompletedTransaction _lastPreview;

	private Stack<WireJoint> _lastPreviewJoints = new Stack<WireJoint>();

	private WireJoint _lastTackJoint;

	private IWiringEnd _lastWiringEnd;

	private DiagramPoint _lastWiringEndPoint;

	private bool _registeredMouseButton;

	private DiagramCanvas _rootCanvas;

	private Rect _showingTerminalRect;

	private FrameworkElement _showingTerminalsFor;

	private IWirePathPresentation _startWirePresentation;

	private WiringTerminalAdorner _terminalAdorner;

	private WireRouteHint _userHint = WireRouteHint.AnyDirection;

	private IEnumerable<ControlAdorner> _wiringBarAdorners;

	private FrameworkElement _wiringBarChild;

	private WiringContext _wiringContext;

	private UIPosition _wiringTerminalBarStart;

	public static readonly double HitTestDistance;

	public static readonly DependencyProperty WiringToolProperty;

	private DispatcherTimer _addWiringTerminalBarTimer;

	public static readonly RibbonCommand CreateWiresCommand;

	public static readonly RibbonCommand RemoveBrokenWiresCommand;

	public static readonly RibbonCommand RemoveBrokenWiresFromSelectionCommand;

	public static readonly RibbonCommand RemoveWiresCommand;

	public static readonly RibbonCommand DisconnectSelectionCommand;

	public static readonly RibbonCommand ToggleAutoRoutingCommand;

	public static readonly RoutedCommand ToggleTackingCommand;



	public AdornerManager AdornerManager => AdornerManager.GetAdornerManager((DependencyObject)(object)this);

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IWireAutoRouter, IWireAutoRouterInfo>> AutoRouters { get; set; }

	public static bool DiagramAutoRoutingEnabled
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(WiringTool), "DiagramAutoRoutingEnabled", defaultValue: true);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(WiringTool), "DiagramAutoRoutingEnabled", value);
		}
	}

	public static bool SupportsTacking { get; set; }

	public bool InWireOperation => _wiringContext != null;

	public bool ShowChildTerminals { get; set; }

	public bool ShowWiringTerminalBar { get; set; }

	private bool ShowWireHints
	{
		get
		{
			ITransactionManager transactionManager = TransactionManager;
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			if (transactionManager == null || designer == null || (transactionManager.ActiveTransactionOwner != this && designer.IsTrackingUser))
			{
				return false;
			}
			return true;
		}
	}

	public bool WireDraggingOnly { get; set; }

	public bool AutoRoutingWire
	{
		get
		{
			if (_wiringContext != null)
			{
				return _wiringContext.Behavior.AutoRoutingEnabled;
			}
			return false;
		}
		set
		{
			if (_wiringContext != null)
			{
				_wiringContext.Behavior.AutoRoutingEnabled = value;
				ForceWiringPreview();
			}
		}
	}

	public bool IsEditTool => true;

	public bool IsModalTool => false;

	public FrameworkElement Child
	{
		get
		{
			return ((IEnumerable)((Panel)ToolContent).Children).OfType<FrameworkElement>().FirstOrDefault();
		}
		set
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Clear();
			if (value != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Add((UIElement)(object)value);
			}
		}
	}

	public bool UseCustomEventRouting => true;

	public ITransactionManager TransactionManager => DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_rootCanvas)?.TransactionManager;

	public WiringTool()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		InitializeComponent();
		PlatformInit();
		ShowWiringTerminalBar = true;
		ShowChildTerminals = true;
		((FrameworkElement)this).Loaded += HandleLoaded;
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(CreateWiresCommand, HandleCreateWires));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(RemoveBrokenWiresCommand, HandleRemoveBrokenWires));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(RemoveBrokenWiresFromSelectionCommand, HandleRemoveBrokenWiresFromSelection));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(RemoveWiresCommand, HandleRemoveWires));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DisconnectSelectionCommand, HandleDisconnectSelection));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ToggleAutoRoutingCommand, HandleToggleAutoRouting));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ToggleTackingCommand, HandleToggleTacking));
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static WiringTool()
	{
		HitTestDistance = 6.0;
		WiringToolProperty = DependencyProperty.RegisterAttached("WiringTool", typeof(WiringTool), typeof(WiringTool), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));
		CreateWiresCommand = DocumentCommands.CreateRibbonCommand("Auto Create Wires", typeof(WiringTool), "Designer/Resources/auto_create_wires32.png", "Designer/Resources/auto_create_wires32.png", "Creates wires between horizontally aligned terminals. (Ctrl+Shift+W)");
		RemoveBrokenWiresCommand = DocumentCommands.CreateRibbonCommand("Remove Broken Wires", typeof(WiringTool), "Designer/Resources/remove_broken_wires32.png", "Designer/Resources/remove_broken_wires32.png", "Removes all broken wires from the block diagram. (Ctrl+B)");
		RemoveBrokenWiresFromSelectionCommand = DocumentCommands.CreateRibbonCommand("Remove Broken Wires", typeof(WiringTool), "Designer/Resources/remove_broken_wires32.png", "Designer/Resources/remove_broken_wires32.png", "Removes all broken wires from the block diagram. (Ctrl+B)");
		RemoveWiresCommand = DocumentCommands.CreateRibbonCommand("Remove Wires", typeof(WiringTool), "Designer/Resources/remove_wires32.png", "Designer/Resources/remove_wires32.png");
		DisconnectSelectionCommand = DocumentCommands.CreateRibbonCommand("Disconnect Selection", typeof(WiringTool), "Designer/Resources/disconnect_selection32.png", "Designer/Resources/disconnect_selection32.png");
		ToggleAutoRoutingCommand = DocumentCommands.CreateRibbonCommand("Toggle Auto Routing", typeof(WiringTool), "Designer/Resources/disconnect_selection32.png", "Designer/Resources/disconnect_selection32.png");
		ToggleTackingCommand = DocumentCommands.CreateRibbonCommand("Toggle Tacking", typeof(WiringTool), "Designer/Resources/disconnect_selection32.png", "Designer/Resources/disconnect_selection32.png");
		SupportsTacking = true;
	}

	public void CancelWiring()
	{
		ResetMembers();
		if (_isAggregate)
		{
			((FrameworkElement)(object)this).SetForceCursor(force: false);
		}
		RemoveWiringTerminalBar();
		ITransactionManager transactionManager = TransactionManager;
		if (transactionManager != null && transactionManager.ActiveTransactionOwner == this)
		{
			transactionManager.EndAsyncTransaction(this, cancel: true);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Can't use the base type because Silverlight requires the child type")]
	public static WiringTool GetWiringTool(FrameworkElement source)
	{
		return ((DependencyObject)(object)source).GetInheritedValue(WiringToolProperty) as WiringTool;
	}

	public void PreviewEndWiringOnTerminal(WireableTerminal terminal, UIPosition position)
	{
		if (_wiringContext == null)
		{
			return;
		}
		using (DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager.BeginAtomicAction())
		{
			RollbackLastPreview();
			if (terminal != null && terminal.State == ContentState.Attached && terminal != _beginTerminal)
			{
				ITransactionManager transactionManager = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager;
				using IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Extend Wire", TransactionPurpose.NonUser);
				WireJoint item = _wiringContext.PreviewEndOnTerminal(_userHint, terminal);
				_lastWiringEnd = terminal;
				ICompletedTransaction completedTransaction = activeTransaction.Commit();
				if (completedTransaction.Status == TransactionResultStatus.Success)
				{
					_lastPreviewJoints.Push(item);
					_lastPreview = completedTransaction;
				}
				return;
			}
			ITransactionManager transactionManager2 = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager;
			using IActiveTransaction activeTransaction2 = transactionManager2.BeginTransaction("Extend Wire", TransactionPurpose.NonUser);
			DiagramPoint diagramPoint = MoveWiringPointAwayFromMouse(CreateDiagramPointInRootDiagram(position, roundToGrid: false));
			WireJoint wireJoint = _wiringContext.PreviewEndOnDiagram(_userHint, diagramPoint);
			_lastWiringEnd = wireJoint.Wire.Diagram;
			_lastWiringEndPoint = diagramPoint;
			((UIElement)(object)this).PlatformFocus();
			ICompletedTransaction completedTransaction2 = activeTransaction2.Commit();
			if (completedTransaction2.Status == TransactionResultStatus.Success)
			{
				_lastPreview = completedTransaction2;
				_lastPreviewJoints.Push(wireJoint);
			}
		}
	}

	public void StartOrEndWiringFromTerminal(WireableTerminal terminal, FrameworkElement child)
	{
		StartOrEndWiringFromTerminalCore(terminal, child, alreadyTracking: false);
	}

	private void StartOrEndWiringFromTerminalCore(WireableTerminal terminal, FrameworkElement child, bool alreadyTracking)
	{
		if (_wiringContext != null)
		{
			if (terminal != _beginTerminal)
			{
				EndWiring(child, terminal, terminal.HotspotDiagramPoint);
			}
		}
		else
		{
			StartWiring(child, terminal, terminal.HotspotDiagramPoint, terminal.HotspotDiagramPoint, alreadyTracking);
		}
	}

	public void StartOrEndWiringFromTerminalWhileAlreadyTracking(WireableTerminal terminal, FrameworkElement child)
	{
		StartOrEndWiringFromTerminalCore(terminal, child, alreadyTracking: true);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public void CreateWiresBetweenSelection()
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
		RootDiagram rootDiagram = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_rootCanvas) as RootDiagram;
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Auto wire", TransactionPurpose.User);
		IEnumerable<Element> source = selectionTool.SelectedElements.Concat(selectionTool.SelectedElements.SelectMany((Element c) => c.GetDescendantsBreadthFirst(null)));
		IEnumerable<Connectable> source2 = source.OfType<Connectable>();
		IOrderedEnumerable<WireableTerminal> orderedEnumerable = source2.SelectMany((Connectable connectable) => from terminal in connectable.Terminals.Where((Terminal t) => t.Direction == Direction.Input || t.Direction == Direction.Unknown).OfType<WireableTerminal>()
			where !terminal.Connected
			select terminal).OrderBy((WireableTerminal terminal) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			Point val3 = terminal.Diagram.TransformPoint(terminal.TransformActualHotspot(terminal.Diagram), terminal.Diagram.RootDiagram);
			return val3.X;
		});
		IOrderedEnumerable<WireableTerminal> orderedEnumerable2 = source2.SelectMany((Connectable connectable) => from terminal in connectable.Terminals.Where((Terminal t) => t.Direction == Direction.Output || t.Direction == Direction.Unknown).OfType<WireableTerminal>()
			where !terminal.Connected
			select terminal).OrderBy((WireableTerminal terminal) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			Point val3 = terminal.Diagram.TransformPoint(terminal.TransformActualHotspot(terminal.Diagram), terminal.Diagram.RootDiagram);
			return val3.X;
		});
		foreach (WireableTerminal item in orderedEnumerable2)
		{
			Point val = item.Diagram.TransformPoint(item.TransformActualHotspot(item.Diagram), item.Diagram.RootDiagram);
			foreach (WireableTerminal item2 in orderedEnumerable)
			{
				Point val2 = item2.Diagram.TransformPoint(item2.TransformActualHotspot(item2.Diagram), item2.Diagram.RootDiagram);
				if (!item2.Connected && item2.Parent != item.Parent && item2.Diagram == item.Diagram && val2.Y == val.Y && val2.X > val.X)
				{
					rootDiagram.WireBetween(item, item2);
					break;
				}
			}
		}
		activeTransaction.Commit();
	}

	public void RemoveBrokenWires()
	{
		if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_rootCanvas) is RootDiagram rootDiagram)
		{
			RemoveBrokenWires(rootDiagram.GetDescendantsBreadthFirst(null).OfType<Wire>().ToArray());
		}
	}

	public void RemoveBrokenWiresFromSelection()
	{
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
		if (selectionTool != null)
		{
			IEnumerable<Element> source = selectionTool.SelectedElements.SelectMany((Element c) => c.GetSelfAndDescendantsBreadthFirst(null));
			RemoveBrokenWires(source.OfType<Wire>().ToArray());
		}
	}

	public void DisconnectSelection()
	{
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
		IEnumerable<Connectable> source = selectionTool.SelectedElements.SelectMany((Element c) => c.GetSelfAndDescendantsBreadthFirst(null)).OfType<Connectable>();
		IEnumerable<Terminal> terminals = source.SelectMany((Connectable connectable) => connectable.Terminals.Where((Terminal terminal) => terminal.ConnectedTerminal is WireTerminal));
		IEnumerable<Wire> source2 = terminals.Select((Terminal terminal) => ((WireTerminal)terminal.ConnectedTerminal).Wire);
		IEnumerable<Wire> source3 = source2.Where((Wire wire) => wire.Terminals.Any((Terminal wireTerm) => !wireTerm.Connected || !terminals.Contains(wireTerm.ConnectedTerminal)));
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Disconnect selection.", TransactionPurpose.User);
		source3.ToArray().ForEach((Wire w) =>
		{
			w.Delete();
		});
		activeTransaction.Commit();
	}

	public void FlipWire()
	{
		if (_wiringContext != null)
		{
			_userHint = _wiringContext.Behavior.ToggleUserRouteHint(_userHint);
			ForceWiringPreview();
		}
	}

	public void RemoveWiresFromSelection()
	{
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
		IEnumerable<Element> source = selectionTool.SelectedElements.SelectMany((Element c) => c.GetDescendantsBreadthFirst(null));
		IEnumerable<Wire> items = source.OfType<Wire>();
		ILookup<Wire, WireSegment> lookup = source.OfType<WireSegment>().ToLookup((WireSegment segment) => segment.Wire);
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Remove wires", TransactionPurpose.User);
		foreach (IGrouping<Wire, WireSegment> item in lookup)
		{
			item.Key.DeleteSegments(item.ToList(), item.Key.GetWiringBehavior());
		}
		items.ForEach((Wire w) =>
		{
			w.Delete();
		});
		activeTransaction.Commit();
	}

	internal bool ProcessPreviewLeftButtonDown(UIPosition pos)
	{
		if (_ignoreNextLeftButtonDown)
		{
			_ignoreNextLeftButtonDown = false;
			return false;
		}
		FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, pos, null);
		if (frameworkElementAtPosition != null && (object)frameworkElementAtPosition != this)
		{
			Structure tunnelStructure = null;
			bool wasOverTempTunnel = CheckForTunnel(pos, out tunnelStructure);
			RollbackLastPreview();
			frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, pos, null);
			FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)frameworkElementAtPosition);
			DiagramCanvas designerCanvas = GetDesignerCanvas(frameworkElementAtPosition);
			return PreviewLeftButtonDownInternal(pos, selectableElement, designerCanvas, tunnelStructure, wasOverTempTunnel);
		}
		return false;
	}

	internal bool ProcessPreviewLeftButtonDownForTesting(UIPosition pos, FrameworkElement elementAtPosition, Structure previousStructure, bool wasOverTempTunnel)
	{
		if (_ignoreNextLeftButtonDown)
		{
			_ignoreNextLeftButtonDown = false;
			return false;
		}
		FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, pos, null);
		if ((object)frameworkElementAtPosition != this)
		{
			Structure tunnelStructure = null;
			CheckForTunnel(pos, out tunnelStructure);
			RollbackLastPreview();
			frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, pos, null);
			FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)elementAtPosition);
			DiagramCanvas designerCanvas = GetDesignerCanvas(elementAtPosition);
			return PreviewLeftButtonDownInternal(pos, selectableElement, designerCanvas, previousStructure, wasOverTempTunnel);
		}
		return false;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	internal bool PreviewLeftButtonDownInternal(UIPosition pos, FrameworkElement selectableVisual, DiagramCanvas diagramCanvas, Structure previousStructure, bool wasOverTempTunnel)
	{
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		NearestWire nearestWire = GetNearestWire(pos, WiringToolHitBehavior.IgnoreRecentJoints);
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectableVisual);
		if ((modelForVisual is WireSegment || modelForVisual is Wire) && _wiringContext == null)
		{
			return flag;
		}
		if (modelForVisual == null || modelForVisual is Wire)
		{
			if (selectableVisual == null && nearestWire.Presentation != null && nearestWire.Model.Child.Wire.GetWiringBehavior().SupportsSegmentBranching)
			{
				selectableVisual = nearestWire.Presentation;
			}
			if (selectableVisual != null && nearestWire.Model != null)
			{
				_ = (Diagram)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)diagramCanvas);
				if (nearestWire.Presentation != null)
				{
					selectableVisual = nearestWire.Presentation;
				}
				if (_wiringContext != null)
				{
					IWireChild child = nearestWire.Model.Child;
					if ((child is WireJoint || child is WireSegment) && !nearestWire.Model.Child.Wire.GetWiringBehavior().SupportsSegmentBranching)
					{
						return flag;
					}
					if (child is IWiringEnd end)
					{
						flag = true;
						EndWiring(selectableVisual, end, nearestWire.BranchPoint);
					}
				}
				else if (nearestWire.Model.Child is IWiringStart start)
				{
					flag = true;
					StartWiring(selectableVisual, start, nearestWire.BranchPoint, CreateDiagramPointInRootDiagram(pos, roundToGrid: true), alreadyTrackingIsOk: false);
				}
			}
		}
		if (!flag && _wiringContext != null && modelForVisual is Structure)
		{
			Structure end2 = (Structure)modelForVisual;
			EndWiring(selectableVisual, end2, CreateDiagramPointInRootDiagram(pos, roundToGrid: true));
			flag = true;
		}
		if (!flag && _wiringContext != null && modelForVisual is Node)
		{
			Node node = (Node)modelForVisual;
			DiagramPoint p = CreateDiagramPointInRootDiagram(pos, roundToGrid: true);
			RootDiagram rootDiagram = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_rootCanvas) as RootDiagram;
			var source = node.WireableTerminals.Select((WireableTerminal t) =>
			{
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				return new
				{
					Terminal = t,
					Distance = GetDistance(t.TransformActualHotspot(rootDiagram), p.Point)
				};
			});
			if (source.Any())
			{
				var anon = source.OrderBy(d => d.Distance).First();
				if (anon.Terminal != _beginTerminal)
				{
					EndWiring(selectableVisual, anon.Terminal, p);
					flag = true;
				}
			}
		}
		if (!flag && _wiringContext != null && wasOverTempTunnel)
		{
			EndWiring(selectableVisual, previousStructure, CreateDiagramPointInRootDiagram(pos, roundToGrid: true));
			flag = true;
		}
		if (!flag && _wiringContext != null)
		{
			if (_wiringContext.Behavior.SupportsTacking)
			{
				RollbackLastPreview();
				ITransactionManager transactionManager = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager;
				using IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Tack Wire", TransactionPurpose.NonUser);
				DiagramPoint currentMousePoint = CreateDiagramPointInRootDiagram(pos, roundToGrid: false);
				currentMousePoint = MoveWiringPointAwayFromMouse(currentMousePoint);
				currentMousePoint = new DiagramPoint(currentMousePoint.Diagram, RoundToGrid(currentMousePoint.Point));
				_lastTackJoint = _wiringContext.TackCurrentWire(_userHint, currentMousePoint, WiringTackBehavior.HitVisibleDiagram);
				_lastPreviewJoints.Push(_lastTackJoint);
				_userHint = WireRouteHint.AnyDirection;
				flag = true;
				activeTransaction.Commit();
			}
			else if (!WireDraggingOnly)
			{
				ProcessPreviewMouseMove(pos);
				flag = true;
			}
		}
		return flag;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	internal void ProcessPreviewMouseMove(UIPosition pos)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		UIElement captured = Mouse.Captured as UIElement;
		FrameworkElement val = (FrameworkElement)(object)((captured is FrameworkElement) ? captured : null);
		if (val != null)
		{
			return;
		}
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		using (BeginAtomicAction(designer.SourceFile.TransactionManager))
		{
			if (_wiringBarChild != null)
			{
				Point position = _wiringTerminalBarStart.GetPosition((UIElement)(object)designer);
				Point position2 = pos.GetPosition((UIElement)(object)designer);
				if (Math.Abs(position.X - position2.X) > 50.0 || Math.Abs(position.Y - position2.Y) > 50.0)
				{
					RemoveWiringTerminalBar();
				}
			}
			RollbackLastPreview();
			MouseMoveUpdateAdorners(pos);
			FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, pos, HitTestFilterCallback);
			FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)frameworkElementAtPosition);
			DiagramCanvas designerCanvas = GetDesignerCanvas(frameworkElementAtPosition);
			DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)frameworkElementAtPosition);
			Diagram lastWiringEnd = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)designerCanvas) as Diagram;
			NearestWire nearestWire = GetNearestWire(pos, WiringToolHitBehavior.IgnoreRecentJoints);
			if (_wiringContext == null)
			{
				return;
			}
			DiagramPoint diagramPoint = CreateDiagramPointInRootDiagram(pos, roundToGrid: false);
			DiagramPoint startDiagramPoint = _wiringContext.GetStartDiagramPoint();
			_userHint = _wiringContext.Behavior.GetInitialUserHint(startDiagramPoint, diagramPoint, _userHint);
			ITransactionManager transactionManager = designer.SourceFile.TransactionManager;
			using IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Extend Wire", TransactionPurpose.NonUser);
			WireJoint item = null;
			if (nearestWire != null && nearestWire.Model != null && nearestWire.Model.Child.Wire.GetWiringBehavior().SupportsSegmentBranching)
			{
				if (nearestWire.Model.Child is WireJoint)
				{
					_lastWiringEnd = (WireJoint)nearestWire.Model.Child;
					item = _wiringContext.PreviewEndOnJoint(_userHint, (WireJoint)nearestWire.Model.Child);
					UpdateEndWirePresentation(nearestWire.Presentation as IWirePathPresentation);
				}
				else if (nearestWire.Model.Child is WireSegment)
				{
					_lastWiringEnd = (WireSegment)nearestWire.Model.Child;
					_lastWiringEndPoint = nearestWire.BranchPoint;
					item = _wiringContext.PreviewEndWiringOnSegment(_userHint, (WireSegment)nearestWire.Model.Child, nearestWire.BranchPoint);
					UpdateEndWirePresentation(nearestWire.Presentation as IWirePathPresentation);
				}
			}
			else
			{
				if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectableElement) is Structure structure)
				{
					item = _wiringContext.PreviewEndOnStructure(_userHint, structure, diagramPoint);
					_lastWiringEnd = structure;
					_lastWiringEndPoint = diagramPoint;
				}
				else
				{
					diagramPoint = MoveWiringPointAwayFromMouse(diagramPoint);
					item = _wiringContext.PreviewEndOnDiagram(_userHint, diagramPoint);
					_lastWiringEnd = lastWiringEnd;
					_lastWiringEndPoint = diagramPoint;
				}
				UpdateEndWirePresentation(null);
			}
			((UIElement)(object)this).PlatformFocus();
			ICompletedTransaction completedTransaction = activeTransaction.Commit();
			if (completedTransaction.Status == TransactionResultStatus.Success)
			{
				_lastPreview = completedTransaction;
				_lastPreviewJoints.Push(item);
			}
		}
	}

	internal void ProcessPreviewLeftButtonUp(UIPosition pos)
	{
		if (WireDraggingOnly)
		{
			EndWiringForMouse(pos);
		}
	}

	private void EndWiringForMouse(UIPosition pos)
	{
		if (_wiringContext != null)
		{
			FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, pos, null);
			DiagramCanvas designerCanvas = GetDesignerCanvas(frameworkElementAtPosition);
			Diagram end = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)designerCanvas) as Diagram;
			EndWiring(null, end, CreateDiagramPointInRootDiagram(pos, roundToGrid: true));
		}
	}

	internal void ProcessMouseDoubleClick(UIPosition pos)
	{
		if (!WireDraggingOnly && _wiringContext != null)
		{
			EndWiringForMouse(pos);
			_ignoreNextLeftButtonDown = true;
		}
	}

	internal bool ProcessPreviewKeyDown(Key key)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		bool result = false;
		if ((int)key == 8)
		{
			_ = _wiringContext;
			CancelWiring();
		}
		else if ((int)key == 9)
		{
			FlipWire();
		}
		return result;
	}

	internal void ProcessAnyMouseLeftButtonDown(object source)
	{
		if (InWireOperation)
		{
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			FrameworkElement val = (FrameworkElement)((source is FrameworkElement) ? source : null);
			if (designer == null || (val != null && UIHelpers.RootVisual != null && ((DependencyObject)(object)UIHelpers.RootVisual).IsAncestorOf((DependencyObject)(object)val) && !((DependencyObject)(object)designer).IsAncestorOf((DependencyObject)(object)val)))
			{
				CancelWiring();
			}
		}
	}

	internal virtual void ShowTerminalsForChild(FrameworkElement child)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		if ((!ShowWireHints && child != null) || !ShowChildTerminals || _showingTerminalsFor == child)
		{
			return;
		}
		if (child == null)
		{
			if (_terminalAdorner != null)
			{
				AdornerManager.RemoveAdorner(this, (FrameworkElement)_terminalAdorner.AdornedElement, _terminalAdorner);
				_terminalAdorner = null;
			}
			_showingTerminalsFor = null;
			return;
		}
		ShowTerminalsForChild(null);
		if (DesignerNodeProperties.GetShowTerminals((DependencyObject)(object)child))
		{
			_terminalAdorner = new WiringTerminalAdorner((UIElement)(object)child, this);
			AdornerManager.AddActiveAdorner(this, child, _terminalAdorner);
			_showingTerminalsFor = child;
			_showingTerminalRect = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)child, (FrameworkElement)(object)this);
			_showingTerminalRect = _showingTerminalRect.Inflated(30.0, 30.0);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	protected virtual void StartWiring(FrameworkElement presentationElement, IWiringStart start, DiagramPoint p, DiagramPoint mousePoint, bool alreadyTrackingIsOk)
	{
		if (!alreadyTrackingIsOk && DesignerEditControl.GetDesigner((DependencyObject)(object)this).IsTrackingUser)
		{
			return;
		}
		if (_commandManagerLock == null)
		{
			_commandManagerLock = NiCommandCompat.BeginIgnoreInvalidateRequery();
		}
		_beginElement = presentationElement;
		_beginTerminal = start as WireableTerminal;
		ITransactionManager transactionManager = TransactionManager;
		transactionManager.BeginAsyncTransaction("Wiring", this);
		using (IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Start Wiring", TransactionPurpose.NonUser))
		{
			_wiringContext = start.StartWiring(WiringScope.InterDiagram, WireDanglingEndHandling.Clip, p);
			if (_wiringContext.Behavior != null)
			{
				DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
				_wiringContext.Behavior.SnapToGridLine = DesignerSurfaceProperties.GetSnapToGrid((DependencyObject)(object)designer.EditPanel);
				_wiringContext.Behavior.AutoRoutingEnabled = DiagramAutoRoutingEnabled;
				_wiringContext.Behavior.SupportsTacking = SupportsTacking;
			}
			_lastTackJoint = _wiringContext.StartJoint;
			activeTransaction.AddTag(new WiringTransactionTag(WiringTransaction.StartWiring));
			activeTransaction.AddTag(new StartWiringTerminalTransactionTag(_wiringContext.StartJoint.Terminal));
			AddAdditionalTagsForBehavior(activeTransaction, _wiringContext.Behavior);
			_lastPreviewJoints.Push(_wiringContext.StartJoint);
			_userHint = _wiringContext.Behavior.GetInitialUserHint(_wiringContext.StartJoint.DiagramPoint, p, WireRouteHint.AnyDirection);
			activeTransaction.Commit();
		}
		using (IActiveTransaction activeTransaction2 = transactionManager.BeginTransaction("Initial Wire Stub", TransactionPurpose.NonUser))
		{
			WireJoint item = _wiringContext.PreviewEndOnDiagram(_userHint, mousePoint);
			ICompletedTransaction completedTransaction = activeTransaction2.Commit();
			if (completedTransaction.Status == TransactionResultStatus.Success)
			{
				_lastPreview = completedTransaction;
				_lastPreviewJoints.Push(item);
			}
		}
		if (_isAggregate && ShowWireHints)
		{
			((FrameworkElement)(object)this).SetForceCursor(force: true);
		}
		if (ShowWiringTerminalBar)
		{
			AddWiringTerminalBar();
		}
		SelectionTool.GetSelectionTool((DependencyObject)(object)_rootCanvas)?.DeselectAll();
		ShowTerminalsForChild(null);
		if (presentationElement is IWirePathPresentation)
		{
			_startWirePresentation = (IWirePathPresentation)presentationElement;
			_startWirePresentation.UpdateStroke(WirePathPresentationState.Wiring);
		}
		((UIElement)(object)this).PlatformFocus();
	}

	private static void AddAdditionalTagsForBehavior(IActiveTransaction transaction, IWiringBehavior behavior)
	{
		foreach (WiringTransaction item in behavior.AdditionalWiringTransactionTagsForBehavior)
		{
			transaction.AddTag(new WiringTransactionTag(item));
		}
	}

	private void AddWiringTerminalBar()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (_addWiringTerminalBarTimer == null)
		{
			_addWiringTerminalBarTimer = new DispatcherTimer();
			_addWiringTerminalBarTimer.Interval = TimeSpan.FromMilliseconds(300.0);
			_addWiringTerminalBarTimer.Tick += OnAddWiringTerminalBarTimerTick;
			_addWiringTerminalBarTimer.Start();
		}
	}

	private void OnAddWiringTerminalBarTimerTick(object sender, EventArgs e)
	{
		if (StopAddWiringTerminalBarTimer())
		{
			DoAddWiringTerminalBar();
		}
	}

	private bool StopAddWiringTerminalBarTimer()
	{
		if (_addWiringTerminalBarTimer != null)
		{
			_addWiringTerminalBarTimer.Stop();
			_addWiringTerminalBarTimer.Tick -= OnAddWiringTerminalBarTimerTick;
			_addWiringTerminalBarTimer = null;
			return true;
		}
		return false;
	}

	private void DoAddWiringTerminalBar()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		if (_beginTerminal == null)
		{
			return;
		}
		IWiringAdornerProvider wiringAdornerProvider = DesignerSurfaceProperties.GetWiringAdornerProvider((DependencyObject)(object)_beginElement);
		if (wiringAdornerProvider == null)
		{
			return;
		}
		_wiringBarAdorners = wiringAdornerProvider.CreateWireAdorners(_beginElement, _beginTerminal);
		if (_wiringBarAdorners == null)
		{
			return;
		}
		_wiringBarChild = _beginElement;
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)_beginElement);
		GeneralTransform val = ((UIElement)this).TransformToVisual((UIElement)(object)adornerLayer);
		if (adornerLayer != null)
		{
			foreach (ControlAdorner wiringBarAdorner in _wiringBarAdorners)
			{
				WireableTerminal beginTerminal = _beginTerminal;
				IViewElement viewElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_beginElement) as IViewElement;
				Rect val2 = val.TransformBounds(viewElement.Bounds);
				Rect bounds = viewElement.Bounds;
				double left = bounds.Left;
				Rect bounds2 = beginTerminal.Bounds;
				double num = left + bounds2.Left;
				Rect bounds3 = viewElement.Bounds;
				double top = bounds3.Top;
				Rect bounds4 = beginTerminal.Bounds;
				double num2 = top + bounds4.Top;
				Rect bounds5 = beginTerminal.Bounds;
				double width = bounds5.Width;
				Rect bounds6 = beginTerminal.Bounds;
				Rect val3 = val.TransformBounds(new Rect(num, num2, width, bounds6.Height));
				wiringBarAdorner.ForceOffset = true;
				switch (WiringTerminalAdorner.DeterminePositioning(beginTerminal))
				{
				case TerminalVisualPositioning.LeftOf:
				{
					double num4 = val3.Top - val2.Top;
					double height2 = val3.Height;
					Point relativeHotspot2 = beginTerminal.RelativeHotspot;
					wiringBarAdorner.PlacementOffset = new Point(10.0, num4 + height2 * relativeHotspot2.Y - val2.Height / 2.0);
					wiringBarAdorner.Placement = Placement.RightOfCenterLeft;
					break;
				}
				case TerminalVisualPositioning.Above:
					wiringBarAdorner.PlacementOffset = new Point(10.0 - val2.Width / 2.0, -6.0 - val2.Height / 2.0);
					wiringBarAdorner.Placement = Placement.RightOfCenterRight;
					break;
				case TerminalVisualPositioning.RightOf:
				{
					double num3 = val3.Top - val2.Top;
					double height = val3.Height;
					Point relativeHotspot = beginTerminal.RelativeHotspot;
					wiringBarAdorner.PlacementOffset = new Point(10.0, num3 + height * relativeHotspot.Y - val2.Height / 2.0);
					wiringBarAdorner.Placement = Placement.LeftOfCenterRight;
					break;
				}
				case TerminalVisualPositioning.Below:
					wiringBarAdorner.PlacementOffset = new Point(10.0 - val2.Width / 2.0, val2.Height / 2.0 + 6.0);
					wiringBarAdorner.Placement = Placement.LeftOfCenterLeft;
					break;
				}
				adornerLayer.Add(wiringBarAdorner);
			}
		}
		_wiringTerminalBarStart = new UIPosition();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "wireModel", Justification = "TODO")]
	private static double AdjustHitTestDistance(FrameworkElement wirePresentation, Wire wireModel)
	{
		double result = HitTestDistance;
		if (wirePresentation is IWirePathPresentation wirePathPresentation)
		{
			result = wirePathPresentation.StrokeThickness / 2.0 + HitTestDistance;
		}
		return result;
	}

	private IDisposable BeginAtomicAction(ITransactionManager transactionManager)
	{
		if (_wiringContext != null)
		{
			return transactionManager.BeginAtomicAction();
		}
		return null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Point CenterOfRect(Rect rect)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		return new Point(rect.Left + rect.Width / 2.0, rect.Top + rect.Height / 2.0);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private bool CheckForTunnel(UIPosition pos, out Structure tunnelStructure)
	{
		tunnelStructure = null;
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, pos, null)));
		if (modelForVisual is Tunnel)
		{
			tunnelStructure = ((Tunnel)modelForVisual).Structure;
			return true;
		}
		return false;
	}

	private DiagramPoint CreateDiagramPointInRootDiagram(UIPosition uipos, bool roundToGrid)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Point val = uipos.GetAsModelPosition((FrameworkElement)(object)_rootCanvas);
		if (roundToGrid)
		{
			val = RoundToGrid(val);
		}
		RootDiagram d = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_rootCanvas) as RootDiagram;
		return new DiagramPoint(d, val);
	}

	private double DistanceFromPoint(IViewElement element, Point point)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		double num = double.PositiveInfinity;
		Rect bounds = element.Bounds;
		if (bounds.Left <= point.X && point.X <= bounds.Right)
		{
			num = Math.Min(num, Math.Abs(point.Y - bounds.Top));
			num = Math.Min(num, Math.Abs(point.Y - bounds.Bottom));
		}
		if (bounds.Top <= point.Y && point.Y <= bounds.Bottom)
		{
			num = Math.Min(num, Math.Abs(point.X - bounds.Left));
			num = Math.Min(num, Math.Abs(point.X - bounds.Right));
		}
		if (!double.IsInfinity(num))
		{
			return num * num;
		}
		num = DistanceSquared(point, CenterOfRect(bounds));
		num = Math.Min(num, DistanceSquared(point, bounds.TopLeft()));
		num = Math.Min(num, DistanceSquared(point, bounds.TopRight()));
		num = Math.Min(num, DistanceSquared(point, bounds.BottomLeft()));
		return Math.Min(num, DistanceSquared(point, bounds.BottomRight()));
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double DistanceSquared(Point a, Point b)
	{
		double num = a.X - b.X;
		double num2 = a.Y - b.Y;
		return num * num + num2 * num2;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "child", Justification = "TODO")]
	private void EndWiring(FrameworkElement child, IWiringEnd end, DiagramPoint p)
	{
		using (DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager.BeginAtomicAction())
		{
			RollbackLastPreview();
			ITransactionManager transactionManager = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager;
			using IActiveTransaction activeTransaction = transactionManager.BeginTransaction("End Wiring", TransactionPurpose.NonUser);
			end.EndWiring(_wiringContext, _userHint, p);
			activeTransaction.Commit();
		}
		TransactionManager.EndAsyncTransaction(this, cancel: false);
		ResetMembers();
		if (_isAggregate)
		{
			((FrameworkElement)(object)this).SetForceCursor(force: false);
		}
		RemoveWiringTerminalBar();
		ShowTerminalsForChild(null);
	}

	private void ForceWiringPreview()
	{
		if (_lastWiringEnd == null)
		{
			return;
		}
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		using (designer.SourceFile.TransactionManager.BeginAtomicAction())
		{
			RollbackLastPreview();
			ITransactionManager transactionManager = designer.SourceFile.TransactionManager;
			using IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Extend Wire", TransactionPurpose.NonUser);
			WireJoint item = _lastWiringEnd.PreviewEndWiring(_wiringContext, _userHint, _lastWiringEndPoint);
			ICompletedTransaction completedTransaction = activeTransaction.Commit();
			if (completedTransaction.Status == TransactionResultStatus.Success)
			{
				_lastPreviewJoints.Push(item);
				_lastPreview = completedTransaction;
			}
		}
	}

	private bool ElementIsVisible(Element e)
	{
		if (e == null)
		{
			return true;
		}
		if (e.Parent is NestedDiagram)
		{
			NestedDiagram nestedDiagram = (NestedDiagram)e.Parent;
			if (!nestedDiagram.Structure.VisibleNestedDiagrams.Contains(nestedDiagram))
			{
				return false;
			}
		}
		return ElementIsVisible(e.Parent);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private IEnumerable<Tuple<IViewElement, double>> GetCloseElements(IViewElement element, Rect hitRect)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<IViewElement> source = element.HitTest(hitRect);
		IEnumerable<Structure> enumerable = source.OfType<Structure>();
		IEnumerable<Diagram> enumerable2 = source.OfType<Diagram>();
		source = source.Where((IViewElement e) => !(e is Structure) && !(e is Diagram));
		source = source.Where((IViewElement e) => !(e is Element) || ElementIsVisible((Element)e));
		IEnumerable<Tuple<IViewElement, double>> enumerable3 = source.Select((IViewElement s) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return new Tuple<IViewElement, double>(s, DistanceFromPoint(s, CenterOfRect(hitRect)));
		});
		foreach (Structure item in enumerable)
		{
			enumerable3 = enumerable3.Concat(GetCloseElements(item, element.TransformRect(hitRect, item)));
		}
		foreach (Diagram item2 in enumerable2)
		{
			enumerable3 = enumerable3.Concat(GetCloseElements(item2, element.TransformRect(hitRect, item2)));
		}
		return enumerable3;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private static DiagramCanvas GetDesignerCanvas(FrameworkElement element)
	{
		if (element is DiagramCanvas)
		{
			return element as DiagramCanvas;
		}
		return DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)element) as DiagramCanvas;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double GetDistance(Point p1, Point p2)
	{
		return Math.Sqrt(Math.Pow(p2.X - p1.X, 2.0) + Math.Pow(p2.Y - p1.Y, 2.0));
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "gridSize", Justification = "TODO")]
	private WireRouteHint GetLastProminentSegmentDirection(WireJoint lastPreviewJoint, Size gridSize)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (lastPreviewJoint.AdjacentJoints.Count == 0)
		{
			return new WireRouteHint(WireRouteDirections.Horizontal);
		}
		WireJoint wireJoint = lastPreviewJoint.AdjacentJoints[0];
		Point point = lastPreviewJoint.Point;
		WireRouteHint result = new WireRouteHint((Math.Abs(point.X - wireJoint.X) <= WireJoint.JointDoubleEpsilon) ? WireRouteDirections.Vertical : WireRouteDirections.Horizontal);
		return result;
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.SourceModel.Modeling.DiagramPoint", Justification = "TODO")]
	private NearestWire GetNearestWire(UIPosition position, WiringToolHitBehavior hitBehavior)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		NearestWire nearestWire = new NearestWire();
		double num = double.PositiveInfinity;
		DiagramCanvas diagramCanvas = DesignerNodeHelpers.PanelFromPosition((DependencyObject)(object)this, position, null) as DiagramCanvas;
		Diagram diagram = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)diagramCanvas) as Diagram;
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (diagramCanvas != null && diagram != null)
		{
			new DiagramPoint(diagram, position.GetAsModelPosition((FrameworkElement)(object)diagramCanvas));
			foreach (Wire wire in diagram.Wires)
			{
				FrameworkElement val = designer.TryGetVisualForModel(wire);
				if (val != null)
				{
					NearWireChild nearestWireChild = GetNearestWireChild(val, wire, position, hitBehavior);
					if (nearestWireChild != null && nearestWireChild.Distance < num)
					{
						num = nearestWireChild.Distance;
						nearestWire.Presentation = val;
						nearestWire.Model = nearestWireChild;
					}
				}
			}
		}
		return nearestWire;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private FrameworkElement GetNearestWireable(UIPosition position)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Panel val = DesignerNodeHelpers.DiagramPanelFromPosition((DependencyObject)(object)this, position);
		if (val == null)
		{
			val = (Panel)DesignerNodeHelpers.GetRootElement((DependencyObject)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this).EditPanel);
		}
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val);
		IViewElement viewElement = modelForVisual as IViewElement;
		position = new UIPosition((UIElement)(object)val, position.GetPosition((UIElement)(object)val));
		Point val2 = position.GetAsModelPosition((FrameworkElement)(object)val);
		if (modelForVisual is NestedDiagram)
		{
			IViewElement thisViewModel = viewElement;
			viewElement = (IViewElement)((NestedDiagram)modelForVisual).Parent;
			val2 = thisViewModel.TransformPoint(val2, viewElement);
		}
		Rect rect = new Rect(val2, new Size(0.0, 0.0));
		rect = rect.Inflated(20.0, 20.0);
		Element modelElement = GetNearestWireableModel(viewElement, rect) as Element;
		return DesignerEditControl.GetDesigner((DependencyObject)(object)this).TryGetVisualForModel(modelElement);
	}

	private IViewElement GetNearestWireableModel(IViewElement element, Rect hitRect)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<Tuple<IViewElement, double>> closeElements = GetCloseElements(element, hitRect);
		CenterOfRect(hitRect);
		foreach (IViewElement item in from e in closeElements
			orderby e.Item2
			select e.Item1)
		{
			if (!(item is Terminal) && IsAcceptableWireable(item, hitRect))
			{
				return item;
			}
		}
		return null;
	}

	private NearWireChild GetNearestWireChild(FrameworkElement wirePresentation, Wire wireModel, UIPosition position, WiringToolHitBehavior hitBehavior)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		DiagramCanvas diagramCanvas = VisualTreeWalker.GetParent((DependencyObject)(object)wirePresentation) as DiagramCanvas;
		Diagram d = (Diagram)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)diagramCanvas);
		Point p = DesignerSurfaceProperties.TranslateToModelPosition((Panel)(object)diagramCanvas, position.GetPosition((UIElement)(object)diagramCanvas));
		double adjustedHitTestDistance = AdjustHitTestDistance(wirePresentation, wireModel);
		IEnumerable<NearWireChild> nearWireChildren = wireModel.GetWiringBehavior().GetNearWireChildren(wireModel, new DiagramPoint(d, p), adjustedHitTestDistance);
		if (hitBehavior == WiringToolHitBehavior.IgnoreRecentJoints && _lastPreviewJoints.Count > 0)
		{
			IEnumerable<WireJoint> enumerable;
			if (_lastPreviewJoints.Peek() != _wiringContext.StartJoint)
			{
				enumerable = from adjacentOrderedPair in wireModel.WalkJoints(_lastPreviewJoints.Peek()).TakeWhile((AdjacentOrderedPair<WireJoint> adjacentOrderedPair) => adjacentOrderedPair.Current.GetDistance(_lastPreviewJoints.Peek()) < adjustedHitTestDistance || adjacentOrderedPair.Current != _wiringContext.StartJoint)
					select adjacentOrderedPair.Current;
			}
			else
			{
				List<WireJoint> list = new List<WireJoint>();
				list.Add(_wiringContext.StartJoint);
				enumerable = list;
			}
			IEnumerable<WireSegment> source = enumerable.SelectMany((WireJoint j) => j.GetSegments()).Distinct();
			enumerable.Concat(_wiringContext.StartJoint.AdjacentJoints);
			IEnumerable<IWireChild> skipChildren = enumerable.Cast<IWireChild>().Concat(source.Cast<IWireChild>());
			return (from c in nearWireChildren
				where !skipChildren.Contains(c.Child)
				orderby c.Distance
				select c).FirstOrDefault();
		}
		return nearWireChildren.OrderBy((NearWireChild c) => c.Distance).FirstOrDefault();
	}

	private void HandleAnyMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ProcessAnyMouseLeftButtonDown(((RoutedEventArgs)e).OriginalSource);
	}

	private void HandleCreateWires(object sender, ExecutedRoutedEventArgs e)
	{
		CreateWiresBetweenSelection();
	}

	private void HandleDisconnectSelection(object sender, ExecutedRoutedEventArgs e)
	{
		DisconnectSelection();
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		if (!_didLoadedInit)
		{
			ICompositionHost host = ((DependencyObject)(object)this).GetHost();
			if (host != null)
			{
				host.CompositionContainer.SatisfyImportsOnce(this);
				_didLoadedInit = true;
			}
		}
	}

	private void HandlePreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		e.Handled = ProcessPreviewKeyDown(e.Key);
	}

	private void HandlePreviewLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = ProcessPreviewLeftButtonDown(new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
	}

	private void HandlePreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		ProcessMouseDoubleClick(new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
	}

	private void HandlePreviewMouseMove(object sender, MouseEventArgs e)
	{
		ProcessPreviewMouseMove(new UIPosition((FrameworkElement)(object)this, e));
	}

	private void HandlePreviewLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (WireDraggingOnly)
		{
			HandlePreviewLeftButtonDown(sender, e);
			if (!e.Handled)
			{
				ProcessPreviewLeftButtonUp(new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
			}
		}
	}

	private void HandleRemoveBrokenWires(object sender, ExecutedRoutedEventArgs e)
	{
		RemoveBrokenWires();
	}

	private void HandleRemoveBrokenWiresFromSelection(object sender, ExecutedRoutedEventArgs e)
	{
		RemoveBrokenWiresFromSelection();
	}

	private void HandleRemoveWires(object sender, ExecutedRoutedEventArgs e)
	{
		RemoveWiresFromSelection();
	}

	private void HandleToggleAutoRouting(object sender, ExecutedRoutedEventArgs e)
	{
		AutoRoutingWire = !AutoRoutingWire;
	}

	private void HandleToggleTacking(object sender, ExecutedRoutedEventArgs e)
	{
		SupportsTacking = !SupportsTacking;
		if (_wiringContext != null)
		{
			_wiringContext.Behavior.SupportsTacking = SupportsTacking;
		}
	}

	private void HandleTransactionStarted(object sender, TransactionEventArgs e)
	{
		if (e.Reason == TransactionChangeReason.Started && e.Scope == TransactionScope.Outer && DesignerEditControl.GetDesigner((DependencyObject)(object)this) != null)
		{
			ShowTerminalsForChild(null);
		}
	}

	private HitTestFilterBehavior HitTestFilterCallback(DependencyObject potentialHitTestTarget)
	{
		FrameworkElement val = (FrameworkElement)(object)((potentialHitTestTarget is FrameworkElement) ? potentialHitTestTarget : null);
		if (val != null && DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val) is Content { State: not ContentState.Attached })
		{
			return HitTestFilterBehavior.ContinueSkipSelf;
		}
		return HitTestFilterBehavior.Continue;
	}

	private bool IsAcceptableWireable(IViewElement element, Rect hitRect)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (_showingTerminalsFor != null)
		{
			IViewElement viewElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_showingTerminalsFor) as IViewElement;
			if (viewElement == element)
			{
				return true;
			}
		}
		IViewElement viewElement2 = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_beginElement) as IViewElement;
		if (viewElement2 == element)
		{
			Point val = new Point(hitRect.Left + hitRect.Width / 2.0, hitRect.Top + hitRect.Height / 2.0);
			Rect bounds = element.Bounds;
			if (!bounds.Contains(val))
			{
				return false;
			}
		}
		return true;
	}

	private void MouseMoveUpdateAdorners(UIPosition pos)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		UIElement captured = Mouse.Captured as UIElement;
		FrameworkElement val = (FrameworkElement)(object)((captured is FrameworkElement) ? captured : null);
		if (val != null)
		{
			return;
		}
		FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, pos, null);
		FrameworkElement val2 = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)frameworkElementAtPosition);
		DiagramCanvas designerCanvas = GetDesignerCanvas(frameworkElementAtPosition);
		bool force = false;
		bool flag = false;
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val2);
		Element modelForVisual2 = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)frameworkElementAtPosition);
		NearestWire nearestWire = GetNearestWire(pos, WiringToolHitBehavior.IgnoreRecentJoints);
		if (val2 != null)
		{
			if (_wiringContext != null && (modelForVisual2 is WireSegment || modelForVisual2 is Wire))
			{
				val2 = null;
			}
			if (modelForVisual != modelForVisual2)
			{
				val2 = null;
			}
			if (val2 != null)
			{
				Element modelForVisual3 = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val2);
				if (!(modelForVisual3 is Wire) && !(modelForVisual3 is Content { State: not ContentState.Attached }))
				{
					ShowTerminalsForChild(val2);
					flag = true;
				}
			}
		}
		if (val2 == null && designerCanvas != null)
		{
			if (nearestWire.Presentation == null)
			{
				DesignerNodeHelpers.PanelFromPosition((DependencyObject)(object)this, pos, null);
				FrameworkElement nearestWireable = GetNearestWireable(pos);
				if (nearestWireable != null)
				{
					ShowTerminalsForChild(nearestWireable);
					flag = true;
				}
			}
			else if (nearestWire.Model.Child.Wire.GetWiringBehavior().SupportsSegmentBranching)
			{
				force = true;
			}
		}
		if (!flag && _showingTerminalsFor != null && !_showingTerminalRect.Contains(pos.GetPosition((UIElement)(object)this)))
		{
			ShowTerminalsForChild(null);
		}
		if (_wiringContext == null && _isAggregate && ShowWireHints)
		{
			((FrameworkElement)(object)this).SetForceCursor(force);
		}
		if (_terminalAdorner != null)
		{
			_terminalAdorner.UpdateLastMouseMoveTime();
		}
	}

	private DiagramPoint MoveWiringPointAwayFromMouse(DiagramPoint currentMousePoint)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (_lastPreviewJoints.Count > 0)
		{
			DiagramPoint diagramPoint = currentMousePoint.TransformTo(_lastPreviewJoints.Peek().Wire.Diagram);
			Point point = diagramPoint.Point;
			double value = point.X - _lastPreviewJoints.Peek().X;
			Point point2 = diagramPoint.Point;
			double value2 = point2.Y - _lastPreviewJoints.Peek().Y;
			Point point3 = currentMousePoint.Point;
			point3.X -= (double)Math.Sign(value);
			point3.Y -= (double)Math.Sign(value2);
			return new DiagramPoint(currentMousePoint.Diagram, point3);
		}
		return currentMousePoint;
	}

	private void RegisterHandleAnyMouseLeftButtonDown()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		if (!_registeredMouseButton && UIHelpers.RootVisual != null)
		{
			UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(HandleAnyMouseLeftButtonDown), true);
			_registeredMouseButton = true;
		}
	}

	private void RemoveBrokenWires(IEnumerable<Wire> fromList)
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Remove broken wires", TransactionPurpose.User);
		foreach (Wire from in fromList)
		{
			from.RemoveBrokenSegments();
		}
		activeTransaction.Commit();
	}

	private void RemoveWiringTerminalBar()
	{
		StopAddWiringTerminalBarTimer();
		if (_wiringBarChild == null)
		{
			return;
		}
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)_wiringBarChild);
		if (adornerLayer != null)
		{
			foreach (ControlAdorner wiringBarAdorner in _wiringBarAdorners)
			{
				adornerLayer.Remove(wiringBarAdorner);
			}
		}
		_wiringBarAdorners = null;
		_wiringBarChild = null;
	}

	private void ResetMembers()
	{
		_beginTerminal = null;
		_beginElement = null;
		_wiringContext = null;
		_lastPreview = null;
		_lastPreviewJoints.Clear();
		_userHint = new WireRouteHint(WireRouteDirections.Any);
		_userHint = new WireRouteHint(WireRouteDirections.Any);
		if (_commandManagerLock != null)
		{
			_commandManagerLock.Dispose();
			_commandManagerLock = null;
		}
		_userHint = WireRouteHint.AnyDirection;
		if (_startWirePresentation != null)
		{
			_startWirePresentation.UpdateStroke(WirePathPresentationState.Normal);
			_startWirePresentation = null;
		}
		if (_endWirePresentation != null)
		{
			_endWirePresentation.UpdateStroke(WirePathPresentationState.Normal);
			_endWirePresentation = null;
		}
	}

	private void RollbackLastPreview()
	{
		_ = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager;
		if (_lastPreview != null)
		{
			try
			{
				_lastPreview.RevertCommittedNestedTransaction();
			}
			finally
			{
				_lastPreview = null;
				_lastPreviewJoints.Pop();
			}
		}
	}

	private Point RoundToGrid(Point currentPosition)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (DesignerSurfaceProperties.GetSnapToGrid((DependencyObject)(object)designer.EditPanel))
		{
			currentPosition = DesignerSurfaceProperties.RoundToGrid((DependencyObject)(object)designer.EditPanel, currentPosition, 1);
		}
		return currentPosition;
	}

	private void UnregisterHandleAnyMouseLeftButtonDown()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		if (UIHelpers.RootVisual != null && _registeredMouseButton)
		{
			UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(HandleAnyMouseLeftButtonDown));
			_registeredMouseButton = false;
		}
	}

	private void UpdateEndWirePresentation(IWirePathPresentation wirePathPresentation)
	{
		if (_startWirePresentation != null)
		{
			_startWirePresentation.UpdateStroke(WirePathPresentationState.Wiring);
		}
		if (wirePathPresentation != _endWirePresentation)
		{
			if (_endWirePresentation != null)
			{
				_endWirePresentation.UpdateStroke(WirePathPresentationState.Normal);
			}
			_endWirePresentation = wirePathPresentation;
			if (_endWirePresentation != null)
			{
				_endWirePresentation.UpdateStroke(WirePathPresentationState.Wiring);
			}
		}
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
		((DependencyObject)designer).SetValue(WiringToolProperty, (object)this);
		_rootCanvas = designerPanel as DiagramCanvas;
		_isAggregate = isAggregate;
		designer.AddInputBindings(this, ((UIElement)(object)this).GetInputBindings());
		designer.SourceFile.TransactionManager.TransactionStarted += HandleTransactionStarted;
		RegisterHandleAnyMouseLeftButtonDown();
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
		if (GetWiringTool((FrameworkElement)(object)designer) == this)
		{
			((DependencyObject)designer).SetValue(WiringToolProperty, (object)null);
		}
		designer.RemoveInputBindings(((UIElement)(object)this).GetInputBindings());
		designer.SourceFile.TransactionManager.TransactionStarted -= HandleTransactionStarted;
		UnregisterHandleAnyMouseLeftButtonDown();
		StopAddWiringTerminalBarTimer();
	}

	public void CancelPendingOperations()
	{
	}

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> selection)
	{
		if (selection.Count() > 1)
		{
			List<Control> list = new List<Control>();
			list.Add((Control)(object)new MultiSelectWireRibbonGroup());
			return list;
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return null;
	}

	public void CompleteTransaction(bool cancel)
	{
		CancelWiring();
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CancelCurrent;
	}

	private void PlatformInit()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		((FrameworkElement)this).Cursor = Cursors.None;
		DesigntimeCanvas.SetCustomCursor((DependencyObject)(object)this, (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Resources/wireCursor.png"));
		DesigntimeCanvas.AddPreviewMouseLeftButtonDown((DependencyObject)(object)this, HandlePreviewLeftButtonDown);
		DesigntimeCanvas.AddPreviewMouseDoubleClick((DependencyObject)(object)this, HandlePreviewMouseDoubleClick);
		DesigntimeCanvas.AddPreviewMouseMove((DependencyObject)(object)this, HandlePreviewMouseMove);
		DesigntimeCanvas.AddPreviewKeyDown((DependencyObject)(object)this, HandlePreviewKeyDown);
		DesigntimeCanvas.AddPreviewMouseLeftButtonUp((DependencyObject)(object)this, HandlePreviewLeftButtonUp);
	}

}
