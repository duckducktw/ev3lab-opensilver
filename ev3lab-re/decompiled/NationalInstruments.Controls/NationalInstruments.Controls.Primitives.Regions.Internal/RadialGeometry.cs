using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions.Internal;

internal sealed class RadialGeometry : RegionGeometryBase
{
	private int _smallestChildAreaIdentifier;

	private int _largestChildAreaIdentifier;

	private RadialBounds _bounds;

	private Rect _boundingRect;

	private double _lastParentSweep;

	private double _lastParentHeight;

	private double _lastOffset;

	protected override bool IsDesiredCalculationDirty => _bounds.IsDesiredCalculationDirty;

	public RadialGeometry(RadialGeometry parent, IRegionLayoutSettingsProvider layoutSettings)
		: base(parent, layoutSettings)
	{
	}

	public override RegionGeometry GetChildGeometry(IRegionLayoutSettingsProvider layoutSettings)
	{
		layoutSettings.GuardParam("layoutSettings").NotNull();
		bool flag = RegionLayoutSettingsProvider.IsDefinition(layoutSettings);
		if (flag)
		{
			RadialBounds radialBounds = new RadialBounds(layoutSettings, 0);
			flag = !radialBounds.IsEdge || !radialBounds.IsVertical;
		}
		if (flag)
		{
			return new RadialGeometry(this, layoutSettings);
		}
		return new CartesianGeometry(this, layoutSettings);
	}

