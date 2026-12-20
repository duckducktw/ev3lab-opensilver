using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
[MetadataAttribute]
public class WhenActiveContextualRibbonTabGroupAliasAttribute : Attribute
{
	public string WhenActiveAliasName { get; private set; }

	public WhenActiveContextualRibbonTabGroupAliasAttribute(string whenActiveAliasName)
	{
		WhenActiveAliasName = whenActiveAliasName;
	}
}
