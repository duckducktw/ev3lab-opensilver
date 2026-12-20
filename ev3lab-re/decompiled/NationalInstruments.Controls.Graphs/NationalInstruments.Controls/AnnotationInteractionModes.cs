using System;

namespace NationalInstruments.Controls;

[Flags]
public enum AnnotationInteractionModes
{
	None = 0,
	DragLabel = 1,
	DragTarget = 4,
	DragLabelAndTarget = DragLabel | DragTarget
}
