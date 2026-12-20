using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public interface IWireDescriptionContext
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	bool TryGetWireableTerminal(string connectableId, string terminalId, out WireableTerminal terminal);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	WireableTerminal GetWireableTerminal(string connectableId, string terminalId);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	bool ValidateSegment(Point p1, Point p2, IWiringBehavior wiringBehavior);

	void SimplifyWire(Wire wire);

	bool ShapeWire(Wire wire);

	bool PatchUpBadWireWithJoints(WireDescription wireDescription);
}
