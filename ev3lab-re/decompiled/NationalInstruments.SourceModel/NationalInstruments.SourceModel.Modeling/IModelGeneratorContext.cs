using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public interface IModelGeneratorContext
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	bool ShouldGenerateWireForTerminal(string wireId, string wireableId, string terminalId);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	bool ShouldGenerateJointForTerminal(string wireableId, string terminalId);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	string MapWireIdentifier(string wireId, string wireableId, string terminalId);

	Point MapWireStartPoint(string wireId, Point defaultStartPoint);

	int MapWireStartJointIndex(string wireId, int defaultIndex);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wirable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	string MapWirableIdentifier(Wireable wireable);

	Rect MapViewElementBounds(IViewElement viewElement);
}
