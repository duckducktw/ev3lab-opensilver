using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class UIElementGridAdorner : Adorner, IDesignerToolAdorner, IWeakEventListener
{
	private enum DirectionIndex
	{
		North,
		South,
		East,
		West
	}

	private const string HorizontalMarginStyleKey = "HorizontalMarginAdornerStyle";

	private const string VerticalMarginStyleKey = "VerticalMarginAdornerStyle";

	private const string AlignmentToggleStyleKey = "AlignmentToggleStyle";

	private const string MarginLabelStyleKey = "MarginLabelStyle";

	private static readonly PropertyIdentifier _marginIdentifier = new PropertyIdentifier("Margin");

	private static readonly PropertyIdentifier _gridRowIdentifier = new PropertyIdentifier("Row", typeof(Grid));

	private static readonly PropertyIdentifier _gridColumnIdentifier = new PropertyIdentifier("Column", typeof(Grid));

	private static readonly PropertyIdentifier _gridRowSpanIdentifier = new PropertyIdentifier("RowSpan", typeof(Grid));

	private static readonly PropertyIdentifier _gridColumnSpanIdentifier = new PropertyIdentifier("ColumnSpan", typeof(Grid));

	private static readonly PropertyIdentifier _horizontalAlignmentIdentifier = new PropertyIdentifier("HorizontalAlignment");

	private static readonly PropertyIdentifier _verticalAlignmentIdentifier = new PropertyIdentifier("VerticalAlignment");

	private readonly Dictionary<DirectionIndex, MarginAdornerUI> _marginAdorners = new Dictionary<DirectionIndex, MarginAdornerUI>();

	private readonly UIElementGridAdornerResources _resources = new UIElementGridAdornerResources();

	private readonly Dictionary<DirectionIndex, ContentControl> _marginLabelHolders = new Dictionary<DirectionIndex, ContentControl>();

	private readonly Dictionary<DirectionIndex, Rect> _marginAdornerBounds = new Dictionary<DirectionIndex, Rect>();

	private GridLineOverlay _gridLines;

	private FrameworkElement _adornedElement;

	private UIElementModel _adornedModel;

	private readonly VisualCollection _visualCollection;

	private readonly Grid _gridParent;

	private Rectangle _gridAlignedBB;

	protected override int VisualChildrenCount => _visualCollection.Count;

	private GeneralTransform AdornerTransform => DesignerNodeHelpers.GetAdornerTransform((Adorner)this, (UIElement)(object)_gridParent);

	private Rect VisualRect
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return DesignerNodeHelpers.GetElementRect((UIElement)(object)_adornedElement);
		}
	}

	private Rect CellRect
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return LayoutInformation.GetLayoutSlot(_adornedElement);
		}
	}

	private double XScale => this.GetXScale((UIElement)(object)_gridParent);

	private double YScale => this.GetYScale((UIElement)(object)_gridParent);

	public UIElementGridAdorner(FrameworkElement adornedElement)
		: base((UIElement)(object)adornedElement)
	{
		_visualCollection = new VisualCollection((UIElement)(object)this);
		_adornedElement = adornedElement;
		_adornedModel = (UIElementModel)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)adornedElement);
		PropertyChangedEventManager.AddListener(_adornedModel, this, string.Empty);
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)adornedElement);
		_gridParent = (Grid)(object)((parentPanel is Grid) ? parentPanel : null);
		_gridParent.VerifyValueIsNotNull<Grid>("_gridParent");
		CreateGridAlignedBB();
		CreateGridLines();
		CreateUIElements(DirectionIndex.North);
		CreateUIElements(DirectionIndex.South);
		CreateUIElements(DirectionIndex.East);
		CreateUIElements(DirectionIndex.West);
		UpdateAdornerState();
	}

	private void CreateGridAlignedBB()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Rectangle val = new Rectangle();
		((Shape)val).Stroke = (Brush)(object)Brushes.Black;
		((Shape)val).StrokeThickness = 1.0;
		_gridAlignedBB = val;
		_visualCollection.Add((UIElement)(object)_gridAlignedBB);
	}

	private void CreateUIElements(DirectionIndex index)
	{
		CreateMarginAdorner(index);
		CreateMarginLabel(index);
	}

	private void CreateMarginLabel(DirectionIndex index)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		ContentControl val = new ContentControl();
		((UIElement)val).RenderTransformOrigin = new Point(0.5, 0.5);
		((UIElement)val).IsHitTestVisible = false;
		ContentControl val2 = new ContentControl();
		object obj = ((ResourceDictionary)_resources)[(object)"MarginLabelStyle"];
		((FrameworkElement)val2).Style = (Style)((obj is Style) ? obj : null);
		((UIElement)val2).RenderTransformOrigin = new Point(0.5, 0.5);
		if (IsVerticalDirection(index))
		{
			RotateTransform val3 = new RotateTransform();
			val3.Angle = 90.0;
			((UIElement)val2).RenderTransform = (Transform)(object)val3;
		}
		val.Content = val2;
		_visualCollection.Add((UIElement)(object)val);
		_marginLabelHolders.Add(index, val);
	}

	private void CreateGridLines()
	{
		_gridLines = new GridLineOverlay(_gridParent);
		_visualCollection.Add((UIElement)(object)_gridLines);
	}

	private void CreateMarginAdorner(DirectionIndex index)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		MarginAdornerUI marginAdornerUI = new MarginAdornerUI();
		string text = ((index != DirectionIndex.North && index != DirectionIndex.South) ? "HorizontalMarginAdornerStyle" : "VerticalMarginAdornerStyle");
		object obj = ((ResourceDictionary)_resources)[(object)text];
		((FrameworkElement)marginAdornerUI).Style = (Style)((obj is Style) ? obj : null);
		((UIElement)marginAdornerUI).MouseLeftButtonDown += OnAlignmentToggleClick;
		if (IsVerticalDirection(index))
		{
			((UIElement)marginAdornerUI).RenderTransformOrigin = new Point(0.5, 0.0);
		}
		else
		{
			((UIElement)marginAdornerUI).RenderTransformOrigin = new Point(0.0, 0.5);
		}
		_visualCollection.Add((UIElement)(object)marginAdornerUI);
		_marginAdorners.Add(index, marginAdornerUI);
	}

	private void HandleVerticalToggle(DirectionIndex index)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected I4, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Invalid comparison between Unknown and I4
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		VerticalAlignment val = (VerticalAlignment)_adornedModel.GetValueProperty(_verticalAlignmentIdentifier);
		VerticalAlignment val3;
		switch (index)
		{
		case DirectionIndex.North:
		{
			VerticalAlignment val4 = val;
			val3 = ((int)val4) switch
			{
				1 => (VerticalAlignment)0, 
				2 => (VerticalAlignment)3, 
				0 => (VerticalAlignment)1, 
				3 => (VerticalAlignment)2, 
				_ => throw new NotSupportedException(), 
			};
			break;
		}
		case DirectionIndex.South:
		{
			VerticalAlignment val2 = val;
			val3 = ((int)val2) switch
			{
				1 => (VerticalAlignment)2, 
				2 => (VerticalAlignment)1, 
				0 => (VerticalAlignment)3, 
				3 => (VerticalAlignment)0, 
				_ => throw new NotSupportedException(), 
			};
			break;
		}
		default:
			throw new NotSupportedException();
		}
		Rect bounds = default;
		if ((int)val3 != 1)
		{
			bounds = _adornedModel.Bounds;
		}
		using IActiveTransaction activeTransaction = _adornedModel.TransactionManager.BeginTransaction("Setting alignment", TransactionPurpose.User);
		_adornedModel.SetValueProperty(_verticalAlignmentIdentifier, val3);
		if ((int)val3 == 3)
		{
			_adornedModel.SetValueProperty(PropertyIdentifier.Height, double.NaN);
		}
		if ((int)val3 != 1)
		{
			_adornedModel.Bounds = bounds;
		}
		else
		{
			Thickness val5 = (Thickness)_adornedModel.GetValueProperty(_marginIdentifier);
			double top = (val5.Bottom = 0.0);
			val5.Top = top;
			_adornedModel.SetValueProperty(_marginIdentifier, val5);
		}
		activeTransaction.Commit();
	}

	private void HandleHorizontalToggle(DirectionIndex index)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected I4, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected I4, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Invalid comparison between Unknown and I4
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		HorizontalAlignment val = (HorizontalAlignment)_adornedModel.GetValueProperty(_horizontalAlignmentIdentifier);
		HorizontalAlignment val3;
		switch (index)
		{
		case DirectionIndex.East:
		{
			HorizontalAlignment val4 = val;
			val3 = ((int)val4) switch
			{
				1 => (HorizontalAlignment)2, 
				0 => (HorizontalAlignment)3, 
				2 => (HorizontalAlignment)1, 
				3 => (HorizontalAlignment)0, 
				_ => throw new NotSupportedException(), 
			};
			break;
		}
		case DirectionIndex.West:
		{
			HorizontalAlignment val2 = val;
			val3 = ((int)val2) switch
			{
				1 => (HorizontalAlignment)0, 
				0 => (HorizontalAlignment)1, 
				2 => (HorizontalAlignment)3, 
				3 => (HorizontalAlignment)2, 
				_ => throw new NotSupportedException(), 
			};
			break;
		}
		default:
			throw new NotSupportedException();
		}
		Rect bounds = default;
		if ((int)val3 != 1)
		{
			bounds = _adornedModel.Bounds;
		}
		using IActiveTransaction activeTransaction = _adornedModel.TransactionManager.BeginTransaction("Setting alignment", TransactionPurpose.User);
		_adornedModel.SetValueProperty(_horizontalAlignmentIdentifier, val3);
		if ((int)val3 == 3)
		{
			_adornedModel.SetValueProperty(PropertyIdentifier.Width, double.NaN);
		}
		if ((int)val3 != 1)
		{
			_adornedModel.Bounds = bounds;
		}
		else
		{
			Thickness val5 = (Thickness)_adornedModel.GetValueProperty(_marginIdentifier);
			double left = (val5.Right = 0.0);
			val5.Left = left;
			_adornedModel.SetValueProperty(_marginIdentifier, val5);
		}
		activeTransaction.Commit();
	}

	private void OnAlignmentToggleClick(object sender, RoutedEventArgs e)
	{
		DirectionIndex key = _marginAdorners.First((KeyValuePair<DirectionIndex, MarginAdornerUI> kvp) => object.ReferenceEquals(kvp.Value, sender)).Key;
		switch (key)
		{
		case DirectionIndex.North:
		case DirectionIndex.South:
			HandleVerticalToggle(key);
			break;
		case DirectionIndex.East:
		case DirectionIndex.West:
			HandleHorizontalToggle(key);
			break;
		}
	}

	private void UpdateHorizontalAdornerState()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		HorizontalAlignment val = (HorizontalAlignment)_adornedModel.GetValueProperty(_horizontalAlignmentIdentifier);
		_marginAdorners[DirectionIndex.West].Active = (int)val == 3 || (int)val == 0;
		_marginAdorners[DirectionIndex.East].Active = (int)val == 3 || (int)val == 2;
	}

	private void UpdateVerticalAdornerState()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		VerticalAlignment val = (VerticalAlignment)_adornedModel.GetValueProperty(_verticalAlignmentIdentifier);
		_marginAdorners[DirectionIndex.North].Active = (int)val == 3 || (int)val == 0;
		_marginAdorners[DirectionIndex.South].Active = (int)val == 3 || (int)val == 2;
	}

	private void UpdateAdornerState()
	{
		UpdateHorizontalAdornerState();
		UpdateVerticalAdornerState();
	}

	private void SetMarginLabelContent(DirectionIndex index, object content)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		((ContentControl)_marginLabelHolders[index].Content).Content = content;
	}

	private double GetMarginGap(DirectionIndex index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		switch (index)
		{
		case DirectionIndex.North:
		{
			Rect cellRect4 = CellRect;
			double top = cellRect4.Top;
			Rect visualRect4 = VisualRect;
			return top - visualRect4.Top;
		}
		case DirectionIndex.South:
		{
			Rect cellRect3 = CellRect;
			double bottom = cellRect3.Bottom;
			Rect visualRect3 = VisualRect;
			return bottom - visualRect3.Bottom;
		}
		case DirectionIndex.East:
		{
			Rect cellRect2 = CellRect;
			double right = cellRect2.Right;
			Rect visualRect2 = VisualRect;
			return right - visualRect2.Right;
		}
		case DirectionIndex.West:
		{
			Rect cellRect = CellRect;
			double left = cellRect.Left;
			Rect visualRect = VisualRect;
			return left - visualRect.Left;
		}
		default:
			throw new NotSupportedException();
		}
	}

	private void ArrangeMarginAdorner(DirectionIndex index)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val = (FrameworkElement)(object)_marginAdorners[index];
		Point marginAdornerGridPosition = GetMarginAdornerGridPosition(index);
		marginAdornerGridPosition = AdornerTransform.Transform(marginAdornerGridPosition);
		double marginGap = GetMarginGap(index);
		Size marginAdornerArrangeSize = GetMarginAdornerArrangeSize(index);
		TransformGroup val2 = new TransformGroup();
		if (marginGap > 0.0)
		{
			ScaleTransform val3 = new ScaleTransform();
			if (IsVerticalDirection(index))
			{
				val3.CenterY = marginAdornerArrangeSize.Height / 2.0;
				val3.ScaleY = -1.0;
			}
			else
			{
				val3.CenterX = marginAdornerArrangeSize.Width / 2.0;
				val3.ScaleX = -1.0;
			}
			((PresentationFrameworkCollection<Transform>)(object)val2.Children).Add((Transform)(object)val3);
		}
		Matrix orientation = this.GetOrientation((UIElement)(object)_gridParent);
		MatrixTransform val4 = new MatrixTransform();
		val4.Matrix = orientation;
		((PresentationFrameworkCollection<Transform>)(object)val2.Children).Add((Transform)(object)val4);
		TranslateTransform val5 = new TranslateTransform();
		if (IsVerticalDirection(index))
		{
			val5.X = (0.0 - marginAdornerArrangeSize.Width) / 2.0;
		}
		else
		{
			val5.Y = (0.0 - marginAdornerArrangeSize.Height) / 2.0;
		}
		((PresentationFrameworkCollection<Transform>)(object)val2.Children).Add((Transform)(object)val5);
		((UIElement)val).RenderTransform = (Transform)(object)val2;
		((UIElement)val).Arrange(new Rect(marginAdornerGridPosition, marginAdornerArrangeSize));
	}

	private Size GetMarginAdornerArrangeSize(DirectionIndex index)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val = (FrameworkElement)(object)_marginAdorners[index];
		double marginGap = GetMarginGap(index);
		Size desiredSize = ((UIElement)val).DesiredSize;
		double width = desiredSize.Width;
		Size desiredSize2 = ((UIElement)val).DesiredSize;
		Size result = new Size(width, desiredSize2.Height);
		if (IsVerticalDirection(index))
		{
			result.Height = Math.Abs(marginGap) * YScale;
		}
		else
		{
			result.Width = Math.Abs(marginGap) * XScale;
		}
		return result;
	}

	private Size GetMarginAdornerMeasureSize(DirectionIndex index)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		double marginGap = GetMarginGap(index);
		Size result = new Size(double.PositiveInfinity, double.PositiveInfinity);
		if (IsVerticalDirection(index))
		{
			result.Height = YScale * Math.Abs(marginGap);
		}
		else
		{
			result.Width = XScale * Math.Abs(marginGap);
		}
		return result;
	}

	private Point GetMarginAdornerGridPosition(DirectionIndex index)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		_ = _marginAdorners[index];
		double num;
		double num2;
		switch (index)
		{
		case DirectionIndex.North:
		{
			Rect cellRect4 = CellRect;
			double top = cellRect4.Top;
			Rect visualRect4 = VisualRect;
			num = Math.Min(top, visualRect4.Top);
			Point val4 = RectCentroid(VisualRect);
			num2 = val4.X;
			break;
		}
		case DirectionIndex.South:
		{
			Rect visualRect3 = VisualRect;
			double bottom = visualRect3.Bottom;
			Rect cellRect3 = CellRect;
			num = Math.Min(bottom, cellRect3.Bottom);
			Point val3 = RectCentroid(VisualRect);
			num2 = val3.X;
			break;
		}
		case DirectionIndex.East:
		{
			Point val2 = RectCentroid(VisualRect);
			num = val2.Y;
			Rect cellRect2 = CellRect;
			double right = cellRect2.Right;
			Rect visualRect2 = VisualRect;
			num2 = Math.Min(right, visualRect2.Right);
			break;
		}
		case DirectionIndex.West:
		{
			Point val = RectCentroid(VisualRect);
			num = val.Y;
			Rect cellRect = CellRect;
			double left = cellRect.Left;
			Rect visualRect = VisualRect;
			num2 = Math.Min(left, visualRect.Left);
			break;
		}
		default:
			throw new NotSupportedException();
		}
		return new Point(num2, num);
	}

	private Point GetMarginAdornerPosition(DirectionIndex index, Rect visualRect, Rect cellRect)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val = (FrameworkElement)(object)_marginAdorners[index];
		double num;
		double num2;
		switch (index)
		{
		case DirectionIndex.North:
		{
			num = Math.Min(cellRect.Top, visualRect.Top);
			double left2 = visualRect.Left;
			double width2 = visualRect.Width;
			Size desiredSize4 = ((UIElement)val).DesiredSize;
			num2 = left2 + (width2 - desiredSize4.Width) / 2.0;
			break;
		}
		case DirectionIndex.South:
		{
			num = Math.Min(visualRect.Bottom, cellRect.Bottom);
			double left = visualRect.Left;
			double width = visualRect.Width;
			Size desiredSize3 = ((UIElement)val).DesiredSize;
			num2 = left + (width - desiredSize3.Width) / 2.0;
			break;
		}
		case DirectionIndex.East:
		{
			double top2 = visualRect.Top;
			double height2 = visualRect.Height;
			Size desiredSize2 = ((UIElement)val).DesiredSize;
			num = top2 + (height2 - desiredSize2.Height) / 2.0;
			num2 = Math.Min(cellRect.Right, visualRect.Right);
			break;
		}
		case DirectionIndex.West:
		{
			double top = visualRect.Top;
			double height = visualRect.Height;
			Size desiredSize = ((UIElement)val).DesiredSize;
			num = top + (height - desiredSize.Height) / 2.0;
			num2 = Math.Min(cellRect.Left, visualRect.Left);
			break;
		}
		default:
			throw new NotSupportedException();
		}
		return new Point(num2, num);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "HorizontalAlignment")
			{
				UpdateHorizontalAdornerState();
			}
			else if (e2.PropertyName == "VerticalAlignment")
			{
				UpdateVerticalAdornerState();
			}
			else if (e2.PropertyName == "Margin")
			{
				((UIElement)this).InvalidateMeasure();
			}
			else if (e2.PropertyName == "Grid.Column" || e2.PropertyName == "Grid.ColumnSpan")
			{
				((UIElement)this).InvalidateMeasure();
			}
			else if (e2.PropertyName == "Grid.Row" || e2.PropertyName == "Grid.RowSpan")
			{
				((UIElement)this).InvalidateMeasure();
			}
		}
		return false;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<DirectionIndex, MarginAdornerUI> marginAdorner in _marginAdorners)
		{
			ArrangeMarginAdorner(marginAdorner.Key);
			ArrangeMarginLabel(marginAdorner.Key);
		}
		ArrangeGridAlignedBB();
		ArrangeGridLines();
		return finalSize;
	}

	private void ArrangeGridLines()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Point val = default;
		val = AdornerTransform.Transform(val);
		Matrix orientation = this.GetOrientation((UIElement)(object)_gridParent);
		MatrixTransform val2 = new MatrixTransform();
		val2.Matrix = orientation;
		((UIElement)_gridLines).RenderTransform = (Transform)(object)val2;
		Rect val3 = new Rect(val.X, val.Y, ((FrameworkElement)_gridParent).ActualWidth * XScale, ((FrameworkElement)_gridParent).ActualHeight * YScale);
		((UIElement)_gridLines).Arrange(val3);
	}

	private void ArrangeGridAlignedBB()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Point val = AdornerTransform.Transform(VisualRect.TopLeft());
		new TransformGroup();
		Matrix orientation = this.GetOrientation((UIElement)(object)_gridParent);
		MatrixTransform val2 = new MatrixTransform();
		val2.Matrix = orientation;
		((UIElement)_gridAlignedBB).RenderTransform = (Transform)(object)val2;
		Rectangle gridAlignedBB = _gridAlignedBB;
		double x = val.X;
		double y = val.Y;
		Rect visualRect = VisualRect;
		double num = visualRect.Width * XScale;
		Rect visualRect2 = VisualRect;
		((UIElement)gridAlignedBB).Arrange(new Rect(x, y, num, visualRect2.Height * YScale));
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualCollection[index];
	}

	public void Initialize(IDesignerTool tool)
	{
		tool.VerifyArgumentIsNotNull("tool");
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	private Point RectCentroid(Rect r)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		double num = (r.Left + r.Right) / 2.0;
		double num2 = (r.Top + r.Bottom) / 2.0;
		return new Point(num, num2);
	}

	private Rect CenterRectInRect(Rect a, Rect b)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		double num = b.Top + (b.Height - a.Height) / 2.0;
		double num2 = b.Left + (b.Width - a.Width) / 2.0;
		return new Rect(num2, num, a.Width, a.Height);
	}

	private void ArrangeMarginLabel(DirectionIndex index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Point marginLabelGridPosition = GetMarginLabelGridPosition(index);
		Point val = AdornerTransform.Transform(marginLabelGridPosition);
		Transform marginLabelOffset = GetMarginLabelOffset(index);
		MatrixTransform val2 = new MatrixTransform();
		val2.Matrix = this.GetOrientation((UIElement)(object)_gridParent);
		TransformGroup val3 = new TransformGroup();
		((PresentationFrameworkCollection<Transform>)(object)val3.Children).Add((Transform)(object)val2);
		((PresentationFrameworkCollection<Transform>)(object)val3.Children).Add(marginLabelOffset);
		FrameworkElement val4 = (FrameworkElement)(object)_marginLabelHolders[index];
		((UIElement)val4).RenderTransform = (Transform)(object)val3;
		((UIElement)val4).Arrange(new Rect(val, ((UIElement)val4).DesiredSize));
	}

	private Transform GetMarginLabelOffset(DirectionIndex index)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		ContentControl val = _marginLabelHolders[index];
		double marginGap = GetMarginGap(index);
		double y;
		double x;
		switch (index)
		{
		case DirectionIndex.North:
		case DirectionIndex.South:
		{
			double num2 = Math.Abs(marginGap) * YScale;
			Size desiredSize5 = ((UIElement)val).DesiredSize;
			if (num2 >= desiredSize5.Width * 3.0)
			{
				Size desiredSize6 = ((UIElement)val).DesiredSize;
				y = (0.0 - desiredSize6.Width) / 2.0;
			}
			else if (marginGap < 0.0)
			{
				double fontSize = ((Control)val).FontSize;
				Size desiredSize7 = ((UIElement)val).DesiredSize;
				y = 0.0 - (fontSize + desiredSize7.Width);
			}
			else
			{
				y = ((Control)val).FontSize;
			}
			Size desiredSize8 = ((UIElement)val).DesiredSize;
			x = (0.0 - desiredSize8.Width) / 2.0;
			break;
		}
		case DirectionIndex.East:
		case DirectionIndex.West:
		{
			double num = Math.Abs(marginGap) * XScale;
			Size desiredSize = ((UIElement)val).DesiredSize;
			if (num >= desiredSize.Width * 3.0)
			{
				Size desiredSize2 = ((UIElement)val).DesiredSize;
				x = (0.0 - desiredSize2.Width) / 2.0;
			}
			else if (marginGap < 0.0)
			{
				Size desiredSize3 = ((UIElement)val).DesiredSize;
				x = 0.0 - (desiredSize3.Width + ((Control)val).FontSize);
			}
			else
			{
				x = ((Control)val).FontSize;
			}
			Size desiredSize4 = ((UIElement)val).DesiredSize;
			y = (0.0 - desiredSize4.Height) / 2.0;
			break;
		}
		default:
			throw new NotSupportedException();
		}
		TranslateTransform val2 = new TranslateTransform();
		val2.X = x;
		val2.Y = y;
		return (Transform)(object)val2;
	}

	private Point GetMarginLabelGridPosition(DirectionIndex index)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		ContentControl val = _marginLabelHolders[index];
		double marginGap = GetMarginGap(index);
		double num3;
		double num2;
		switch (index)
		{
		case DirectionIndex.North:
		case DirectionIndex.South:
		{
			double num4 = Math.Abs(marginGap) * YScale;
			Size desiredSize2 = ((UIElement)val).DesiredSize;
			if (num4 >= desiredSize2.Width * 3.0)
			{
				Point marginAdornerGridPosition4 = GetMarginAdornerGridPosition(index);
				num3 = marginAdornerGridPosition4.Y + Math.Abs(marginGap) / 2.0;
			}
			else if (marginGap < 0.0)
			{
				Point marginAdornerGridPosition5 = GetMarginAdornerGridPosition(index);
				num3 = marginAdornerGridPosition5.Y;
			}
			else
			{
				Point marginAdornerGridPosition6 = GetMarginAdornerGridPosition(index);
				num3 = marginAdornerGridPosition6.Y + Math.Abs(marginGap);
			}
			Point val3 = RectCentroid(VisualRect);
			num2 = val3.X;
			break;
		}
		case DirectionIndex.East:
		case DirectionIndex.West:
		{
			double num = Math.Abs(marginGap) * XScale;
			Size desiredSize = ((UIElement)val).DesiredSize;
			if (num >= desiredSize.Width * 3.0)
			{
				Point marginAdornerGridPosition = GetMarginAdornerGridPosition(index);
				num2 = marginAdornerGridPosition.X + Math.Abs(marginGap) / 2.0;
			}
			else if (marginGap < 0.0)
			{
				Point marginAdornerGridPosition2 = GetMarginAdornerGridPosition(index);
				num2 = marginAdornerGridPosition2.X;
			}
			else
			{
				Point marginAdornerGridPosition3 = GetMarginAdornerGridPosition(index);
				num2 = marginAdornerGridPosition3.X + Math.Abs(marginGap);
			}
			Point val2 = RectCentroid(VisualRect);
			num3 = val2.Y;
			break;
		}
		default:
			throw new NotSupportedException();
		}
		return new Point(num2, num3);
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<DirectionIndex, MarginAdornerUI> marginAdorner in _marginAdorners)
		{
			MeasureMarginAdorner(marginAdorner.Key);
		}
		Size val = new Size(double.PositiveInfinity, double.PositiveInfinity);
		foreach (KeyValuePair<DirectionIndex, ContentControl> marginLabelHolder in _marginLabelHolders)
		{
			double marginGap = GetMarginGap(marginLabelHolder.Key);
			SetMarginLabelContent(marginLabelHolder.Key, Math.Abs(marginGap));
			((UIElement)marginLabelHolder.Value).Measure(val);
		}
		Rectangle gridAlignedBB = _gridAlignedBB;
		Rect visualRect = VisualRect;
		double num = visualRect.Width * XScale;
		Rect visualRect2 = VisualRect;
		((UIElement)gridAlignedBB).Measure(new Size(num, visualRect2.Height * YScale));
		((UIElement)_gridLines).Measure(new Size(((FrameworkElement)_gridParent).ActualWidth * XScale, ((FrameworkElement)_gridParent).ActualHeight * YScale));
		return default;
	}

	private bool IsVerticalDirection(DirectionIndex index)
	{
		if (index != DirectionIndex.North)
		{
			return index == DirectionIndex.South;
		}
		return true;
	}

	private void MeasureMarginAdorner(DirectionIndex index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Size marginAdornerMeasureSize = GetMarginAdornerMeasureSize(index);
		FrameworkElement val = (FrameworkElement)(object)_marginAdorners[index];
		((UIElement)val).Measure(marginAdornerMeasureSize);
	}
}
