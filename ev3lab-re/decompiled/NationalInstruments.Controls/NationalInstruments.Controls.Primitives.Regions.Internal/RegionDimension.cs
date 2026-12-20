using System;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls.Primitives.Regions.Internal;

internal struct RegionDimension
{
	public double InteriorSizeAbsolute;

	public Relative InteriorSizeRelative;

	public Range<double> InteriorSizeConstraints;

	public double InteriorSizeOffset;

	public double InteriorSizeOverhang;

	public double InteriorSizeOffsetMinimum;

	public double ParentInteriorSizeOffsetMinimum;

	public double InteriorPositionAbsolute;

	public Relative InteriorPositionRelative;

	public RelativeAlignment InteriorPositionAlignment;

	public double InteriorPositionOffset;

	public double InteriorPositionOverhang;

	public double InteriorPositionOffsetMinimum;

	public double ParentInteriorPositionOffsetMinimum;

	public double SmallestPosition;

	public double LargestPosition;

	public double NearPadding;

	public double NearMargin;

	public double FarPadding;

	public double FarMargin;

	public double AlignedInteriorPosition => Relative.Align(InteriorPositionAbsolute, InteriorPositionAlignment, InteriorSizeAbsolute) + InteriorPositionOffset;

	public double InteriorSpacing => InteriorNearSpacing + InteriorFarSpacing;

	public double InteriorNearSpacing => NearPadding.PositiveMagnitude() + NearMargin.PositiveMagnitude();

	public double InteriorFarSpacing => FarPadding.PositiveMagnitude() + FarMargin.PositiveMagnitude();

	public double ChildArea => InteriorSizeAbsolute - InteriorSpacing;

	public double LargestExteriorSize => LargestPosition - SmallestPosition;

	public double ExteriorSpacing => ExteriorNearSpacing + ExteriorFarSpacing;

	public double ExteriorNearSpacing => NearPadding.NegativeMagnitude() + NearMargin.NegativeMagnitude();

	public double ExteriorFarSpacing => FarPadding.NegativeMagnitude() + FarMargin.NegativeMagnitude();

	public double SizeOffset
	{
		get
		{
			if (!double.IsNaN(InteriorSizeOffset))
			{
				return InteriorPositionOffset + InteriorSizeOffset;
			}
			return 0.0;
		}
	}

	public double ExteriorSizeAbsolute => InteriorSizeAbsolute + ExteriorSpacing;

	public RegionDimension(IRegionLayoutSettingsProvider layoutSettings, bool horizontal)
	{
		if (horizontal)
		{
			InteriorSizeRelative = layoutSettings.RelativeWidth;
			InteriorSizeConstraints = new Range<double>(layoutSettings.MinWidth, layoutSettings.MaxWidth);
			InteriorPositionRelative = layoutSettings.RelativeHorizontalPosition;
			InteriorPositionAlignment = layoutSettings.RelativeHorizontalAlignment;
		}
		else
		{
			InteriorSizeRelative = layoutSettings.RelativeHeight;
			InteriorSizeConstraints = new Range<double>(layoutSettings.MinHeight, layoutSettings.MaxHeight);
			InteriorPositionRelative = layoutSettings.RelativeVerticalPosition;
			InteriorPositionAlignment = layoutSettings.RelativeVerticalAlignment;
		}
		InteriorSizeAbsolute = 0.0;
		InteriorPositionAbsolute = 0.0;
		InteriorPositionOffset = 0.0;
		InteriorPositionOverhang = double.NaN;
		InteriorPositionOffsetMinimum = double.NegativeInfinity;
		ParentInteriorPositionOffsetMinimum = double.NegativeInfinity;
		InteriorSizeOffset = 0.0;
		InteriorSizeOverhang = double.NaN;
		InteriorSizeOffsetMinimum = double.NegativeInfinity;
		ParentInteriorSizeOffsetMinimum = double.NegativeInfinity;
		SmallestPosition = 0.0;
		LargestPosition = 0.0;
		NearPadding = 0.0;
		NearMargin = 0.0;
		FarPadding = 0.0;
		FarMargin = 0.0;
	}

	public void ApplyMinimumConstraints()
	{
		InteriorSizeConstraints.Minimum.UseIfLarger(ref InteriorSizeAbsolute);
		InteriorSpacing.UseIfLarger(ref InteriorSizeAbsolute);
		LargestPosition = InteriorSizeAbsolute;
	}

