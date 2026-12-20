using System.Collections.Generic;
using System.ComponentModel;

namespace NationalInstruments.SourceModel.Shell;

public interface IContextualRibbonTabGroupInfo
{
	string ContextName { get; }

	[DefaultValue(null)]
	IEnumerable<string> AliasName { get; }

	[DefaultValue(null)]
	IEnumerable<string> WhenActiveAliasName { get; }
}
