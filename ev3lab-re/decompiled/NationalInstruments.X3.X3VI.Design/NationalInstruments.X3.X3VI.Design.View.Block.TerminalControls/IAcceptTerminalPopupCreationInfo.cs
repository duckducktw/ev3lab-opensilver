using System.Windows;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public interface IAcceptTerminalPopupCreationInfo<T>
{
	BlockTerminalViewModel BlockTerminalViewModel { get; }

	void SetInfoForPopup(Point point, ICreateTerminalPopup<T> creator);
}
