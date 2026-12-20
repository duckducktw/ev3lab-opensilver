using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Divelements.SandDock.Primitives;

public class DropShadow : ContentControl
{
	public static readonly DependencyProperty ShadowColorProperty;

	public static readonly DependencyProperty ShadowSizeProperty;

	public static readonly DependencyProperty ShadowIndentProperty;

	private Rectangle x8de0bac947d780f6;

	private Rectangle x4a9cf23fd426984a;

	private Rectangle x3848620e02df5d88;

	private Rectangle x44b536c7e056337b;

	private Rectangle xd1866893cda3d0d0;

	private Rectangle x828f49b31311b5cf;

	private Rectangle xb9d3e06ce2548fa2;

	private Rectangle x595255422039c9c8;

	public Color ShadowColor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(ShadowColorProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ShadowColorProperty, (object)value);
		}
	}

	public double ShadowSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ShadowSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShadowSizeProperty, (object)value);
		}
	}

	public double ShadowIndent
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ShadowIndentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShadowIndentProperty, (object)value);
		}
	}

	static DropShadow()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		ShadowColorProperty = DependencyProperty.Register("ShadowColor", typeof(Color), typeof(DropShadow), new PropertyMetadata((object)Color.FromArgb((byte)113, (byte)0, (byte)0, (byte)0), (PropertyChangedCallback)x54e764f1b65cb876));
		ShadowSizeProperty = DependencyProperty.Register("ShadowSize", typeof(double), typeof(DropShadow), new PropertyMetadata((object)8.0, (PropertyChangedCallback)x3b1a5281b02f4395));
		ShadowIndentProperty = DependencyProperty.Register("ShadowIndent", typeof(double), typeof(DropShadow), new PropertyMetadata((object)1.0, (PropertyChangedCallback)xf3858da99ac5bd15));
	}

	public DropShadow()
	{
		base.DefaultStyleKey = typeof(DropShadow);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("Left");
		x4a9cf23fd426984a = (Rectangle)(object)((templateChild is Rectangle) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("TopLeft");
		xd1866893cda3d0d0 = (Rectangle)(object)((templateChild2 is Rectangle) ? templateChild2 : null);
		DependencyObject templateChild3 = base.GetTemplateChild("Top");
		x8de0bac947d780f6 = (Rectangle)(object)((templateChild3 is Rectangle) ? templateChild3 : null);
		DependencyObject templateChild4 = base.GetTemplateChild("TopRight");
		x828f49b31311b5cf = (Rectangle)(object)((templateChild4 is Rectangle) ? templateChild4 : null);
		DependencyObject templateChild5 = base.GetTemplateChild("Right");
		x44b536c7e056337b = (Rectangle)(object)((templateChild5 is Rectangle) ? templateChild5 : null);
		DependencyObject templateChild6 = base.GetTemplateChild("BottomRight");
		x595255422039c9c8 = (Rectangle)(object)((templateChild6 is Rectangle) ? templateChild6 : null);
		DependencyObject templateChild7 = base.GetTemplateChild("Bottom");
		x3848620e02df5d88 = (Rectangle)(object)((templateChild7 is Rectangle) ? templateChild7 : null);
		DependencyObject templateChild8 = base.GetTemplateChild("BottomLeft");
		xb9d3e06ce2548fa2 = (Rectangle)(object)((templateChild8 is Rectangle) ? templateChild8 : null);
		x9d782da9f0fb0aa8();
		x0bd3f0875505ea21();
	}

	private void x0bd3f0875505ea21()
	{
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		double num = ShadowSize - ShadowIndent;
		if (x4a9cf23fd426984a != null)
		{
			((FrameworkElement)x4a9cf23fd426984a).Width = ShadowSize;
			((FrameworkElement)x4a9cf23fd426984a).Margin = new Thickness(0.0 - num, ShadowIndent, 0.0, ShadowIndent);
		}
		if (xd1866893cda3d0d0 == null)
		{
			goto IL_0013;
		}
		((FrameworkElement)xd1866893cda3d0d0).Width = ShadowSize;
		goto IL_0231;
		IL_0231:
		((FrameworkElement)xd1866893cda3d0d0).Height = ShadowSize;
		((FrameworkElement)xd1866893cda3d0d0).Margin = new Thickness(0.0 - num, 0.0 - num, 0.0, 0.0);
		goto IL_0013;
		IL_0013:
		if (x8de0bac947d780f6 != null)
		{
			if (3 == 0)
			{
				goto IL_0231;
			}
			((FrameworkElement)x8de0bac947d780f6).Height = ShadowSize;
			((FrameworkElement)x8de0bac947d780f6).Margin = new Thickness(ShadowIndent, 0.0 - num, ShadowIndent, 0.0);
		}
		if (x828f49b31311b5cf != null)
		{
			((FrameworkElement)x828f49b31311b5cf).Width = ShadowSize;
			((FrameworkElement)x828f49b31311b5cf).Height = ShadowSize;
			((FrameworkElement)x828f49b31311b5cf).Margin = new Thickness(0.0, 0.0 - num, 0.0 - num, 0.0);
		}
		if (x44b536c7e056337b != null)
		{
			((FrameworkElement)x44b536c7e056337b).Width = ShadowSize;
			((FrameworkElement)x44b536c7e056337b).Margin = new Thickness(0.0, ShadowIndent, 0.0 - num, ShadowIndent);
		}
		if (x595255422039c9c8 != null)
		{
			((FrameworkElement)x595255422039c9c8).Width = ShadowSize;
			((FrameworkElement)x595255422039c9c8).Height = ShadowSize;
			((FrameworkElement)x595255422039c9c8).Margin = new Thickness(0.0, 0.0, 0.0 - num, 0.0 - num);
		}
		if (x3848620e02df5d88 != null)
		{
			((FrameworkElement)x3848620e02df5d88).Height = ShadowSize;
			((FrameworkElement)x3848620e02df5d88).Margin = new Thickness(ShadowIndent, 0.0, ShadowIndent, 0.0 - num);
		}
		if (xb9d3e06ce2548fa2 != null)
		{
			((FrameworkElement)xb9d3e06ce2548fa2).Width = ShadowSize;
			((FrameworkElement)xb9d3e06ce2548fa2).Height = ShadowSize;
			((FrameworkElement)xb9d3e06ce2548fa2).Margin = new Thickness(0.0 - num, 0.0, 0.0, 0.0 - num);
		}
	}

	private void x9d782da9f0fb0aa8()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		if (x4a9cf23fd426984a != null)
		{
			((Shape)x4a9cf23fd426984a).Fill = (Brush)(object)xae2623500f42ac1b(new Point(1.0, 0.0), new Point(0.0, 0.0));
		}
		if (x44b536c7e056337b != null)
		{
			((Shape)x44b536c7e056337b).Fill = (Brush)(object)xae2623500f42ac1b(new Point(0.0, 0.0), new Point(1.0, 0.0));
		}
		if (x8de0bac947d780f6 != null)
		{
			((Shape)x8de0bac947d780f6).Fill = (Brush)(object)xae2623500f42ac1b(new Point(0.0, 1.0), new Point(0.0, 0.0));
		}
		if (x3848620e02df5d88 != null)
		{
			((Shape)x3848620e02df5d88).Fill = (Brush)(object)xae2623500f42ac1b(new Point(0.0, 0.0), new Point(0.0, 1.0));
		}
		if (xd1866893cda3d0d0 != null)
		{
			((Shape)xd1866893cda3d0d0).Fill = (Brush)(object)x34e2d86dbe6dfad7(new Point(1.0, 1.0));
		}
		if (x828f49b31311b5cf != null)
		{
			((Shape)x828f49b31311b5cf).Fill = (Brush)(object)x34e2d86dbe6dfad7(new Point(0.0, 1.0));
		}
		if (x595255422039c9c8 != null)
		{
			((Shape)x595255422039c9c8).Fill = (Brush)(object)x34e2d86dbe6dfad7(new Point(0.0, 0.0));
		}
		if (xb9d3e06ce2548fa2 != null)
		{
			((Shape)xb9d3e06ce2548fa2).Fill = (Brush)(object)x34e2d86dbe6dfad7(new Point(1.0, 0.0));
		}
	}

	private RadialGradientBrush x34e2d86dbe6dfad7(Point x9e8f25190daa42b1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		RadialGradientBrush val = new RadialGradientBrush();
		((GradientBrush)val).GradientStops = x695377c46aafca07(ShadowColor);
		val.Center = x9e8f25190daa42b1;
		val.GradientOrigin = x9e8f25190daa42b1;
		val.RadiusX = 1.0;
		val.RadiusY = 1.0;
		return val;
	}

	private LinearGradientBrush xae2623500f42ac1b(Point xcb09bd0cee4909a3, Point xa2da454aa40879d2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		LinearGradientBrush val = new LinearGradientBrush();
		((GradientBrush)val).GradientStops = x695377c46aafca07(ShadowColor);
		val.StartPoint = xcb09bd0cee4909a3;
		val.EndPoint = xa2da454aa40879d2;
		return val;
	}

	private GradientStopCollection x695377c46aafca07(Color x3c4da2980d043c95)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		GradientStopCollection val = new GradientStopCollection();
		GradientStop val2 = new GradientStop();
		val2.Color = x3c4da2980d043c95;
		val2.Offset = 0.0;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val2);
		Color color = x3c4da2980d043c95;
		color.A = (byte)(0.74336 * (double)(int)x3c4da2980d043c95.A);
		GradientStop val3 = new GradientStop();
		val3.Color = color;
		val3.Offset = 0.2;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val3);
		color.A = (byte)(0.38053 * (double)(int)x3c4da2980d043c95.A);
		GradientStop val4 = new GradientStop();
		val4.Color = color;
		val4.Offset = 0.4;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val4);
		color.A = (byte)(0.12389 * (double)(int)x3c4da2980d043c95.A);
		GradientStop val5 = new GradientStop();
		val5.Color = color;
		val5.Offset = 0.6;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val5);
		color.A = (byte)(0.02654 * (double)(int)x3c4da2980d043c95.A);
		GradientStop val6 = new GradientStop();
		val6.Color = color;
		val6.Offset = 0.8;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val6);
		color.A = 0;
		GradientStop val7 = new GradientStop();
		val7.Color = color;
		val7.Offset = 1.0;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val7);
		return val;
	}

	private static void x54e764f1b65cb876(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		DropShadow dropShadow = (DropShadow)(object)x4bbc2c453c470189;
		dropShadow.x9d782da9f0fb0aa8();
	}

	private static void x3b1a5281b02f4395(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		DropShadow dropShadow = (DropShadow)(object)x4bbc2c453c470189;
		dropShadow.x0bd3f0875505ea21();
	}

	private static void xf3858da99ac5bd15(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		DropShadow dropShadow = (DropShadow)(object)x4bbc2c453c470189;
		dropShadow.x0bd3f0875505ea21();
	}
}
