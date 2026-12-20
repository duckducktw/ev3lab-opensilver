using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[TemplatePart(Name = "Part_designer", Type = typeof(DesignerEditControl))]
[TemplatePart(Name = "Part_diagram", Type = typeof(DataflowDiagramCanvas))]
[TemplatePart(Name = "Part_unplacedItems", Type = typeof(DiagramUnplacedElementDrawer))]
public class VIDiagramControl : DocumentEditControl, IWiringAdornerProvider, IAsyncTransactionCreator
{
	private bool _isReadOnly;

	private Control _savedTool;

	private Dictionary<string, FrameworkElement> _pathToVisuals = new Dictionary<string, FrameworkElement>();

	public static readonly RibbonCommand CreateConstantCommand = DocumentCommands.CreateRibbonCommand("Create Constant", typeof(VIDiagramControl), "Designer/Resources/BlockDiagram/create_constant32x32.png", "Designer/Resources/BlockDiagram/create_constant16x16.png");

	public static readonly RibbonCommand CreateInputTerminalCommand = DocumentCommands.CreateRibbonCommand("Create Input Terminal", typeof(VIDiagramControl), "Designer/Resources/BlockDiagram/create_input_terminal32.png", "Designer/Resources/BlockDiagram/create_input_terminal16.png");

	public static readonly RibbonCommand CreateOutputTerminalCommand = DocumentCommands.CreateRibbonCommand("Create Output Terminal", typeof(VIDiagramControl), "Designer/Resources/BlockDiagram/create_output_terminal32.png", "Designer/Resources/BlockDiagram/create_output_terminal16.png");

	protected DesignerEditControl DesignerPart { get; set; }

	public DataflowDiagramCanvas Diagram { get; protected set; }

	protected DiagramUnplacedElementDrawer UnplacedItems { get; set; }

	public override DesignerEditControl Designer => DesignerPart;

	public VIDocument VIDocument => EditorInfo?.Document as VIDocument;

	public BlockDiagram BlockDiagram => ((FrameworkElement)this).DataContext as BlockDiagram;

	public bool IsReadOnly
	{
		get
		{
			return _isReadOnly;
		}
		set
		{
			if (_isReadOnly != value)
			{
				_isReadOnly = value;
				OnReadOnlyChanged();
			}
		}
	}

	private ICompositionHost Host => EditorInfo.Document.Host;

	internal Dictionary<string, FrameworkElement> PathToVisuals => _pathToVisuals;

	public ITransactionManager TransactionManager => Designer.SourceFile.TransactionManager;

