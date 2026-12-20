using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public sealed class SimpleHTMLControlType : SimpleControlType<SimpleHTMLControl>, ISimpleControlButtonSelectorsType
{
	public SimpleHTMLControlType()
	{
		Name = "HTML";
		SelectorImagePath = "Resources/simple-control-HTML.png";
		Weight = 8.0;
	}
}
