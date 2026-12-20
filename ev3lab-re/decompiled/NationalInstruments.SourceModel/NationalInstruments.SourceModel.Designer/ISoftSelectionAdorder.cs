using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Adorder", Justification = "TODO")]
public interface ISoftSelectionAdorder
{
	void UpdateToHardSelection();
}
