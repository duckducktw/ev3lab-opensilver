using System;

namespace NationalInstruments.GuidedHelpFramework.Model;

public interface IGuidedHelpStateChanged
{
	event EventHandler<GuidedHelpStateChangedEventArgs> GuidedHelpStateChanged;
}
