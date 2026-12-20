using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

public class Gallery : ItemsControl, x4288293a2fd66d27
{
	public static readonly DependencyProperty ViewportWidthProperty;

	public static readonly DependencyProperty ViewportHeightProperty;

	public static readonly DependencyProperty ItemWidthProperty;

	public static readonly DependencyProperty ItemHeightProperty;

	public static readonly DependencyProperty MinimumViewportWidthProperty;

	public static readonly DependencyProperty MinimumViewportHeightProperty;

	public static readonly DependencyProperty MaximumViewportWidthProperty;

	public static readonly DependencyProperty MaximumViewportHeightProperty;

	private Primitives.WrapPanel xd445dd981e346f78;

	private Primitives.WrapPanel x1752379040242db6
	{
		get
		{
			return xd445dd981e346f78;
		}
		set
		{
			if (value != xd445dd981e346f78)
			{
				xd445dd981e346f78 = value;
				x974044d74eb6d973();
			}
		}
	}

	[Category("User Resizing")]
	public double MinimumViewportWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MinimumViewportWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinimumViewportWidthProperty, (object)value);
		}
	}

	[Category("User Resizing")]
	public double MinimumViewportHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MinimumViewportHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinimumViewportHeightProperty, (object)value);
		}
	}

	[Category("User Resizing")]
	public double MaximumViewportWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MaximumViewportWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MaximumViewportWidthProperty, (object)value);
		}
	}

	[Category("User Resizing")]
	public double MaximumViewportHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MaximumViewportHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MaximumViewportHeightProperty, (object)value);
		}
	}

	[Category("Common Properties")]
	public double ItemWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ItemWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemWidthProperty, (object)value);
		}
	}

	[Category("Common Properties")]
	public double ItemHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ItemHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemHeightProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double ViewportWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ViewportWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ViewportWidthProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double ViewportHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ViewportHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ViewportHeightProperty, (object)value);
		}
	}

	static Gallery()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected Obj, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected Obj, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected Obj, but got Unknown
		ViewportWidthProperty = DependencyProperty.Register("ViewportWidth", typeof(double), typeof(Gallery), new PropertyMetadata((object)173.0));
		ViewportHeightProperty = DependencyProperty.Register("ViewportHeight", typeof(double), typeof(Gallery), new PropertyMetadata((object)200.0));
		ItemWidthProperty = DependencyProperty.Register("ItemWidth", typeof(double), typeof(Gallery), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)xaa6049ca29ebd990));
		ItemHeightProperty = DependencyProperty.Register("ItemHeight", typeof(double), typeof(Gallery), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)xaa6049ca29ebd990));
		MinimumViewportWidthProperty = DependencyProperty.Register("MinimumViewportWidth", typeof(double), typeof(Gallery), new PropertyMetadata((object)150.0, (PropertyChangedCallback)x0c565607369051e0));
		MinimumViewportHeightProperty = DependencyProperty.Register("MinimumViewportHeight", typeof(double), typeof(Gallery), new PropertyMetadata((object)20.0, (PropertyChangedCallback)x0c565607369051e0));
		MaximumViewportWidthProperty = DependencyProperty.Register("MaximumViewportWidth", typeof(double), typeof(Gallery), new PropertyMetadata((object)double.MaxValue, (PropertyChangedCallback)x0c565607369051e0));
		MaximumViewportHeightProperty = DependencyProperty.Register("MaximumViewportHeight", typeof(double), typeof(Gallery), new PropertyMetadata((object)double.MaxValue, (PropertyChangedCallback)x0c565607369051e0));
	}

	public Gallery()
	{
		base.DefaultStyleKey = typeof(Gallery);
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is GalleryButton;
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return (DependencyObject)(object)new GalleryButton();
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		base.PrepareContainerForItemOverride(element, item);
	}

	private void x974044d74eb6d973()
	{
		if (x1752379040242db6 != null)
		{
			x1752379040242db6.ItemWidth = ItemWidth;
			x1752379040242db6.ItemHeight = ItemHeight;
		}
	}

	private void x67c5ecb48a0af3ba(Primitives.WrapPanel xec1f499ce754ba2c)
	{
		x1752379040242db6 = xec1f499ce754ba2c;
	}

	void x4288293a2fd66d27.xa80341a2608d500e(Primitives.WrapPanel xec1f499ce754ba2c)
	{
		//ILSpy generated this explicit interface implementation from .override directive in x67c5ecb48a0af3ba
		this.x67c5ecb48a0af3ba(xec1f499ce754ba2c);
	}

	private static void x0c565607369051e0(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Gallery gallery = (Gallery)(object)x4bbc2c453c470189;
		gallery.ViewportWidth = Math.Max(Math.Min(gallery.ViewportWidth, gallery.MaximumViewportWidth), gallery.MinimumViewportWidth);
		gallery.ViewportHeight = Math.Max(Math.Min(gallery.ViewportHeight, gallery.MaximumViewportHeight), gallery.MinimumViewportHeight);
	}

	private static void xaa6049ca29ebd990(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		Gallery gallery = (Gallery)(object)x4bbc2c453c470189;
		gallery.x974044d74eb6d973();
	}
}
