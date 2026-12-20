using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions.Internal;

internal sealed class CartesianGeometry : RegionGeometryBase
{
	private static readonly double _cubicBezierCircleConstant = 4.0 * ((Math.Sqrt(2.0) - 1.0) / 3.0);

	private readonly double _aspectRatio;

	private int _smallestChildAreaIdentifier;

	private int _largestChildAreaIdentifier;

	internal CartesianBounds Bounds;

	private Size _lastParentSize;

	private double _lastOffset;

	protected override bool IsDesiredCalculationDirty => Bounds.IsDesiredCalculationDirty;

	public CartesianGeometry(IRegionLayoutSettingsProvider layoutSettings, CartesianLayoutMode layoutMode, double aspectRatio)
		: base(null, layoutSettings)
	{
		LayoutFlags = CartesianBounds.GetLayoutModeFlags(layoutMode);
		_aspectRatio = aspectRatio;
	}

	public CartesianGeometry(RegionGeometryBase parent, IRegionLayoutSettingsProvider layoutSettings)
		: base(parent, layoutSettings)
	{
	}

	public override RegionGeometry GetChildGeometry(IRegionLayoutSettingsProvider layoutSettings)
	{
		layoutSettings.GuardParam("layoutSettings").NotNull();
		return new CartesianGeometry(this, layoutSettings);
	}

