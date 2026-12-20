using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<TickShape>))]
public abstract class TickShape : EnumObject
{
	private sealed class TickShapeImpl : TickShape
	{
		private FigureCreator _shapeInstance;

		internal override ShapeType ShapeType => _shapeInstance.ShapeType;

		public override string Name => _shapeInstance.Name;

		internal TickShapeImpl(FigureCreator shapeInstance)
		{
			_shapeInstance = shapeInstance;
		}

		public override PathFigure CreateFigure(Rect boundingBox)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _shapeInstance.CreateFigure(boundingBox);
		}
	}

	private sealed class PointShapeImpl : TickShape
	{
		private PointShape _wrappedShape;

		internal override ShapeType ShapeType => _wrappedShape.ShapeType;

		public override string Name => _wrappedShape.Name;

		internal PointShapeImpl(PointShape wrappedShape)
		{
			_wrappedShape = wrappedShape;
		}

		public override PathFigure CreateFigure(Rect boundingBox)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _wrappedShape.CreateFigure(boundingBox);
		}
	}

	private static readonly TickShape _diamondInstance = new TickShapeImpl(new FigureCreator(ShapeType.Diamond, isFilled: true));

	private static readonly TickShape _diamondOutlineInstance = new TickShapeImpl(new FigureCreator(ShapeType.Diamond, isFilled: false));

	private static readonly TickShape _ellipseInstance = new TickShapeImpl(new FigureCreator(ShapeType.Ellipse, isFilled: true));

	private static readonly TickShape _ellipseOutlineInstance = new TickShapeImpl(new FigureCreator(ShapeType.Ellipse, isFilled: false));

	private static readonly TickShape _inwardTriangleInstance = new TickShapeImpl(new FigureCreator(ShapeType.InwardTriangle, isFilled: true));

	private static readonly TickShape _inwardTriangleOutlineInstance = new TickShapeImpl(new FigureCreator(ShapeType.InwardTriangle, isFilled: false));

	private static readonly TickShape _outwardTriangleInstance = new TickShapeImpl(new FigureCreator(ShapeType.OutwardTriangle, isFilled: true));

	private static readonly TickShape _outwardTriangleOutlineInstance = new TickShapeImpl(new FigureCreator(ShapeType.OutwardTriangle, isFilled: false));

	private static readonly TickShape _rectangleInstance = new TickShapeImpl(new FigureCreator(ShapeType.Rectangle, isFilled: true));

	private static readonly TickShape _rectangleOutlineInstance = new TickShapeImpl(new FigureCreator(ShapeType.Rectangle, isFilled: false));

	public static TickShape Diamond => _diamondInstance;

	public static TickShape DiamondOutline => _diamondOutlineInstance;

	public static TickShape Ellipse => _ellipseInstance;

	public static TickShape EllipseOutline => _ellipseOutlineInstance;

	public static TickShape InwardTriangle => _inwardTriangleInstance;

	public static TickShape InwardTriangleOutline => _inwardTriangleOutlineInstance;

	public static TickShape OutwardTriangle => _outwardTriangleInstance;

	public static TickShape OutwardTriangleOutline => _outwardTriangleOutlineInstance;

	public static TickShape Rectangle => _rectangleInstance;

	public static TickShape RectangleOutline => _rectangleOutlineInstance;

	public sealed override Type UnderlyingType => typeof(TickShape);

	internal virtual ShapeType ShapeType => ShapeType.UserDefined;

	public abstract PathFigure CreateFigure(Rect boundingBox);

	public PathFigure CreateFigure()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return CreateFigure(FigureCreator.DefaultBoundingBox);
	}

	public static implicit operator TickShape(PointShape pointShape)
	{
		return FromPointShape(pointShape);
	}

	public static TickShape FromPointShape(PointShape pointShape)
	{
		if (pointShape != null)
		{
			return new PointShapeImpl(pointShape);
		}
		return null;
	}

	internal Path CreateTickMark(Size tickSize, Brush tickBrush)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		PathFigureCollection val = new PathFigureCollection();
		((PresentationFrameworkCollection<PathFigure>)(object)val).Add(CreateFigure());
		PathFigureCollection figures = val;
		PathGeometry val2 = new PathGeometry();
		val2.Figures = figures;
		PathGeometry data = val2;
		Path val3 = new Path();
		val3.Data = (Geometry)(object)data;
		((Shape)val3).Fill = tickBrush;
		((Shape)val3).Stretch = (Stretch)1;
		((FrameworkElement)val3).Height = tickSize.Height;
		((FrameworkElement)val3).Width = tickSize.Width;
		return val3;
	}
}
