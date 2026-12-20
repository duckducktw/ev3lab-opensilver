using System;
using System.Windows;

namespace NationalInstruments.Controls.Primitives.Regions;

public interface IRegionLayoutSettingsProvider
{
	double MinWidth { get; }

	double MaxWidth { get; }

	double MinHeight { get; }

	double MaxHeight { get; }

	double RelativeWidth { get; }

	double RelativeHeight { get; }

	double RelativeHorizontalPosition { get; }

	double RelativeVerticalPosition { get; }

	RelativeAlignment RelativeHorizontalAlignment { get; }

	RelativeAlignment RelativeVerticalAlignment { get; }

	RelativeOrientation RelativeOrientation { get; }

	Thickness Margin { get; }

	Thickness Padding { get; }

	Thickness OcclusionMargin { get; }

	RegionLayoutOptions LayoutOptions { get; }

	event EventHandler<RegionLayoutInvalidatedEventArgs> Invalidated;

	void Invalidate(RegionLayoutInvalidatedEventArgs e);
}
