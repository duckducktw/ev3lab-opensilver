using NationalInstruments.Core;

namespace NationalInstruments.X3.Base.View.Popup;

public class PopupControlAndPlacementInfo<T>
{
	public IPopupControl<T> ThePopupControl { get; set; }

	public double CustomTop { get; set; }

	public double CustomLeft { get; set; }

	public Placement Placement { get; set; }

	public PopupPositionAroundOrigin PopupPositionAroundOrigin { get; set; }
}
