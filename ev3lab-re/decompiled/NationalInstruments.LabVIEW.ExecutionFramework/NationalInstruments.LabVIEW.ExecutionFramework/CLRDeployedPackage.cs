using System.Reflection;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class CLRDeployedPackage : IDeployedPackage
{
	private CLRBuiltPackage _package;

	public Assembly GeneratedAssembly => _package.GeneratedAssembly;

	public VIInfo VIInfo => _package.VIInfo;

	public CLRDeployedPackage(CLRBuiltPackage package)
	{
		_package = package;
	}

	public CLRDeployedPackage(Assembly generatedAssembly, string typeName, string viName)
	{
		_package = new CLRBuiltPackage(generatedAssembly, typeName, viName);
	}
}
