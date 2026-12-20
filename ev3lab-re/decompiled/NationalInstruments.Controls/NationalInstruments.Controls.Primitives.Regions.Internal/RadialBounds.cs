using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls.Primitives.Regions.Internal;

internal struct RadialBounds
{
	private struct Polar(double radius, double angle)
	{
		public readonly double Radius = radius;

		public readonly double Angle = angle;

		public Polar Midpoint(Polar other)
		{
			return new Polar((Radius + other.Radius) / 2.0, (Angle + other.Angle) / 2.0);
		}

		public void Apply(ref Rect rect)
		{
			ApplyPoint(ref rect, Radius, Angle);
		}

		public bool ApplyAndTest(ref Rect rect)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			Rect val = rect;
			Apply(ref rect);
			return rect != val;
		}
	}

	private const RegionLayoutSettings DesiredEffectingSettings = RegionLayoutSettings.MinWidth | RegionLayoutSettings.MaxWidth | RegionLayoutSettings.MinHeight | RegionLayoutSettings.MaxHeight | RegionLayoutSettings.RelativeWidth | RegionLayoutSettings.RelativeHeight | RegionLayoutSettings.RelativeOrientation | RegionLayoutSettings.Margin | RegionLayoutSettings.Padding | RegionLayoutSettings.LayoutOptions;

	private const RegionLayoutSettings FinalEffectingSettings = RegionLayoutSettings.RelativeHorizontalPosition | RegionLayoutSettings.RelativeVerticalPosition | RegionLayoutSettings.RelativeHorizontalAlignment | RegionLayoutSettings.RelativeVerticalAlignment;

	private static readonly int _nonCartesianParentFlags = CartesianBounds.GetNonCartesianParentFlags();

	private RegionDimension _horizontal;

	private RegionDimension _vertical;

	private double _desiredVerticalInteriorPositionOffset;

	private RegionLayoutFlags _layoutFlags;

	private RelativeOrientation _orientation;

	public bool IsEdge => (_layoutFlags & RegionLayoutFlags.EdgeMask) != 0;

	public bool IsVertical => _layoutFlags.HasFlag(RegionLayoutFlags.Vertical);

	public int ChildLayoutFlags => (int)_layoutFlags | _nonCartesianParentFlags;

	public double ChildHeight => _vertical.ChildArea;

	public double ExteriorOffset => _vertical.SmallestPosition.NegativeMagnitude();

	public double ExteriorHeight => _vertical.LargestExteriorSize;

	public int AreaIdentifier
	{
		get
		{
			int num = ((!_layoutFlags.HasFlag(RegionLayoutFlags.HorizontalNearEdge)) ? (_layoutFlags.HasFlag(RegionLayoutFlags.HorizontalFarEdge) ? 1 : (_layoutFlags.HasFlag(RegionLayoutFlags.VerticalNearEdge) ? 2 : ((!_layoutFlags.HasFlag(RegionLayoutFlags.VerticalFarEdge)) ? (-1) : 3))) : 0);
			if (_layoutFlags.HasFlag(RegionLayoutFlags.Inside))
			{
				num += 4;
			}
			return num;
		}
	}

	public double AreaOffset
	{
		get
		{
			if (!IsEdge)
			{
				return 0.0;
			}
			return _vertical.InteriorSizeAbsolute;
		}
	}

	public double AreaBaseAngle
	{
		get
		{
			double num;
			if (_layoutFlags.HasFlag(RegionLayoutFlags.VerticalNearEdge))
			{
				num = -90.0;
			}
			else if (_layoutFlags.HasFlag(RegionLayoutFlags.VerticalFarEdge) || _layoutFlags.HasFlag(RegionLayoutFlags.VerticalContentDefinition))
			{
				num = 90.0;
			}
			else
			{
				num = ((!_layoutFlags.HasFlag(RegionLayoutFlags.HorizontalNearEdge)) ? 0.0 : 180.0);
			}
			if (_layoutFlags.HasFlag(RegionLayoutFlags.InEdgeDefinition | RegionLayoutFlags.InContentDefinition | RegionLayoutFlags.InvertOrientation))
			{
				num -= 90.0;
			}
			return num;
		}
	}

	public double AreaRelativeSweepAngle => _horizontal.InteriorSizeRelative.Value;

	public double AreaRelativeBaseAngle
	{
		get
		{
			if (_layoutFlags.HasFlag(RegionLayoutFlags.Definition))
			{
				double num = AreaRelativeSweepAngle;
				if (double.IsNaN(num))
				{
					num = 0.0;
				}
				return Relative.Align(_horizontal.InteriorPositionRelative.Value, _horizontal.InteriorPositionAlignment, num);
			}
			return _horizontal.InteriorPositionRelative.Value;
		}
	}

	public double AreaCalculatedRelativeBaseAngle => _horizontal.InteriorPositionAbsolute + _horizontal.InteriorPositionOffset;

	public double AreaCalculatedRelativeSweepAngle => _horizontal.InteriorSizeAbsolute;

	public double InnerRadius => _vertical.InteriorNearSpacing + _vertical.AlignedInteriorPosition;

	public double HorizontalPositionOffset
	{
		get
		{
			return _horizontal.InteriorPositionOffset;
		}
		set
		{
			_horizontal.InteriorPositionOffset = value;
		}
	}

	public double VerticalPositionOffset
	{
		get
		{
			return _vertical.InteriorPositionOffset;
		}
		set
		{
			_vertical.InteriorPositionOffset = value;
		}
	}

	public bool IsDesiredCalculationDirty => !_layoutFlags.HasFlag(RegionLayoutFlags.CalculatedDesired);

	public bool IsFinalCalculationDirty => !_layoutFlags.HasFlag(RegionLayoutFlags.CalculatedFinal);

	private RegionLayoutFlags EdgeChildOrientationFlag
	{
		get
		{
			if (!_layoutFlags.HasFlag(RegionLayoutFlags.Content | RegionLayoutFlags.Definition))
			{
				return RegionLayoutFlags.Horizontal;
			}
			return _layoutFlags & RegionLayoutFlags.OrientationMask;
		}
	}

	public RadialBounds(IRegionLayoutSettingsProvider layoutSettings, int parentLayoutFlags)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		_layoutFlags = GetLayoutFlags(layoutSettings, parentLayoutFlags);
		_orientation = layoutSettings.RelativeOrientation;
		_desiredVerticalInteriorPositionOffset = 0.0;
		bool flag = _layoutFlags.HasFlag(RegionLayoutFlags.Horizontal);
		_horizontal = new RegionDimension(layoutSettings, flag);
		_vertical = new RegionDimension(layoutSettings, !flag);
		_horizontal.InteriorSizeOffset = double.NaN;
		if (!_horizontal.InteriorSizeRelative.IsValid)
		{
			_horizontal.InteriorSizeRelative = 1.0;
		}
		GetSpacingFromThickness(layoutSettings.Padding, out _horizontal.NearPadding, out _horizontal.FarPadding, out _vertical.NearPadding, out _vertical.FarPadding);
		GetSpacingFromThickness(layoutSettings.Margin, out _horizontal.NearMargin, out _horizontal.FarMargin, out _vertical.NearMargin, out _vertical.FarMargin);
		if (_layoutFlags.HasFlag(RegionLayoutFlags.Definition))
		{
			if (_layoutFlags.HasFlag(RegionLayoutFlags.InvertPositions))
			{
				_horizontal.InteriorPositionRelative.Value += _horizontal.InteriorSizeRelative.Value;
				_layoutFlags ^= RegionLayoutFlags.InvertHorizontal | RegionLayoutFlags.InvertPositions;
			}
			if (_layoutFlags.HasFlag(RegionLayoutFlags.InvertOrientation))
			{
				_layoutFlags ^= RegionLayoutFlags.OrientationMask;
				if (_layoutFlags.HasFlag(RegionLayoutFlags.Vertical))
				{
					_layoutFlags |= RegionLayoutFlags.OrientVertical;
				}
				else
				{
					_layoutFlags &= ~RegionLayoutFlags.OrientVertical;
				}
			}
		}
		InvertIfRelativeIsInverted(RegionLayoutFlags.InvertHorizontal, negate: false, ref _horizontal.InteriorSizeRelative);
		InvertIfRelativeIsInverted(RegionLayoutFlags.InvertVertical, negate: true, ref _vertical.InteriorSizeRelative);
		if (_layoutFlags.HasFlag(RegionLayoutFlags.InvertVertical))
		{
			_vertical.InteriorPositionAlignment = Relative.GetInverseAlignment(_vertical.InteriorPositionAlignment);
			Swap(ref _vertical.NearPadding, ref _vertical.FarPadding);
			Swap(ref _vertical.NearMargin, ref _vertical.FarMargin);
		}
		if (_layoutFlags.HasFlag(RegionLayoutFlags.Near))
		{
			_layoutFlags ^= RegionLayoutFlags.InvertVertical;
		}
	}

	public Rect GetExteriorRect(double rootOuterRadius, GeometryLayoutSettingsProvider geometryLayoutSettings)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		double exteriorSizeAbsolute = _vertical.ExteriorSizeAbsolute;
		double alignedInteriorPosition = _vertical.AlignedInteriorPosition;
		double alignedInteriorPosition2 = _horizontal.AlignedInteriorPosition;
		double interiorSizeAbsolute = _horizontal.InteriorSizeAbsolute;
		double startAngle = 360.0 * alignedInteriorPosition2;
		double sweepAngle = 360.0 * interiorSizeAbsolute;
		return (geometryLayoutSettings == null) ? GetExteriorRectCore(rootOuterRadius, exteriorSizeAbsolute, alignedInteriorPosition, startAngle, sweepAngle) : GetExteriorRectCore(rootOuterRadius, geometryLayoutSettings.NormalizedPoints, exteriorSizeAbsolute, alignedInteriorPosition, startAngle, sweepAngle);
	}

	public Size GetUnitExteriorSize()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		double rootOuterRadius = 1.0;
		double height = 1.0;
		double innerRadius = 0.0;
		double startAngle = 360.0 * AreaRelativeBaseAngle;
		double sweepAngle = 360.0 * AreaRelativeSweepAngle;
		Rect exteriorRectCore = GetExteriorRectCore(rootOuterRadius, height, innerRadius, startAngle, sweepAngle);
		return new Size(exteriorRectCore.Width, exteriorRectCore.Height);
	}

	private static Rect GetExteriorRectCore(double rootOuterRadius, double height, double innerRadius, double startAngle, double sweepAngle)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		double outerRadius = innerRadius + height;
		double second = startAngle + sweepAngle;
		if (startAngle > second)
		{
			Swap(ref startAngle, ref second);
		}
		Rect rect = Rect.Empty;
		int num = (int)Math.Ceiling(startAngle / 90.0);
		int num2 = (int)Math.Floor(second / 90.0);
		for (int i = num; i <= num2; i++)
		{
			double angleDegrees = (double)i * 90.0;
			ApplyAngle(ref rect, innerRadius, outerRadius, angleDegrees);
		}
		if (startAngle != (double)num * 90.0)
		{
			ApplyAngle(ref rect, innerRadius, outerRadius, startAngle);
		}
		if (second != (double)num2 * 90.0)
		{
			ApplyAngle(ref rect, innerRadius, outerRadius, second);
		}
		rect.X += rootOuterRadius;
		rect.Y += rootOuterRadius;
		return rect;
	}

	private Rect GetExteriorRectCore(double rootOuterRadius, Point[] relativePoints, double height, double innerRadius, double startAngle, double sweepAngle)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = Rect.Empty;
		Stack<Polar> stack = new Stack<Polar>(relativePoints.Length);
		for (int i = 0; i < relativePoints.Length; i++)
		{
			Point val = relativePoints[i];
			Polar item = new Polar(innerRadius + height * val.Y, startAngle + sweepAngle * val.X);
			stack.Push(item);
			item.Apply(ref rect);
		}
		while (stack.Count > 1)
		{
			Polar polar = stack.Pop();
			Polar other = stack.Peek();
			Polar polar2 = polar.Midpoint(other);
			polar2.Apply(ref rect);
			Polar item2 = other.Midpoint(polar2);
			bool flag = item2.ApplyAndTest(ref rect);
			Polar item3 = polar2.Midpoint(polar);
			bool flag2 = item3.ApplyAndTest(ref rect);
			if (flag || flag2)
			{
				stack.Push(item2);
				stack.Push(polar2);
				if (flag2)
				{
					stack.Push(item3);
					stack.Push(polar);
				}
			}
		}
		rect.X += rootOuterRadius + _horizontal.ExteriorNearSpacing;
		rect.Y += rootOuterRadius + _vertical.ExteriorNearSpacing;
		rect.Width = Math.Max(rect.Width, _horizontal.ExteriorSpacing);
		rect.Height = Math.Max(rect.Height, _vertical.ExteriorSpacing);
		return rect;
	}

	public int Dirty(IRegionLayoutSettingsProvider layoutSettings, RegionLayoutSettings changedSettings)
	{
		RegionLayoutFlags regionLayoutFlags;
		if (layoutSettings is EdgeDefinition)
		{
			regionLayoutFlags = RegionLayoutFlags.CalculatedDesired | RegionLayoutFlags.CalculatedFinal;
		}
		else
		{
			regionLayoutFlags = (RegionLayoutFlags)0;
			bool flag = changedSettings == RegionLayoutSettings.Other || (changedSettings & (RegionLayoutSettings.MinWidth | RegionLayoutSettings.MaxWidth | RegionLayoutSettings.MinHeight | RegionLayoutSettings.MaxHeight | RegionLayoutSettings.RelativeWidth | RegionLayoutSettings.RelativeHeight | RegionLayoutSettings.RelativeOrientation | RegionLayoutSettings.Margin | RegionLayoutSettings.Padding | RegionLayoutSettings.LayoutOptions)) != 0;
			if (flag)
			{
				regionLayoutFlags |= RegionLayoutFlags.CalculatedDesired;
			}
			if (flag || (changedSettings & (RegionLayoutSettings.RelativeHorizontalPosition | RegionLayoutSettings.RelativeVerticalPosition | RegionLayoutSettings.RelativeHorizontalAlignment | RegionLayoutSettings.RelativeVerticalAlignment)) != 0)
			{
				regionLayoutFlags |= RegionLayoutFlags.CalculatedFinal;
				if (changedSettings.HasFlag(RegionLayoutSettings.RelativeVerticalAlignment) && _layoutFlags.HasFlag(RegionLayoutFlags.InEdgeDefinition))
				{
					regionLayoutFlags |= RegionLayoutFlags.CalculatedDesired;
				}
			}
		}
		if (!regionLayoutFlags.HasFlag(RegionLayoutFlags.CalculatedDesired))
		{
			RefreshFinalEffectingSettings(layoutSettings, changedSettings);
		}
		ClearFlags(regionLayoutFlags);
		return (int)regionLayoutFlags;
	}

	public void Dirty(int dirtyFlags)
	{
		ClearFlags((RegionLayoutFlags)dirtyFlags);
	}

	public void ApplyDesiredSize(Size desired)
	{
		desired.Width.UseIfLarger(ref _vertical.InteriorSizeAbsolute);
		desired.Height.UseIfLarger(ref _vertical.InteriorSizeAbsolute);
		_vertical.ApplyMinimumConstraints();
	}

	public void AggregateChildDesiredBounds(ref RadialBounds child, double baseAngle)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		bool flag = child._layoutFlags.HasFlag(RegionLayoutFlags.ClipLayout);
		if (IsEdge || child.IsEdge || !flag)
		{
			Size size = new Size(child._horizontal.InteriorSizeAbsolute, child._vertical.InteriorSizeAbsolute);
			double num = child._orientation.GetRotationAngle(baseAngle) - baseAngle;
			Matrix matrix = MathUtility.CreateRotationMatrix(num);
			Size childOrientedSize = matrix.Transform(size);
			if (child._layoutFlags.HasFlag(RegionLayoutFlags.Content | RegionLayoutFlags.Horizontal))
			{
				AggregateContentChildDesiredBounds(childOrientedSize, num, flag, ref child._horizontal, ref child._vertical);
			}
			else if (!child._layoutFlags.HasFlag(RegionLayoutFlags.Content | RegionLayoutFlags.Vertical) && child._layoutFlags.HasFlag(EdgeChildOrientationFlag))
			{
				AggregateEdgeSize(ref child, ref _vertical);
			}
		}
	}

	public void AggregateChildDesiredBounds(ref CartesianBounds child, double baseAngle)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = child.LayoutFlags.HasFlag(RegionLayoutFlags.ClipLayout);
		if (IsEdge || child.IsEdge || !flag)
		{
			Size size = new Size(child.Horizontal.InteriorSizeAbsolute, child.Vertical.InteriorSizeAbsolute);
			if (child.IsEdge)
			{
				_vertical.AggregateChildMinimumDimension(ref child.Horizontal, size.Width);
				PullChildMinimumOffsets(ref child.Horizontal, ref _vertical);
				return;
			}
			double num = child.Orientation.GetRotationAngle(baseAngle) - baseAngle;
			Matrix matrix = MathUtility.CreateRotationMatrix(num);
			Size childOrientedSize = matrix.Transform(size);
			AggregateContentChildDesiredBounds(childOrientedSize, num, flag, ref child.Horizontal, ref child.Vertical);
		}
	}

	public void DesiredCalculationComplete()
	{
		_vertical.UpdateOffsets();
		_desiredVerticalInteriorPositionOffset = _vertical.InteriorPositionOffset;
		_layoutFlags |= RegionLayoutFlags.CalculatedDesired;
	}

	public void ApplyParentSize(double height, double sweep, double offset, int layoutFlags)
	{
		_vertical.InteriorPositionOffset = _desiredVerticalInteriorPositionOffset;
		if (IsEdge && !double.IsNaN(_vertical.InteriorSizeOffset))
		{
			_vertical.InteriorSizeAbsolute += _vertical.InteriorPositionOffset;
			_vertical.InteriorSizeOffset = double.NaN;
			_vertical.InteriorPositionOffset = 0.0;
		}
		RegionLayoutFlags regionLayoutFlags = (RegionLayoutFlags)(layoutFlags & 0xC00);
		bool invertPosition = regionLayoutFlags.HasFlag(RegionLayoutFlags.InvertVertical);
		_horizontal.ApplyParentDimension(sweep, invertPosition: false);
		if (!double.IsNaN(height))
		{
			_vertical.ApplyParentDimension(height, invertPosition);
		}
		if (IsEdge && !_layoutFlags.HasFlag(RegionLayoutFlags.NullParent))
		{
			_vertical.InteriorPositionOffset = (_layoutFlags.HasFlag(RegionLayoutFlags.InvertVertical) ? (0.0 - offset) : offset);
		}
		_vertical.ApplyMaximumConstraints();
	}

	public void AggregateChildFinalBounds(ref RadialBounds child)
	{
		if (child.IsEdge || !child._layoutFlags.HasFlag(RegionLayoutFlags.ClipLayout))
		{
			RegionLayoutFlags regionLayoutFlags = (child.IsEdge ? EdgeChildOrientationFlag : RegionLayoutFlags.Horizontal);
			if (child._layoutFlags.HasFlag(regionLayoutFlags))
			{
				_horizontal.AggregateChildFinalDimension(ref child._horizontal);
				_vertical.AggregateChildFinalDimension(ref child._vertical);
			}
		}
	}

	public void AggregateChildFinalBounds(ref CartesianBounds child)
	{
		if (child.IsEdge || !child.LayoutFlags.HasFlag(RegionLayoutFlags.ClipLayout))
		{
			_vertical.AggregateChildFinalDimension(ref child.Horizontal);
			if (!child.IsEdge)
			{
				_vertical.AggregateChildFinalDimension(ref child.Vertical);
			}
		}
	}

	public void FinalCalculationComplete()
	{
		_layoutFlags |= RegionLayoutFlags.CalculatedFinal;
	}

	public Point RelativeToLocal(Point relative, double rootOuterRadius, double stretchFactor)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		double exteriorSizeAbsolute = _vertical.ExteriorSizeAbsolute;
		double alignedInteriorPosition = _vertical.AlignedInteriorPosition;
		double num = 360.0 * _horizontal.AlignedInteriorPosition;
		double num2 = 360.0 * _horizontal.InteriorSizeAbsolute;
		double x = relative.X;
		double num3 = InvertRelativeIfInverted(RegionLayoutFlags.InvertVertical, relative.Y);
		double angleDegrees = num + x * num2;
		double radius = alignedInteriorPosition + num3 * exteriorSizeAbsolute;
		Point point = GetPoint(angleDegrees, radius);
		point.X += rootOuterRadius;
		point.Y += rootOuterRadius;
		point.X *= stretchFactor;
		point.Y *= stretchFactor;
		return point;
	}

	public Point RelativeToAbsolute(Point relative, double rootOuterRadius)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		double exteriorSizeAbsolute = _vertical.ExteriorSizeAbsolute;
		double alignedInteriorPosition = _vertical.AlignedInteriorPosition;
		double num = 360.0 * _horizontal.AlignedInteriorPosition;
		double num2 = 360.0 * _horizontal.InteriorSizeAbsolute;
		double x = relative.X;
		double num3 = InvertRelativeIfInverted(RegionLayoutFlags.InvertVertical, relative.Y);
		double angleDegrees = num + x * num2;
		double radius = alignedInteriorPosition + num3 * exteriorSizeAbsolute;
		Point point = GetPoint(angleDegrees, radius);
		point.X += rootOuterRadius;
		point.Y += rootOuterRadius;
		return point;
	}

	public Point AbsoluteToRelative(Point absolute, double rootOuterRadius)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		double exteriorSizeAbsolute = _vertical.ExteriorSizeAbsolute;
		double alignedInteriorPosition = _vertical.AlignedInteriorPosition;
		double num = 360.0 * _horizontal.AlignedInteriorPosition;
		double num2 = 360.0 * _horizontal.InteriorSizeAbsolute;
		absolute.X -= rootOuterRadius;
		absolute.Y -= rootOuterRadius;
		InversePoint(absolute, out var angleDegrees, out var radius);
		double num3 = (MathUtility.AreClose(radius, 0.0) ? 0.0 : AngleUtility.ModAngleToBetweenNegAndPos360(angleDegrees - num + 360.0, inclusive: false));
		double num4 = num3 / num2;
		double num5 = InvertRelativeIfInverted(RegionLayoutFlags.InvertVertical, (radius - alignedInteriorPosition) / exteriorSizeAbsolute);
		return new Point(num4, num5);
	}

	public double Orient(double angle)
	{
		if (!_layoutFlags.HasFlag(RegionLayoutFlags.InvertVertical))
		{
			return angle;
		}
		return angle - 180.0;
	}

	private static RegionLayoutFlags GetLayoutFlags(IRegionLayoutSettingsProvider layoutSettings, int parentLayoutFlags)
	{
		RegionLayoutFlags regionLayoutFlags = (RegionLayoutFlags)(parentLayoutFlags & 0x3FC00);
		if (regionLayoutFlags.HasFlag(RegionLayoutFlags.InEdgeDefinition | RegionLayoutFlags.InvertOrientation))
		{
			regionLayoutFlags &= ~RegionLayoutFlags.InvertOrientation;
		}
		RegionLayoutOptions layoutOptions = layoutSettings.LayoutOptions;
		if (layoutOptions.HasFlag(RegionLayoutOptions.ClipLayout))
		{
			regionLayoutFlags |= RegionLayoutFlags.ClipLayout;
		}
		if (!(layoutSettings is EdgeDefinition edgeDefinition))
		{
			regionLayoutFlags |= RegionLayoutFlags.Content | RegionLayoutFlags.Horizontal;
			if (layoutSettings is ContentDefinition)
			{
				regionLayoutFlags |= RegionLayoutFlags.Definition | RegionLayoutFlags.InContentDefinition;
			}
		}
		else
		{
			regionLayoutFlags |= RegionLayoutFlags.Definition | RegionLayoutFlags.InEdgeDefinition;
			bool flag;
			if (double.IsNaN(layoutSettings.RelativeHeight))
			{
				regionLayoutFlags |= RegionLayoutFlags.Horizontal;
				flag = layoutSettings.RelativeVerticalAlignment == RelativeAlignment.Far;
			}
			else
			{
				regionLayoutFlags |= RegionLayoutFlags.Vertical | RegionLayoutFlags.OrientVertical;
				flag = layoutSettings.RelativeHorizontalAlignment == RelativeAlignment.Far;
			}
			regionLayoutFlags = ((!flag) ? (regionLayoutFlags | RegionLayoutFlags.Far) : (regionLayoutFlags | RegionLayoutFlags.Near));
			if (edgeDefinition.Location == EdgeLocation.Inside)
			{
				regionLayoutFlags |= RegionLayoutFlags.Inside;
			}
			if (edgeDefinition.Parent == null)
			{
				regionLayoutFlags |= RegionLayoutFlags.NullParent;
			}
		}
		return regionLayoutFlags;
	}

	private static void GetSpacingFromThickness(Thickness spacing, out double left, out double right, out double bottom, out double top)
	{
		left = spacing.Left;
		right = spacing.Right;
		bottom = spacing.Bottom;
		top = spacing.Top;
	}

	private void RefreshFinalEffectingSettings(IRegionLayoutSettingsProvider layoutSettings, RegionLayoutSettings settings)
	{
		RegionLayoutSettings regionLayoutSettings = settings & (RegionLayoutSettings.RelativeHorizontalPosition | RegionLayoutSettings.RelativeVerticalPosition | RegionLayoutSettings.RelativeHorizontalAlignment | RegionLayoutSettings.RelativeVerticalAlignment);
		if (regionLayoutSettings.HasFlag(RegionLayoutSettings.RelativeHorizontalPosition))
		{
			_horizontal.InteriorPositionRelative = layoutSettings.RelativeHorizontalPosition;
		}
		if (regionLayoutSettings.HasFlag(RegionLayoutSettings.RelativeHorizontalAlignment))
		{
			_horizontal.InteriorPositionAlignment = layoutSettings.RelativeHorizontalAlignment;
		}
		if (regionLayoutSettings.HasFlag(RegionLayoutSettings.RelativeVerticalPosition))
		{
			_vertical.InteriorPositionRelative = layoutSettings.RelativeVerticalPosition;
		}
		if (regionLayoutSettings.HasFlag(RegionLayoutSettings.RelativeVerticalAlignment))
		{
			_vertical.InteriorPositionAlignment = layoutSettings.RelativeVerticalAlignment;
		}
	}

	private void ClearFlags(RegionLayoutFlags flags)
	{
		RegionLayoutFlags regionLayoutFlags = ~flags;
		_layoutFlags &= regionLayoutFlags;
	}

	[Conditional("DEBUG")]
	private static void CheckInversionFlag(RegionLayoutFlags inversionFlag)
	{
	}

	private void InvertIfRelativeIsInverted(RegionLayoutFlags inversionFlag, bool negate, ref Relative relative)
	{
		if (relative.Value < 0.0)
		{
			_layoutFlags ^= inversionFlag;
			if (negate)
			{
				relative.Value = 0.0 - relative.Value;
			}
		}
	}

	private double InvertRelativeIfInverted(RegionLayoutFlags inversionFlag, double relative)
	{
		if (_layoutFlags.HasFlag(inversionFlag))
		{
			relative = 1.0 - relative;
		}
		return relative;
	}

	private static void Swap(ref double first, ref double second)
	{
		double num = first;
		first = second;
		second = num;
	}

	private static void ApplyAngle(ref Rect rect, double innerRadius, double outerRadius, double angleDegrees)
	{
		ApplyPoint(ref rect, outerRadius, angleDegrees);
		ApplyPoint(ref rect, innerRadius, angleDegrees);
	}

	private static void ApplyPoint(ref Rect rect, double radius, double angleDegrees)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Point point = GetPoint(angleDegrees, radius);
		rect.Union(point);
	}

	private static Point GetPoint(double angleDegrees, double radius)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		double num = AngleUtility.DegreesToRadians(angleDegrees);
		double num2 = Math.Round(radius * Math.Cos(num), 15);
		double num3 = Math.Round(radius * Math.Sin(num), 15);
		return new Point(num2, 0.0 - num3);
	}

	private static void InversePoint(Point absolute, out double angleDegrees, out double radius)
	{
		double x = absolute.X;
		double num = 0.0 - absolute.Y;
		double radians = Math.Atan2(num, x);
		radius = Math.Sqrt(x * x + num * num);
		angleDegrees = AngleUtility.RadiansToDegrees(radians);
	}

	private static bool IsHorizontalUIAngle(double childOffsetAngle)
	{
		double num = AngleUtility.ModAngleToBetween0And360(childOffsetAngle);
		return num <= 45.0 || num >= 315.0 || (num >= 135.0 && num <= 225.0);
	}

	private void AggregateContentChildDesiredBounds(Size childOrientedSize, double childOffsetAngle, bool clip, ref RegionDimension childHorizontal, ref RegionDimension childVertical)
	{
		_vertical.AggregateChildMinimumDimension(ref childVertical, childOrientedSize.Height);
		if (!clip)
		{
			_vertical.AggregateChildMinimumDimension(ref childHorizontal, childOrientedSize.Width);
			bool invertAlignment = _layoutFlags.HasFlag(RegionLayoutFlags.Inside | RegionLayoutFlags.InvertVertical);
			if (IsHorizontalUIAngle(childOffsetAngle))
			{
				_vertical.UpdateExtremePositions(ref childVertical, childOrientedSize.Height, invertAlignment);
				AggregateChildMinimumOffsets(ref _vertical, ref childVertical, childOrientedSize.Height, RegionLayoutFlags.InvertVertical);
			}
			else
			{
				_vertical.UpdateExtremePositions(ref childHorizontal, childOrientedSize.Height, invertAlignment);
				AggregateChildMinimumOffsets(ref _vertical, ref childHorizontal, childOrientedSize.Height, RegionLayoutFlags.InvertHorizontal);
			}
		}
	}

	private void UpdateChildMinimumOffsets(ref RegionDimension dimension, double childPositionOffsetMinimum, double childSizeOffsetMinimum, bool direct)
	{
		if (direct && IsEdge)
		{
			double value = (_layoutFlags.HasFlag(RegionLayoutFlags.InvertHorizontal) ? (0.0 - childSizeOffsetMinimum) : (0.0 - childPositionOffsetMinimum));
			value.UseIfSmaller(ref dimension.InteriorPositionOffset);
			value.UseIfLarger(ref dimension.InteriorPositionOffsetMinimum);
		}
		else if (_layoutFlags.HasFlag(RegionLayoutFlags.InEdgeDefinition))
		{
			childPositionOffsetMinimum.UseIfLarger(ref dimension.ParentInteriorPositionOffsetMinimum);
			childSizeOffsetMinimum.UseIfLarger(ref dimension.ParentInteriorSizeOffsetMinimum);
		}
		else
		{
			childPositionOffsetMinimum.UseIfLarger(ref dimension.InteriorPositionOffsetMinimum);
			childSizeOffsetMinimum.UseIfLarger(ref dimension.InteriorSizeOffsetMinimum);
		}
	}

	private void PullChildMinimumOffsets(ref RegionDimension child, ref RegionDimension dimension)
	{
		UpdateChildMinimumOffsets(ref dimension, child.ParentInteriorPositionOffsetMinimum, child.ParentInteriorSizeOffsetMinimum, direct: false);
		child.ParentInteriorPositionOffsetMinimum = 0.0;
		child.ParentInteriorSizeOffsetMinimum = 0.0;
	}

	private void AggregateChildMinimumOffsets(ref RegionDimension dimension, ref RegionDimension child, double orientedChildSize, RegionLayoutFlags inversionFlag)
	{
		bool invertAlignment = _layoutFlags.HasFlag(inversionFlag);
		bool direct = inversionFlag == RegionLayoutFlags.InvertVertical;
		dimension.GetChildOverhang(ref child, orientedChildSize, invertAlignment, out var nearOverhang, out var farOverhang);
		if (_layoutFlags.HasFlag(RegionLayoutFlags.InvertHorizontal))
		{
			Swap(ref nearOverhang, ref farOverhang);
		}
		UpdateChildMinimumOffsets(ref dimension, nearOverhang, farOverhang, direct);
		PullChildMinimumOffsets(ref child, ref dimension);
	}

	private void AggregateEdgeSize(ref RadialBounds edge, ref RegionDimension dimension)
	{
		bool flag = !edge._layoutFlags.HasFlag(RegionLayoutFlags.Inside);
		bool flag2 = edge._layoutFlags.HasFlag(RegionLayoutFlags.Near);
		if (_layoutFlags.HasFlag(RegionLayoutFlags.Content | RegionLayoutFlags.InvertVertical))
		{
			flag2 = !flag2;
		}
		if (flag)
		{
			double num = edge._vertical.InteriorSizeAbsolute + edge._vertical.SizeOffset;
			double num2 = Math.Max(0.0, edge._vertical.LargestPosition - num);
			if (!edge._layoutFlags.HasFlag(RegionLayoutFlags.NullParent))
			{
				if (flag2)
				{
					dimension.InteriorPositionOffset += num;
					dimension.InteriorPositionOverhang = num2;
				}
				else
				{
					dimension.InteriorSizeOffset += num;
					dimension.InteriorSizeOverhang = num2;
				}
			}
			else
			{
				double value = num + num2;
				if (flag2)
				{
					value.UseIfLarger(ref dimension.InteriorPositionOffsetMinimum);
				}
				else
				{
					value.UseIfLarger(ref dimension.InteriorSizeOffsetMinimum);
				}
			}
		}
		else
		{
			flag2 = !flag2;
			double value2 = 0.0 - edge._vertical.SmallestPosition;
			if (flag2)
			{
				value2.UseIfLarger(ref dimension.InteriorPositionOffsetMinimum);
			}
			else
			{
				value2.UseIfLarger(ref dimension.InteriorSizeOffsetMinimum);
			}
		}
	}
}
