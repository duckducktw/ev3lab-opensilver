using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class MergeResult
{
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public IList<Element> ElementsAdded { get; set; }

	public static MergeResult SingleItemResult(Element item)
	{
		MergeResult mergeResult = new MergeResult();
		mergeResult.ElementsAdded = new List<Element>();
		mergeResult.ElementsAdded.Add(item);
		return mergeResult;
	}
}
