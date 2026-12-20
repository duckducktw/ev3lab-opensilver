using System;
using System.Windows;

namespace Divelements.SandRibbon;

public class BeforeOpenEventArgs : EventArgs
{
	private RibbonPopup xd70b090e3181abff;

	private UIElement x4bbc2c453c470189;

	private bool x57602a0a0d178a2e;

	public bool Cancel
	{
		get
		{
			return x57602a0a0d178a2e;
		}
		set
		{
			x57602a0a0d178a2e = value;
		}
	}

	public RibbonPopup Popup => xd70b090e3181abff;

	public UIElement Element => x4bbc2c453c470189;

	internal BeforeOpenEventArgs(RibbonPopup popup, UIElement element)
	{
		xd70b090e3181abff = popup;
		x4bbc2c453c470189 = element;
	}
}
