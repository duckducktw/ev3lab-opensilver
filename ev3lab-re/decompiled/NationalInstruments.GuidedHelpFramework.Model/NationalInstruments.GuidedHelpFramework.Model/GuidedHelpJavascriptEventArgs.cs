using System;
using System.Collections.Generic;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class GuidedHelpJavascriptEventArgs : EventArgs
{
	public IList<string> Parameters { get; private set; }

	public GuidedHelpJavascriptEventArgs(string[] parameters)
	{
		Parameters = parameters;
	}
}
