using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[Export(typeof(IOnSlideChange))]
public class EmptyCommand : JavaScriptCommand, IOnSlideChange
{
	public EmptyCommand()
		: base(NationalInstruments.X3.Localization.ActivityEditor.ActionEmpty, null, null, null, string.Empty, null)
	{
	}
}
