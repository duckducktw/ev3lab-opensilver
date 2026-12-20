namespace Divelements.SandRibbon;

public interface IRibbonPopupHost
{
	RibbonPopup Popup { get; set; }

	bool IsMouseOver { get; }
}
