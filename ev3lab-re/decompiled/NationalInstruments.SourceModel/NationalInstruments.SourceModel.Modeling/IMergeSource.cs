using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public interface IMergeSource
{
	IEnumerable<Element> ItemsToAddToSelection { get; }

	IEnumerable<Element> ItemsToAddToBuilder { get; }

	void AddFusedParameters(MergeScriptBuilder builder);

	void ProcessItem(MergeScriptResolver resolver, IMergeTarget target);
}
