using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls.Primitives.Regions.Internal;

internal struct CartesianBounds
{
	private const RegionLayoutSettings DesiredEffectingSettings = RegionLayoutSettings.MinWidth | RegionLayoutSettings.MaxWidth | RegionLayoutSettings.MinHeight | RegionLayoutSettings.MaxHeight | RegionLayoutSettings.RelativeWidth | RegionLayoutSettings.RelativeHeight | RegionLayoutSettings.RelativeOrientation | RegionLayoutSettings.Margin | RegionLayoutSettings.Padding | RegionLayoutSettings.LayoutOptions;

	private const RegionLayoutSettings FinalEffectingSettings = RegionLayoutSettings.RelativeHorizontalPosition | RegionLayoutSettings.RelativeVerticalPosition | RegionLayoutSettings.RelativeHorizontalAlignment | RegionLayoutSettings.RelativeVerticalAlignment;

	private static readonly RelativeOrientation _nonCartesianParentNearEdgeRotation = RelativeOrientation.CreateOffset(90.0);

	private static readonly RelativeOrientation _nonCartesianParentFarEdgeRotation = RelativeOrientation.CreateOffset(-90.0);

	internal RegionDimension Horizontal;

	internal RegionDimension Vertical;

	internal RegionLayoutFlags LayoutFlags;

	internal RelativeOrientation Orientation;

	public bool IsEdge => (LayoutFlags & RegionLayoutFlags.EdgeMask) != 0;

	public bool SmoothRotation
	{
		get
		{
			if (Horizontal.InteriorPositionAlignment == RelativeAlignment.Center)
			{
				return Vertical.InteriorPositionAlignment != RelativeAlignment.Center;
			}
			return true;
		}
	}

	public int ChildLayoutFlags => (int)(LayoutFlags & RegionLayoutFlags.InheritedFlagsMask);

