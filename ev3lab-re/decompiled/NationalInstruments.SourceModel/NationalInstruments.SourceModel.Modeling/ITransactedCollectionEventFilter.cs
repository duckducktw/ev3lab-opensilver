using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public interface ITransactedCollectionEventFilter
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	void BeginFilter(List<TransactedEventInfo> transactedEvents);

	void FilterEvent(TransactedEventInfo transactedEvent);

	void EndFilter();
}
