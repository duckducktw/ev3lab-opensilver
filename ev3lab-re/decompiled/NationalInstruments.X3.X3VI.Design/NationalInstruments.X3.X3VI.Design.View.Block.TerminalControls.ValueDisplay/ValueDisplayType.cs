namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayType<T> : IValueDisplayType where T : IValueDisplay, new()
{
	public IValueDisplay Create()
	{
		return new T();
	}
}
