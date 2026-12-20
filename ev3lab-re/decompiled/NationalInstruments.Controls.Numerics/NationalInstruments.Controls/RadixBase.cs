using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Design", "CA1027:MarkEnumsWithFlags", Justification = "Represents a set of discrete values, not combinable flag values.")]
[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue", Justification = "Zero is invalid value for a numeric base.")]
public enum RadixBase
{
	Binary = 2,
	Octal = 8,
	Decimal = 10,
	Hexadecimal = 16
}
