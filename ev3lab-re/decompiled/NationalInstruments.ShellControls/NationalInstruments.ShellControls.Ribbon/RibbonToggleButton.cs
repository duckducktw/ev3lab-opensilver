using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.ShellControls.Ribbon;

public class RibbonToggleButton : RibbonButton
{
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Want people using ribboncommand")]
	public new static RibbonToggleButton Create(RibbonItemSize size, RibbonCommand command)
	{
		RibbonToggleButton ribbonToggleButton = new RibbonToggleButton();
		ribbonToggleButton.Command = command;
		ribbonToggleButton.Size = size;
		return ribbonToggleButton;
	}
}
