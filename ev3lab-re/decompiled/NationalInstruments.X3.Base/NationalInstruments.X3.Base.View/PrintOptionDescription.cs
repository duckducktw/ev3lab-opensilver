using System.Collections.Generic;

namespace NationalInstruments.X3.Base.View;

public class PrintOptionDescription
{
	public string DisplayName { get; private set; }

	public string Description { get; private set; }

	public string ImageSource { get; private set; }

	public string ImageSourceMouseOver { get; private set; }

	public PrintOption Option { get; private set; }

	public bool Enabled { get; private set; }

	public List<PrintOption> OptionsToFalse { get; private set; }

	public PrintOptionDescription(string displayName, string description, string imageSource, string imageSourceMouseOver, PrintOption option, bool enabled)
		: this(displayName, description, imageSource, imageSourceMouseOver, option, enabled, null)
	{
	}

	public PrintOptionDescription(string displayName, string description, string imageSource, string imageSourceMouseOver, PrintOption option, List<PrintOption> optionsToFalse)
		: this(displayName, description, imageSource, imageSourceMouseOver, option, enabled: true, optionsToFalse)
	{
	}

	public PrintOptionDescription(string displayName, string description, string imageSource, string imageSourceMouseOver, PrintOption option, bool enabled, List<PrintOption> optionsToFalse)
	{
		DisplayName = displayName;
		Description = description;
		ImageSource = imageSource;
		ImageSourceMouseOver = imageSourceMouseOver;
		Option = option;
		Enabled = enabled;
		OptionsToFalse = optionsToFalse;
	}
}
