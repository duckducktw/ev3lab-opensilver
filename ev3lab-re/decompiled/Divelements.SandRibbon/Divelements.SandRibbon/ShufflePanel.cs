using System;
using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

public class ShufflePanel : Panel, IVariantAwareControl
{
	private class xdc848bfcb5bd3bb5 : IEnumerator, IEnumerable
	{
		private ShufflePanel xec1f499ce754ba2c;

		private int xc0c4c459c6ccbd00 = -1;

		private UIElement x3bd62873fafa6252;

		public object Current => x3bd62873fafa6252;

		public xdc848bfcb5bd3bb5(ShufflePanel panel)
		{
			xec1f499ce754ba2c = panel;
		}

		public IEnumerator GetEnumerator()
		{
			return this;
		}

		public bool MoveNext()
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Invalid comparison between Unknown and I4
			UIElement val;
			do
			{
				xc0c4c459c6ccbd00++;
				val = null;
				if (xec1f499ce754ba2c.IsCondensed && xec1f499ce754ba2c.x76c9d8bbd35c64ad != null && xec1f499ce754ba2c.x76c9d8bbd35c64ad.Length != 0)
				{
					if (xc0c4c459c6ccbd00 >= 0 && xc0c4c459c6ccbd00 < xec1f499ce754ba2c.x76c9d8bbd35c64ad.Length && xec1f499ce754ba2c.x76c9d8bbd35c64ad[xc0c4c459c6ccbd00] >= 0 && xec1f499ce754ba2c.x76c9d8bbd35c64ad[xc0c4c459c6ccbd00] < ((PresentationFrameworkCollection<UIElement>)(object)((Panel)xec1f499ce754ba2c).Children).Count)
					{
						val = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)xec1f499ce754ba2c).Children)[xec1f499ce754ba2c.x76c9d8bbd35c64ad[xc0c4c459c6ccbd00]];
					}
				}
				else if (xc0c4c459c6ccbd00 >= 0 && xc0c4c459c6ccbd00 < ((PresentationFrameworkCollection<UIElement>)(object)((Panel)xec1f499ce754ba2c).Children).Count)
				{
					val = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)xec1f499ce754ba2c).Children)[xc0c4c459c6ccbd00];
				}
				if (val == null)
				{
					return false;
				}
			}
			while ((int)val.Visibility == 1);
			x3bd62873fafa6252 = val;
			return true;
		}

		public void Reset()
		{
			xc0c4c459c6ccbd00 = -1;
		}
	}

	private const double xa805067365bbd93d = 7.0;

	public static readonly DependencyProperty CondensedChildOrderProperty;

	public static readonly DependencyProperty CondenseProperty;

	public static readonly DependencyProperty IsCondensedProperty;

	public static readonly DependencyProperty ItemSpacingProperty;

	private static readonly DependencyProperty x049d532cd79fb0bc;

	private RibbonGroupVariant x28b7cf2bb4684554;

	private int[] x3ab4a71ea85340db = new int[0];

	private int[] x76c9d8bbd35c64ad
	{
		get
		{
			return x3ab4a71ea85340db;
		}
		set
		{
			x3ab4a71ea85340db = value;
			if (IsCondensed)
			{
				((UIElement)this).InvalidateMeasure();
			}
		}
	}

	private IEnumerable x7645d3fac3fdba96 => new xdc848bfcb5bd3bb5(this);

	[Category("Layout")]
	public double ItemSpacing
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ItemSpacingProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemSpacingProperty, (object)value);
		}
	}

	[Category("Ribbon Resizing")]
	public string CondensedChildOrder
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(CondensedChildOrderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CondensedChildOrderProperty, (object)value);
		}
	}

	public bool IsCondensed
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsCondensedProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsCondensedProperty, (object)value);
		}
	}

	[Category("Ribbon Resizing")]
	public CollapseThreshold Condense
	{
		get
		{
			return (CollapseThreshold)((DependencyObject)this).GetValue(CondenseProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CondenseProperty, (object)value);
		}
	}

	static ShufflePanel()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		CondensedChildOrderProperty = DependencyProperty.Register("CondensedChildOrder", typeof(string), typeof(ShufflePanel), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)x8d4cd31f46ec0e54));
		CondenseProperty = DependencyProperty.Register("Condense", typeof(CollapseThreshold), typeof(ShufflePanel), new PropertyMetadata((object)CollapseThreshold.WhenGroupIsMedium, (PropertyChangedCallback)x49eafc218b36a471));
		IsCondensedProperty = DependencyProperty.Register("IsCondensed", typeof(bool), typeof(ShufflePanel), new PropertyMetadata((object)false, (PropertyChangedCallback)x27bb3087f1da6631));
		ItemSpacingProperty = DependencyProperty.Register("ItemSpacing", typeof(double), typeof(ShufflePanel), new PropertyMetadata((object)3.0));
		x049d532cd79fb0bc = DependencyProperty.RegisterAttached("LineNumber", typeof(int), typeof(ShufflePanel), new PropertyMetadata((object)0));
	}

	public ShufflePanel()
	{
		((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)1;
	}

	private void x39121a9171627b47(RibbonGroupVariant xfcc1227758b6239a)
	{
		x28b7cf2bb4684554 = xfcc1227758b6239a;
		xc06be46be80305cc();
	}

	void IVariantAwareControl.SetAmbientVariant(RibbonGroupVariant xfcc1227758b6239a)
	{
		//ILSpy generated this explicit interface implementation from .override directive in x39121a9171627b47
		this.x39121a9171627b47(xfcc1227758b6239a);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		double num2 = (IsCondensed ? 0.0 : 7.0);
		for (int i = 0; i < (IsCondensed ? 3 : 2); i++)
		{
			double num3 = 0.0;
			foreach (UIElement item in x7645d3fac3fdba96)
			{
				UIElement val = item;
				if (x9805062da1d6685b(val) == i)
				{
					double val2 = num3;
					Size desiredSize = val.DesiredSize;
					num3 = Math.Max(val2, desiredSize.Height);
				}
			}
			double num4 = 0.0;
			foreach (UIElement item2 in x7645d3fac3fdba96)
			{
				UIElement val3 = item2;
				if (x9805062da1d6685b(val3) == i)
				{
					double num5 = num;
					if (!IsCondensed)
					{
						num5 -= 0.5;
					}
					double num6 = num4;
					double num7 = num5;
					Size desiredSize2 = val3.DesiredSize;
					double width = desiredSize2.Width;
					Size desiredSize3 = val3.DesiredSize;
					val3.Arrange(new Rect(num6, num7, width, desiredSize3.Height));
					double num8 = num4;
					Size desiredSize4 = val3.DesiredSize;
					num4 = num8 + (desiredSize4.Width + ItemSpacing);
				}
			}
			num += num3 + num2;
		}
		return finalSize;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		int num8 = default;
		int[] array = null;
		int num5 = default;
		num8 = default;
		array = null;
		num5 = default;
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Invalid comparison between Unknown and I4
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			item.Measure(availableSize);
			if ((int)item.Visibility != 1)
			{
				num++;
			}
		}
		double num2 = double.MaxValue;
		double num4 = default;
		if (!IsCondensed)
		{
			int xf3ddd9e321fb643e = -1;
			for (int i = 0; i < num - 1; i++)
			{
				x243f64cb4dee1cf3(i);
				double num3 = Math.Max(xea2e832890c34abe(0), xea2e832890c34abe(1));
				if (!(num3 < num2))
				{
					continue;
				}
				if ((uint)num <= uint.MaxValue)
				{
					num2 = num3;
					xf3ddd9e321fb643e = i;
					continue;
				}
				goto IL_0089;
			}
			if ((uint)(num - (int)(uint)num4) >= 0u)
			{
				x243f64cb4dee1cf3(xf3ddd9e321fb643e);
				goto IL_000f;
			}
			goto IL_01ad;
		}
		array = new int[2];
		num5 = 0;
		goto IL_00ae;
		IL_000f:
		if (IsCondensed)
		{
			double num6 = Math.Max(Math.Max(xea2e832890c34abe(0), xea2e832890c34abe(1)), xea2e832890c34abe(2));
			double num7 = x8c4fef372d31f587(0) + x8c4fef372d31f587(1) + x8c4fef372d31f587(2);
			return new Size(num6, num7);
		}
		goto IL_01ad;
		IL_00a1:
		num8 = default;
		if (num8 < num - 1)
		{
			xfb6dc71aa7df0274(num5, num8);
			num4 = Math.Max(Math.Max(xea2e832890c34abe(0), xea2e832890c34abe(1)), xea2e832890c34abe(2));
			goto IL_0089;
		}
		num5++;
		goto IL_00ae;
		IL_00ae:
		if (num5 >= num - 2)
		{
			xfb6dc71aa7df0274(array[0], array[1]);
			goto IL_000f;
		}
		num8 = num5 + 1;
		goto IL_00a1;
		IL_0089:
		if (num4 < num2)
		{
			num2 = num4;
			array[0] = num5;
			array[1] = num8;
		}
		num8++;
		goto IL_00a1;
		IL_01ad:
		return new Size(Math.Max(xea2e832890c34abe(0), xea2e832890c34abe(1)), x8c4fef372d31f587(0) + x8c4fef372d31f587(1) + 7.0);
	}

	private void xfb6dc71aa7df0274(int x3f06e333e324f50a, int x1b9afc94d1be9a27)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		int num = 0;
		foreach (UIElement item in x7645d3fac3fdba96)
		{
			UIElement x4bbc2c453c = item;
			if (num <= x3f06e333e324f50a)
			{
				x72f6b0c616c4ae01(x4bbc2c453c, 0);
			}
			else if (num <= x1b9afc94d1be9a27)
			{
				x72f6b0c616c4ae01(x4bbc2c453c, 1);
			}
			else
			{
				x72f6b0c616c4ae01(x4bbc2c453c, 2);
			}
			num++;
		}
	}

	private void x243f64cb4dee1cf3(int xf3ddd9e321fb643e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		int num = 0;
		foreach (UIElement item in x7645d3fac3fdba96)
		{
			UIElement x4bbc2c453c = item;
			x72f6b0c616c4ae01(x4bbc2c453c, (num > xf3ddd9e321fb643e) ? 1 : 0);
			num++;
		}
	}

	private double xea2e832890c34abe(int x311e7a92306d7199)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		int num2 = 0;
		foreach (UIElement item in x7645d3fac3fdba96)
		{
			UIElement val = item;
			if (x9805062da1d6685b(val) == x311e7a92306d7199)
			{
				double num3 = num;
				Size desiredSize = val.DesiredSize;
				num = num3 + desiredSize.Width;
				num2++;
			}
		}
		if (num2 != 0)
		{
			num += ItemSpacing * (double)(num2 - 1);
		}
		return num;
	}

	private double x8c4fef372d31f587(int x311e7a92306d7199)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		foreach (UIElement item in x7645d3fac3fdba96)
		{
			UIElement val = item;
			if (x9805062da1d6685b(val) == x311e7a92306d7199)
			{
				double val2 = num;
				Size desiredSize = val.DesiredSize;
				num = Math.Max(val2, desiredSize.Height);
			}
		}
		return num;
	}

	private void xc06be46be80305cc()
	{
		IsCondensed = (Condense == CollapseThreshold.WhenGroupIsMedium && (x28b7cf2bb4684554 == RibbonGroupVariant.Medium || x28b7cf2bb4684554 == RibbonGroupVariant.Small)) || (Condense == CollapseThreshold.WhenGroupIsSmall && x28b7cf2bb4684554 == RibbonGroupVariant.Small);
	}

	private void x72f6b0c616c4ae01(UIElement x4bbc2c453c470189, int xbcea506a33cf9111)
	{
		((DependencyObject)x4bbc2c453c470189).SetValue(x049d532cd79fb0bc, (object)xbcea506a33cf9111);
	}

	private int x9805062da1d6685b(UIElement x4bbc2c453c470189)
	{
		return (int)((DependencyObject)x4bbc2c453c470189).GetValue(x049d532cd79fb0bc);
	}

	private static void x8d4cd31f46ec0e54(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ShufflePanel shufflePanel = (ShufflePanel)(object)x800a2ad83daa6425;
		shufflePanel.x76c9d8bbd35c64ad = (int[])new x8a61dbc7c038faad().ConvertFrom(shufflePanel.CondensedChildOrder);
	}

	private static bool xb06043acf1fa9857(object xbcea506a33cf9111)
	{
		return xbcea506a33cf9111 != null;
	}

	private static void x27bb3087f1da6631(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ShufflePanel shufflePanel = (ShufflePanel)(object)x4bbc2c453c470189;
		((UIElement)shufflePanel).InvalidateMeasure();
	}

	private static void x49eafc218b36a471(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ShufflePanel shufflePanel = (ShufflePanel)(object)x800a2ad83daa6425;
		shufflePanel.xc06be46be80305cc();
	}
}
