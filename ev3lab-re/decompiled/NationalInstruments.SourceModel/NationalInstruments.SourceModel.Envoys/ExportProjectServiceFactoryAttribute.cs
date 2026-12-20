using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
[MetadataAttribute]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class ExportProjectServiceFactoryAttribute : ExportAttribute
{
	private string _providedInterface;

	public string ProvidedInterface => _providedInterface;

	public ExportProjectServiceFactoryAttribute(string providedInterface)
		: base(typeof(IProjectServiceInitialization))
	{
		_providedInterface = providedInterface;
	}
}
