using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<PointShape>))]
public abstract class PointShape : EnumObject
{
	private sealed class PointShapeImpl : PointShape
	{
		private FigureCreator _shapeInstance;

		internal override ShapeType ShapeType => _shapeInstance.ShapeType;

		public override string Name => _shapeInstance.Name;

		internal PointShapeImpl(FigureCreator shapeInstance)
		{
			_shapeInstance = shapeInstance;
		}

		internal override bool VerifyFigure(PathFigure figure, Rect boundingBox)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return _shapeInstance.VerifyFigure(figure, boundingBox);
		}

		public override PathFigure CreateFigure(Rect boundingBox)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _shapeInstance.CreateFigure(boundingBox);
		}
	}

	private static readonly PointShape _diamondInstance = new PointShapeImpl(new FigureCreator(ShapeType.Diamond, isFilled: true));

	private static readonly PointShape _ellipseInstance = new PointShapeImpl(new FigureCreator(ShapeType.Ellipse, isFilled: true));

	private static readonly PointShape _inwardTriangleInstance = new PointShapeImpl(new FigureCreator(ShapeType.InwardTriangle, isFilled: true));

	private static readonly PointShape _outwardTriangleInstance = new PointShapeImpl(new FigureCreator(ShapeType.OutwardTriangle, isFilled: true));

	private static readonly PointShape _rectangleInstance = new PointShapeImpl(new FigureCreator(ShapeType.Rectangle, isFilled: true));

	public static PointShape Diamond => _diamondInstance;

	public static PointShape Ellipse => _ellipseInstance;

	public static PointShape InwardTriangle => _inwardTriangleInstance;

	public static PointShape OutwardTriangle => _outwardTriangleInstance;

	public static PointShape Rectangle => _rectangleInstance;

	public sealed override Type UnderlyingType => typeof(PointShape);

	internal virtual ShapeType ShapeType => ShapeType.UserDefined;

	public abstract PathFigure CreateFigure(Rect boundingBox);

	public PathFigure CreateFigure()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return CreateFigure(FigureCreator.DefaultBoundingBox);
	}

	internal virtual bool VerifyFigure(PathFigure figure, Rect boundingBox)
	{
		return false;
	}
}
