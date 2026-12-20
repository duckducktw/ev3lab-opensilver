using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace Divelements.SandRibbon;

internal class xcfcafcd1e90e85ff
{
	private static xcfcafcd1e90e85ff x6ed4ed9ed59eb694;

	private UIElement x5f7e4982cef86855;

	private object x26dc71ea855b9bb6;

	private DispatcherTimer x420067493d7ebb36;

	private ILivePreview x1cb06a491a6c5f13;

	public static xcfcafcd1e90e85ff x9834ddb0e0bd5996
	{
		get
		{
			if (x6ed4ed9ed59eb694 == null)
			{
				x6ed4ed9ed59eb694 = new xcfcafcd1e90e85ff();
			}
			return x6ed4ed9ed59eb694;
		}
	}

	private UIElement x57dbfaaf59e92e7a => x5f7e4982cef86855;

	private DispatcherTimer xc5466382afbbbcf6
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			if (x420067493d7ebb36 == null)
			{
				x420067493d7ebb36 = new DispatcherTimer();
				x420067493d7ebb36.Interval = TimeSpan.FromMilliseconds(350.0);
				x420067493d7ebb36.Tick += x0f7fdae17d8cfcb5;
			}
			return x420067493d7ebb36;
		}
	}

	private xcfcafcd1e90e85ff()
	{
	}

	private void x0400ca5f5e996250()
	{
		if (x1cb06a491a6c5f13 != null)
		{
			x1cb06a491a6c5f13.RemovePreview();
			x1cb06a491a6c5f13 = null;
		}
	}

	private void x56c49ace4e402ebb(UIElement x4bbc2c453c470189, object xd5c0c70f88c94f5c)
	{
		LivePreviewEventArgs e = new LivePreviewEventArgs(x4bbc2c453c470189, xd5c0c70f88c94f5c);
		x39679a093a02414d(x4bbc2c453c470189)?.OnLivePreview(e);
		x1cb06a491a6c5f13 = e.PreviewObject;
		if (x1cb06a491a6c5f13 != null)
		{
			x1cb06a491a6c5f13.ActivatePreview();
		}
	}

	private Ribbon x39679a093a02414d(UIElement x4bbc2c453c470189)
	{
		UIElement val = x4bbc2c453c470189;
		while (val != null)
		{
			if (val is RibbonPopup ribbonPopup)
			{
				val = (UIElement)(object)ribbonPopup.x7f6185ee21056a36;
			}
			if (val is Ribbon result)
			{
				return result;
			}
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)val);
			val = (UIElement)(object)((parent is UIElement) ? parent : null);
		}
		return null;
	}

	public void xc41542615cddb5dc()
	{
		x5f7e4982cef86855 = null;
		x26dc71ea855b9bb6 = null;
		x0400ca5f5e996250();
	}

	public void xf69dc13caec6ec0f(UIElement x4bbc2c453c470189, object xd5c0c70f88c94f5c)
	{
		if (x4bbc2c453c470189 != x5f7e4982cef86855 || xd5c0c70f88c94f5c != x26dc71ea855b9bb6)
		{
			x5f7e4982cef86855 = x4bbc2c453c470189;
			x26dc71ea855b9bb6 = xd5c0c70f88c94f5c;
			x2cc3c54569769af7();
		}
	}

	private void x0f7fdae17d8cfcb5(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		xc5466382afbbbcf6.Stop();
		if (x57dbfaaf59e92e7a != null)
		{
			x56c49ace4e402ebb(x57dbfaaf59e92e7a, x26dc71ea855b9bb6);
		}
	}

	private void x2cc3c54569769af7()
	{
		x0400ca5f5e996250();
		if (x57dbfaaf59e92e7a != null)
		{
			if (RibbonPopup.xea913c34fcf31308(x57dbfaaf59e92e7a) != null)
			{
				xc5466382afbbbcf6.Interval = TimeSpan.FromMilliseconds(1.0);
			}
			else
			{
				xc5466382afbbbcf6.Interval = TimeSpan.FromMilliseconds(350.0);
			}
			xc5466382afbbbcf6.Start();
		}
	}
}
