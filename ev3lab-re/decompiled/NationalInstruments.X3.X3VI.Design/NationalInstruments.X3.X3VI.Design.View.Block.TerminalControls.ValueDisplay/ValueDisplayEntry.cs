namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public abstract class ValueDisplayEntry
{
	public string ImageSuffix { get; set; }

	public virtual bool CanMatchWired => true;

	public virtual bool CanMatchUnwired => true;

	public ValueDisplayDefinition SubDefinition { get; set; }

	public ValueDisplayEntry(string imageSuffix)
	{
		ImageSuffix = imageSuffix;
	}

	public abstract bool Contains(string configuredValue);
}
