using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public class DeployedPackage : IDeployedPackage
{
	public BuiltPackage Package { get; private set; }

	public string DeployedExecutableName => Package.BuiltPackageIdentity.Name;

	public DeployedPackage(BuiltPackage package)
	{
		Package = package;
	}

	public IExecutionVI GetExecutionVI(string viName, DeployExecutionAndDebugTarget debTarget)
	{
		if (viName == Package.TopViName)
		{
			return new ExecutionAndDebugVI(this, debTarget);
		}
		return null;
	}
}
