using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Documents;

namespace NationalInstruments.SourceModel.Designer;

public interface IDesignerParentAdornerProvider
{
	bool ShowHighlightRect { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	IEnumerable<Adorner> GetDragOverAdorners(IEnumerable<ReparentingInformation> infos);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	IEnumerable<Adorner> GetBoundsChangeAdorners(IEnumerable<ReparentingInformation> infos);
}
