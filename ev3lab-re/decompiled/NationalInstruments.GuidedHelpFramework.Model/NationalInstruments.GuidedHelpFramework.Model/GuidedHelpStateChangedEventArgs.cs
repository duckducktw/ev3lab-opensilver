using System;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class GuidedHelpStateChangedEventArgs : EventArgs
{
	public GuidedHelpStateMode Mode { get; set; }

	public GuidedHelpSize Size { get; set; }

	public GuidedHelpSlideSection Section { get; set; }

	public string Data { get; set; }
}
