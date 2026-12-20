using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Namespace", Justification = "This is a good name in this case")]
public class Namespace : Element, IDisposable
{
	private readonly List<Stream> _streams = new List<Stream>();

	private bool _disposed;

	internal IXamlGenerator XamlGenerator { get; private set; }

	internal IEnumerable<Class> Classes => from child in Children
		where child is Class
		select child as Class;

	public Namespace(Element parent, string name, IXamlGenerator xamlGenerator)
		: base(parent, name, null)
	{
		name.VerifyArgumentIsNotNullOrEmpty("name");
		XamlGenerator = xamlGenerator;
	}

	~Namespace()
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
		if (disposing)
		{
			foreach (Stream stream in _streams)
			{
				stream.Dispose();
			}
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

	internal void RegisterStreamForDispose(Stream stream)
	{
		_streams.Add(stream);
	}

	internal void Compile(AssemblyBuilder assemblyBuilder, ModuleBuilder moduleBuilder)
	{
		assemblyBuilder.VerifyArgumentIsNotNull("assemblyBuilder");
		moduleBuilder.VerifyArgumentIsNotNull("moduleBuilder");
		ThrowIfDisposed();
		foreach (Class @class in Classes)
		{
			@class.Compile(assemblyBuilder, moduleBuilder);
		}
	}

	internal void CompileTypes(AssemblyBuilder assemblyBuilder, ModuleBuilder moduleBuilder)
	{
		assemblyBuilder.VerifyArgumentIsNotNull("assemblyBuilder");
		moduleBuilder.VerifyArgumentIsNotNull("moduleBuilder");
		ThrowIfDisposed();
		Name = Name.RemoveWhiteSpace();
		foreach (Class @class in Classes)
		{
			@class.CompileTypes(assemblyBuilder, moduleBuilder);
		}
	}
}
