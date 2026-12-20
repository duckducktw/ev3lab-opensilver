using System.Windows;

namespace Divelements.SandRibbon;

public interface ICustomPopupPlacement
{
	Rect CalculatePlacementRect(RibbonPopup ribbonPopup, UIElement screenElement, Size desiredSize);
}
