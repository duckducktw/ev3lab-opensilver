using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class ExportModelGeneratorAttribute : ExportAttribute
{
	private string _schemaName;

	public string SchemaName => _schemaName;

	public ExportModelGeneratorAttribute(string schemaName)
		: base(typeof(IModelGenerator))
	{
		_schemaName = schemaName;
	}
}
