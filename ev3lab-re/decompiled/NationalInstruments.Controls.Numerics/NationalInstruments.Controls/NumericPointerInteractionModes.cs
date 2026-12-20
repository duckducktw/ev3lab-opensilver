using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue", Justification = "ReadOnly is equivalent to no interaction.")]
[Flags]
public enum NumericPointerInteractionModes
{
	ReadOnly = 0,
	ArrowKeys = 1,
	ScrollWheel = 2,
	SnapPointer = 4,
	DragPointer = 8,
	EditRange = 0x10
}
