using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[MetadataAttribute]
public class RelativeImportanceAttribute : Attribute
{
	private readonly double _relativeImportance;

	public double RelativeImportance => _relativeImportance;

	public RelativeImportanceAttribute(double relativeImportance)
	{
		_relativeImportance = relativeImportance;
	}
}
