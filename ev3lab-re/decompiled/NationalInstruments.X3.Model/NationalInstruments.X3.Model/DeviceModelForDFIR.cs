using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.DFIRVIModelTranslation;

namespace NationalInstruments.X3.Model;

[Export(typeof(IDeviceModel))]
[PartMetadata("ForRootCatalog", null)]
public class DeviceModelForDFIR : IDeviceModel
{
	[Import]
	public DeviceModel DeviceModel;

	string IDeviceModel.GetRuntimeType()
	{
		return DeviceModel.RuntimeType;
	}
}
