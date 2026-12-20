using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal abstract class DrawAction
{
	private sealed class LineImpl : DrawAction
	{
		private readonly Point _relativeStart;

		private readonly Point _relativeEnd;

		internal LineImpl(RenderTargetOptions options, Point relativeStart, Point relativeEnd)
			: base(options)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			_relativeStart = relativeStart;
			_relativeEnd = relativeEnd;
		}

		protected override Shape DrawCore(DrawAction previousAction)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			Shape shape = previousAction.Shape;
			Line val = (Line)(((object)((shape is Line) ? shape : null)) ?? ((object)new Line()));
			((Shape)val).Stretch = (Stretch)1;
			RegionPanel.SetZIndex((UIElement)(object)val, Options.GetSetting<int>(RenderTargetOptionsSetting.ZIndex));
			Point relativeStart = _relativeStart;
			val.X1 = relativeStart.X;
			Point relativeEnd = _relativeEnd;
			val.X2 = relativeEnd.X;
			Point relativeStart2 = _relativeStart;
			val.Y1 = 1.0 - relativeStart2.Y;
			Point relativeEnd2 = _relativeEnd;
			val.Y2 = 1.0 - relativeEnd2.Y;
			Point relativeStart3 = _relativeStart;
			double x = relativeStart3.X;
			Point relativeEnd3 = _relativeEnd;
			double num = Math.Round(Math.Abs(x - relativeEnd3.X), 7);
			if (num > 0.0)
			{
				RegionPanel.SetRelativeWidth((UIElement)(object)val, num);
			}
			Point relativeStart4 = _relativeStart;
			double y = relativeStart4.Y;
			Point relativeEnd4 = _relativeEnd;
			double num2 = Math.Round(Math.Abs(y - relativeEnd4.Y), 7);
			if (num2 > 0.0)
			{
				RegionPanel.SetRelativeHeight((UIElement)(object)val, num2);
			}
			RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)val, RelativeAlignment.Center);
			RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)val, RelativeAlignment.Center);
			Point relativeStart5 = _relativeStart;
			double x2 = relativeStart5.X;
			Point relativeEnd5 = _relativeEnd;
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)val, (x2 + relativeEnd5.X) / 2.0);
			Point relativeStart6 = _relativeStart;
			double y2 = relativeStart6.Y;
			Point relativeEnd6 = _relativeEnd;
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)val, (y2 + relativeEnd6.Y) / 2.0);
			return (Shape)(object)val;
		}
	}

	private sealed class SingleShapePathImpl : DrawAction
	{
		private readonly Point _relativePosition;

		private readonly PointShape _shape;

		private readonly Size _screenSize;

		internal SingleShapePathImpl(RenderTargetOptions options, Point relativePosition, PointShape shape, Size screenSize)
			: base(options)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			_relativePosition = relativePosition;
			_shape = shape;
			_screenSize = screenSize;
		}

		protected override Shape DrawCore(DrawAction previousAction)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			Path path = GetPath(previousAction, (Stretch)1, out var geometry);
			Size screenSize = _screenSize;
			((FrameworkElement)path).Width = screenSize.Width;
			Size screenSize2 = _screenSize;
			((FrameworkElement)path).Height = screenSize2.Height;
			if (!(previousAction is SingleShapePathImpl singleShapePathImpl) || !_shape.Equals(singleShapePathImpl._shape))
			{
				PathFigure val = _shape.CreateFigure();
				PathFigureCollection figures = geometry.Figures;
				if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count == 1)
				{
					((PresentationFrameworkCollection<PathFigure>)(object)figures)[0] = val;
				}
				else
				{
					((PresentationFrameworkCollection<PathFigure>)(object)figures).Clear();
					((PresentationFrameworkCollection<PathFigure>)(object)figures).Add(val);
				}
			}
			Point relativePosition = _relativePosition;
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)path, relativePosition.X);
			RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)path, RelativeAlignment.Center);
			Point relativePosition2 = _relativePosition;
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)path, relativePosition2.Y);
			RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)path, RelativeAlignment.Center);
			return (Shape)(object)path;
		}
	}

	private sealed class MultiShapePathImpl : DrawAction
	{
		private readonly PointShape _shape;

		private readonly List<Rect> _boundsCollection;

		internal MultiShapePathImpl(RenderTargetOptions options, PointShape shape, List<Rect> boundsCollection)
			: base(options)
		{
			_shape = shape;
			_boundsCollection = boundsCollection;
		}

		protected override Shape DrawCore(DrawAction previousAction)
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			Path path = GetPath(previousAction, (Stretch)1, out var geometry);
			if (_boundsCollection.Count == 0)
			{
				((PresentationFrameworkCollection<PathFigure>)(object)geometry.Figures).Clear();
				return (Shape)(object)path;
			}
			PathFigureCollection figures = geometry.Figures;
			int num = 0;
			int i = 0;
			Rect val = _boundsCollection[i];
			if (previousAction is MultiShapePathImpl multiShapePathImpl && _shape.Equals(multiShapePathImpl._shape))
			{
				while (i < _boundsCollection.Count && num < ((PresentationFrameworkCollection<PathFigure>)(object)figures).Count && _shape.VerifyFigure(((PresentationFrameworkCollection<PathFigure>)(object)figures)[num], _boundsCollection[i]))
				{
					val.Union(_boundsCollection[i]);
					i++;
					num++;
				}
			}
			if (num < ((PresentationFrameworkCollection<PathFigure>)(object)figures).Count || i < _boundsCollection.Count)
			{
				geometry.Figures = null;
				for (int num2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures).Count - 1; num2 >= num; num2--)
				{
					((PresentationFrameworkCollection<PathFigure>)(object)figures).RemoveAt(num2);
				}
				for (; i < _boundsCollection.Count; i++)
				{
					Rect val2 = _boundsCollection[i];
					PathFigure val3 = _shape.CreateFigure(val2);
					((PresentationFrameworkCollection<PathFigure>)(object)figures).Add(val3);
					val.Union(val2);
				}
				geometry.Figures = figures;
			}
			RegionPanel.SetRelativeWidth((UIElement)(object)path, val.Width / 10.0);
			RegionPanel.SetRelativeHeight((UIElement)(object)path, val.Height / 10.0);
			RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)path, RelativeAlignment.Center);
			RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)path, RelativeAlignment.Center);
			double num3 = 0.5 * (val.Left + val.Right);
			double num4 = 10.0 - 0.5 * (val.Top + val.Bottom);
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)path, num3 / 10.0);
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)path, num4 / 10.0);
			return (Shape)(object)path;
		}
	}

	internal sealed class PathImpl : DrawAction
	{
		private class NewFigurePointsItererator
		{
			private readonly IEnumerator<Point> _pointsEnumerator;

			private double _xmin = double.PositiveInfinity;

			private double _xmax = double.NegativeInfinity;

			private double _ymin = double.PositiveInfinity;

			private double _ymax = double.NegativeInfinity;

			internal bool IsEmpty { get; private set; }

			internal double XCenter => (_xmax + _xmin) / 2.0;

			internal double YCenter => (_ymax + _ymin) / 2.0;

			internal double XRange
			{
				get
				{
					double num = Math.Min(_xmax - _xmin, double.MaxValue);
					return (num == 0.0) ? 10.0 : num;
				}
			}

			internal double YRange
			{
				get
				{
					double num = Math.Min(_ymax - _ymin, double.MaxValue);
					return (num == 0.0) ? 10.0 : num;
				}
			}

			internal NewFigurePointsItererator(IEnumerable<Point> points)
			{
				_pointsEnumerator = points.GetEnumerator();
				IsEmpty = true;
			}

			internal List<Point> GetNext()
			{
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				List<Point> list = new List<Point>();
				while (_pointsEnumerator.MoveNext())
				{
					Point current = _pointsEnumerator.Current;
					if (!double.IsNaN(current.Y) && !double.IsNaN(current.X))
					{
						list.Add(current);
						if (list.Count == 2)
						{
							AdjustMinAndMax(list[0]);
						}
						if (list.Count >= 2)
						{
							AdjustMinAndMax(current);
						}
					}
					else
					{
						if (list.Count > 1)
						{
							IsEmpty = false;
							return list;
						}
						list.Clear();
					}
				}
				if (list.Count > 1)
				{
					IsEmpty = false;
					return list;
				}
				return null;
			}

			private void AdjustMinAndMax(Point point)
			{
				double x = point.X;
				double num = FlipY(point.Y);
				if (x < _xmin)
				{
					_xmin = x;
				}
				if (x > _xmax)
				{
					_xmax = x;
				}
				if (num < _ymin)
				{
					_ymin = num;
				}
				if (num > _ymax)
				{
					_ymax = num;
				}
			}
		}

		private readonly Buffer<double> _xRelativeValues;

		private readonly Buffer<double> _yRelativeValues;

		private readonly Size _targetSize;

		private readonly bool _isFigureFilled;

		internal PathImpl(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues, Size targetSize, bool isFigureFilled)
			: base(options)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			_xRelativeValues = xRelativeValues;
			_yRelativeValues = yRelativeValues;
			_targetSize = targetSize;
			_isFigureFilled = isFigureFilled;
		}

		protected override Shape DrawCore(DrawAction previousAction)
		{
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Expected Obj, but got Unknown
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Expected Obj, but got Unknown
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			Path path = GetPath(previousAction, (Stretch)1, out var geometry);
			NewFigurePointsItererator newFigurePointsItererator = new NewFigurePointsItererator(GetPathPoints(_xRelativeValues, _yRelativeValues));
			List<Point> next = newFigurePointsItererator.GetNext();
			if (newFigurePointsItererator.IsEmpty)
			{
				((PresentationFrameworkCollection<PathFigure>)(object)geometry.Figures).Clear();
				return (Shape)(object)path;
			}
			PathFigureCollection figures = geometry.Figures;
			int num = 0;
			while (next != null && num < ((PresentationFrameworkCollection<PathFigure>)(object)figures).Count && EqualPoints(((PresentationFrameworkCollection<PathFigure>)(object)figures)[num], next) && ((PresentationFrameworkCollection<PathFigure>)(object)figures)[num].IsFilled == _isFigureFilled)
			{
				next = newFigurePointsItererator.GetNext();
				num++;
			}
			if (num < ((PresentationFrameworkCollection<PathFigure>)(object)figures).Count || next != null)
			{
				geometry.Figures = null;
				for (int num2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures).Count - 1; num2 >= num; num2--)
				{
					((PresentationFrameworkCollection<PathFigure>)(object)figures).RemoveAt(num2);
				}
				bool setting = Options.GetSetting<bool>(RenderTargetOptionsSetting.IsClosed);
				while (next != null)
				{
					PathFigure val = new PathFigure();
					val.StartPoint = ScalePoint(next[0]);
					val.IsFilled = _isFigureFilled;
					val.IsClosed = setting;
					PathFigure val2 = val;
					for (int i = 1; i < next.Count; i++)
					{
						Point point = ScalePoint(next[i]);
						LineSegment val3 = new LineSegment();
						val3.Point = point;
						LineSegment val4 = val3;
						((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Add((PathSegment)(object)val4);
					}
					((PresentationFrameworkCollection<PathFigure>)(object)figures).Add(val2);
					next = newFigurePointsItererator.GetNext();
				}
				geometry.Figures = figures;
			}
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)path, newFigurePointsItererator.XCenter / 10.0);
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)path, newFigurePointsItererator.YCenter / 10.0);
			RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)path, RelativeAlignment.Center);
			RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)path, RelativeAlignment.Center);
			return (Shape)(object)path;
		}

		private Point ScalePoint(Point point)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			Point result = default;
			double x = point.X;
			Size targetSize = _targetSize;
			result.X = x * targetSize.Width / 10.0;
			double y = point.Y;
			Size targetSize2 = _targetSize;
			result.Y = y * targetSize2.Height / 10.0;
			return result;
		}

		internal IEnumerable<Point> GetPathPoints(Buffer<double> xValues, Buffer<double> yValues)
		{
			int cullLocationsIndex = -1;
			IList<int> cullLocations = BufferExtensions.GetCullLocations(xValues, yValues);
			int nextSeparationIndex = cullLocations.GetNextIndexValue(ref cullLocationsIndex, 1);
			for (int i = 0; i < xValues.Size && i < yValues.Size; i++)
			{
				double xValue = xValues[i];
				double yValue = yValues[i];
				if (i == nextSeparationIndex)
				{
					nextSeparationIndex = cullLocations.GetNextIndexValue(ref cullLocationsIndex);
					yield return new Point(double.NaN, double.NaN);
				}
				if (double.IsNaN(xValue) || double.IsNaN(yValue))
				{
					yield return new Point(double.NaN, double.NaN);
					continue;
				}
				bool xInfinite = double.IsInfinity(xValue);
				bool yInfinite = double.IsInfinity(yValue);
				if (!xInfinite && !yInfinite)
				{
					yield return GetScaledYFlippedPoint(xValue, yValue);
				}
				else if (yInfinite && !xInfinite)
				{
					double yInfinityReplacement = ((yValue > 0.0) ? (-100.0) : 100.0);
					if (i == 0 || i == yValues.Size - 1)
					{
						if (xValues.Size > 1)
						{
							if (i == 0)
							{
								yield return GetScaledPoint(xValues[i + 1], yInfinityReplacement);
							}
							else if (i == yValues.Size - 1)
							{
								yield return GetScaledPoint(xValues[i - 1], yInfinityReplacement);
							}
						}
					}
					else if ((!double.IsInfinity(yValues[i - 1]) || !double.IsInfinity(yValues[i + 1])) && i < xValues.Size - 1 && xValues.Size > 0)
					{
						if (!double.IsInfinity(yValues[i - 1]))
						{
							yield return GetScaledPoint(xValues[i - 1], yInfinityReplacement);
						}
						if (!double.IsInfinity(yValues[i + 1]))
						{
							yield return GetScaledPoint(xValues[i + 1], yInfinityReplacement);
						}
					}
				}
				else if (!yInfinite && xInfinite)
				{
					double xReplacement = ((xValue > 0.0) ? 100.0 : (-100.0));
					if (i == 0 || i == xValues.Size - 1)
					{
						if (yValues.Size > 1)
						{
							if (i == 0)
							{
								yield return GetScaledYFlippedPoint(xReplacement, yValues[i + 1]);
							}
							else if (i == xValues.Size - 1)
							{
								yield return GetScaledYFlippedPoint(xReplacement, yValues[i - 1]);
							}
						}
					}
					else if ((!double.IsInfinity(xValues[i - 1]) || !double.IsInfinity(xValues[i + 1])) && i < yValues.Size - 1 && yValues.Size > 0)
					{
						if (!double.IsInfinity(xValues[i - 1]))
						{
							yield return GetScaledYFlippedPoint(xReplacement, yValues[i - 1]);
						}
						if (!double.IsInfinity(xValues[i + 1]))
						{
							yield return GetScaledYFlippedPoint(xReplacement, yValues[i + 1]);
						}
					}
				}
				else
				{
					double xInfinityReplacement = ((xValue > 0.0) ? 100.0 : (-100.0));
					double yInfinityReplacement2 = ((yValue > 0.0) ? (-100.0) : 100.0);
					yield return GetScaledPoint(xInfinityReplacement, yInfinityReplacement2);
				}
			}
		}

		private static double FlipY(double yValue)
		{
			return 10.0 - yValue;
		}

		private static Point GetScaledPoint(double x, double y)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			return new Point(x * 10.0, y * 10.0);
		}

		private static Point GetScaledYFlippedPoint(double x, double y)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			return new Point(x * 10.0, FlipY(y * 10.0));
		}

		private static bool EqualPoints(PathFigure oldFigure, List<Point> newPoints)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			PathSegmentCollection segments = oldFigure.Segments;
			if (((PresentationFrameworkCollection<PathSegment>)(object)segments).Count + 1 != newPoints.Count || oldFigure.StartPoint != newPoints[0])
			{
				return false;
			}
			for (int i = 1; i < newPoints.Count; i++)
			{
				PathSegment val = ((PresentationFrameworkCollection<PathSegment>)(object)segments)[i - 1];
				LineSegment val2 = (LineSegment)(object)((val is LineSegment) ? val : null);
				if (val2 == null || val2.Point != newPoints[i])
				{
					return false;
				}
			}
			return true;
		}
	}

	private sealed class NullImpl : DrawAction
	{
		internal static readonly NullImpl Instance = new NullImpl();

		private NullImpl()
			: base(null)
		{
		}

		protected override Shape DrawCore(DrawAction previousAction)
		{
			throw ExceptionBuilderBase.NotSupported();
		}
	}

	private readonly RenderTargetOptions _options;

	internal RenderTargetOptions Options => _options;

	internal Shape Shape { get; private set; }

	internal static DrawAction CreateLine(RenderTargetOptions options, Point relativeStart, Point relativeEnd)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return new LineImpl(options, relativeStart, relativeEnd);
	}

	internal static DrawAction CreateSingleShapePath(RenderTargetOptions options, Point relativePosition, PointShape shape, Size screenSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return new SingleShapePathImpl(options, relativePosition, shape, screenSize);
	}

	internal static DrawAction CreateMultiShapePath(RenderTargetOptions options, PointShape shape, List<Rect> boundsCollection)
	{
		return new MultiShapePathImpl(options, shape, boundsCollection);
	}

	internal static DrawAction CreatePath(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues, Size targetSize, bool isFigureFilled)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return new PathImpl(options, xRelativeValues, yRelativeValues, targetSize, isFigureFilled);
	}

	internal void RemoveBindingsAndCallbacks()
	{
		Shape shape = Shape;
		if (shape != null && Options != null)
		{
			Options.RemoveBindingsAndCallbacks(shape);
		}
	}

	internal Shape Draw(DrawAction previousAction)
	{
		if (previousAction == null || (object)previousAction.GetType() != GetType())
		{
			previousAction = NullImpl.Instance;
		}
		Shape = DrawCore(previousAction);
		if (previousAction.Options == null)
		{
			Options.SetPropertiesAndCallbacks(Shape);
		}
		if (!object.ReferenceEquals(Shape, previousAction.Shape))
		{
			previousAction.RemoveBindingsAndCallbacks();
		}
		return Shape;
	}

	protected DrawAction(RenderTargetOptions options)
	{
		_options = options;
	}

	protected abstract Shape DrawCore(DrawAction previousAction);

	protected Path GetPath(DrawAction previousAction, Stretch stretch, out PathGeometry geometry)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		Shape shape = previousAction.Shape;
		Path val = (Path)(((object)((shape is Path) ? shape : null)) ?? ((object)new Path()));
		((Shape)val).Stretch = stretch;
		RegionPanel.SetZIndex((UIElement)(object)val, Options.GetSetting<int>(RenderTargetOptionsSetting.ZIndex));
		Geometry data = val.Data;
		geometry = (PathGeometry)(object)((data is PathGeometry) ? data : null);
		if (geometry == null)
		{
			geometry = new PathGeometry();
			val.Data = (Geometry)(object)geometry;
		}
		geometry.FillRule = Options.GetSetting<FillRule>(RenderTargetOptionsSetting.FillRule);
		return val;
	}
}
