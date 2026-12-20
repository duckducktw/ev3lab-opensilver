using System.Windows;

namespace NationalInstruments.Controls.Rendering;

public interface IVectorRenderTarget : IRenderTarget
{
	void AddUIElement(UIElement element);
}
