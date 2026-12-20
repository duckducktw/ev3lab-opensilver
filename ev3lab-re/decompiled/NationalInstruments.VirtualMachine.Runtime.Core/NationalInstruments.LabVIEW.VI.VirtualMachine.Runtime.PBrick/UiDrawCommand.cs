using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public enum UiDrawCommand
{
	Update,
	Clean,
	Pixel,
	Line,
	Circle,
	Text,
	Icon,
	Picture,
	Value,
	FillRect,
	Rect,
	Notification,
	Question,
	Keyboard,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pjroject", Justification = "TODO")]
	PjrojectSelect,
	AppSelect,
	InverseRect,
	SelectFont,
	TopLine,
	EraseWindow,
	CacheSelect,
	DotLine,
	ViewValue
}
