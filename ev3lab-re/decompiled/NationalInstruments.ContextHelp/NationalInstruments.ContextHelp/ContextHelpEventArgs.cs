using System;
using NationalInstruments.ContextHelp.HelpContent;

namespace NationalInstruments.ContextHelp;

public class ContextHelpEventArgs : EventArgs
{
	private IHelpContent _help;

	public IHelpContent HelpContent => _help;

	internal ContextHelpEventArgs(IHelpContent help)
	{
		_help = help;
	}
}