	public void AggregateChildMinimumDimension(ref RegionDimension child, double childInteriorSizeAbsolute)
	{
		double num = child.InteriorSizeRelative.InverseApply(childInteriorSizeAbsolute + child.SizeOffset);
		double value = num + InteriorSpacing;
		value.UseIfLarger(ref InteriorSizeAbsolute);
	}

	public void UpdateExtremePositions(ref RegionDimension child, double childInteriorSizeAbsolute, bool invertAlignment)
	{
		double childAlignedInteriorPosition = GetChildAlignedInteriorPosition(ref child, childInteriorSizeAbsolute, invertAlignment);
		UpdateExtremePositions(ref child, childAlignedInteriorPosition);
	}

	public void GetChildOverhang(ref RegionDimension child, double childInteriorSizeAbsolute, bool invertAlignment, out double nearOverhang, out double farOverhang)
	{
		double alignedInteriorPosition = GetChildAlignedInteriorPosition(ref child, childInteriorSizeAbsolute, invertAlignment) + child.InteriorPositionOffset;
		GetChildExtremePositions(ref child, alignedInteriorPosition, out var childSmallestPosition, out var childLargestPosition);
		nearOverhang = 0.0 - Math.Min(0.0, childSmallestPosition);
		farOverhang = Math.Max(0.0, childLargestPosition - InteriorSizeAbsolute);
	}

	public void UpdateOffsets()
	{
		(InteriorPositionOffset + InteriorPositionOverhang).UseIfLarger(ref InteriorPositionOffset);
		(InteriorSizeOffset + InteriorSizeOverhang).UseIfLarger(ref InteriorSizeOffset);
		InteriorPositionOffsetMinimum.UseIfLarger(ref InteriorPositionOffset);
		InteriorSizeOffsetMinimum.UseIfLarger(ref InteriorSizeOffset);
	}

	public void ApplyParentDimension(double parent, bool invertPosition)
	{
		ApplyParentSize(parent);
		ApplyParentPosition(parent, invertPosition);
	}

	public void ApplyParentSize(double parent)
	{
		double reference = parent - SizeOffset;
		InteriorSizeRelative.Apply(reference, invert: false, ref InteriorSizeAbsolute);
	}

	public void ApplyParentPosition(double parent, bool invertPosition)
	{
		double reference = parent - SizeOffset;
		InteriorPositionRelative.Apply(reference, invertPosition, ref InteriorPositionAbsolute);
	}

	public void ApplyMaximumConstraints()
	{
		InteriorSizeAbsolute = InteriorSizeConstraints.Clip(InteriorSizeAbsolute);
		SmallestPosition = AlignedInteriorPosition - ExteriorNearSpacing;
		LargestPosition = SmallestPosition + ExteriorSizeAbsolute;
	}

	public void AggregateChildFinalDimension(ref RegionDimension child)
	{
		UpdateExtremePositions(ref child, AlignedInteriorPosition);
	}

	private double GetChildAlignedInteriorPosition(ref RegionDimension child, double childInteriorSizeAbsolute, bool invertAlignment)
	{
		child.ApplyParentDimension(ChildArea, invertPosition: false);
		RelativeAlignment alignment = (invertAlignment ? Relative.GetInverseAlignment(child.InteriorPositionAlignment) : child.InteriorPositionAlignment);
		return Relative.Align(child.InteriorPositionAbsolute, alignment, childInteriorSizeAbsolute);
	}

	private void GetChildExtremePositions(ref RegionDimension child, double alignedInteriorPosition, out double childSmallestPosition, out double childLargestPosition)
	{
		double num = alignedInteriorPosition + NearPadding + NearMargin;
		childSmallestPosition = child.SmallestPosition + num;
		childLargestPosition = child.LargestPosition + num;
	}

	private void UpdateExtremePositions(ref RegionDimension child, double alignedInteriorPosition)
	{
		GetChildExtremePositions(ref child, alignedInteriorPosition, out var childSmallestPosition, out var childLargestPosition);
		childSmallestPosition.UseIfSmaller(ref SmallestPosition);
		childLargestPosition.UseIfLarger(ref LargestPosition);
	}
}
