using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public class BuiltPackageIdentity : IBuiltPackageIdentity
{
	public string Name { get; set; }

	public BuiltPackageIdentity(string executableName)
	{
		Name = executableName;
	}
}
