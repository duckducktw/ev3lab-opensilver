using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class ExportDefinitionAttribute : ExportAttribute
{
	private readonly string _modelDefinitionType;

	public string ModelDefinitionType => _modelDefinitionType;

	public ExportDefinitionAttribute(string modelDefinitionType)
		: base(typeof(Definition))
	{
		_modelDefinitionType = modelDefinitionType;
	}
}
