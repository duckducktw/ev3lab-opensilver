using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class ExportContextualRibbonTabGroup : ExportAttribute
{
	public string ContextName { get; private set; }

	public ExportContextualRibbonTabGroup(string contextName)
		: base(typeof(IContextualRibbonTabGroup))
	{
		ContextName = contextName;
	}
}
