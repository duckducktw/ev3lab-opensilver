using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class VIInfo : IVIInfo, IDeployedPackage
{
	public string TypeName { get; private set; }

	public string VIName { get; private set; }

	public VIInfo(string typeName, string viName)
	{
		TypeName = typeName;
		VIName = viName;
	}
}
