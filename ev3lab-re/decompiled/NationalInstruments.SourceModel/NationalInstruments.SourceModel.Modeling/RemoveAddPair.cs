using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal struct RemoveAddPair : IComparer<RemoveAddPair>
{
	public int RemoveIndex { get; set; }

	public int AddIndex { get; set; }

	public int Compare(RemoveAddPair x, RemoveAddPair y)
	{
		if (x.AddIndex > y.AddIndex)
		{
			return 1;
		}
		if (x.AddIndex < y.AddIndex)
		{
			return -1;
		}
		return 0;
	}
}
