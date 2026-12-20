using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class ExportProjectServiceAttribute : ExportAttribute
{
	private string _providedInterface;

	public string ProvidedInterface => _providedInterface;

	public ExportProjectServiceAttribute(string providedInterface)
		: base(typeof(IProjectService))
	{
		_providedInterface = providedInterface;
	}
}
