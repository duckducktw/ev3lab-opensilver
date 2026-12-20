using System;
using System.Collections.Generic;
using System.Reflection;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class CLRBuiltPackage : IBuiltPackage
{
	private CLRBuiltPackageIdentity _identity;

	public Assembly GeneratedAssembly { get; private set; }

	public VIInfo VIInfo { get; private set; }

	public IBuiltPackageIdentity BuiltPackageIdentity => _identity;

	public CLRBuiltPackage(Assembly generatedAssembly, string typeName, string topLevelVI)
	{
		GeneratedAssembly = generatedAssembly;
		VIInfo = new VIInfo(typeName, topLevelVI);
		_identity = new CLRBuiltPackageIdentity(typeName, topLevelVI);
	}

	public byte[] GetBinary()
	{
		throw new NotImplementedException();
	}

	public IEnumerable<IBuiltPackageIdentity> GetDependencies()
	{
		throw new NotImplementedException();
	}
}
