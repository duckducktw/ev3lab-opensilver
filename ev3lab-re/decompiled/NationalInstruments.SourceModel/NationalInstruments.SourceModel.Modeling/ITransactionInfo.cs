using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public interface ITransactionInfo
{
	IEnumerable<ITag> Tags { get; }

	TransactionPurpose Purpose { get; }

	ITag GetTag(string tagName);

	void AddTag(ITag tag);

	bool RemoveTag(string tagName);
}
