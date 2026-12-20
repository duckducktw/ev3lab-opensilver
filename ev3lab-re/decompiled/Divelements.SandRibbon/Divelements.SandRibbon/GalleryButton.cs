using System.Windows;
using System.Windows.Input;

namespace Divelements.SandRibbon;

public class GalleryButton : Button
{
	static GalleryButton()
	{
	}

	public GalleryButton()
	{
		AutoSize = false;
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonUp(e);
	}

	protected override void TriggerLivePreview()
	{
		if (((FrameworkElement)this).Parent is Gallery x4bbc2c453c)
		{
			xcfcafcd1e90e85ff.x9834ddb0e0bd5996.xf69dc13caec6ec0f((UIElement)(object)x4bbc2c453c, this);
		}
	}
}
