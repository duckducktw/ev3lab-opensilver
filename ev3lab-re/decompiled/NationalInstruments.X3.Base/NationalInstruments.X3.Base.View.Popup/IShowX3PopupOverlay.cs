using System.Windows;
using System.Windows.Input;
using NationalInstruments.Core;

namespace NationalInstruments.X3.Base.View.Popup;

public interface IShowX3PopupOverlay
{
	X3PopupOverlay ShowX3Popup(FrameworkElement popup, UIElement relativeTo, Placement preferredPlacement, MouseButtonEventArgs initialMouseEventArgs);

	void CloseX3Popup(bool cancel);
}
