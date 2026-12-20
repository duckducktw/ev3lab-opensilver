using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Divelements.SandDock.Primitives;

namespace Divelements.SandDock;

public class SplitContainer : ItemsControl
{
	private class xf8b5f4a600fbe14f
	{
		public ProportionalPanel x5d1028eb5f1c2afa;

		public FrameworkElement x0cbf4a400da8b450;

		public FrameworkElement xd6c7d057a17b73fb;

		public double x24ce271741dfb2da;

		public double xacd536da1dfd2148;

		public double xdd3e677401b20831;

		public xf8b5f4a600fbe14f(ProportionalPanel panel, FrameworkElement elementBefore, FrameworkElement elementAfter)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			x5d1028eb5f1c2afa = panel;
			x0cbf4a400da8b450 = elementBefore;
			xd6c7d057a17b73fb = elementAfter;
			x24ce271741dfb2da = (((int)panel.Orientation == 0) ? elementBefore.ActualHeight : elementBefore.ActualWidth);
			xacd536da1dfd2148 = (((int)panel.Orientation == 0) ? elementAfter.ActualHeight : elementAfter.ActualWidth);
		}
	}

	public static readonly DependencyProperty WorkingSizeProperty;

	internal ProportionalPanel x0741055a93c1096f;

	private xf8b5f4a600fbe14f xcbe3d3f6a70b0b8f;

	private DockSite x7f72cb59f44fe44c;

	private xaa3c066bb09ef43f x9c911703d455884e;

	private UnpinnedTray xc52e01d3c7c64b75;

	private int x7b665a8ca816ce65;

	[Category("Common")]
	public Size WorkingSize
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(WorkingSizeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(WorkingSizeProperty, (object)value);
		}
	}

	internal event EventHandler xb567ad2b13e32ae2;

	internal event EventHandler x0771bae1ba2f8617;

	static SplitContainer()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		WorkingSizeProperty = DependencyProperty.Register("WorkingSize", typeof(Size), typeof(SplitContainer), new PropertyMetadata((object)ProportionalPanel.x678a32e378f73fe6, (PropertyChangedCallback)x6723505c5d17a271));
	}

	public SplitContainer()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		base.DefaultStyleKey = typeof(SplitContainer);
		x6723505c5d17a271((DependencyObject)(object)this, default);
	}

	internal void x8223ac2ccd62f481(EventArgs xfbf34718e704c6bc)
	{
		if (x0771bae1ba2f8617 != null)
		{
			x0771bae1ba2f8617(this, xfbf34718e704c6bc);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (x0741055a93c1096f != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)x0741055a93c1096f).Children).Clear();
		}
		x0741055a93c1096f = base.GetTemplateChild("ProportionalPanel") as ProportionalPanel;
		if (x0741055a93c1096f != null)
		{
			x01c3881dbf96e4fb();
			x939b53621784eef4();
			x19459885ae340c2d();
		}
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnItemsChanged(e);
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			if (x0741055a93c1096f != null)
			{
				x01c3881dbf96e4fb();
			}
			x939b53621784eef4();
			break;
		case NotifyCollectionChangedAction.Remove:
			if (e.OldItems[0] is SplitContainer splitContainer)
			{
				splitContainer.x91d006a8299d7934(null, xaa3c066bb09ef43f.x4d0b9d4447ba7566, xc52e01d3c7c64b75, 0);
			}
			if (e.OldItems[0] is WindowGroup windowGroup)
			{
				windowGroup.x91d006a8299d7934(null, xaa3c066bb09ef43f.x4d0b9d4447ba7566, null);
			}
			if (x0741055a93c1096f != null)
			{
				x01c3881dbf96e4fb();
			}
			break;
		default:
			if (x0741055a93c1096f != null)
			{
				x01c3881dbf96e4fb();
			}
			x939b53621784eef4();
			break;
		}
		if (xb567ad2b13e32ae2 != null)
		{
			xb567ad2b13e32ae2(this, e);
		}
	}

	private void x939b53621784eef4()
	{
		for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count; i++)
		{
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[i] is SplitContainer x32a48f2091f0f2d)
			{
				x939b53621784eef4(x32a48f2091f0f2d);
			}
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[i] is WindowGroup x2df2648551d)
			{
				x939b53621784eef4(x2df2648551d);
			}
		}
	}

	private void x939b53621784eef4(WindowGroup x2df2648551d39285)
	{
		x2df2648551d39285.x91d006a8299d7934(x7f72cb59f44fe44c, x9c911703d455884e, xc52e01d3c7c64b75);
	}

	private void x939b53621784eef4(SplitContainer x32a48f2091f0f2d3)
	{
		x32a48f2091f0f2d3.x91d006a8299d7934(x7f72cb59f44fe44c, x9c911703d455884e, xc52e01d3c7c64b75, x7b665a8ca816ce65 + 1);
	}

	internal void x91d006a8299d7934(DockSite x7f72cb59f44fe44c, xaa3c066bb09ef43f x9c911703d455884e, UnpinnedTray xc52e01d3c7c64b75, int x7b665a8ca816ce65)
	{
		this.x7f72cb59f44fe44c = x7f72cb59f44fe44c;
		this.x9c911703d455884e = x9c911703d455884e;
		this.xc52e01d3c7c64b75 = xc52e01d3c7c64b75;
		this.x7b665a8ca816ce65 = x7b665a8ca816ce65;
		x939b53621784eef4();
		x10215fa0ee78b00b();
	}

	internal virtual void x10215fa0ee78b00b()
	{
		x19459885ae340c2d();
	}

	internal void x51ab7a76f11d5437()
	{
		if (x0741055a93c1096f != null)
		{
			x01c3881dbf96e4fb();
		}
		if (((FrameworkElement)this).Parent is SplitContainer splitContainer)
		{
			splitContainer.x51ab7a76f11d5437();
		}
	}

	internal static bool x9706e4eb58b05ad7(UIElement x4bbc2c453c470189)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		if (x4bbc2c453c470189 is SplitContainer splitContainer)
		{
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items).Count == 0)
			{
				return true;
			}
			foreach (UIElement item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)splitContainer).Items)
			{
				UIElement x4bbc2c453c470190 = item;
				if (x9706e4eb58b05ad7(x4bbc2c453c470190))
				{
					return true;
				}
			}
			return false;
		}
		if (x4bbc2c453c470189 is WindowGroup windowGroup)
		{
			return !windowGroup.IsCollapsed;
		}
		return true;
	}

	private void x01c3881dbf96e4fb()
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)x0741055a93c1096f).Children).Clear();
		int num = 0;
		UIElement[] array = new UIElement[((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count];
		for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count; i++)
		{
			int num2 = num;
			object obj = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[i];
			array[num2] = (UIElement)((obj is UIElement) ? obj : null);
			if (array[num] != null && x9706e4eb58b05ad7(array[num]))
			{
				num++;
			}
		}
		for (int j = 0; j < num; j++)
		{
			OpenSilverCompat.AddChild((Panel)x0741055a93c1096f, array[j]);
			if (j < num - 1)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)x0741055a93c1096f).Children).Add((UIElement)(object)x45cc785ccdf47120(array[j], array[j + 1]));
			}
		}
		x8223ac2ccd62f481(EventArgs.Empty);
	}

	private void x19459885ae340c2d()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		if (x0741055a93c1096f == null)
		{
			return;
		}
		if ((int)CalculateSplitterOrientation() == 1)
		{
			x0741055a93c1096f.Orientation = (Orientation)0;
		}
		else
		{
			x0741055a93c1096f.Orientation = (Orientation)1;
		}
		for (int i = 0; i < ((PresentationFrameworkCollection<UIElement>)(object)((Panel)x0741055a93c1096f).Children).Count; i++)
		{
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)x0741055a93c1096f).Children)[i] is Splitter splitter)
			{
				if ((int)x0741055a93c1096f.Orientation == 1)
				{
					((FrameworkElement)splitter).Cursor = Cursors.SizeWE;
				}
				else
				{
					((FrameworkElement)splitter).Cursor = Cursors.SizeNS;
				}
			}
		}
	}

	public Orientation CalculateSplitterOrientation()
	{
		if (x9c911703d455884e == xaa3c066bb09ef43f.xa18d78abe52c222f || x9c911703d455884e == xaa3c066bb09ef43f.xc37416c68fbf7598 || x9c911703d455884e == xaa3c066bb09ef43f.x58d2ccae3c5cfd08)
		{
			if (x7b665a8ca816ce65 % 2 == 0)
			{
				return (Orientation)0;
			}
			return (Orientation)1;
		}
		if (x7b665a8ca816ce65 % 2 == 0)
		{
			return (Orientation)1;
		}
		return (Orientation)0;
	}

	private FrameworkElement x45cc785ccdf47120(UIElement xa2ee25c74a98d083, UIElement xc258e5b3d9bb62fd)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		Splitter splitter = new Splitter();
		((FrameworkElement)splitter).Tag = xa2ee25c74a98d083;
		((FrameworkElement)splitter).MinWidth = 4.0;
		((FrameworkElement)splitter).MinHeight = 4.0;
		splitter.DragStarted += x4aaca2014021a6cf;
		splitter.DragDelta += x75772296601d4520;
		splitter.DragCompleted += x6b094947df39b386;
		if (x0741055a93c1096f != null && (int)x0741055a93c1096f.Orientation == 1)
		{
			((FrameworkElement)splitter).Cursor = Cursors.SizeWE;
		}
		else
		{
			((FrameworkElement)splitter).Cursor = Cursors.SizeNS;
		}
		return (FrameworkElement)(object)splitter;
	}

	private void x6b094947df39b386(object xe0292b9ed559da7d, DragCompletedEventArgs xfbf34718e704c6bc)
	{
		xcbe3d3f6a70b0b8f = null;
	}

	private void x75772296601d4520(object xe0292b9ed559da7d, DragDeltaEventArgs xfbf34718e704c6bc)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		if (xcbe3d3f6a70b0b8f != null)
		{
			xcbe3d3f6a70b0b8f.xdd3e677401b20831 += (((int)xcbe3d3f6a70b0b8f.x5d1028eb5f1c2afa.Orientation == 0) ? xfbf34718e704c6bc.VerticalChange : xfbf34718e704c6bc.HorizontalChange);
			double num = Math.Min(Math.Max(xcbe3d3f6a70b0b8f.xdd3e677401b20831, ProportionalPanel.x5ee4c7a4e772b1da - xcbe3d3f6a70b0b8f.x24ce271741dfb2da), xcbe3d3f6a70b0b8f.xacd536da1dfd2148 - ProportionalPanel.x5ee4c7a4e772b1da);
			double num2 = (xcbe3d3f6a70b0b8f.x24ce271741dfb2da + num) / (xcbe3d3f6a70b0b8f.x24ce271741dfb2da + xcbe3d3f6a70b0b8f.xacd536da1dfd2148);
			Size workingSize = ProportionalPanel.GetWorkingSize(xcbe3d3f6a70b0b8f.x0cbf4a400da8b450);
			Size workingSize2 = ProportionalPanel.GetWorkingSize(xcbe3d3f6a70b0b8f.xd6c7d057a17b73fb);
			double num3 = (((int)xcbe3d3f6a70b0b8f.x5d1028eb5f1c2afa.Orientation == 0) ? (workingSize.Height + workingSize2.Height) : (workingSize.Width + workingSize2.Width));
			if ((int)xcbe3d3f6a70b0b8f.x5d1028eb5f1c2afa.Orientation == 0)
			{
				ProportionalPanel.SetWorkingSize(xcbe3d3f6a70b0b8f.x0cbf4a400da8b450, new Size(workingSize.Width, num3 * num2));
				ProportionalPanel.SetWorkingSize(xcbe3d3f6a70b0b8f.xd6c7d057a17b73fb, new Size(workingSize2.Width, num3 * (1.0 - num2)));
			}
			else
			{
				ProportionalPanel.SetWorkingSize(xcbe3d3f6a70b0b8f.x0cbf4a400da8b450, new Size(num3 * num2, workingSize.Height));
				ProportionalPanel.SetWorkingSize(xcbe3d3f6a70b0b8f.xd6c7d057a17b73fb, new Size(num3 * (1.0 - num2), workingSize2.Height));
			}
		}
	}

	private void x4aaca2014021a6cf(object xe0292b9ed559da7d, DragStartedEventArgs xfbf34718e704c6bc)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		Splitter splitter = (Splitter)xe0292b9ed559da7d;
		ProportionalPanel proportionalPanel = (ProportionalPanel)(object)((FrameworkElement)splitter).Parent;
		xcbe3d3f6a70b0b8f = null;
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)proportionalPanel).Children).IndexOf((UIElement)(object)splitter) <= 0 || ((PresentationFrameworkCollection<UIElement>)(object)((Panel)proportionalPanel).Children).IndexOf((UIElement)(object)splitter) >= ((PresentationFrameworkCollection<UIElement>)(object)((Panel)proportionalPanel).Children).Count - 1)
		{
			return;
		}
		UIElement val = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)proportionalPanel).Children)[((PresentationFrameworkCollection<UIElement>)(object)((Panel)proportionalPanel).Children).IndexOf((UIElement)(object)splitter) - 1];
		FrameworkElement val2 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
		UIElement val3 = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)proportionalPanel).Children)[((PresentationFrameworkCollection<UIElement>)(object)((Panel)proportionalPanel).Children).IndexOf((UIElement)(object)splitter) + 1];
		FrameworkElement val4 = (FrameworkElement)(object)((val3 is FrameworkElement) ? val3 : null);
		Size workingSize = ProportionalPanel.GetWorkingSize(val2);
		if (!workingSize.IsEmpty)
		{
			Size workingSize2 = ProportionalPanel.GetWorkingSize(val4);
			if (!workingSize2.IsEmpty)
			{
				xcbe3d3f6a70b0b8f = new xf8b5f4a600fbe14f(proportionalPanel, val2, val4);
			}
		}
	}

	private static void x6723505c5d17a271(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SplitContainer splitContainer = (SplitContainer)(object)x4bbc2c453c470189;
		ProportionalPanel.SetWorkingSize((FrameworkElement)(object)splitContainer, splitContainer.WorkingSize);
	}
}
