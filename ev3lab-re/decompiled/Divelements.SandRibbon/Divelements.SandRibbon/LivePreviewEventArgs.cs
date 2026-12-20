using System;
using System.Windows;

namespace Divelements.SandRibbon;

public class LivePreviewEventArgs : EventArgs
{
	private UIElement x43bec302f92080b9;

	private ILivePreview xc454d5a18992766a;

	private object xd5c0c70f88c94f5c;

	public UIElement Control => x43bec302f92080b9;

	public object Parameter => xd5c0c70f88c94f5c;

	public ILivePreview PreviewObject
	{
		get
		{
			return xc454d5a18992766a;
		}
		set
		{
			xc454d5a18992766a = value;
		}
	}

	internal LivePreviewEventArgs(UIElement control, object parameter)
	{
		x43bec302f92080b9 = control;
		xd5c0c70f88c94f5c = parameter;
	}
}
