namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public abstract class DisplayAdornerFont
{
	public abstract int FontWidth { get; }

	public abstract int FontHeight { get; }

	public abstract int FontHorz { get; }

	public abstract byte FontFirst { get; }

	public abstract byte FontLast { get; }

	public abstract int FontBitsWidth { get; }

	public abstract int FontBitsHeight { get; }

	public abstract byte[] FontBits { get; }
}
