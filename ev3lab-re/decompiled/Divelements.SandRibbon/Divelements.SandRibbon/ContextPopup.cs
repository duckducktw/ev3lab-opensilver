using System;
using System.Windows;

namespace Divelements.SandRibbon;

public class ContextPopup : RibbonPopup
{
	private Rect x7d27b8ae118b88e0;

	internal Rect xf044703fa4c0be8e
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return x7d27b8ae118b88e0;
		}
	}

	public void Show(FrameworkElement justifyParent, Rect justifyRect)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		x7f6185ee21056a36 = justifyParent;
		x0fafce58eb0494ae = xb7f2291f91189b00.x8283aa471a6e403a;
		x7d27b8ae118b88e0 = justifyRect;
		x870fd9e9e2051cb5.x9834ddb0e0bd5996.xe7f1ba969defd20b(this, xc301afa072787492: true, LaunchPopupFocusAction.FocusPopup);
	}

	protected override void OnClosed(EventArgs e)
	{
		base.OnClosed(e);
		x7f6185ee21056a36 = null;
	}
}
