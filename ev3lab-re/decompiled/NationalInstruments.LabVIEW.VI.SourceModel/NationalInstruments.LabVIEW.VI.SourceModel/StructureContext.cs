using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public sealed class StructureContext : IDisposable
{
	private VirtualInstrumentGenerator _generator;

	private string _prefix;

	public string Prefix => _prefix;

	public StructureContext(VirtualInstrumentGenerator generator, string prefix)
	{
		_generator = generator;
		_prefix = prefix;
	}

	[SuppressMessage("Microsoft.Usage", "CA1816:CallGCSuppressFinalizeCorrectly", Justification = "It is")]
	public void Dispose()
	{
		GC.SuppressFinalize(this);
		_generator.EndStructure(this);
	}
}
