using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.ShellControls;

public class RibbonCommandInstance : ICommandProvider
{
	public RibbonCommand Command { get; set; }

	public object Parameter { get; set; }

	public RibbonCommandInstance(RibbonCommand command, object parameter)
		: this(command)
	{
		Parameter = parameter;
	}

	public RibbonCommandInstance(RibbonCommand command)
	{
		Command = command;
	}
}