	public override Rect GetScreenLayoutBounds()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		InitializeBounds(out var _, out var _);
		Rect boundingRect = _boundingRect;
		boundingRect.X = 0.0;
		boundingRect.Y = 0.0;
		return boundingRect;
	}

	protected override Matrix GetTransformMatrix(RegionGeometryBase geometry, Point rootOffset, double rootHeight, double baseAngle)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		Matrix val2;
		if (geometry is RadialGeometry radialGeometry)
		{
			Matrix val = default;
			val.OffsetX = radialGeometry._boundingRect.X + rootOffset.X;
			val.OffsetY = radialGeometry._boundingRect.Y + rootOffset.Y;
			val2 = val;
		}
		else
		{
			CartesianGeometry cartesianGeometry = geometry.AssertType<CartesianGeometry>(new string[0]);
			Point rootOffset2 = default;
			CartesianGeometry cartesianGeometry2 = cartesianGeometry;
			RadialGeometry radialGeometry2 = cartesianGeometry2.Parent as RadialGeometry;
			while (radialGeometry2 == null)
			{
				cartesianGeometry2 = cartesianGeometry2.Parent.AssertType<CartesianGeometry>(new string[0]);
				radialGeometry2 = cartesianGeometry2.Parent as RadialGeometry;
				Point interiorOffset = cartesianGeometry2.Bounds.InteriorOffset;
				rootOffset2.X += interiorOffset.X;
				rootOffset2.Y += interiorOffset.Y;
			}
			Point rootOffset3 = new Point(rootHeight + rootOffset.X, rootHeight + rootOffset.Y);
			val2 = GetTransformMatrix(rootOffset3, radialGeometry2, baseAngle, cartesianGeometry2);
			if (cartesianGeometry != cartesianGeometry2)
			{
				Point exteriorOffset = cartesianGeometry2.Bounds.ExteriorOffset;
				rootOffset2.X += exteriorOffset.X - cartesianGeometry2.Bounds.Horizontal.AlignedInteriorPosition.PositiveMagnitude();
				rootOffset2.Y += exteriorOffset.Y - cartesianGeometry2.Bounds.Vertical.AlignedInteriorPosition.PositiveMagnitude();
				double exteriorHeight = cartesianGeometry2.Bounds.ExteriorHeight;
				RelativeOrientation orientation = cartesianGeometry2.Bounds.Orientation;
				double rotationAngle = orientation.GetRotationAngle(baseAngle);
				double rotationAngle2 = cartesianGeometry.LayoutSettings.RelativeOrientation.GetRotationAngle(rotationAngle);
				double orientationAngle = rotationAngle2 - rotationAngle;
				Matrix transformMatrix = cartesianGeometry.GetTransformMatrix(rootOffset2, exteriorHeight, 0.0, orientationAngle);
				val2 = transformMatrix.Multiply(val2);
			}
		}
		return val2;
	}

	protected override Point RelativeToScreenCore(RegionGeometryBase geometry, Point relative, Point rootOffset, double rootHeight, double baseAngle)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (geometry is RadialGeometry radialGeometry)
		{
			Point val = radialGeometry._bounds.RelativeToAbsolute(relative, rootHeight);
			return new Point(rootOffset.X + val.X, rootOffset.Y + val.Y);
		}
		throw ExceptionBuilderBase.NotSupported();
	}

	protected override Point ScreenToRelativeCore(RegionGeometryBase geometry, Point screen, Point rootOffset, double rootHeight, double baseAngle)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (geometry is RadialGeometry radialGeometry)
		{
			Point absolute = new Point(screen.X - rootOffset.X, screen.Y - rootOffset.Y);
			return radialGeometry._bounds.AbsoluteToRelative(absolute, rootHeight);
		}
		throw ExceptionBuilderBase.NotSupported();
	}

	protected override RegionFrameworkGeometry GetFrameworkGeometryCore(RegionFrameworkGeometry existingGeometry, Point start, Point[] points)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		GeometryLayoutSettingsProvider geometryLayoutSettingsProvider = (existingGeometry.LayoutSettings as GeometryLayoutSettingsProvider) ?? new GeometryLayoutSettingsProvider(existingGeometry.LayoutSettings);
		geometryLayoutSettingsProvider.EnsureLength(points.Length + 1);
		Point[] normalizedPoints = geometryLayoutSettingsProvider.NormalizedPoints;
		normalizedPoints[0] = start;
		double target = start.X;
		double target2 = start.X;
		double target3 = start.Y;
		double target4 = start.Y;
		for (int i = 0; i < points.Length; i++)
		{
			Point val = points[i];
			normalizedPoints[i + 1] = val;
			val.X.UseIfSmaller(ref target);
			val.X.UseIfLarger(ref target2);
			val.Y.UseIfSmaller(ref target3);
			val.Y.UseIfLarger(ref target4);
		}
		geometryLayoutSettingsProvider.RelativeHorizontalPosition = target;
		geometryLayoutSettingsProvider.RelativeVerticalPosition = target3;
		geometryLayoutSettingsProvider.RelativeWidth = Math.Round(target2 - target, 15);
		geometryLayoutSettingsProvider.RelativeHeight = Math.Round(target4 - target3, 15);
		RegionGeometry childGeometry = GetChildGeometry(geometryLayoutSettingsProvider);
		RegionFrameworkGeometry regionFrameworkGeometry = new RegionFrameworkGeometry(CreateFrameworkGeometry, childGeometry);
		regionFrameworkGeometry.Apply(existingGeometry);
		return regionFrameworkGeometry;
	}

	private Geometry CreateFrameworkGeometry(RegionFrameworkGeometry frameworkGeometry)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		double stretchFactor = frameworkGeometry.StretchFactor;
		GeometryLayoutSettingsProvider geometryLayoutSettingsProvider = frameworkGeometry.LayoutSettings.AssertType<GeometryLayoutSettingsProvider>(new string[0]);
		Point[] normalizedPoints = geometryLayoutSettingsProvider.NormalizedPoints;
		InitializeBounds(out var _, out var rootHeight);
		bool flag = normalizedPoints[0] == normalizedPoints[^1];
		return (flag && normalizedPoints.Length > 4 && MathUtility.AreClose(1.0, Math.Abs(_bounds.AreaCalculatedRelativeSweepAngle)) && IsClosedLoop(normalizedPoints, 0) && IsClosedLoop(normalizedPoints, normalizedPoints.Length - 3)) ? CreateGeometry(flag, GetFigurePoints(normalizedPoints, 0, 2, rootHeight, stretchFactor), GetFigurePoints(normalizedPoints, 2, normalizedPoints.Length - 1, rootHeight, stretchFactor)) : CreateGeometry(flag, GetFigurePoints(normalizedPoints, 0, normalizedPoints.Length, rootHeight, stretchFactor));
	}

	private Pair<Point, List<Point>> GetFigurePoints(Point[] allPoints, int begin, int limit, double rootHeight, double stretchFactor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		Point relative = allPoints[begin];
		Point item = _bounds.RelativeToLocal(relative, rootHeight, stretchFactor);
		List<Point> list = new List<Point>();
		for (int i = begin + 1; i < limit; i++)
		{
			Point val = allPoints[i];
			double num = val.X - relative.X;
			double num2 = val.Y - relative.Y;
			int num3 = Math.Max(1, (int)Math.Ceiling(Math.Abs(num) * 64.0));
			for (int j = 1; j <= num3; j++)
			{
				Point relative2 = new Point(relative.X + (double)j * num / (double)num3, relative.Y + (double)j * num2 / (double)num3);
				list.Add(_bounds.RelativeToLocal(relative2, rootHeight, stretchFactor));
			}
			list.Add(_bounds.RelativeToLocal(val, rootHeight, stretchFactor));
			relative = val;
		}
		return Pair.Create<Point, List<Point>>(item, list);
	}

	private static Geometry CreateGeometry(bool isClosed, params Pair<Point, List<Point>>[] figurePoints)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		PathGeometry val = new PathGeometry();
		for (int i = 0; i < figurePoints.Length; i++)
		{
			PolyLineSegment val2 = new PolyLineSegment();
			PathFigure val3 = new PathFigure();
			val3.IsClosed = isClosed;
			val3.StartPoint = figurePoints[i].Item1;
			((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments).Add((PathSegment)(object)val2);
			PathFigure val4 = val3;
			((ICollection<Point>)val2.Points).AddRange(figurePoints[i].Item2);
			((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Add(val4);
		}
		return (Geometry)(object)val;
	}

	protected override int Dirty(RegionLayoutSettings settings)
	{
		return _bounds.Dirty(LayoutSettings, settings);
	}

	protected override void Dirty(int dirtyFlags)
	{
		_bounds.Dirty(dirtyFlags);
	}

	private static Size GetRootFillingSize(Size unitSize, Size desired)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Min(desired.Width / unitSize.Width, desired.Height / unitSize.Height);
		return (Size)((num < 0.0) ? desired : new Size(num, num));
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	private void InitializeLayout(out double rootOuterRadius)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		Size desiredSize = DesiredSize;
		int layoutFlags = LayoutFlags;
		bool flag = _bounds.IsDesiredCalculationDirty || layoutFlags != LayoutFlags;
		if (flag && !desiredSize.IsEmpty)
		{
			_bounds = new RadialBounds(LayoutSettings, layoutFlags);
			Size unitExteriorSize = _bounds.GetUnitExteriorSize();
			Size rootFillingSize = GetRootFillingSize(unitExteriorSize, desiredSize);
			CalculateDesiredBounds(rootFillingSize, layoutFlags, 0.0, 1.0);
			InitializeFinalLayout(layoutFlags, out rootOuterRadius);
			double num = _boundingRect.Width - desiredSize.Width;
			double num2 = _boundingRect.Height - desiredSize.Height;
			if ((num > 0.0 || num2 > 0.0) && num < desiredSize.Width && num2 < desiredSize.Height)
			{
				Size desired = new Size(desiredSize.Width - num, desiredSize.Height - num2);
				Size rootFillingSize2 = GetRootFillingSize(unitExteriorSize, desired);
				CalculateDesiredBounds(rootFillingSize2, layoutFlags, 0.0, 1.0);
				InitializeFinalLayout(layoutFlags, out rootOuterRadius);
			}
		}
		else
		{
			if (flag)
			{
				CalculateDesiredBounds(desiredSize, layoutFlags, 0.0, 1.0);
			}
			InitializeFinalLayout(layoutFlags, out rootOuterRadius);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	private void InitializeFinalLayout(int rootLayoutFlags, out double rootOuterRadius)
	{
		CalculateFinalBounds(double.NaN, 1.0, 0.0, rootLayoutFlags);
		rootOuterRadius = _bounds.ExteriorHeight;
		CalculateBoundingRect(rootOuterRadius);
	}

	protected override void InitializeBoundsCore(RegionGeometryBase geometry, out Point rootOffset, out double rootOuterRadius, out double baseAngle)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		InitializeLayout(out rootOuterRadius);
		CartesianGeometry cartesianGeometry = geometry as CartesianGeometry;
		double num = cartesianGeometry.GetValueOrDefault((CartesianGeometry g) => g.LayoutSettings.RelativeHorizontalPosition, double.NaN);
		for (RegionGeometry parent = geometry.Parent; parent != null; parent = parent.Parent)
		{
			if (parent is RadialGeometry radialGeometry)
			{
				if (double.IsNaN(num))
				{
					num = radialGeometry._bounds.AreaRelativeBaseAngle;
				}
				else
				{
					double areaRelativeSweepAngle = radialGeometry._bounds.AreaRelativeSweepAngle;
					if (!double.IsNaN(areaRelativeSweepAngle))
					{
						num *= areaRelativeSweepAngle;
					}
					num += radialGeometry._bounds.AreaRelativeBaseAngle;
				}
			}
			else
			{
				cartesianGeometry = parent.AssertType<CartesianGeometry>(new string[0]);
				num = cartesianGeometry.LayoutSettings.RelativeHorizontalPosition;
			}
		}
		rootOffset = new Point(0.0 - _boundingRect.X, 0.0 - _boundingRect.Y);
		if (cartesianGeometry == null)
		{
			baseAngle = (double.IsNaN(num) ? 0.0 : num);
		}
		else
		{
			baseAngle = 90.0 - num * 360.0;
		}
	}

	private void CalculateDesiredBounds(Size desiredSize, int layoutFlags, double parentRelativeAngle, double parentRelativeSweep)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		_bounds = new RadialBounds(LayoutSettings, layoutFlags);
		_bounds.ApplyDesiredSize(desiredSize);
		if (Children != null)
		{
			int childLayoutFlags = _bounds.ChildLayoutFlags;
			double num = parentRelativeAngle + _bounds.AreaRelativeBaseAngle * parentRelativeSweep;
			double num2 = 90.0 - num * 360.0;
			double areaRelativeSweepAngle = _bounds.AreaRelativeSweepAngle;
			_smallestChildAreaIdentifier = int.MaxValue;
			_largestChildAreaIdentifier = int.MinValue;
			foreach (RegionGeometryBase child in Children)
			{
				if (child is RadialGeometry radialGeometry)
				{
					radialGeometry.CalculateDesiredBounds(radialGeometry.DesiredSize, childLayoutFlags, num, areaRelativeSweepAngle);
					_bounds.AggregateChildDesiredBounds(ref radialGeometry._bounds, num2);
					int areaIdentifier = radialGeometry._bounds.AreaIdentifier;
					areaIdentifier.UseIfSmaller(ref _smallestChildAreaIdentifier);
					areaIdentifier.UseIfLarger(ref _largestChildAreaIdentifier);
				}
				else
				{
					CartesianGeometry cartesianGeometry = child.AssertType<CartesianGeometry>(new string[0]);
					cartesianGeometry.CalculateDesiredBounds(cartesianGeometry.DesiredSize, childLayoutFlags, num2);
					_bounds.AggregateChildDesiredBounds(ref cartesianGeometry.Bounds, num2);
					int areaIdentifier2 = cartesianGeometry.Bounds.AreaIdentifier;
					areaIdentifier2.UseIfSmaller(ref _smallestChildAreaIdentifier);
					areaIdentifier2.UseIfLarger(ref _largestChildAreaIdentifier);
				}
			}
		}
		LayoutFlags = layoutFlags;
		_bounds.DesiredCalculationComplete();
	}

	private void CalculateFinalBounds(double height, double sweep, double offset, int layoutFlags)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		if (!_bounds.IsFinalCalculationDirty && sweep.Equals(_lastParentSweep) && height.Equals(_lastParentHeight) && offset == _lastOffset && layoutFlags == LayoutFlags)
		{
			return;
		}
		_boundingRect = Rect.Empty;
		_bounds.ApplyParentSize(height, sweep, offset, layoutFlags);
		if (Children != null)
		{
			double childHeight = _bounds.ChildHeight;
			double num = sweep * _bounds.AreaRelativeSweepAngle;
			Size parent = new Size(childHeight, childHeight);
			int childLayoutFlags = _bounds.ChildLayoutFlags;
			double[] array = new double[1 + _largestChildAreaIdentifier - _smallestChildAreaIdentifier];
			foreach (RegionGeometryBase child in Children)
			{
				if (child is RadialGeometry radialGeometry)
				{
					int num2 = radialGeometry._bounds.AreaIdentifier - _smallestChildAreaIdentifier;
					double num3 = radialGeometry._bounds.AreaCalculatedRelativeBaseAngle - radialGeometry._bounds.HorizontalPositionOffset;
					radialGeometry._bounds.HorizontalPositionOffset = _bounds.AreaCalculatedRelativeBaseAngle + num3 * num;
					radialGeometry.CalculateFinalBounds(childHeight, num, array[num2], childLayoutFlags);
					_bounds.AggregateChildFinalBounds(ref radialGeometry._bounds);
					array[num2] += radialGeometry._bounds.AreaOffset;
				}
				else
				{
					CartesianGeometry cartesianGeometry = child.AssertType<CartesianGeometry>(new string[0]);
					int num4 = cartesianGeometry.Bounds.AreaIdentifier - _smallestChildAreaIdentifier;
					cartesianGeometry.CalculateFinalBounds(parent, array[num4], childLayoutFlags);
					_bounds.AggregateChildFinalBounds(ref cartesianGeometry.Bounds);
					array[num4] += cartesianGeometry.Bounds.AreaOffset;
				}
			}
		}
		_lastParentSweep = sweep;
		_lastParentHeight = height;
		_lastOffset = offset;
		LayoutFlags = layoutFlags;
		_bounds.FinalCalculationComplete();
	}

	private void CalculateBoundingRect(double rootOuterRadius)
	{
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (!_boundingRect.IsEmpty)
		{
			return;
		}
		if (Children != null)
		{
			foreach (RegionGeometryBase child in Children)
			{
				if (child is RadialGeometry radialGeometry)
				{
					double innerRadius = _bounds.InnerRadius;
					if (radialGeometry._bounds.VerticalPositionOffset < innerRadius)
					{
						radialGeometry._bounds.VerticalPositionOffset += innerRadius;
					}
					if (_bounds.IsEdge && radialGeometry._bounds.IsEdge && radialGeometry._bounds.InnerRadius < 0.0)
					{
						radialGeometry._bounds.VerticalPositionOffset += radialGeometry._bounds.ExteriorHeight;
					}
					radialGeometry.CalculateBoundingRect(rootOuterRadius);
					_boundingRect.Union(radialGeometry._boundingRect);
					continue;
				}
				CartesianGeometry cartesianGeometry = child.AssertType<CartesianGeometry>(new string[0]);
				if (cartesianGeometry.Bounds.IsEdge || !cartesianGeometry.Bounds.LayoutFlags.HasFlag(RegionLayoutFlags.ClipLayout))
				{
					double areaCalculatedRelativeBaseAngle = _bounds.AreaCalculatedRelativeBaseAngle;
					double areaCalculatedRelativeSweepAngle = _bounds.AreaCalculatedRelativeSweepAngle;
					double num = areaCalculatedRelativeBaseAngle + cartesianGeometry.LayoutSettings.RelativeHorizontalPosition * areaCalculatedRelativeSweepAngle;
					double screenBaseAngle = 90.0 - 360.0 * num;
					Matrix transformMatrix = GetTransformMatrix(new Point(rootOuterRadius, rootOuterRadius), this, screenBaseAngle, cartesianGeometry);
					Rect exteriorRect = cartesianGeometry.Bounds.ExteriorRect;
					double x = (exteriorRect.Y = 0.0);
					exteriorRect.X = x;
					Rect val = transformMatrix.Transform(exteriorRect);
					_boundingRect.Union(val);
				}
			}
		}
		Rect exteriorRect2 = _bounds.GetExteriorRect(rootOuterRadius, LayoutSettings as GeometryLayoutSettingsProvider);
		_boundingRect.Union(exteriorRect2);
	}

	private static Matrix GetTransformMatrix(Point rootOffset, RadialGeometry parent, double screenBaseAngle, CartesianGeometry child)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		Rect exteriorRect = child.Bounds.ExteriorRect;
		double num = exteriorRect.Width / 2.0;
		double num2 = exteriorRect.Height / 2.0;
		Matrix val = default;
		val.OffsetX = 0.0 - num;
		val.OffsetY = 0.0 - num2;
		Matrix matrix = val;
		double num3 = parent._bounds.Orient(screenBaseAngle);
		RelativeOrientation orientation = child.Bounds.Orientation;
		double rotationAngle = orientation.GetRotationAngle(num3);
		double num4 = rotationAngle - num3;
		if (child.Bounds.IsEdge)
		{
			double num5 = Math.Abs(child.Bounds.Vertical.InteriorPositionOffset);
			if (num4 < 0.0 == child.Bounds.LayoutFlags.HasFlag(RegionLayoutFlags.Far))
			{
				num5 = 0.0 - num5;
			}
			matrix.OffsetY += num5;
			num4 %= 180.0;
		}
		else
		{
			num4 = parent._bounds.Orient(num4);
			num4 = AngleUtility.ModAngleToBetween0And360(num4);
		}
		Matrix val2 = MathUtility.CreateRotationMatrix(num4);
		if (child.Bounds.SmoothRotation)
		{
			double num6 = (double)child.Bounds.Horizontal.InteriorPositionAlignment / 2.0;
			double num7 = (double)child.Bounds.Vertical.InteriorPositionAlignment / 2.0;
			if (child.Bounds.IsEdge)
			{
				double num8 = num6;
				num6 = num7;
				num7 = num8;
			}
			double num9 = 0.5 - num6;
			double num10 = num7 - 0.5;
			Size val3 = MathUtility.Transform(size: new Size(exteriorRect.Width, exteriorRect.Height), matrix: val2);
			val2.OffsetX = val3.Width * num9;
			val2.OffsetY = val3.Height * num10;
		}
		double num11 = (child.Bounds.IsEdge ? parent._bounds.InnerRadius : (child.Bounds.Vertical.InteriorPositionAbsolute + parent._bounds.InnerRadius));
		val2.OffsetY -= num11;
		Matrix matrix2 = MathUtility.CreateRotationMatrix(screenBaseAngle);
		matrix2.OffsetX = rootOffset.X;
		matrix2.OffsetY = rootOffset.Y;
		Matrix result = matrix.Multiply(val2).Multiply(matrix2);
		double x = (exteriorRect.Y = 0.0);
		exteriorRect.X = x;
		return result;
	}

	private static bool IsClosedLoop(Point[] allPoints, int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Point val = allPoints[index];
		Point val2 = allPoints[index + 1];
		if (MathUtility.AreClose(val.Y, val2.Y))
		{
			return MathUtility.AreClose(1.0, Math.Abs(val.X - val2.X));
		}
		return false;
	}
}
