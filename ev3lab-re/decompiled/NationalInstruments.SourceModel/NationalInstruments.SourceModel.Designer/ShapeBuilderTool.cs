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
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

public partial class ShapeBuilderTool : UserControl, IDesignerTool, IPlacementTool
{
	private ShapeBuilderHelperTextAdorner _shapeBuilderText;

	private bool _helperTextVisible;

	private readonly PlacementTool _tool;

	private ShapeBuilderBase _shapeBuilder;

	private XamlElement _proxy;

	private DesignerEditControl _designer;

	private Panel _targetPanel;

	private string _shapeType;

	private double _defaultStroke;

	public static readonly RibbonCommand NextSegment = DocumentCommands.CreateRibbonCommand("Next Segment", typeof(DocumentCommands), null, null);



	public ICompositionHost Host { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IShapeBuilder, IShapeBuilderInfo>> ShapeBuilders { get; set; }

	public bool IsEditTool => true;

	public bool IsModalTool => true;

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

	public ShapeBuilderTool(XamlElement el, PlacementTool placementTool)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		Host = el.Host;
		el.VerifyArgumentIsNotNull("el");
		_proxy = el;
		placementTool.VerifyArgumentIsNotNull("placementTool");
		InitializeComponent();
		_tool = placementTool;
		_shapeType = (string)el.GetValueProperty(ShapeBuilderBase.ShapeTypeIdentifier);
		el.ClearValueProperty(ShapeBuilderBase.ShapeTypeIdentifier);
		_defaultStroke = (double)el.GetValueProperty(new PropertyIdentifier("StrokeThickness"));
		((FrameworkElement)this).Cursor = Cursors.None;
		DesigntimeCanvas.SetCustomCursor((DependencyObject)(object)this, (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Resources/crosshair.png"));
		DesigntimeCanvas.SetCustomCursorHotSpot((DependencyObject)(object)this, new Point(8.0, 8.0));
		InitHandlers();
	}

	private void CreateShapeBuilder()
	{
		Host.CompositionContainer.SatisfyImportsOnce(this);
		foreach (Lazy<IShapeBuilder, IShapeBuilderInfo> shapeBuilder in ShapeBuilders)
		{
			if (shapeBuilder.Metadata.ShapeType == _shapeType && shapeBuilder.Metadata.PanelType.IsAssignableFrom(((object)_targetPanel).GetType()))
			{
				IShapeBuilder value = shapeBuilder.Value;
				_shapeBuilder = value.CreateShapeBuilder(_proxy);
				_shapeBuilder.Panel = _targetPanel;
				_shapeBuilder.DefaultStrokeThickness = _defaultStroke;
				break;
			}
		}
	}

	private void InitHandlers()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(NextSegment, OnNextSegment));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(NextSegment, new KeyGesture(Key.Tab, ModifierKeys.None)));
		DesigntimeCanvas.AddMouseLeftButtonDown((DependencyObject)(object)this, OnMouseLeftButtonDown);
		DesigntimeCanvas.AddMouseMove((DependencyObject)(object)this, OnMouseMove);
		DesigntimeCanvas.AddMouseLeftButtonUp((DependencyObject)(object)this, OnMouseLeftButtonUp);
		DesigntimeCanvas.AddMouseDoubleClick((DependencyObject)(object)this, OnMouseDoubleClick);
		((FrameworkElement)this).Loaded += HandleLoaded;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		((FrameworkElement)(object)this).SetForceCursor(force: true);
	}

	internal void ProcessMouseLeftButtonDown(UIPosition position)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (_targetPanel == null)
		{
			ChooseTargetPanel(position);
		}
		Point position2 = position.GetPosition((UIElement)(object)_shapeBuilder.Panel);
		if (_shapeBuilder != null)
		{
			if (!_shapeBuilder.Drawing && _shapeBuilder.ShapeName != "Pen")
			{
				SetupBuildHelperTextBlocks(position2);
			}
			_shapeBuilder.BeginShape(position2);
		}
	}

	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ProcessMouseLeftButtonDown(new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
	}

	internal void ProcessMouseLeftButtonUp(UIPosition position)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (_shapeBuilder != null && _shapeBuilder.OnMouseUp(position.GetPosition((UIElement)(object)_shapeBuilder.Panel)))
		{
			ClearHelperTextBlocks();
			List<UIElement> list = new List<UIElement>();
			_proxy = _shapeBuilder.CurrentShapeElement;
			FrameworkElement item = _designer.TryGetVisualForModel(_proxy);
			list.Add((UIElement)(object)item);
			((FrameworkElement)(object)this).SetForceCursor(force: false);
			_tool.PlacementHelperToolFinished(list);
			_shapeBuilder.ShapeFinished();
			_shapeBuilder = null;
		}
	}

	private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		ProcessMouseLeftButtonUp(new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
	}

	internal void ProcessMouseMove(UIPosition position)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (_shapeBuilder == null)
		{
			return;
		}
		UpdatePositionHelperText(position.GetPosition((UIElement)(object)_shapeBuilder.Panel));
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_shapeBuilder.Panel);
		using IActiveTransaction activeTransaction = modelForVisual.TransactionManager.BeginTransaction("Shape Creation Move Operation", TransactionPurpose.NonUser);
		_shapeBuilder.OnMouseMove(position.GetPosition((UIElement)(object)_shapeBuilder.Panel));
		activeTransaction.Commit();
	}

	private void OnMouseMove(object sender, MouseEventArgs e)
	{
		ProcessMouseMove(new UIPosition((FrameworkElement)(object)this, e));
	}

	private void ChooseTargetPanel(UIPosition pos)
	{
		_targetPanel = DesignerNodeHelpers.PanelFromPosition((DependencyObject)(object)_designer.EditPanel, pos, null);
		IDesignerParent nonInheritedDesignerParent = DesignerNodeHelpers.GetNonInheritedDesignerParent((DependencyObject)(object)_targetPanel);
		MovementHelper context = new MovementHelper(_designer);
		ReparentingInformation reparentingInformation = new ReparentingInformation((Element)_proxy, context);
		if (nonInheritedDesignerParent == null || (nonInheritedDesignerParent != null && !nonInheritedDesignerParent.CanAddChildren(new ReparentingInformation[1] { reparentingInformation })))
		{
			_targetPanel = null;
		}
		else if (nonInheritedDesignerParent is XamlElement)
		{
			FrameworkElement rootElement = DesignerNodeHelpers.GetRootElement((DependencyObject)(object)_targetPanel);
			_targetPanel = (Panel)(object)((rootElement is Panel) ? rootElement : null);
		}
		if (_targetPanel != null)
		{
			CreateShapeBuilder();
		}
		else
		{
			CancelShape();
		}
	}

	private void EndShape()
	{
		if (_shapeBuilder != null && _shapeBuilder.EndShape())
		{
			ClearHelperTextBlocks();
			_proxy = _shapeBuilder.CurrentShapeElement;
			FrameworkElement item = _designer.TryGetVisualForModel(_proxy);
			List<UIElement> list = new List<UIElement>();
			list.Add((UIElement)(object)item);
			_shapeBuilder.ShapeFinished();
			((FrameworkElement)(object)this).SetForceCursor(force: false);
			_tool.PlacementHelperToolFinished(list);
			_shapeBuilder = null;
		}
	}

	private void CancelShape()
	{
		if (_shapeBuilder != null && _shapeBuilder.CancelShape())
		{
			ClearHelperTextBlocks();
			_shapeBuilder = null;
		}
		((FrameworkElement)(object)this).SetForceCursor(force: false);
		_tool.PlacementHelperToolCanceled();
	}

	private void OnNextSegment(object sender, ExecutedRoutedEventArgs args)
	{
		_shapeBuilder.ContinueShape();
	}

	private void OnMouseDoubleClick(object sender, MouseEventArgs e)
	{
		ProcessMouseDoubleClick();
	}

	internal void ProcessMouseDoubleClick()
	{
		EndShape();
	}

	private void ClearHelperTextBlocks()
	{
		_helperTextVisible = false;
		if (_shapeBuilderText != null)
		{
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
			adornerLayer.Remove(_shapeBuilderText);
		}
	}

	private void UpdatePositionHelperText(Point p)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (_shapeBuilderText != null)
		{
			double x = p.X;
			Point initialPoint = _shapeBuilder.InitialPoint;
			int num = (int)(x - initialPoint.X);
			double y = p.Y;
			Point initialPoint2 = _shapeBuilder.InitialPoint;
			int num2 = (int)(y - initialPoint2.Y);
			string posnHelperText = "(" + num + "," + num2 + ")";
			_shapeBuilderText.UpdatePosnHelper(posnHelperText);
		}
	}

	private void SetupBuildHelperTextBlocks(Point p)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (!_helperTextVisible && _shapeBuilder != null)
		{
			_helperTextVisible = true;
			string helperText = _shapeBuilder.GetHelperText();
			string posnHelperText = "(0, 0)";
			_shapeBuilderText = new ShapeBuilderHelperTextAdorner((UIElement)(object)this, helperText, posnHelperText, _shapeBuilder.Panel);
			_shapeBuilderText.HelperTextPosition = p;
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
			adornerLayer.Add(_shapeBuilderText);
		}
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
		_designer = designer;
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
	}

	public void CancelPendingOperations()
	{
	}

	public void Cancel()
	{
		CancelShape();
	}

}
