namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public class LoopNameViewModel
{
	public string Name { get; private set; }

	public string Text => Name;

	public LoopNameViewModel(string name)
	{
		Name = name;
	}
}
