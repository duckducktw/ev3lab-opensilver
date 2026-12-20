using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.Designer;

public class RubberBandAdorner : Adorner
{
	internal enum RubberBandMoveDirection
	{
		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
		none,
		TopLeft,
		TopRight,
		BottomLeft,
		BottomRight
	}

	private Path _path;

	private readonly Point _anchorPoint;

	private readonly bool _coloring;

	private readonly VisualCollection _visualChildren;

	private Point _endpoint;

	private RubberBandMoveDirection _direction;

	protected override int VisualChildrenCount => _visualChildren.Count;

	public RubberBandAdorner(UIElement element, Point anchorPoint, bool coloring)
		: base(element)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		_visualChildren = new VisualCollection((UIElement)(object)this);
		_anchorPoint = anchorPoint;
		_endpoint = anchorPoint;
		_coloring = coloring;
		_path = new Path();
		Brush val = null;
		if (!_coloring)
		{
			val = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)153, (byte)153, (byte)153));
			val.Opacity = 0.2;
		}
		Brush val2 = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, (byte)0));
		val2.Opacity = 0.2;
		((Shape)_path).Fill = val;
		((Shape)_path).Stroke = val2;
		((Shape)_path).StrokeThickness = 2.0;
		Path path = _path;
		RectangleGeometry val3 = new RectangleGeometry();
		val3.RadiusX = 3.0;
		val3.RadiusY = 3.0;
		val3.Rect = GetRectFromEndPoint();
		path.Data = (Geometry)(object)val3;
		_visualChildren.Add((UIElement)(object)_path);
	}

	private Rect GetRectFromEndPoint()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Rect val = DesignerNodeHelpers.CreateNormalizedRect(_anchorPoint, _endpoint);
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		return adornerTransform.TransformBounds(val);
	}

	public void UpdateEndpoint(Point endpoint)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		_endpoint = endpoint;
		if (_coloring)
		{
			RubberBandMoveDirection rubberBandMoveDirection = RubberBandMoveDirection.none;
			double x = endpoint.X;
			Point anchorPoint = _anchorPoint;
			if (x > anchorPoint.X)
			{
				double y = endpoint.Y;
				Point anchorPoint2 = _anchorPoint;
				rubberBandMoveDirection = ((!(y > anchorPoint2.Y)) ? RubberBandMoveDirection.TopRight : RubberBandMoveDirection.BottomRight);
			}
			else
			{
				double y2 = endpoint.Y;
				Point anchorPoint3 = _anchorPoint;
				rubberBandMoveDirection = ((!(y2 > anchorPoint3.Y)) ? RubberBandMoveDirection.TopLeft : RubberBandMoveDirection.BottomLeft);
			}
			Brush val = null;
			if (rubberBandMoveDirection != _direction)
			{
				switch (rubberBandMoveDirection)
				{
				case RubberBandMoveDirection.TopLeft:
					val = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, (byte)96, (byte)128));
					val.Opacity = 0.3;
					break;
				case RubberBandMoveDirection.TopRight:
					val = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)96, byte.MaxValue, byte.MaxValue));
					val.Opacity = 0.3;
					break;
				case RubberBandMoveDirection.BottomLeft:
					val = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)96, byte.MaxValue, byte.MaxValue));
					val.Opacity = 0.3;
					break;
				case RubberBandMoveDirection.BottomRight:
					val = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)128, byte.MaxValue, (byte)96));
					val.Opacity = 0.3;
					break;
				default:
					val = null;
					break;
				}
				((Shape)_path).Fill = val;
			}
		}
		((RectangleGeometry)_path.Data).Rect = GetRectFromEndPoint();
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return base.MeasureOverride(availableSize);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)_path).Arrange(new Rect(new Point(0.0, 0.0), finalSize));
		return finalSize;
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}
}