	public override void OnApplyTemplate()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		DesignerPart = (DesignerEditControl)(object)base.GetTemplateChild("Part_designer");
		Diagram = (DataflowDiagramCanvas)(object)base.GetTemplateChild("Part_diagram");
		UnplacedItems = (DiagramUnplacedElementDrawer)(object)base.GetTemplateChild("Part_unplacedItems");
		if (Designer?.EditPanel != null)
		{
			Designer.EditPanel.Background = (Brush)new SolidColorBrush(Colors.Transparent);
		}
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
	}

	public VIDiagramControl()
	{
		base.DefaultStyleKey = typeof(VIDiagramControl);
		// OpenSilver port: skip ApplyTemplate() in base ctor so derived classes (e.g. X3VIDiagramControl) can set DefaultStyleKey first;
		// ApplyTemplate() is called later in DocumentEditControl.Activate() / Loaded.
		if ((object)GetType() == typeof(VIDiagramControl))
		{
			((Control)this).ApplyTemplate();
		}
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(CreateConstantCommand, HandleCreateConstant, HandleCanCreateConstant));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(CreateInputTerminalCommand, HandleCreateInput, HandleCanCreateInput));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(CreateOutputTerminalCommand, HandleCreateOutput, HandleCanCreateOutput));
	}

	internal void ShowUnplacedTerminal(DataItem forWho)
	{
		UnplacedItems.ShowUnplacedItem(forWho);
	}

	public override ICollection<Control> CreateRibbonBars()
	{
		List<Control> list = new List<Control>();
		list.Add((Control)(object)new StandardWiringRibbonBar());
		return list;
	}

	public static DesignerPaletteBase GetBlockDiagramPalette(ICompositionHost host)
	{
		DesignerPaletteController exportedValue = host.CompositionContainer.GetExportedValue<DesignerPaletteController>();
		return exportedValue.GetPaletteBase("Diagram");
	}

	public static VIDiagramControl GetVIDiagramControl(Document doc)
	{
		return doc.Editors.OfType<VIDiagramControl>().FirstOrDefault();
	}

	public void MoveToOpenSpace(Node createdNode)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		RelativeLocation relativeLocation = RelativeLocation.Above | RelativeLocation.Below;
		Point val = IViewDiagramHelpers.FindOpenSpace(toLook: (createdNode.Terminals.First().Direction != Direction.Output) ? (relativeLocation | RelativeLocation.Right) : (relativeLocation | RelativeLocation.Left), diagram: createdNode.Diagram, element: createdNode);
		if (val.X != createdNode.Left || val.Y != createdNode.Top)
		{
			createdNode.Left = val.X;
			createdNode.Top = val.Y;
		}
	}

	protected override Control CreateDefaultTool()
	{
		AutoTool autoTool = new AutoTool();
		Collection<IDesignerTool> collection = new Collection<IDesignerTool>();
		collection.Add(new NavigateTool(autoTool));
		collection.Add(new PlacementTool());
		collection.Add(new WiringTool());
		collection.Add(new TextTool());
		collection.Add(new SelectionTool());
		collection.Add(new ToolTipTool());
		autoTool.Tools = collection;
		return (Control)(object)autoTool;
	}

	protected override void Initialize()
	{
		base.Initialize();
		VIDocument vIDocument = (VIDocument)EditorInfo.Document;
		((FrameworkElement)this).DataContext = vIDocument.BlockDiagram;
		DesignerSurfaceProperties.SetWiringAdornerProvider((DependencyObject)(object)this, this);
	}

	protected virtual void OnReadOnlyChanged()
	{
		_pathToVisuals.Clear();
		if (_isReadOnly)
		{
			_savedTool = Designer.ActiveTool;
			Designer.ActiveTool = (Control)(object)new OperateTool();
			{
				foreach (DesignerItem modelVisual in Designer.ModelVisuals)
				{
					if (modelVisual.Model is Connectable connectable)
					{
						_pathToVisuals.Add(connectable.IdentifierPath, modelVisual.View);
					}
				}
				return;
			}
		}
		if (_savedTool != null)
		{
			Designer.ActiveTool = _savedTool;
		}
		else
		{
			Designer.ActiveTool = CreateDefaultTool();
		}
	}

	private void EndDesignerTransaction(bool cancel)
	{
		if (TransactionManager.ActiveTransactionOwner == this)
		{
			TransactionManager.EndAsyncTransaction(this, cancel);
		}
	}

	private Rect GetSuitablePositionForLiteralOrInputOrOutputNode(Terminal sourceTerminal, Node destinationNode)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		WireableTerminal wireableTerminal = sourceTerminal as WireableTerminal;
		WireableTerminal wireableTerminal2 = destinationNode.Terminals.First() as WireableTerminal;
		IViewElement viewElement = sourceTerminal.Parent as IViewElement;
		Rect bounds = viewElement.Bounds;
		double width = bounds.Width;
		Rect bounds2 = viewElement.Bounds;
		Rect val = viewElement.TransformRect(new Rect(0.0, 0.0, width, bounds2.Width), destinationNode.Diagram);
		Rect bounds3 = wireableTerminal2.Bounds;
		Point actualHotspot = wireableTerminal2.ActualHotspot;
		Point point = wireableTerminal.HotspotDiagramPoint.Point;
		switch (wireableTerminal.Side)
		{
		case TerminalSide.Left:
			bounds3.X = val.Left - destinationNode.Width - 28.0;
			bounds3.Y = ((wireableTerminal2.Direction == Direction.Input) ? (point.Y - actualHotspot.Y + 7.0) : (point.Y - actualHotspot.Y));
			break;
		case TerminalSide.Right:
			bounds3.X = val.Right + 28.0;
			bounds3.Y = ((wireableTerminal2.Direction == Direction.Output) ? (point.Y - actualHotspot.Y + 7.0) : (point.Y - actualHotspot.Y));
			break;
		case TerminalSide.Bottom:
			bounds3.X = ((wireableTerminal2.Direction == Direction.Output) ? (point.X - destinationNode.Width - 7.0) : (point.X + 7.0));
			bounds3.Y = val.Bottom + 28.0;
			break;
		case TerminalSide.Top:
			bounds3.X = ((wireableTerminal2.Direction == Direction.Output) ? (point.X - destinationNode.Width - 7.0) : (point.X + 7.0));
			bounds3.Y = val.Top - destinationNode.Height - 28.0;
			break;
		}
		return bounds3;
	}

	private bool CanCreateInputOutputOrConstant(CanExecuteRoutedEventArgs e)
	{
		IEnumerable<IDesignerItem> selectedItems = Designer.SelectedItems;
		if (!selectedItems.Any())
		{
			return true;
		}
		CreateFromTerminalRibbonGroupInfo info = CreateFromTerminalRibbonGroup.GetInfo(selectedItems.Select((IDesignerItem item) => item.View));
		return info != null;
	}

	private void HandleCanCreateConstant(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanCreateInputOutputOrConstant(e);
		if (!(e.Parameter is CreateFromTerminalCommandParameter { Terminal: not null } createFromTerminalCommandParameter) || !Literal.SupportsType(createFromTerminalCommandParameter.Terminal.DataType))
		{
			e.CanExecute = false;
		}
	}

	private void HandleCanCreateInput(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanCreateInputOutputOrConstant(e);
		if (!(e.Parameter is CreateFromTerminalCommandParameter { Terminal: not null } createFromTerminalCommandParameter) || !DataAccessor.SupportsType(createFromTerminalCommandParameter.Terminal.DataType))
		{
			e.CanExecute = false;
		}
	}

	private void HandleCanCreateOutput(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanCreateInputOutputOrConstant(e);
		if (!(e.Parameter is CreateFromTerminalCommandParameter { Terminal: not null } createFromTerminalCommandParameter) || !DataAccessor.SupportsType(createFromTerminalCommandParameter.Terminal.DataType))
		{
			e.CanExecute = false;
		}
	}

	private void HandleCreateConstant(object sender, ExecutedRoutedEventArgs e)
	{
		CreateInputOutputOrConstant(e);
	}

	private void HandleCreateInput(object sender, ExecutedRoutedEventArgs e)
	{
		CreateInputOutputOrConstant(e);
	}

	private void HandleCreateOutput(object sender, ExecutedRoutedEventArgs e)
	{
		CreateInputOutputOrConstant(e);
	}

	private void CreateInputOutputOrConstant(ExecutedRoutedEventArgs e)
	{
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		CreateFromTerminalCommandParameter createFromTerminalCommandParameter = e.Parameter as CreateFromTerminalCommandParameter;
		WireableTerminal sourceTerminal = createFromTerminalCommandParameter.Terminal;
		VirtualInstrument.GetVirtualInstrument(BlockDiagram);
		if (Designer == null)
		{
			return;
		}
		if (sourceTerminal == null)
		{
			CreateFromTerminalRibbonGroupInfo info = CreateFromTerminalRibbonGroup.GetInfo(Designer.SelectedItems.Select((IDesignerItem item) => item.View));
			if (info != null)
			{
				sourceTerminal = info.InputTerminal;
				if (e.Command == CreateOutputTerminalCommand)
				{
					sourceTerminal = info.OutputTerminal;
				}
			}
		}
		if (sourceTerminal == null)
		{
			return;
		}
		WiringTool.GetWiringTool((FrameworkElement)(object)Designer)?.CancelWiring();
		_ = sourceTerminal;
		PlacementTool placementTool = PlacementTool.GetPlacementTool((FrameworkElement)(object)Designer);
		if (placementTool == null)
		{
			return;
		}
		Node node = null;
		TransactionManager.BeginAsyncTransaction("Wire from toolbar", this);
		using (IActiveTransaction activeTransaction = BlockDiagram.TransactionManager.BeginTransaction("inner transaction", TransactionPurpose.NonUser))
		{
			if (e.Command == CreateConstantCommand)
			{
				node = LiteralEditor.CreateConstantFromTerminal(sourceTerminal);
			}
			else
			{
				node = ((!(sourceTerminal.Parent is ICreateDiagramContentFromTerminal createDiagramContentFromTerminal)) ? DataAccessor.CreateFromTerminal(sourceTerminal, e.Command == CreateInputTerminalCommand) : createDiagramContentFromTerminal.CreateDataAccessorFromTerminal(sourceTerminal, e.Command == CreateInputTerminalCommand));
			}
			Point asModelPosition = new UIPosition((FrameworkElement)(object)Designer.EditPanel).GetAsModelPosition((FrameworkElement)(object)Designer.EditPanel);
			node.Top = asModelPosition.Y;
			node.Left = asModelPosition.X;
			activeTransaction.Commit();
		}
		Action action = null;
		bool flag = false;
		if (sourceTerminal.ConnectedTerminal != null && sourceTerminal.ConnectedTerminal.Parent is Wire wire)
		{
			flag = wire.Connectivity == WireConnectivity.None;
		}
		if (!sourceTerminal.Connected || flag || sourceTerminal.Direction == Direction.Output)
		{
			Terminal endTerminal = node.Terminals.First();
			if (sourceTerminal.Direction == Terminal.GetOppositeDirection(endTerminal.Direction) || sourceTerminal.Direction == Direction.Unknown)
			{
				action = () =>
				{
					BlockDiagram.WireBetween(sourceTerminal, (IWiringEnd)endTerminal);
				};
			}
		}
		if (createFromTerminalCommandParameter.PassToPlacement)
		{
			placementTool.BeginPlacement(node, null, action);
			return;
		}
		((UIElement)this).UpdateLayout();
		using (IActiveTransaction activeTransaction2 = BlockDiagram.TransactionManager.BeginTransaction("inner transaction", TransactionPurpose.NonUser))
		{
			if (action != null)
			{
				node.Bounds = GetSuitablePositionForLiteralOrInputOrOutputNode(sourceTerminal, node);
				action();
			}
			else
			{
				IViewElement viewElement = sourceTerminal.Parent as IViewElement;
				node.Left = viewElement.Left;
				node.Top = viewElement.Top;
			}
			MoveToOpenSpace(node);
			activeTransaction2.Commit();
		}
		EndDesignerTransaction(cancel: false);
		SelectionTool.GetSelectionTool((DependencyObject)(object)Designer)?.SelectItem((Element)node, true);
	}

	public List<RibbonCommandInstance> CreateTerminalButtons(WireableTerminal terminal)
	{
		List<RibbonCommandInstance> list = new List<RibbonCommandInstance>();
		bool flag = terminal.DataType != BuiltinDataType.Void;
		CreateFromTerminalCommandParameter parameter = new CreateFromTerminalCommandParameter(passToPlacement: true, terminal);
		if (flag)
		{
			list.Add(new RibbonCommandInstance(CreateConstantCommand, parameter));
		}
		list.Add(new RibbonCommandInstance(CreateInputTerminalCommand, parameter));
		list.Add(new RibbonCommandInstance(CreateOutputTerminalCommand, parameter));
		return list;
	}

	public virtual IEnumerable<ControlAdorner> CreateWireAdorners(FrameworkElement child, WireableTerminal terminal)
	{
		Collection<ControlAdorner> collection = new Collection<ControlAdorner>();
		WiringTool.GetWiringTool(child);
		PlacementTool.GetPlacementTool((FrameworkElement)(object)this);
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		DynamicButtonToolbar dynamicButtonToolbar = (DynamicButtonToolbar)(object)(floatingToolBar.ToolBar = (UIElement)(object)new DynamicButtonToolbar());
		floatingToolBar.Orientation = (Orientation)0;
		dynamicButtonToolbar.Orientation = (Orientation)0;
		dynamicButtonToolbar.ButtonItems = CreateTerminalButtons(terminal);
		Placement placement = Placement.LeftOfTopRight;
		if (terminal.Direction == Direction.Input)
		{
			placement = Placement.RightOfTopLeft;
		}
		ControlAdorner controlAdorner = new ControlAdorner((UIElement)(object)child, (FrameworkElement)(object)floatingToolBar, placement);
		Canvas.SetZIndex((UIElement)(object)controlAdorner, 5);
		collection.Add(controlAdorner);
		return collection;
	}

	public override IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> selection)
	{
		List<string> list = new List<string>();
		list.AddRange(base.GetEditingContexts(selection));
		if (CreateFromTerminalRibbonGroup.GetInfo(selection.Select((IDesignerItem item) => item.View)) != null)
		{
			list.Add("BD_CREATE");
		}
		return list;
	}

	public void CompleteTransaction(bool cancel)
	{
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		if (newTransaction is PlacementHelper)
		{
			return TransactionTransferPolicy.PassOwnership;
		}
		return TransactionTransferPolicy.CancelCurrent;
	}
}
