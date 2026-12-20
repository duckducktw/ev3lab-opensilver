using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class ProvidedInterfaceAttribute : Attribute
{
	private readonly string _providedInterface;

	public string ProvidedInterface => _providedInterface;

	public ProvidedInterfaceAttribute(string providedInterface)
	{
		_providedInterface = providedInterface;
	}
}
