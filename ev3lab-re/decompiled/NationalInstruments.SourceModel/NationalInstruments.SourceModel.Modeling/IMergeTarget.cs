using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public interface IMergeTarget
{
	MergeResult Merge(MergeScriptResolver resolver, IEnumerable<Element> toMerge);
}
