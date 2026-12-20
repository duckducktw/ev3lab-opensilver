using System;
using System.Windows;
using System.Windows.Browser;

namespace Divelements.Util;

internal class xeacedae71c600f57
{
	private class x95146ee1cfedda70
	{
		public event EventHandler<xeb676b76f29745d2> xc3cbb378030d9018;

		public x95146ee1cfedda70()
		{
			if (HtmlPage.IsEnabled)
			{
				((HtmlObject)HtmlPage.Window).AttachEvent("DOMMouseScroll", (EventHandler<HtmlEventArgs>)xd6fc2247b803e7ba);
				((HtmlObject)HtmlPage.Window).AttachEvent("onmousewheel", (EventHandler<HtmlEventArgs>)xd6fc2247b803e7ba);
				((HtmlObject)HtmlPage.Document).AttachEvent("onmousewheel", (EventHandler<HtmlEventArgs>)xd6fc2247b803e7ba);
			}
		}

		private void xd6fc2247b803e7ba(object xe0292b9ed559da7d, HtmlEventArgs xce8d8c7e3c2c2426)
		{
			double num = 0.0;
			ScriptObject eventObject = xce8d8c7e3c2c2426.EventObject;
			if (eventObject.GetProperty("wheelDelta") != null)
			{
				num = (double)eventObject.GetProperty("wheelDelta") / 120.0;
				if (((ScriptObject)HtmlPage.Window).GetProperty("opera") != null)
				{
					num = 0.0 - num;
				}
			}
			else if (eventObject.GetProperty("detail") != null)
			{
				num = (0.0 - (double)eventObject.GetProperty("detail")) / 3.0;
				if (HtmlPage.BrowserInformation.UserAgent.IndexOf("Macintosh") != -1)
				{
					num *= 3.0;
				}
			}
			if (num != 0.0 && xc3cbb378030d9018 != null)
			{
				xeb676b76f29745d2 xeb676b76f29745d3 = new xeb676b76f29745d2(num);
				xc3cbb378030d9018(this, xeb676b76f29745d3);
				if (xeb676b76f29745d3.x67e72938a8724f86)
				{
					xce8d8c7e3c2c2426.PreventDefault();
				}
			}
		}
	}

	private static x95146ee1cfedda70 x528054b3be951052;

	private bool x5efe90d754601b85;

	public event EventHandler<xeb676b76f29745d2> xc3cbb378030d9018;

	public xeacedae71c600f57(FrameworkElement element)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		if (x528054b3be951052 == null)
		{
			x528054b3be951052 = new x95146ee1cfedda70();
		}
		x528054b3be951052.xc3cbb378030d9018 += xd6fc2247b803e7ba;
		((UIElement)element).MouseEnter += xbbe2f15835ddc537;
		((UIElement)element).MouseLeave += x3315e260497bcf2a;
		((UIElement)element).MouseMove += xb7987bc36810044c;
	}

	private void xd6fc2247b803e7ba(object xe0292b9ed559da7d, xeb676b76f29745d2 xce8d8c7e3c2c2426)
	{
		if (x5efe90d754601b85)
		{
			xc3cbb378030d9018(this, xce8d8c7e3c2c2426);
		}
	}

	private void xbbe2f15835ddc537(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x5efe90d754601b85 = true;
	}

	private void x3315e260497bcf2a(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x5efe90d754601b85 = false;
	}

	private void xb7987bc36810044c(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x5efe90d754601b85 = true;
	}
}
