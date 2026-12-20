using System;

namespace NationalInstruments.GuidedHelpFramework.Model;

public interface INavigateGuidedHelp
{
	event EventHandler<NavigateGuidedHelpEventArgs> NavigateGuidedHelp;
}
