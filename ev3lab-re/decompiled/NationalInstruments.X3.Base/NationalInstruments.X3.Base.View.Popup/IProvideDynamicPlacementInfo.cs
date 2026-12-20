namespace NationalInstruments.X3.Base.View.Popup;

public interface IProvideDynamicPlacementInfo
{
	double CustomXOffset { get; }

	double CustomYOffset { get; }

	PopupPositionAroundOrigin PopupPositionAroundOrigin { get; }
}
