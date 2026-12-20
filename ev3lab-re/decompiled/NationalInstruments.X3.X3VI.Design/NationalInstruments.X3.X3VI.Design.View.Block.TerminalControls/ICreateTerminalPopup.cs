using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public interface ICreateTerminalPopup<T> : ICreatePopup<T>
{
	BlockTerminalViewModel BlockTerminalViewModel { get; }

	string Filter { get; }
}
