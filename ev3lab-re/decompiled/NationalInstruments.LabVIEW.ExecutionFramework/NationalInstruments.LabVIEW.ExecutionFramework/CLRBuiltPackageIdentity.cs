using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class CLRBuiltPackageIdentity : IBuiltPackageIdentity
{
	private string _identity;

	public string Name => _identity;

	public CLRBuiltPackageIdentity(string typeName, string viName)
	{
		_identity = typeName + "." + viName;
	}
}
