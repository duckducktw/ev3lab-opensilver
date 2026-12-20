using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
public class ContextualRibbonTabGroupAliasAttribute : Attribute
{
	public string AliasName { get; private set; }

	public ContextualRibbonTabGroupAliasAttribute(string aliasName)
	{
		AliasName = aliasName;
	}
}
