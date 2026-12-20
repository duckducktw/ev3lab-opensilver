using System;

namespace NationalInstruments.SourceModel.Modeling.Persistence;

[Flags]
public enum TerminalAttributes
{
	None = 0,
	Name = 2,
	Direction = 4,
	Usage = 8,
	Left = 0x10,
	Top = 0x20,
	Width = 0x40,
	Height = 0x80,
	Hotspot = 0x100,
	Wire = 0x400,
	DataType = 0x800,
	Bounds = Left | Top | Width | Height,
	TopLeft = 0x30,
	Size = 0xC0
}
