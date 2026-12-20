using System;
using System.IO;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public interface IDeployTarget : IDisposable
{
	IDeployedPackage Deploy(IBuiltPackage package);

	void Store(IBuiltPackage package, Stream stream);

	IDeployedPackage DeployFrom(Stream stream);
}
