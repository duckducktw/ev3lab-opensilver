using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

[Flags]
[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue", Justification = "ReadOnly is a more fitting name than 'None'")]
public enum CursorInteractionModes
{
	ReadOnly = 0,
	Mouse = 1
}
