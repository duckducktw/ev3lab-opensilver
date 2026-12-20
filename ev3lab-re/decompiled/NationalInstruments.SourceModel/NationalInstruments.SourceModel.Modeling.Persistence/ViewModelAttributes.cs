using System;

namespace NationalInstruments.SourceModel.Modeling.Persistence;

[Flags]
public enum ViewModelAttributes
{
	None = 0,
	Left = 1,
	Top = 2,
	Width = 4,
	Height = 8,
	Size = Width | Height,
	Bounds = Size | Left | Top,
	TopLeft = 3
}