	public override Rect GetScreenLayoutBounds()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		InitializeBounds(out var _, out var _);
		Rect exteriorRect = Bounds.ExteriorRect;
		exteriorRect.X = 0.0;
		exteriorRect.Y = 0.0;
		return exteriorRect;
	}

	protected override Matrix GetTransformMatrix(RegionGeometryBase geometry, Point rootOffset, double rootHeight, double baseAngle)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		CartesianGeometry cartesianGeometry = geometry.AssertType<CartesianGeometry>(new string[0]);
		RelativeOrientation relativeOrientation = cartesianGeometry.LayoutSettings.RelativeOrientation;
		double rotationAngle = relativeOrientation.GetRotationAngle(baseAngle);
		return cartesianGeometry.GetTransformMatrix(rootOffset, rootHeight, baseAngle, rotationAngle);
	}

	protected override Point RelativeToScreenCore(RegionGeometryBase geometry, Point relative, Point rootOffset, double rootHeight, double baseAngle)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		CartesianGeometry cartesianGeometry = geometry.AssertType<CartesianGeometry>(new string[0]);
		Point val = cartesianGeometry.Bounds.RelativeToAbsolute(relative);
		return new Point(rootOffset.X + val.X, rootHeight - rootOffset.Y - val.Y);
	}

	protected override Point ScreenToRelativeCore(RegionGeometryBase geometry, Point screen, Point rootOffset, double rootHeight, double baseAngle)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		CartesianGeometry cartesianGeometry = geometry.AssertType<CartesianGeometry>(new string[0]);
		Point absolute = new Point(screen.X - rootOffset.X, rootHeight - rootOffset.Y - screen.Y);
		return cartesianGeometry.Bounds.AbsoluteToRelative(absolute);
	}

	protected override RegionFrameworkGeometry GetFrameworkGeometryCore(RegionFrameworkGeometry existingGeometry, Point start, Point[] points)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected Obj, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected Obj, but got Unknown
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Expected Obj, but got Unknown
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Expected Obj, but got Unknown
		GeometryLayoutSettingsProvider geometryLayoutSettingsProvider = (existingGeometry.LayoutSettings as GeometryLayoutSettingsProvider) ?? new GeometryLayoutSettingsProvider(existingGeometry.LayoutSettings);
		double target = start.X;
		double target2 = start.X;
		double target3 = start.Y;
		double target4 = start.Y;
		for (int i = 0; i < points.Length; i++)
		{
			Point val = points[i];
			val.X.UseIfSmaller(ref target);
			val.X.UseIfLarger(ref target2);
			val.Y.UseIfSmaller(ref target3);
			val.Y.UseIfLarger(ref target4);
		}
		geometryLayoutSettingsProvider.RelativeHorizontalPosition = target;
		geometryLayoutSettingsProvider.RelativeVerticalPosition = target3;
		geometryLayoutSettingsProvider.RelativeWidth = Math.Round(target2 - target, 15);
		geometryLayoutSettingsProvider.RelativeHeight = Math.Round(target4 - target3, 15);
		bool flag = start == points[^1];
		int num = points.Length + ((!flag) ? 1 : 0);
		bool flag2 = geometryLayoutSettingsProvider.EnsureLength(num);
		Point[] normalizedPoints = geometryLayoutSettingsProvider.NormalizedPoints;
		flag2 |= NormalizeAndReplace(start, target, target3, ref normalizedPoints[0]);
		for (int j = 1; j < num; j++)
		{
			Point point = points[j - 1];
			flag2 |= NormalizeAndReplace(point, target, target3, ref normalizedPoints[j]);
		}
		RegionGeometryBase root = GetRoot();
		Pair<int, DoubleCollection> pair = Pair.Create<int, DoubleCollection>(root.LayoutFlags, existingGeometry.CornerRounding);
		Pair<int, DoubleCollection>? pair2 = geometryLayoutSettingsProvider.State as Pair<int, DoubleCollection>?;
		flag2 |= !pair.Equals(pair2);
		geometryLayoutSettingsProvider.State = pair;
		if (!flag2)
		{
			Rect bounds = existingGeometry.Geometry.Bounds;
			Rect screenLayoutBounds = existingGeometry.Bounds.GetScreenLayoutBounds();
			flag2 = bounds.Width > screenLayoutBounds.Width || bounds.Height > screenLayoutBounds.Height;
		}
		RegionGeometry childGeometry = GetChildGeometry(geometryLayoutSettingsProvider);
		Geometry geometry;
		if (!flag2)
		{
			geometry = existingGeometry.Geometry;
		}
		else
		{
			InitializeBounds(out var _, out var _);
			double num2 = (double.IsNaN(geometryLayoutSettingsProvider.RelativeWidth) ? 1.0 : geometryLayoutSettingsProvider.RelativeWidth) * existingGeometry.StretchFactor;
			double num3 = (double.IsNaN(geometryLayoutSettingsProvider.RelativeHeight) ? 1.0 : geometryLayoutSettingsProvider.RelativeHeight) * existingGeometry.StretchFactor;
			DoubleCollection cornerRounding = existingGeometry.CornerRounding;
			bool flag3 = cornerRounding != null && ((PresentationFrameworkCollection<double>)(object)cornerRounding).Count > 0;
			double horizontalSizeRange = (flag3 ? 1.0 : num2);
			double verticalSizeRange = (flag3 ? 1.0 : num3);
			Point startPoint = Bounds.RelativeToLocal(normalizedPoints[0], horizontalSizeRange, verticalSizeRange);
			Point[] array = new Point[num - 1];
			for (int k = 1; k < num; k++)
			{
				ref Point reference = ref array[k - 1];
				reference = Bounds.RelativeToLocal(normalizedPoints[k], horizontalSizeRange, verticalSizeRange);
			}
			PointCollection val2 = new PointCollection();
			((ICollection<Point>)val2).AddRange(array);
			PolyLineSegment val3 = new PolyLineSegment();
			val3.Points = val2;
			PolyLineSegment val4 = val3;
			PathFigure val5 = new PathFigure();
			val5.IsClosed = flag;
			val5.StartPoint = startPoint;
			((PresentationFrameworkCollection<PathSegment>)(object)val5.Segments).Add((PathSegment)(object)val4);
			PathFigure val6 = val5;
			PathGeometry val7 = new PathGeometry();
			((PresentationFrameworkCollection<PathFigure>)(object)val7.Figures).Add(val6);
			geometry = (Geometry)(object)val7;
		}
		RegionFrameworkGeometry regionFrameworkGeometry = new RegionFrameworkGeometry((RegionFrameworkGeometry _) => geometry, childGeometry);
		regionFrameworkGeometry.Apply(existingGeometry);
		return regionFrameworkGeometry;
	}

	protected override int Dirty(RegionLayoutSettings settings)
	{
		return Bounds.Dirty(LayoutSettings, settings);
	}

	protected override void Dirty(int dirtyFlags)
	{
		Bounds.Dirty(dirtyFlags);
	}

	private static Size ConstrainSize(Size desired, double aspectRatio)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Min(desired.Width, desired.Height * aspectRatio);
		return (Size)((num >= 0.0) ? new Size(num, num / aspectRatio) : desired);
	}

	protected override void InitializeBoundsCore(RegionGeometryBase geometry, out Point rootOffset, out double rootHeight, out double baseAngle)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		CartesianGeometry cartesianGeometry = geometry.AssertType<CartesianGeometry>(new string[0]);
		int layoutFlags = LayoutFlags;
		if (Bounds.IsDesiredCalculationDirty)
		{
			Size desiredSize = ConstrainSize(DesiredSize, _aspectRatio);
			if (IsDefaultSize && !desiredSize.IsEmpty && CartesianBounds.IsOrientationInverted(layoutFlags))
			{
				desiredSize = new Size(desiredSize.Height, desiredSize.Width);
			}
			CalculateDesiredBounds(desiredSize, layoutFlags, 0.0);
		}
		CalculateFinalBounds(Size.Empty, 0.0, layoutFlags);
		rootHeight = Bounds.ExteriorHeight;
		rootOffset = Bounds.ExteriorOffset;
		baseAngle = cartesianGeometry.Bounds.AreaBaseAngle;
		for (CartesianGeometry cartesianGeometry2 = cartesianGeometry.Parent.AssertTypeOrNull<CartesianGeometry>(new string[0]); cartesianGeometry2 != null; cartesianGeometry2 = cartesianGeometry2.Parent.AssertTypeOrNull<CartesianGeometry>(new string[0]))
		{
			Point interiorOffset = cartesianGeometry2.Bounds.InteriorOffset;
			rootOffset.X += interiorOffset.X;
			rootOffset.Y += interiorOffset.Y;
			baseAngle += cartesianGeometry2.Bounds.AreaBaseAngle;
		}
	}

	public void CalculateDesiredBounds(Size desiredSize, int layoutFlags, double parentBaseAngle)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Bounds = new CartesianBounds(LayoutSettings, layoutFlags, parentBaseAngle);
		Bounds.ApplyDesiredSize(desiredSize);
		if (Children != null)
		{
			int childLayoutFlags = Bounds.ChildLayoutFlags;
			double num = parentBaseAngle + Bounds.AreaBaseAngle;
			_smallestChildAreaIdentifier = int.MaxValue;
			_largestChildAreaIdentifier = int.MinValue;
			foreach (CartesianGeometry child in Children)
			{
				child.CalculateDesiredBounds(child.DesiredSize, childLayoutFlags, num);
				Bounds.AggregateChildDesiredBounds(ref child.Bounds, num);
				int areaIdentifier = child.Bounds.AreaIdentifier;
				areaIdentifier.UseIfSmaller(ref _smallestChildAreaIdentifier);
				areaIdentifier.UseIfLarger(ref _largestChildAreaIdentifier);
			}
		}
		LayoutFlags = layoutFlags;
		Bounds.DesiredCalculationComplete();
	}

	public void CalculateFinalBounds(Size parent, double offset, int layoutFlags)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (!Bounds.IsFinalCalculationDirty && !(parent != _lastParentSize) && offset == _lastOffset && layoutFlags == LayoutFlags)
		{
			return;
		}
		Bounds.ApplyParentSize(parent, offset, layoutFlags);
		if (Children != null)
		{
			Size childArea = Bounds.ChildArea;
			int childLayoutFlags = Bounds.ChildLayoutFlags;
			double[] array = new double[1 + _largestChildAreaIdentifier - _smallestChildAreaIdentifier];
			foreach (CartesianGeometry child in Children)
			{
				int num = child.Bounds.AreaIdentifier - _smallestChildAreaIdentifier;
				child.CalculateFinalBounds(childArea, array[num], childLayoutFlags);
				Bounds.AggregateChildFinalBounds(ref child.Bounds);
				array[num] += child.Bounds.AreaOffset;
			}
		}
		_lastParentSize = parent;
		_lastOffset = offset;
		LayoutFlags = layoutFlags;
		Bounds.FinalCalculationComplete();
	}

	private Rect GetScreenLayoutBounds(Point rootOffset)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Rect exteriorRect = Bounds.ExteriorRect;
		exteriorRect.X += rootOffset.X;
		exteriorRect.Y += rootOffset.Y;
		return exteriorRect;
	}

	internal Matrix GetTransformMatrix(Point rootOffset, double rootHeight, double baseAngle, double orientationAngle)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		Point rootOffset2 = Bounds.OrientPoint(rootOffset);
		Rect screenLayoutBounds = GetScreenLayoutBounds(rootOffset2);
		double width = screenLayoutBounds.Width / 2.0;
		double height = screenLayoutBounds.Height / 2.0;
		Matrix val = default;
		val.OffsetX = 0.0 - width;
		val.OffsetY = 0.0 - height;
		Matrix matrix = val;
		Matrix matrix2 = MathUtility.CreateRotationMatrix(orientationAngle);
		Point val2;
		if (Bounds.OrientSize(ref width, ref height) || orientationAngle == baseAngle || !Bounds.SmoothRotation)
		{
			val2 = default;
		}
		else
		{
			Matrix matrix3 = MathUtility.CreateRotationMatrix(orientationAngle - baseAngle);
			Size size = new Size(width, height);
			Size val3 = matrix3.Transform(size);
			val2 = new Point(GetAlignedDifference(LayoutSettings.RelativeHorizontalAlignment, val3.Width, width), GetAlignedDifference(LayoutSettings.RelativeVerticalAlignment, val3.Height, height));
		}
		Point point = new Point(val2.X + screenLayoutBounds.X + width, val2.Y + screenLayoutBounds.Y + height);
		point = Bounds.OrientPoint(point);
		matrix2.OffsetX = point.X;
		matrix2.OffsetY = rootHeight - point.Y;
		return matrix.Multiply(matrix2);
	}

	private static double GetAlignedDifference(RelativeAlignment alignment, double left, double right)
	{
		return alignment switch
		{
			RelativeAlignment.Near => left - right, 
			RelativeAlignment.Far => right - left, 
			_ => 0.0, 
		};
	}

	private static bool NormalizeAndReplace(Point point, double xMin, double yMin, ref Point target)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(Math.Round(point.X - xMin, 15), Math.Round(point.Y - yMin, 15));
		bool flag = val != target;
		if (flag)
		{
			target = val;
		}
		return flag;
	}

	private static void GetRoundingPoints(Point from, Point to, int index, double xRange, double yRange, DoubleCollection cornerRounding, out Point control, out Point destination)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		double num = ((PresentationFrameworkCollection<double>)(object)cornerRounding)[index % ((PresentationFrameworkCollection<double>)(object)cornerRounding).Count];
		double num2 = num * _cubicBezierCircleConstant;
		if (from.X == to.X && from.Y < to.Y)
		{
			control = new Point(from.X, from.Y + num2);
			destination = new Point(from.X, from.Y + num);
		}
		else if (from.X == to.X)
		{
			control = new Point(from.X, from.Y - num2);
			destination = new Point(from.X, from.Y - num);
		}
		else if (from.X < to.X)
		{
			control = new Point(from.X + num2, from.Y);
			destination = new Point(from.X + num, from.Y);
		}
		else
		{
			control = new Point(from.X - num2, from.Y);
			destination = new Point(from.X - num, from.Y);
		}
		control.X *= xRange;
		control.Y *= yRange;
		destination.X *= xRange;
		destination.Y *= yRange;
	}
}
