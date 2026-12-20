using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class DynamicFileTypeSupportAttribute : Attribute
{
	private readonly bool _dynamicFileTypeSupport;

	public bool DynamicFileTypeSupport => _dynamicFileTypeSupport;

	public DynamicFileTypeSupportAttribute(bool dynamicFileTypeSupport)
	{
		_dynamicFileTypeSupport = dynamicFileTypeSupport;
	}
}
