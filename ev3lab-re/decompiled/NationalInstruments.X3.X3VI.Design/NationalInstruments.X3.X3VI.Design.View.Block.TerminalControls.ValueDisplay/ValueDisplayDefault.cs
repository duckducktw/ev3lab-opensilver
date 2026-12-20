namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayDefault : ValueDisplayEntry
{
	public override bool CanMatchWired => true;

	public ValueDisplayDefault(string imageSuffix)
		: base(imageSuffix)
	{
	}

	public override bool Contains(string configuredValue)
	{
		return true;
	}
}
