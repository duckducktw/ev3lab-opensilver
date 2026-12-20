namespace NationalInstruments.X3.X3VI.Design.View.OverlayHelp;

public class OverlayHelpLayout
{
	public string HelpText { get; set; }

	public OverlayHelpLocation Location { get; set; }

	public OverlayHelpArrowDirection ArrowDirection { get; set; }

	public int MaxTextWidth { get; set; }

	public OverlayHelpLayout(OverlayHelpLocation location, OverlayHelpArrowDirection arrowDirection, string helpText, int maxTextWidth = 300)
	{
		Location = location;
		ArrowDirection = arrowDirection;
		HelpText = helpText;
		MaxTextWidth = maxTextWidth;
	}
}
