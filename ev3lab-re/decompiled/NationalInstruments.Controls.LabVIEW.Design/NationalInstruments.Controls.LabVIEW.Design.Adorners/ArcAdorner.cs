using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class ArcAdorner : Adorner, IDesignerToolAdorner, IAsyncTransactionCreator
{
	private static double _adornerWidth = 10.0;

	private static double _adornerHeight = 10.0;

	private static int _numThumbs = 7;

	private double _minArcSize;

	private AdornerManager _adornerManager;

	private Rectangle _selectionRect;

	private Point _mousePos;

	private static Color _fillColor = Color.FromArgb(byte.MaxValue, (byte)183, (byte)220, (byte)229);

	private static Color _strokeColor = Color.FromArgb(byte.MaxValue, (byte)135, (byte)197, (byte)209);

	private UIElementModel _modelElement;

	private static readonly PropertyIdentifier _endPointIdentifier = new PropertyIdentifier("EndPoint");

	private static readonly PropertyIdentifier _startPointIdentifier = new PropertyIdentifier("StartPoint");

	internal VisualCollection Thumbs { get; set; }

	private IActiveTransaction ActiveTransaction { get; set; }

	protected override int VisualChildrenCount => Thumbs.Count;

	public ITransactionManager TransactionManager => _modelElement.TransactionManager;

	public ArcAdorner(FrameworkElement adornedElement)
		: base((UIElement)(object)adornedElement)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		adornedElement.VerifyArgumentIsNotNull<FrameworkElement>("adornedElement");
		_modelElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)adornedElement) as UIElementModel;
		PathGeometry val = (PathGeometry)(adornedElement as LVArc).Data;
		if (val != null)
		{
			PathFigureCollection figures = val.Figures;
			PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
			_ = (ArcSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0];
			_minArcSize = 1.0;
			if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 1)
			{
				((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[1]).Point = new Point(((FrameworkElement)(adornedElement as LVArc)).Width / 2.0, ((FrameworkElement)(adornedElement as LVArc)).Height / 2.0);
			}
		}
		CreateThumbs();
	}

	private void CreateThumbs()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		Thumbs = new VisualCollection((UIElement)(object)this);
		for (int i = 0; i < _numThumbs; i++)
		{
			Thumbs.Add((UIElement)(object)BuildAdornerCorner(Cursors.Hand));
		}
		foreach (MoveThumb thumb in Thumbs)
		{
			thumb.DragDelta += DragDelta;
			thumb.DragStarted += DragStarted;
			thumb.DragCompleted += DragCompleted;
		}
		_selectionRect = new Rectangle();
		Rect visualRect = UIHelpers.GetVisualRect(AdornedElement, (FrameworkElement)(object)DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement));
		((FrameworkElement)_selectionRect).Width = visualRect.Width + 9.0;
		((FrameworkElement)_selectionRect).Height = visualRect.Height + 9.0;
		((Shape)_selectionRect).Stroke = (Brush)new SolidColorBrush(_strokeColor);
		((Shape)_selectionRect).StrokeThickness = 1.0;
		((Shape)_selectionRect).Fill = null;
		((UIElement)_selectionRect).IsHitTestVisible = false;
		Thumbs.Add((UIElement)(object)_selectionRect);
	}

	private static MoveThumb BuildAdornerCorner(System.Windows.Input.Cursor customizedCursor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		customizedCursor.VerifyArgumentIsNotNull<System.Windows.Input.Cursor>("customizedCursor");
		MoveThumb moveThumb = new MoveThumb(_fillColor, _strokeColor);
		((FrameworkElement)moveThumb).Cursor = customizedCursor;
		double height = (((FrameworkElement)moveThumb).Width = 10.0);
		((FrameworkElement)moveThumb).Height = height;
		((UIElement)moveThumb).Opacity = 0.4;
		return moveThumb;
	}

	private void DragStarted(object sender, DragStartedEventArgs e)
	{
		HandleDragStarted(sender as MoveThumb);
	}

	internal void HandleDragStarted(MoveThumb thumb)
	{
		TransactionManager.BeginAsyncTransaction("Arc move point", this);
		_adornerManager.HideAllAdorners(this, this);
		((FrameworkElement)(object)this).InvalidateVisual();
		((UIElement)thumb).CaptureMouse();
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
		CompleteTransaction(cancel: false);
		PossibleJoinShapes();
	}

	private void PossibleJoinShapes()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		AdornerLayer.GetAdornerLayer(AdornedElement);
		double left = _modelElement.Left;
		double top = _modelElement.Top;
		Point startPoint = (AdornedElement as LVArc).StartPoint;
		startPoint.X += left;
		startPoint.Y += top;
		Point endPoint = (AdornedElement as LVArc).EndPoint;
		endPoint.X += left;
		endPoint.Y += top;
		Element parent = _modelElement.Parent;
		Panel parent2 = (Panel)DesignerEditControl.GetDesigner((DependencyObject)(object)AdornedElement).TryGetVisualForModel(parent);
		ShapeJoinerHelper.PossiblyJoinShapes(_modelElement, parent2, startPoint, endPoint);
	}

	private void DragDelta(object sender, DragDeltaEventArgs args)
	{
		sender.VerifyArgumentIsNotNull("sender");
		args.VerifyArgumentIsNotNull<DragDeltaEventArgs>("args");
		HandleDragDelta(sender as MoveThumb);
	}

	internal void HandleDragDelta(MoveThumb thumb)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		if (!(AdornedElement is FrameworkElement) || thumb == null)
		{
			return;
		}
		for (int i = 0; i < _numThumbs; i++)
		{
			if (!((object)thumb).Equals((object?)Thumbs[i]))
			{
				continue;
			}
			_mousePos = Mouse.GetPosition(AdornedElement);
			PathGeometry pg = (PathGeometry)_modelElement.GetValueProperty(new PropertyIdentifier("Data"));
			PathGeometry val = ShapeBuilderBase.CopyPathGeometry(pg);
			PathFigureCollection figures = val.Figures;
			PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
			ArcSegment val3 = (ArcSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0];
			Point point = new Point(((FrameworkElement)(AdornedElement as LVArc)).Width / 2.0, ((FrameworkElement)(AdornedElement as LVArc)).Height / 2.0);
			Point startPoint = val2.StartPoint;
			double num = startPoint.Y - point.Y;
			Size size = val3.Size;
			double y = num / size.Height;
			Point startPoint2 = val2.StartPoint;
			double num2 = startPoint2.X - point.X;
			Size size2 = val3.Size;
			double num3 = Math.Atan2(y, num2 / size2.Width);
			Point point2 = val3.Point;
			double num4 = point2.Y - point.Y;
			Size size3 = val3.Size;
			double y2 = num4 / size3.Height;
			Point point3 = val3.Point;
			double num5 = point3.X - point.X;
			Size size4 = val3.Size;
			double num6 = Math.Atan2(y2, num5 / size4.Width);
			Size size5 = val3.Size;
			double num7 = size5.Width;
			Size size6 = val3.Size;
			double num8 = size6.Height;
			Point thumbPosition = GetThumbPosition(i);
			double num9 = (thumbPosition.X - _mousePos.X) / 2.0;
			Point thumbPosition2 = GetThumbPosition(i);
			double num10 = (thumbPosition2.Y - _mousePos.Y) / 2.0;
			bool flag = true;
			switch (i)
			{
			case 2:
				num7 += num9;
				num8 += num10;
				point.X -= num9;
				point.Y -= num10;
				break;
			case 3:
				num7 -= num9;
				num8 += num10;
				point.X -= num9;
				point.Y -= num10;
				break;
			case 4:
				num7 += num9;
				num8 -= num10;
				point.X -= num9;
				point.Y -= num10;
				break;
			case 5:
				num7 -= num9;
				num8 -= num10;
				point.X -= num9;
				point.Y -= num10;
				break;
			case 6:
				point = _mousePos;
				break;
			default:
				flag = false;
				break;
			}
			if (num7 < _minArcSize || num8 < _minArcSize)
			{
				break;
			}
			val3.Size = new Size(num7, num8);
			if (flag)
			{
				double left = _modelElement.Left;
				double top = _modelElement.Top;
				Size size7 = val3.Size;
				double num11 = size7.Width * 2.0 + (AdornedElement as LVArc).StrokeThickness;
				Size size8 = val3.Size;
				double num12 = size8.Height * 2.0 + (AdornedElement as LVArc).StrokeThickness;
				double num13 = left;
				double x = point.X;
				Size size9 = val3.Size;
				left = num13 + (x - size9.Width - (AdornedElement as LVArc).StrokeThickness / 2.0);
				double num14 = top;
				double y3 = point.Y;
				Size size10 = val3.Size;
				top = num14 + (y3 - size10.Height - (AdornedElement as LVArc).StrokeThickness / 2.0);
				_modelElement.Bounds = new Rect(left, top, num11, num12);
				Size size11 = val3.Size;
				double num15 = size11.Width + (AdornedElement as LVArc).StrokeThickness / 2.0;
				Size size12 = val3.Size;
				point = new Point(num15, size12.Height + (AdornedElement as LVArc).StrokeThickness / 2.0);
				double x2 = point.X;
				Size size13 = val3.Size;
				double num16 = x2 + size13.Width * Math.Cos(num3);
				double y4 = point.Y;
				Size size14 = val3.Size;
				Point val4 = new Point(num16, y4 + size14.Height * Math.Sin(num3));
				_modelElement.SetValueProperty(_startPointIdentifier, val4);
				val2.StartPoint = val4;
				if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 1)
				{
					((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[2]).Point = val4;
				}
				double x3 = point.X;
				Size size15 = val3.Size;
				double num17 = x3 + size15.Width * Math.Cos(num6);
				double y5 = point.Y;
				Size size16 = val3.Size;
				Point val5 = new Point(num17, y5 + size16.Height * Math.Sin(num6));
				_modelElement.SetValueProperty(_endPointIdentifier, val5);
				val3.Point = val5;
				if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 1)
				{
					((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[1]).Point = point;
				}
			}
			else
			{
				point = new Point(((FrameworkElement)(AdornedElement as LVArc)).Width / 2.0, ((FrameworkElement)(AdornedElement as LVArc)).Height / 2.0);
				double num18 = _mousePos.Y - point.Y;
				Size size17 = val3.Size;
				double y6 = num18 / size17.Height;
				double num19 = _mousePos.X - point.X;
				Size size18 = val3.Size;
				double num20 = Math.Atan2(y6, num19 / size18.Width);
				if (KeyboardHelpers.IsShiftKeyDown())
				{
					num20 = ShapeBuilderBase.GetNextAngle(num20);
				}
				Point val6 = default;
				double x4 = point.X;
				Size size19 = val3.Size;
				val6.X = x4 + size19.Width * Math.Cos(num20);
				double y7 = point.Y;
				Size size20 = val3.Size;
				val6.Y = y7 + size20.Height * Math.Sin(num20);
				switch (i)
				{
				case 0:
					_modelElement.SetValueProperty(_startPointIdentifier, val6);
					val2.StartPoint = val6;
					if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 1)
					{
						((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[2]).Point = val6;
					}
					num3 = num20;
					break;
				case 1:
					_modelElement.SetValueProperty(_endPointIdentifier, val6);
					val3.Point = val6;
					num6 = num20;
					break;
				}
				if (num3 > num6)
				{
					num6 += Math.PI * 2.0;
				}
				val3.IsLargeArc = num6 - num3 > Math.PI;
				if ((int)val3.SweepDirection == 0)
				{
					val3.IsLargeArc = !val3.IsLargeArc;
				}
			}
			_modelElement.SetValueProperty(new PropertyIdentifier("Data"), val);
			((FrameworkElement)(object)this).InvalidateVisual();
			break;
		}
	}

	private Point GetThumbPosition(int index)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		LVArc lVArc = (LVArc)(object)AdornedElement;
		Rect visualRect = UIHelpers.GetVisualRect(AdornedElement, (FrameworkElement)(object)this);
		Point result;
		switch (index)
		{
		case 0:
			return lVArc.StartPoint;
		case 1:
			return lVArc.EndPoint;
		case 2:
			result = new Point(0.0, 0.0);
			break;
		case 3:
			result = new Point(visualRect.Width, 0.0);
			break;
		case 4:
			result = new Point(0.0, visualRect.Height);
			break;
		case 5:
			result = new Point(visualRect.Width, visualRect.Height);
			break;
		case 6:
			result = new Point(visualRect.Width / 2.0, visualRect.Height / 2.0);
			break;
		default:
			result = new Point(0.0, 0.0);
			break;
		}
		return result;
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
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		if (DesignerEditControl.GetDesigner((DependencyObject)(object)AdornedElement) == null)
		{
			return finalSize;
		}
		Rect visualRect = UIHelpers.GetVisualRect(AdornedElement, (FrameworkElement)(object)this);
		((FrameworkElement)_selectionRect).Width = visualRect.Width + 9.0;
		((FrameworkElement)_selectionRect).Height = visualRect.Height + 9.0;
		((UIElement)_selectionRect).Arrange(new Rect(visualRect.Left - 5.0, visualRect.Top - 5.0, ((FrameworkElement)_selectionRect).Width, ((FrameworkElement)_selectionRect).Height));
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		for (int i = 0; i < _numThumbs; i++)
		{
			Point val = adornerTransform.Transform(GetThumbPosition(i));
			Rect val2 = i switch
			{
				2 => new Rect(val.X - _adornerWidth, val.Y - _adornerHeight, _adornerWidth, _adornerHeight), 
				3 => new Rect(val.X, val.Y - _adornerHeight, _adornerWidth, _adornerHeight), 
				4 => new Rect(val.X - _adornerWidth, val.Y, _adornerWidth, _adornerHeight), 
				5 => new Rect(val.X, val.Y, _adornerWidth, _adornerHeight), 
				_ => new Rect(val.X - _adornerWidth / 2.0, val.Y - _adornerHeight / 2.0, _adornerWidth, _adornerHeight), 
			};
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

	public void CompleteTransaction(bool cancel)
	{
		_modelElement.TransactionManager.EndAsyncTransaction(this, cancel);
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CommitCurrent;
	}

	static ArcAdorner()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
	}
}
