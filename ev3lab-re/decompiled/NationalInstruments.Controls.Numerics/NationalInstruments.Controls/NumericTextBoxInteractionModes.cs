using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue", Justification = "ReadOnly is equivalent to no interaction.")]
[Flags]
public enum NumericTextBoxInteractionModes
{
	ReadOnly = 0,
	ArrowKeys = 1,
	ScrollWheel = 2,
	ButtonClicks = 4,
	TextInput = 8
}
