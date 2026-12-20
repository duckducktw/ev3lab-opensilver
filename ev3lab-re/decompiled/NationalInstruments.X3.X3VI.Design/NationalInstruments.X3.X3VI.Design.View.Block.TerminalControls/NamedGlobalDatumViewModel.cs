namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public class NamedGlobalDatumViewModel
{
	public string Name { get; set; }

	public NamedGlobalDatumViewModelKind Kind { get; set; }

	public string Text => Name;

	public NamedGlobalDatumViewModel(string name, NamedGlobalDatumViewModelKind kind)
	{
		Name = name;
		Kind = kind;
	}
}