	public Size ChildArea
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			return new Size(Horizontal.ChildArea, Vertical.ChildArea);
		}
	}

	public Point InteriorOffset
	{
		get
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			return OrientPoint(new Point(Horizontal.InteriorNearSpacing + Horizontal.AlignedInteriorPosition, Vertical.InteriorNearSpacing + Vertical.AlignedInteriorPosition));
		}
	}

	public Point ExteriorOffset
	{
		get
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			return new Point(Horizontal.SmallestPosition.NegativeMagnitude(), Vertical.SmallestPosition.NegativeMagnitude());
		}
	}

	public double ExteriorHeight => Vertical.LargestExteriorSize;

	public Rect ExteriorRect
	{
		get
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			double width = Horizontal.LargestExteriorSize;
			double height = Vertical.LargestExteriorSize;
			OrientSize(ref width, ref height);
			return new Rect(Horizontal.SmallestPosition, Vertical.SmallestPosition, width, height);
		}
	}

	public int AreaIdentifier
	{
		get
		{
			int num = ((!LayoutFlags.HasFlag(RegionLayoutFlags.HorizontalNearEdge)) ? (LayoutFlags.HasFlag(RegionLayoutFlags.HorizontalFarEdge) ? 1 : (LayoutFlags.HasFlag(RegionLayoutFlags.VerticalNearEdge) ? 2 : ((!LayoutFlags.HasFlag(RegionLayoutFlags.VerticalFarEdge)) ? (-1) : 3))) : 0);
			if (LayoutFlags.HasFlag(RegionLayoutFlags.Inside))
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
			return Vertical.InteriorSizeAbsolute;
		}
	}

	public double AreaBaseAngle
	{
		get
		{
			double num;
			if (LayoutFlags.HasFlag(RegionLayoutFlags.VerticalNearEdge))
			{
				num = -90.0;
			}
			else if (LayoutFlags.HasFlag(RegionLayoutFlags.VerticalFarEdge) || LayoutFlags.HasFlag(RegionLayoutFlags.VerticalContentDefinition))
			{
				num = 90.0;
			}
			else
			{
				num = ((!LayoutFlags.HasFlag(RegionLayoutFlags.HorizontalNearEdge)) ? 0.0 : 180.0);
			}
			if (LayoutFlags.HasFlag(RegionLayoutFlags.InEdgeDefinition | RegionLayoutFlags.InContentDefinition | RegionLayoutFlags.InvertOrientation))
			{
				num -= 90.0;
			}
			return num;
		}
	}

	public bool IsDesiredCalculationDirty => !LayoutFlags.HasFlag(RegionLayoutFlags.CalculatedDesired);

	public bool IsFinalCalculationDirty => !LayoutFlags.HasFlag(RegionLayoutFlags.CalculatedFinal);

	private RegionLayoutFlags EdgeChildOrientationFlag
	{
		get
		{
			if (!LayoutFlags.HasFlag(RegionLayoutFlags.Content | RegionLayoutFlags.Definition))
			{
				return RegionLayoutFlags.Horizontal;
			}
			return LayoutFlags & RegionLayoutFlags.OrientationMask;
		}
	}

	public CartesianBounds(IRegionLayoutSettingsProvider layoutSettings, int parentLayoutFlags, double parentBaseAngle)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		LayoutFlags = GetLayoutFlags(layoutSettings, parentLayoutFlags);
		Orientation = layoutSettings.RelativeOrientation;
		bool flag = LayoutFlags.HasFlag(RegionLayoutFlags.Horizontal);
		Horizontal = new RegionDimension(layoutSettings, flag);
		Vertical = new RegionDimension(layoutSettings, !flag);
		GetSpacingFromThickness(layoutSettings.Padding, out Horizontal.NearPadding, out Horizontal.FarPadding, out Vertical.NearPadding, out Vertical.FarPadding);
		GetSpacingFromThickness(layoutSettings.Margin, out Horizontal.NearMargin, out Horizontal.FarMargin, out Vertical.NearMargin, out Vertical.FarMargin);
		if (LayoutFlags.HasFlag(RegionLayoutFlags.Definition))
		{
			if (LayoutFlags.HasFlag(RegionLayoutFlags.InvertPositions))
			{
				Horizontal.InteriorPositionRelative.Value += Horizontal.InteriorSizeRelative.Value;
				LayoutFlags ^= RegionLayoutFlags.InvertHorizontal | RegionLayoutFlags.InvertPositions;
			}
			if (LayoutFlags.HasFlag(RegionLayoutFlags.InvertOrientation))
			{
				LayoutFlags ^= RegionLayoutFlags.OrientationMask;
				if (LayoutFlags.HasFlag(RegionLayoutFlags.Vertical))
				{
					LayoutFlags |= RegionLayoutFlags.OrientVertical;
				}
				else
				{
					LayoutFlags &= ~RegionLayoutFlags.OrientVertical;
				}
			}
			if (LayoutFlags.HasFlag(RegionLayoutFlags.NonCartesianParent))
			{
				Vertical.InteriorPositionAlignment = Relative.GetInverseAlignment(Vertical.InteriorPositionAlignment);
				Orientation = (LayoutFlags.HasFlag(RegionLayoutFlags.Far) ? _nonCartesianParentFarEdgeRotation : _nonCartesianParentNearEdgeRotation);
			}
		}
		else if (!LayoutFlags.HasFlag(RegionLayoutFlags.NonCartesianParent))
		{
			double angle = Orientation.GetRotationAngle(parentBaseAngle) - parentBaseAngle;
			if (!IsHorizontalUIAngle(angle))
			{
				LayoutFlags |= RegionLayoutFlags.NonHorizontalRelativeToParent;
				Swap(ref Horizontal.InteriorSizeRelative, ref Vertical.InteriorSizeRelative);
				Swap(ref Horizontal.InteriorSizeConstraints, ref Vertical.InteriorSizeConstraints);
				Swap(ref Horizontal.NearPadding, ref Vertical.NearPadding);
				Swap(ref Horizontal.NearMargin, ref Vertical.NearMargin);
				Swap(ref Horizontal.FarPadding, ref Vertical.FarPadding);
				Swap(ref Horizontal.FarMargin, ref Vertical.FarMargin);
			}
		}
		InvertIfRelativeIsInverted(RegionLayoutFlags.InvertHorizontal, ref Horizontal.InteriorSizeRelative);
		InvertIfRelativeIsInverted(RegionLayoutFlags.InvertVertical, ref Vertical.InteriorSizeRelative);
		if (LayoutFlags.HasFlag(RegionLayoutFlags.InvertHorizontal))
		{
			Horizontal.InteriorPositionAlignment = Relative.GetInverseAlignment(Horizontal.InteriorPositionAlignment);
			Swap(ref Horizontal.NearPadding, ref Horizontal.FarPadding);
			Swap(ref Horizontal.NearMargin, ref Horizontal.FarMargin);
		}
		if (LayoutFlags.HasFlag(RegionLayoutFlags.InvertVertical))
		{
			Vertical.InteriorPositionAlignment = Relative.GetInverseAlignment(Vertical.InteriorPositionAlignment);
			Swap(ref Vertical.NearPadding, ref Vertical.FarPadding);
			Swap(ref Vertical.NearMargin, ref Vertical.FarMargin);
		}
		if (LayoutFlags.HasFlag(RegionLayoutFlags.Near))
		{
			if (LayoutFlags.HasFlag(RegionLayoutFlags.NonCartesianParent))
			{
				LayoutFlags ^= RegionLayoutFlags.InvertHorizontal;
			}
			else
			{
				LayoutFlags ^= RegionLayoutFlags.InvertVertical;
			}
		}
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
				if (changedSettings.HasFlag(RegionLayoutSettings.RelativeVerticalAlignment) && LayoutFlags.HasFlag(RegionLayoutFlags.InEdgeDefinition))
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

	public static int GetLayoutModeFlags(CartesianLayoutMode layoutMode)
	{
		RegionLayoutFlags regionLayoutFlags = (RegionLayoutFlags)0;
		if (layoutMode.HasFlag(CartesianLayoutMode.InvertPositions))
		{
			regionLayoutFlags |= RegionLayoutFlags.InvertPositions;
		}
		if (layoutMode.HasFlag(CartesianLayoutMode.InvertOrientation))
		{
			regionLayoutFlags |= RegionLayoutFlags.InvertOrientation;
		}
		return (int)regionLayoutFlags;
	}

	public static int GetNonCartesianParentFlags()
	{
		return int.MinValue;
	}

	public static bool IsOrientationInverted(int layoutFlags)
	{
		return ((RegionLayoutFlags)layoutFlags).HasFlag(RegionLayoutFlags.InvertOrientation);
	}

	public void ApplyDesiredSize(Size desired)
	{
		if (LayoutFlags.HasFlag(RegionLayoutFlags.NonHorizontalRelativeToParent))
		{
			desired.Height.UseIfLarger(ref Horizontal.InteriorSizeAbsolute);
			desired.Width.UseIfLarger(ref Vertical.InteriorSizeAbsolute);
		}
		else
		{
			desired.Width.UseIfLarger(ref Horizontal.InteriorSizeAbsolute);
			desired.Height.UseIfLarger(ref Vertical.InteriorSizeAbsolute);
		}
		Horizontal.ApplyMinimumConstraints();
		Vertical.ApplyMinimumConstraints();
	}

	public void AggregateChildDesiredBounds(ref CartesianBounds child, double baseAngle)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		bool flag = child.LayoutFlags.HasFlag(RegionLayoutFlags.ClipLayout);
		if (IsEdge || child.IsEdge || !flag)
		{
			Size val = new Size(child.Horizontal.InteriorSizeAbsolute, child.Vertical.InteriorSizeAbsolute);
			Size childOrientedSize = val;
			if (!child.LayoutFlags.HasFlag(RegionLayoutFlags.NonHorizontalRelativeToParent))
			{
				double angle = child.Orientation.GetRotationAngle(baseAngle) - baseAngle;
				Matrix matrix = MathUtility.CreateRotationMatrix(angle);
				childOrientedSize = matrix.Transform(val);
			}
			if (child.LayoutFlags.HasFlag(RegionLayoutFlags.Content | RegionLayoutFlags.Horizontal))
			{
				AggregateContentChildDesiredBounds(childOrientedSize, flag, ref child.Horizontal, ref child.Vertical);
			}
			else if (child.LayoutFlags.HasFlag(RegionLayoutFlags.Content | RegionLayoutFlags.Vertical))
			{
				AggregateContentChildDesiredBounds(childOrientedSize, flag, ref child.Vertical, ref child.Horizontal);
			}
			else if (child.LayoutFlags.HasFlag(EdgeChildOrientationFlag))
			{
				Horizontal.AggregateChildMinimumDimension(ref child.Horizontal, childOrientedSize.Width);
				PullChildMinimumOffsets(ref child.Horizontal, ref Horizontal);
				AggregateEdgeSize(ref child, ref Vertical);
			}
			else
			{
				Vertical.AggregateChildMinimumDimension(ref child.Horizontal, childOrientedSize.Width);
				PullChildMinimumOffsets(ref child.Horizontal, ref Vertical);
				AggregateEdgeSize(ref child, ref Horizontal);
			}
		}
	}

	public void DesiredCalculationComplete()
	{
		Horizontal.UpdateOffsets();
		Vertical.UpdateOffsets();
		LayoutFlags |= RegionLayoutFlags.CalculatedDesired;
	}

	public void ApplyParentSize(Size parent, double offset, int layoutFlags)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (IsEdge)
		{
			if (!double.IsNaN(Vertical.InteriorSizeOffset))
			{
				Vertical.InteriorSizeAbsolute += Vertical.InteriorPositionOffset;
				Horizontal.InteriorSizeOffset = double.NaN;
				Vertical.InteriorSizeOffset = double.NaN;
				Horizontal.InteriorPositionOffset = 0.0;
				Vertical.InteriorPositionOffset = 0.0;
			}
			if (LayoutFlags.HasFlag(RegionLayoutFlags.InContentDefinition | RegionLayoutFlags.InvertOrientation))
			{
				parent = new Size(parent.Height, parent.Width);
			}
		}
		RegionLayoutFlags regionLayoutFlags = (RegionLayoutFlags)(layoutFlags & 0xC00);
		bool invertPosition = regionLayoutFlags.HasFlag(RegionLayoutFlags.InvertHorizontal);
		bool invertPosition2 = regionLayoutFlags.HasFlag(RegionLayoutFlags.InvertVertical);
		if (LayoutFlags.HasFlag(RegionLayoutFlags.NonHorizontalRelativeToParent))
		{
			Horizontal.ApplyParentPosition(parent.Width, invertPosition);
			Vertical.ApplyParentPosition(parent.Height, invertPosition2);
			Horizontal.ApplyParentSize(parent.Height);
			Vertical.ApplyParentSize(parent.Width);
		}
		else if (LayoutFlags.HasFlag(RegionLayoutFlags.Horizontal))
		{
			Horizontal.ApplyParentDimension(parent.Width, invertPosition);
			Vertical.ApplyParentDimension(parent.Height, invertPosition2);
		}
		else
		{
			Horizontal.ApplyParentDimension(parent.Height, invertPosition);
			Vertical.ApplyParentDimension(parent.Width, invertPosition2);
		}
		if (IsEdge && !LayoutFlags.HasFlag(RegionLayoutFlags.NullParent))
		{
			Vertical.InteriorPositionOffset = (LayoutFlags.HasFlag(RegionLayoutFlags.InvertVertical) ? (0.0 - offset) : offset);
		}
		Horizontal.ApplyMaximumConstraints();
		Vertical.ApplyMaximumConstraints();
	}

	public void AggregateChildFinalBounds(ref CartesianBounds child)
	{
		if (child.IsEdge || !child.LayoutFlags.HasFlag(RegionLayoutFlags.ClipLayout))
		{
			RegionLayoutFlags regionLayoutFlags = (child.IsEdge ? EdgeChildOrientationFlag : RegionLayoutFlags.Horizontal);
			if (child.LayoutFlags.HasFlag(regionLayoutFlags))
			{
				Horizontal.AggregateChildFinalDimension(ref child.Horizontal);
				Vertical.AggregateChildFinalDimension(ref child.Vertical);
			}
			else
			{
				Horizontal.AggregateChildFinalDimension(ref child.Vertical);
				Vertical.AggregateChildFinalDimension(ref child.Horizontal);
			}
		}
	}

	public void FinalCalculationComplete()
	{
		LayoutFlags |= RegionLayoutFlags.CalculatedFinal;
	}

	public Point RelativeToLocal(Point relative, double horizontalSizeRange, double verticalSizeRange)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		double num = InvertRelativeIfInverted(RegionLayoutFlags.InvertHorizontal, relative.X);
		double num2 = InvertRelativeIfInverted(RegionLayoutFlags.InvertVertical, relative.Y);
		if (LayoutFlags.HasFlag(RegionLayoutFlags.Horizontal))
		{
			num2 = 1.0 - num2;
		}
		double num3 = num * Math.Max(0.1, Horizontal.InteriorSizeAbsolute) * horizontalSizeRange;
		double num4 = num2 * Math.Max(0.1, Vertical.InteriorSizeAbsolute) * verticalSizeRange;
		return new Point(num3, num4);
	}

	public Point RelativeToAbsolute(Point relative)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		double num = InvertRelativeIfInverted(RegionLayoutFlags.InvertHorizontal, relative.X);
		double num2 = InvertRelativeIfInverted(RegionLayoutFlags.InvertVertical, relative.Y);
		double first = Horizontal.AlignedInteriorPosition + num * Horizontal.InteriorSizeAbsolute;
		double second = Vertical.AlignedInteriorPosition + num2 * Vertical.InteriorSizeAbsolute;
		if (LayoutFlags.HasFlag(RegionLayoutFlags.Vertical))
		{
			Swap(ref first, ref second);
		}
		return new Point(first, second);
	}

	public Point AbsoluteToRelative(Point absolute)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		double first = absolute.X;
		double second = absolute.Y;
		if (LayoutFlags.HasFlag(RegionLayoutFlags.OrientVertical))
		{
			Swap(ref first, ref second);
		}
		first -= Horizontal.AlignedInteriorPosition;
		second -= Vertical.AlignedInteriorPosition;
		double num = InvertRelativeIfInverted(RegionLayoutFlags.InvertHorizontal, first / Horizontal.InteriorSizeAbsolute);
		double num2 = InvertRelativeIfInverted(RegionLayoutFlags.InvertVertical, second / Vertical.InteriorSizeAbsolute);
		return new Point(num, num2);
	}

	public Point OrientPoint(Point point)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!LayoutFlags.HasFlag(RegionLayoutFlags.OrientVertical))
		{
			return point;
		}
		return new Point(point.Y, point.X);
	}

	public bool OrientSize(ref double width, ref double height)
	{
		bool flag = LayoutFlags.HasFlag(RegionLayoutFlags.NonHorizontalRelativeToParent);
		if (flag)
		{
			Swap(ref width, ref height);
		}
		return flag;
	}

	private static RegionLayoutFlags GetLayoutFlags(IRegionLayoutSettingsProvider layoutSettings, int parentLayoutFlags)
	{
		RegionLayoutFlags regionLayoutFlags = (RegionLayoutFlags)(parentLayoutFlags & -2147222528);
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
				regionLayoutFlags |= RegionLayoutFlags.Vertical;
				flag = layoutSettings.RelativeHorizontalAlignment == RelativeAlignment.Far;
				regionLayoutFlags = ((!regionLayoutFlags.HasFlag(RegionLayoutFlags.NonCartesianParent)) ? (regionLayoutFlags | RegionLayoutFlags.OrientVertical) : (regionLayoutFlags & ~RegionLayoutFlags.InvertHorizontal));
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
			Horizontal.InteriorPositionRelative = layoutSettings.RelativeHorizontalPosition;
		}
		if (regionLayoutSettings.HasFlag(RegionLayoutSettings.RelativeHorizontalAlignment))
		{
			Horizontal.InteriorPositionAlignment = layoutSettings.RelativeHorizontalAlignment;
		}
		if (regionLayoutSettings.HasFlag(RegionLayoutSettings.RelativeVerticalPosition))
		{
			Vertical.InteriorPositionRelative = layoutSettings.RelativeVerticalPosition;
		}
		if (regionLayoutSettings.HasFlag(RegionLayoutSettings.RelativeVerticalAlignment))
		{
			Vertical.InteriorPositionAlignment = layoutSettings.RelativeVerticalAlignment;
		}
	}

	private void ClearFlags(RegionLayoutFlags flags)
	{
		RegionLayoutFlags regionLayoutFlags = ~flags;
		LayoutFlags &= regionLayoutFlags;
	}

	[Conditional("DEBUG")]
	private static void CheckInversionFlag(RegionLayoutFlags inversionFlag)
	{
	}

	private void InvertIfRelativeIsInverted(RegionLayoutFlags inversionFlag, ref Relative relative)
	{
		if (relative.Value < 0.0)
		{
			LayoutFlags ^= inversionFlag;
			relative.Value = 0.0 - relative.Value;
		}
	}

	private double InvertRelativeIfInverted(RegionLayoutFlags inversionFlag, double relative)
	{
		if (LayoutFlags.HasFlag(inversionFlag))
		{
			relative = 1.0 - relative;
		}
		return relative;
	}

	private static void Swap<T>(ref T first, ref T second) where T : struct
	{
		T val = first;
		first = second;
		second = val;
	}

	private static bool IsHorizontalUIAngle(double angle)
	{
		double num = AngleUtility.ModAngleToBetween0And360(angle);
		return num <= 45.0 || num >= 315.0 || (num >= 135.0 && num <= 225.0);
	}

	private void AggregateContentChildDesiredBounds(Size childOrientedSize, bool clip, ref RegionDimension childHorizontal, ref RegionDimension childVertical)
	{
		Vertical.AggregateChildMinimumDimension(ref childVertical, childOrientedSize.Height);
		if (!clip)
		{
			Horizontal.AggregateChildMinimumDimension(ref childHorizontal, childOrientedSize.Width);
			bool invertAlignment = LayoutFlags.HasFlag(RegionLayoutFlags.Inside | RegionLayoutFlags.InvertVertical);
			Vertical.UpdateExtremePositions(ref childVertical, childOrientedSize.Height, invertAlignment);
			AggregateChildMinimumOffsets(ref Horizontal, ref childHorizontal, childOrientedSize.Width, RegionLayoutFlags.InvertHorizontal);
			AggregateChildMinimumOffsets(ref Vertical, ref childVertical, childOrientedSize.Height, RegionLayoutFlags.InvertVertical);
		}
	}

	private void UpdateChildMinimumOffsets(ref RegionDimension dimension, double childPositionOffsetMinimum, double childSizeOffsetMinimum, bool direct)
	{
		if (direct && IsEdge)
		{
			double value = (LayoutFlags.HasFlag(RegionLayoutFlags.InvertHorizontal) ? (0.0 - childSizeOffsetMinimum) : (0.0 - childPositionOffsetMinimum));
			value.UseIfSmaller(ref dimension.InteriorPositionOffset);
			value.UseIfLarger(ref dimension.InteriorPositionOffsetMinimum);
		}
		else if (LayoutFlags.HasFlag(RegionLayoutFlags.InEdgeDefinition))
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
		bool invertAlignment = LayoutFlags.HasFlag(inversionFlag);
		bool direct = inversionFlag == RegionLayoutFlags.InvertVertical;
		dimension.GetChildOverhang(ref child, orientedChildSize, invertAlignment, out var nearOverhang, out var farOverhang);
		if (LayoutFlags.HasFlag(RegionLayoutFlags.InvertHorizontal))
		{
			Swap(ref nearOverhang, ref farOverhang);
		}
		UpdateChildMinimumOffsets(ref dimension, nearOverhang, farOverhang, direct);
		PullChildMinimumOffsets(ref child, ref dimension);
	}

	private void AggregateEdgeSize(ref CartesianBounds edge, ref RegionDimension dimension)
	{
		bool flag = !edge.LayoutFlags.HasFlag(RegionLayoutFlags.Inside);
		bool flag2 = edge.LayoutFlags.HasFlag(RegionLayoutFlags.Near);
		if (LayoutFlags.HasFlag(RegionLayoutFlags.Content | RegionLayoutFlags.InvertVertical))
		{
			flag2 = !flag2;
		}
		if (flag)
		{
			double num = edge.Vertical.InteriorSizeAbsolute + edge.Vertical.SizeOffset;
			double num2 = Math.Max(0.0, edge.Vertical.LargestPosition - num);
			if (!edge.LayoutFlags.HasFlag(RegionLayoutFlags.NullParent))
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
			double value2 = 0.0 - edge.Vertical.SmallestPosition;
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
