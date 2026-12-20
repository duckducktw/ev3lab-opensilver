using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class AttributeMapPair<T> where T : new()
{
	internal Dictionary<int, T> NodeBin { get; set; }

	internal Dictionary<int, T> TerminalBin { get; set; }

	internal Dictionary<int, T> DataItemBin { get; set; }

	internal AttributeMapPair()
	{
		NodeBin = new Dictionary<int, T>();
		TerminalBin = new Dictionary<int, T>();
		DataItemBin = new Dictionary<int, T>();
	}
}
