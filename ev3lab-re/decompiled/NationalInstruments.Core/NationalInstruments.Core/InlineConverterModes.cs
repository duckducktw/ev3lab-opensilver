using System;

namespace NationalInstruments.Core;

[Flags]
public enum InlineConverterModes
{
	None = 0,
	InterpretNumericIdentifiers = 1,
	AllowHex = 2,
	AllowFloatingPointForIntegers = 4
}
