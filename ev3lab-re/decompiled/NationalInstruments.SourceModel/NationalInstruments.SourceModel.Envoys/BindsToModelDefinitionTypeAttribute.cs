using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class BindsToModelDefinitionTypeAttribute : Attribute
{
	private readonly string _modelDefinitionType;

	public string BindsToModelDefinitionType => _modelDefinitionType;

	public BindsToModelDefinitionTypeAttribute(string bindsToModelDefinitionType)
	{
		_modelDefinitionType = bindsToModelDefinitionType;
	}
}
