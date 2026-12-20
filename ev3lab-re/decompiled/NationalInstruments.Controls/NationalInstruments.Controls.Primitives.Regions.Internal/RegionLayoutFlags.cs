using System;

namespace NationalInstruments.Controls.Primitives.Regions.Internal;

[Flags]
internal enum RegionLayoutFlags
{
	HorizontalContentDefinition = 7,
	VerticalContentDefinition = 0xB,
	HorizontalNearEdge = 0x16,
	HorizontalFarEdge = 0x26,
	VerticalNearEdge = 0x1A,
	VerticalFarEdge = 0x2A,
	Content = 1,
	Definition = 2,
	Horizontal = 4,
	Vertical = 8,
	OrientationMask = Horizontal | Vertical,
	Near = 0x10,
	Far = 0x20,
	EdgeMask = Near | Far,
	Inside = 0x40,
	NullParent = 0x80,
	CalculatedDesired = 0x100,
	CalculatedFinal = 0x200,
	InvertHorizontal = 0x400,
	InvertVertical = 0x800,
	InversionMask = InvertHorizontal | InvertVertical,
	OrientVertical = 0x1000,
	InEdgeDefinition = 0x2000,
	InContentDefinition = 0x4000,
	InvertPositions = 0x8000,
	InvertOrientation = 0x10000,
	ClipLayout = 0x20000,
	InheritedFlagsMask = InversionMask | OrientVertical | InEdgeDefinition | InContentDefinition | InvertPositions | InvertOrientation | ClipLayout,
	NonHorizontalRelativeToParent = 0x40000000,
	NonCartesianParent = int.MinValue,
	ExternalFlagsMask = NonCartesianParent | InheritedFlagsMask
}
