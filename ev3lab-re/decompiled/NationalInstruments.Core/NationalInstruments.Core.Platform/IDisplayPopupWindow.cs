using System;
using System.Windows;

namespace NationalInstruments.Core.Platform;

public interface IDisplayPopupWindow
{
	event EventHandler<EventArgs> PopupClosed;

	void ShowModalWindow(BaseWindow window);

	void CloseModalWindow(BaseWindow window);

	void OpenPopup(UIElement popup, UIElement relativeTo, Placement preferredPlacement);

	void ClosePopup();
}
