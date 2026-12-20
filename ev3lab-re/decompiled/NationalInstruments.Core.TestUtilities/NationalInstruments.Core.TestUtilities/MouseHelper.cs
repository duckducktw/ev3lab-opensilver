using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.Core.TestUtilities;

public static class MouseHelper
{
	private static DragDropOverlay Overlay => DragDrop.Overlay;

	public static void SetNewMousePosition(object sender, UIPosition mousePosition)
	{
		Overlay.DoMoveTimerTick(sender, mousePosition);
	}

	public static void DoMouseEnter(object sender, UIPosition mousePosition)
	{
		Overlay.OnMouseEnter(sender, mousePosition);
	}

	public static void DoMouseLeftButtonUp(object sender, UIPosition mousePosition)
	{
		Overlay.OnMouseLeftButtonUp(sender, mousePosition);
	}
}
