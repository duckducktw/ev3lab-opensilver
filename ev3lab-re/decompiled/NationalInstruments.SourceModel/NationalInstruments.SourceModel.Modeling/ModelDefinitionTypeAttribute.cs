using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
public class ModelDefinitionTypeAttribute : Attribute
{
	private readonly string _modelDefinitionType;

	public string ModelDefinitionType => _modelDefinitionType;

	public ModelDefinitionTypeAttribute(string modelDefinitionType)
	{
		_modelDefinitionType = modelDefinitionType;
	}
}
