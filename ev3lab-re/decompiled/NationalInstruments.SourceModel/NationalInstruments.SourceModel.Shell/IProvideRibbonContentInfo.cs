using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace NationalInstruments.SourceModel.Shell;

public interface IProvideRibbonContentInfo
{
	[DefaultValue(null)]
	Type AdornedType { get; }

	Type ModelType { get; }

	[DefaultValue(null)]
	string ContentName { get; }

	[DefaultValue(null)]
	IEnumerable<string> OverridesContent { get; }
}
