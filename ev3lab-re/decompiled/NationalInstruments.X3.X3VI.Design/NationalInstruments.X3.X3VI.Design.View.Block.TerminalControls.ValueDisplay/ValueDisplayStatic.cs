namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayStatic : ValueDisplayEntry
{
	public override bool CanMatchWired => true;

	public ValueDisplayStatic()
		: base(null)
	{
	}

	public override bool Contains(string configuredValue)
	{
		return true;
	}
}
