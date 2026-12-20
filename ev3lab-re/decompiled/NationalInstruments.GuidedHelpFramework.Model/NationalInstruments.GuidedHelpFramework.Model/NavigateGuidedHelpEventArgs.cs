using System;
using System.Collections.Generic;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class NavigateGuidedHelpEventArgs : EventArgs
{
	public NavigateGuidedHelpActions Action { get; set; }

	public List<string> Args { get; set; }
}
