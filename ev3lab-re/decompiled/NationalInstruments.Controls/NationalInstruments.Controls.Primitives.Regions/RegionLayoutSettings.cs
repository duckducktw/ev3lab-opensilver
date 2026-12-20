using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls.Primitives.Regions;

[Flags]
[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue", Justification = "Other is more meaningful than None in this context.")]
public enum RegionLayoutSettings
{
	Other = 0,
	MinWidth = 1,
	MaxWidth = 2,
	MinHeight = 4,
	MaxHeight = 8,
	RelativeWidth = 0x10,
	RelativeHeight = 0x20,
	RelativeHorizontalPosition = 0x40,
	RelativeVerticalPosition = 0x80,
	RelativeHorizontalAlignment = 0x100,
	RelativeVerticalAlignment = 0x200,
	RelativeOrientation = 0x400,
	Margin = 0x800,
	Padding = 0x1000,
	OcclusionMargin = 0x2000,
	LayoutOptions = 0x4000
}
