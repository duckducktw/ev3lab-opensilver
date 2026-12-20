using System;

namespace NationalInstruments.SourceModel.Modeling;

[Flags]
public enum RectangleSides
{
	Top = 1,
	Left = 2,
	Bottom = 4,
	Right = 8,
	All = Top | Left | Bottom | Right
}
