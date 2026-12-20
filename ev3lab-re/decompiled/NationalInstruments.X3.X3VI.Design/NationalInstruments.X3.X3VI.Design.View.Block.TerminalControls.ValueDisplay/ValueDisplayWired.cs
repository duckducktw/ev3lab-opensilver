namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayWired : ValueDisplayEntry
{
	public override bool CanMatchWired => true;

	public override bool CanMatchUnwired => false;

	public ValueDisplayWired(string imageSuffix)
		: base(imageSuffix)
	{
	}

	public override bool Contains(string configuredValue)
	{
		return true;
	}
}
