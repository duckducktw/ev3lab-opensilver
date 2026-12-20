using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class AttributeListPair<T> where T : new()
{
	internal AutoGrowList<T> NodeBin { get; set; }

	internal AutoGrowList<T> TerminalBin { get; set; }

	internal AutoGrowList<T> DataItemBin { get; set; }

	internal AttributeListPair()
	{
		NodeBin = new AutoGrowList<T>();
		TerminalBin = new AutoGrowList<T>();
		DataItemBin = new AutoGrowList<T>();
	}
}
