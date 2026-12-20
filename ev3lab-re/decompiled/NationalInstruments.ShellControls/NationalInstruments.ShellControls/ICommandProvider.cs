using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.ShellControls;

public interface ICommandProvider
{
	RibbonCommand Command { get; }
}
