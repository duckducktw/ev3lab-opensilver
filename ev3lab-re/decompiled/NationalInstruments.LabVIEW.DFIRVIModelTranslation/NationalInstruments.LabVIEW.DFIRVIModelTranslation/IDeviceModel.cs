using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIRVIModelTranslation;

public interface IDeviceModel
{
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	string GetRuntimeType();
}
