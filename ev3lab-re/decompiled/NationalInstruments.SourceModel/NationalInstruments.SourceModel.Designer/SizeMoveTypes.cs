using System;

namespace NationalInstruments.SourceModel.Designer;

[Flags]
public enum SizeMoveTypes
{
	None = 0,
	Move = 1,
	SizeLeft = 2,
	SizeTop = 4,
	SizeRight = 8,
	SizeBottom = 0x10
}
