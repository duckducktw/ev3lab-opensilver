using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
public class DefaultDocumentNameAttribute : Attribute
{
	private readonly string _defaultDocumentName;

	public string DefaultDocumentName => _defaultDocumentName;

	public DefaultDocumentNameAttribute(string defaultDocumentName)
	{
		_defaultDocumentName = defaultDocumentName;
	}
}
