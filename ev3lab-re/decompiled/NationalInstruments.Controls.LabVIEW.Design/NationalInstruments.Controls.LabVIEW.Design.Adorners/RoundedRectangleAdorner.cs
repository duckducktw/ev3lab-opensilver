using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class RoundedRectangleAdorner : Adorner, IDesignerToolAdorner
{
	private static double _adornerWidth = 10.0;

	private static double _adornerHeight = 10.0;

	private AdornerManager _adornerManager;

	private List<Point> _points;

	private static Color _strokeColor = Color.FromArgb(byte.MaxValue, (byte)173, (byte)173, (byte)173);

	private static LinearGradientBrush _fillBrush;

	private static Brush _strokeBrush;

	private double _cornerOffset = 10.0;

	private XamlElement _modelElement;

	private IActiveTransaction _currentTransaction;

	private Point _currentPosition;

	private bool _valueChanging;

	public static readonly DependencyProperty BoundRadiusXProperty = DependencyProperty.Register("BoundRadiusX", typeof(double), typeof(RoundedRectangleAdorner), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnBoundRadiusXChanged));

	public static readonly DependencyProperty BoundRadiusYProperty = DependencyProperty.Register("BoundRadiusYProperty", typeof(double), typeof(RoundedRectangleAdorner), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnBoundRadiusYPropertyChanged));

	internal VisualCollection Thumbs { get; set; }

	protected override int VisualChildrenCount => Thumbs.Count;

	public double BoundRadiusX
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BoundRadiusXProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BoundRadiusXProperty, (object)value);
		}
	}

	public double BoundRadiusY
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BoundRadiusYProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BoundRadiusYProperty, (object)value);
		}
	}

	public RoundedRectangleAdorner(Rectangle adornedElement)
		: base((UIElement)(object)adornedElement)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		adornedElement.VerifyArgumentIsNotNull<Rectangle>("adornedElement");
		Rect elementRect = DesignerNodeHelpers.GetElementRect((UIElement)(object)adornedElement);
		_points = new List<Point>();
		InitializeCornerOffset(elementRect);
		BindToRadii(adornedElement);
		_strokeBrush = (Brush)new SolidColorBrush(_strokeColor);
		GradientStopCollection val = new GradientStopCollection();
		GradientStop val2 = new GradientStop();
		val2.Color = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		val2.Offset = 0.076;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val2);
		GradientStop val3 = new GradientStop();
		val3.Color = Color.FromArgb(byte.MaxValue, (byte)171, (byte)171, (byte)171);
		val3.Offset = 0.594;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val3);
		GradientStop val4 = new GradientStop();
		val4.Color = Color.FromArgb(byte.MaxValue, (byte)233, (byte)243, (byte)245);
		val4.Offset = 1.0;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val4);
		_fillBrush = new LinearGradientBrush();
		((GradientBrush)_fillBrush).GradientStops = val;
		_fillBrush.EndPoint = new Point(0.5, 1.0);
		_fillBrush.StartPoint = new Point(0.5, 0.0);
		CreateThumbs();
		_modelElement = DesignerNodeProperties.GetLocalModelElement((DependencyObject)(object)adornedElement) as XamlElement;
	}

	private void BindToRadii(Rectangle adornedElement)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		Binding val = new Binding("RadiusX");
		val.Source = adornedElement;
		((FrameworkElement)this).SetBinding(BoundRadiusXProperty, val);
		val = new Binding("RadiusY");
		val.Source = adornedElement;
		((FrameworkElement)this).SetBinding(BoundRadiusYProperty, val);
	}

	private void InitializeCornerOffset(Rect elementRect)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		_cornerOffset = elementRect.Width / 10.0;
		if (_cornerOffset > 10.0)
		{
			_cornerOffset = 10.0;
		}
		double num = elementRect.Width / 2.0;
		double num2 = elementRect.Height / 2.0;
		if (_points != null)
		{
			_points.Clear();
			Point item = default;
			if (num != 0.0)
			{
				item.X = num - (num - _cornerOffset) * (num - BoundRadiusX) / num;
			}
			else
			{
				item.X = 0.0;
			}
			if (num2 != 0.0)
			{
				item.Y = num2 - (num2 - _cornerOffset) * (num2 - BoundRadiusY) / num2;
			}
			else
			{
				item.Y = 0.0;
			}
			_points.Add(item);
		}
	}

	private void CreateThumbs()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		Thumbs = new VisualCollection((UIElement)(object)this);
		foreach (Point point in _points)
		{
			_ = point;
			Thumbs.Add((UIElement)(object)BuildAdornerCorner(Cursors.Hand));
		}
		foreach (MoveThumb thumb in Thumbs)
		{
			thumb.DragDelta += DragDelta;
			thumb.DragStarted += DragStarted;
			thumb.DragCompleted += DragCompleted;
		}
	}

	private static MoveThumb BuildAdornerCorner(System.Windows.Input.Cursor customizedCursor)
	{
		customizedCursor.VerifyArgumentIsNotNull<System.Windows.Input.Cursor>("customizedCursor");
		MoveThumb moveThumb = new MoveThumb();
		((FrameworkElement)moveThumb).Cursor = customizedCursor;
		double height = (((FrameworkElement)moveThumb).Width = 10.0);
		((FrameworkElement)moveThumb).Height = height;
		moveThumb.HardSelected = true;
		moveThumb.Fill = (Brush)(object)_fillBrush;
		moveThumb.Stroke = _strokeBrush;
		return moveThumb;
	}

	private void UpdateThumbs()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Canvas.GetLeft((UIElement)(object)this);
		Canvas.GetTop((UIElement)(object)this);
		for (int i = 0; i < _points.Count; i++)
		{
			UIElement val = Thumbs[i];
			Point val2 = _points[i];
			Canvas.SetLeft(val, val2.X - _adornerWidth / 2.0);
			UIElement val3 = Thumbs[i];
			Point val4 = _points[i];
			Canvas.SetTop(val3, val4.Y - _adornerHeight / 2.0);
		}
	}

	private void DragStarted(object sender, DragStartedEventArgs e)
	{
		HandleDragStarted(sender as MoveThumb);
	}

	internal void HandleDragStarted(MoveThumb thumb)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		_adornerManager.HideAllAdorners(this, this);
		((FrameworkElement)(object)this).InvalidateVisual();
		((UIElement)thumb).CaptureMouse();
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		UIPosition position = new UIPosition((FrameworkElement)(object)parentPanel);
		_currentPosition = position.GetAsModelPosition((FrameworkElement)(object)parentPanel);
		if (_modelElement != null)
		{
			_currentTransaction = _modelElement.TransactionManager.BeginTransaction("Change roundedness", TransactionPurpose.User);
		}
	}

	private void DragCompleted(object sender, DragCompletedEventArgs e)
	{
		HandleDragCompleted(sender as MoveThumb);
	}

	internal void HandleDragCompleted(MoveThumb thumb)
	{
		_adornerManager.RestoreHiddenAdorners(this);
		((FrameworkElement)(object)this).InvalidateVisual();
		((UIElement)thumb).ReleaseMouseCapture();
		if (_modelElement != null)
		{
			_currentTransaction.Commit();
		}
	}

	private void DragDelta(object sender, DragDeltaEventArgs args)
	{
		HandleDragDelta(sender as MoveThumb);
	}

	internal void HandleDragDelta(MoveThumb thumb)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		if (!(AdornedElement is FrameworkElement) || thumb == null)
		{
			return;
		}
		for (int i = 0; i < Thumbs.Count; i++)
		{
			if (!((object)thumb).Equals((object?)Thumbs[i]))
			{
				continue;
			}
			UIElement adornedElement = AdornedElement;
			Rectangle val = (Rectangle)(object)((adornedElement is Rectangle) ? adornedElement : null);
			UIPosition position = new UIPosition((FrameworkElement)(object)val);
			Point asModelPosition = position.GetAsModelPosition((FrameworkElement)(object)val);
			if (!(asModelPosition.X < 0.0) && !(asModelPosition.Y < 0.0) && !(asModelPosition.X > ((FrameworkElement)val).Width / 2.0) && !(asModelPosition.Y > ((FrameworkElement)val).Height / 2.0))
			{
				Point value = default;
				Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
				UIPosition position2 = new UIPosition((FrameworkElement)(object)parentPanel);
				Point asModelPosition2 = position2.GetAsModelPosition((FrameworkElement)(object)parentPanel);
				DesignerNodeHelpers.GetElementRect((UIElement)(FrameworkElement)AdornedElement);
				Point val2 = _points[i];
				value.X = val2.X + asModelPosition2.X - _currentPosition.X;
				Point val3 = _points[i];
				value.Y = val3.Y + asModelPosition2.Y - _currentPosition.Y;
				_currentPosition = asModelPosition2;
				if (value.X > ((FrameworkElement)val).Width / 2.0)
				{
					value.X = ((FrameworkElement)val).Width / 2.0;
				}
				else if (value.X < _cornerOffset)
				{
					value.X = _cornerOffset;
				}
				if (value.Y > ((FrameworkElement)val).Height / 2.0)
				{
					value.Y = ((FrameworkElement)val).Height / 2.0;
				}
				else if (value.Y < _cornerOffset)
				{
					value.Y = _cornerOffset;
				}
				double num = ((FrameworkElement)val).ActualWidth / 2.0;
				double num2 = ((FrameworkElement)val).ActualHeight / 2.0;
				double num3 = num * (1.0 - (num - value.X) / (num - _cornerOffset));
				double num4 = num2 * (1.0 - (num2 - value.Y) / (num2 - _cornerOffset));
				if (_modelElement != null)
				{
					_valueChanging = true;
					_modelElement.SetValueProperty(new PropertyIdentifier("RadiusX"), num3);
					_modelElement.SetValueProperty(new PropertyIdentifier("RadiusY"), num4);
					_valueChanging = false;
				}
				else
				{
					val.RadiusX = num3;
					val.RadiusY = num4;
				}
				_points[i] = value;
				UpdateThumbs();
				((FrameworkElement)(object)this).InvalidateVisual();
			}
			break;
		}
	}

	protected override UIElement GetVisualChild(int index)
	{
		if (index >= 0 && index < VisualChildrenCount)
		{
			return Thumbs[index];
		}
		return null;
	}

	public void Initialize(IDesignerTool tool)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		tool.VerifyArgumentIsNotNull("tool");
		_adornerManager = DesignerEditControl.GetDesigner((DependencyObject)tool).AdornerManager;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		Rect visualRect = UIHelpers.GetVisualRect(AdornedElement, (FrameworkElement)(object)this);
		InitializeCornerOffset(DesignerNodeHelpers.GetElementRect((UIElement)(FrameworkElement)AdornedElement));
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		_ = (Rectangle)AdornedElement;
		for (int i = 0; i < _points.Count; i++)
		{
			Point val = _points[i];
			val = adornerTransform.Transform(val);
			if (val.X > visualRect.Left + visualRect.Width / 2.0)
			{
				val.X = visualRect.Left + visualRect.Width / 2.0;
			}
			if (val.Y > visualRect.Top + visualRect.Height / 2.0)
			{
				val.Y = visualRect.Top + visualRect.Height / 2.0;
			}
			Rect val2 = new Rect(val.X - _adornerWidth / 2.0, val.Y - _adornerHeight / 2.0, _adornerWidth, _adornerHeight);
			((UIElement)(Thumbs[i] as MoveThumb)).Arrange(val2);
		}
		return finalSize;
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	private static void OnBoundRadiusXChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		RoundedRectangleAdorner roundedRectangleAdorner = (RoundedRectangleAdorner)sender;
		roundedRectangleAdorner.UpdatePosition();
	}

	private static void OnBoundRadiusYPropertyChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		RoundedRectangleAdorner roundedRectangleAdorner = (RoundedRectangleAdorner)sender;
		roundedRectangleAdorner.UpdatePosition();
	}

	public void UpdatePosition()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (!_valueChanging)
		{
			Rect elementRect = DesignerNodeHelpers.GetElementRect((UIElement)(FrameworkElement)AdornedElement);
			double num = elementRect.Width / 2.0;
			double num2 = elementRect.Height / 2.0;
			Point value = default;
			value.X = num - (num - _cornerOffset) * (num - BoundRadiusX) / num;
			value.Y = num2 - (num2 - _cornerOffset) * (num2 - BoundRadiusY) / num2;
			_points[0] = value;
			if (Thumbs != null && Thumbs.Count > 0)
			{
				UpdateThumbs();
				((FrameworkElement)(object)this).InvalidateVisual();
			}
		}
	}

	static RoundedRectangleAdorner()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
	}
}
