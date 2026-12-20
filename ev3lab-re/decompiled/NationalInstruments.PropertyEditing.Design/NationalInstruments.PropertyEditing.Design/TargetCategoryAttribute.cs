using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.PropertyEditing.Design;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class TargetCategoryAttribute : Attribute
{
	private string _targetCategory;

	public string TargetCategory => _targetCategory;

	public TargetCategoryAttribute(string targetCategory)
	{
		_targetCategory = targetCategory;
	}
}
