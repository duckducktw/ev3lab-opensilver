using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT015:TypeNamesDoNotUseMfcConventions", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "CLR", Justification = "TODO")]
public sealed class CLRBackEnd : IDisposable
{
	private bool _disposed;

	private Namespace _namespace;

	private AssemblyBuilder AssemblyBuilder { get; set; }

	private ModuleBuilder ModuleBuilder { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	public TypeBuilder ExecutionTargetType { get; private set; }

	public CLRBackEnd(AssemblyBuilder assemblyBuilder, ModuleBuilder moduleBuilder)
	{
		assemblyBuilder.VerifyArgumentIsNotNull("assemblyBuilder");
		moduleBuilder.VerifyArgumentIsNotNull("moduleBuilder");
		AssemblyBuilder = assemblyBuilder;
		ModuleBuilder = moduleBuilder;
	}

	~CLRBackEnd()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing && _namespace != null)
		{
			_namespace.Dispose();
		}
		_disposed = true;
	}

	private void ThrowIfDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(ToString());
		}
	}

	public void CompileModel(Element rootElement)
	{
		rootElement.VerifyArgumentIsNotNull("rootElement");
		ThrowIfDisposed();
		_namespace = rootElement as Namespace;
		if (_namespace != null)
		{
			_namespace.Compile(AssemblyBuilder, ModuleBuilder);
		}
	}

	public void CompileTypes(Namespace rootElement)
	{
		rootElement.VerifyArgumentIsNotNull("rootElement");
		ThrowIfDisposed();
		rootElement.CompileTypes(AssemblyBuilder, ModuleBuilder);
	}
}
