using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT015:TypeNamesDoNotUseMfcConventions", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "CLR", Justification = "TODO")]
public sealed class CLRDeployTarget : IDeployTarget, IDisposable
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ICompositionHost _host;

	public CLRDeployTarget(ICompositionHost host)
	{
		_host = host;
	}

	public IDeployedPackage Deploy(IBuiltPackage package)
	{
		return new CLRDeployedPackage(package as CLRBuiltPackage);
	}

	public void Store(IBuiltPackage package, Stream stream)
	{
		throw new NotImplementedException();
	}

	public IDeployedPackage DeployFrom(Stream stream)
	{
		throw new NotImplementedException();
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "isDisposing", Justification = "TODO")]
	private void Dispose(bool isDisposing)
	{
	}
}
