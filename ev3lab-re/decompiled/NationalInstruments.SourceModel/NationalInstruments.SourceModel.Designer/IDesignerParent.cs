using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

public interface IDesignerParent
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparenting", Justification = "TODO")]
	ReparentingStyle ReparentingStyle { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	bool CanAddChildren(IEnumerable<ReparentingInformation> infos);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	bool CanRemoveChildren(IEnumerable<ReparentingInformation> infos);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	void AddChildren(IEnumerable<ReparentingInformation> infos);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	void RemoveChildren(IEnumerable<ReparentingInformation> infos);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	void UpdatePositions(IEnumerable<ReparentingInformation> infos);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	void FinishPlacement(IEnumerable<ReparentingInformation> infos);
}
