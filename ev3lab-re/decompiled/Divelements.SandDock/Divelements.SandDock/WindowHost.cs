using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Browser;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Divelements.Licensing;
using Divelements.SandDock.Properties;
using Divelements.Util;

namespace Divelements.SandDock;

public class WindowHost : Panel
{
	private class x7c596d2b86e1626a
	{
		public Rectangle xe8ac30b349d0047d;

		public Window x2370723dc8f1aec9;

		public IEnumerable<Window> xbc429784138401e9;
	}

	public static readonly DependencyProperty XProperty;

	public static readonly DependencyProperty YProperty;

	public static readonly DependencyProperty ModalBlackoutBrushProperty;

	public static readonly DependencyProperty RestoredSizeProperty;

	public static readonly DependencyProperty MinimizedPositionProperty;

	internal static WindowHost x830068c534b5c431;

	private Stack<x7c596d2b86e1626a> xf7fb675276e0bc37;

	private IEnumerable<Control> x26d5ffd4e7b6ac36;

	private bool x3b3ca57b246d4f14 = true;

	private Point xad6476ebeb4ae857 = new Point(0.0, 0.0);

	private Point xd69bc979dc89a91c = x6e9aee45db0cd219;

	private int x53a1bdf9bddb837c;

	private TextBlock xf585dd9abe5feca3;

	private static Point x6e9aee45db0cd219;

	[CompilerGenerated]
	private static Func<Window, DateTime> xcb5110745db8648f;

	[DefaultValue(true)]
	public bool AnimateWindows
	{
		get
		{
			return x3b3ca57b246d4f14;
		}
		set
		{
			x3b3ca57b246d4f14 = value;
		}
	}

	public static WindowHost Default
	{
		get
		{
			if (x830068c534b5c431 == null)
			{
				x431aa01b770fc44b();
			}
			return x830068c534b5c431;
		}
	}

	public IEnumerable<Control> ModalDisableElements
	{
		get
		{
			return x26d5ffd4e7b6ac36;
		}
		set
		{
			x26d5ffd4e7b6ac36 = value;
		}
	}

	public Brush ModalBlackoutBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(ModalBlackoutBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ModalBlackoutBrushProperty, (object)value);
		}
	}

	static WindowHost()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected Obj, but got Unknown
		x6e9aee45db0cd219 = new Point(double.PositiveInfinity, double.PositiveInfinity);
		XProperty = DependencyProperty.RegisterAttached("X", typeof(double), typeof(WindowHost), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)x27eadecf5c5237a9));
		YProperty = DependencyProperty.RegisterAttached("Y", typeof(double), typeof(WindowHost), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)x27eadecf5c5237a9));
		ModalBlackoutBrushProperty = DependencyProperty.Register("ModalBlackoutBrush", typeof(Brush), typeof(WindowHost), new PropertyMetadata((object)new SolidColorBrush(Color.FromArgb((byte)50, (byte)0, (byte)0, (byte)0))));
		RestoredSizeProperty = DependencyProperty.RegisterAttached("RestoredSize", typeof(Size), typeof(WindowHost), new PropertyMetadata((object)Size.Empty, (PropertyChangedCallback)xd753e19083bd0306));
		MinimizedPositionProperty = DependencyProperty.RegisterAttached("MinimizedPosition", typeof(Point), typeof(WindowHost), new PropertyMetadata((object)x6e9aee45db0cd219, (PropertyChangedCallback)x50609a0a5e8a000e));
	}

	public WindowHost()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		xf7fb675276e0bc37 = new Stack<x7c596d2b86e1626a>();
		x98ea55e2728ade45();
	}

	private void x98ea55e2728ade45()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		if (!x82d9ac98ca71b857.x08d5ab2a795e82ff)
		{
			if (xf585dd9abe5feca3 == null)
			{
				xf585dd9abe5feca3 = new TextBlock();
			}
			Canvas.SetZIndex((UIElement)(object)xf585dd9abe5feca3, 99999);
			xf585dd9abe5feca3.Foreground = (Brush)new SolidColorBrush(Color.FromArgb((byte)30, (byte)0, (byte)0, (byte)0));
			xf585dd9abe5feca3.FontSize = 16.0;
			((FrameworkElement)xf585dd9abe5feca3).HorizontalAlignment = (HorizontalAlignment)2;
			((FrameworkElement)xf585dd9abe5feca3).VerticalAlignment = (VerticalAlignment)2;
			((UIElement)xf585dd9abe5feca3).IsHitTestVisible = false;
			xf585dd9abe5feca3.Padding = new Thickness(10.0);
			((UIElement)xf585dd9abe5feca3).Visibility = (Visibility)0;
			((FrameworkElement)xf585dd9abe5feca3).Width = double.NaN;
			((FrameworkElement)xf585dd9abe5feca3).Height = double.NaN;
			if (HtmlPage.IsEnabled && HtmlPage.Document.DocumentUri.Host.ToLower().IndexOf("divelements") != -1)
			{
				xf585dd9abe5feca3.Text = "demo";
			}
			else
			{
				xf585dd9abe5feca3.Text = "unregistered";
			}
			if (!((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Contains((UIElement)(object)xf585dd9abe5feca3))
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)xf585dd9abe5feca3);
			}
		}
	}

	internal Rectangle xe1532e6fcaa0d4cf()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		Rectangle val = new Rectangle();
		Binding val2 = new Binding();
		val2.Source = this;
		val2.Path = new PropertyPath("ModalBlackoutBrush", new object[0]);
		((FrameworkElement)val).SetBinding(Shape.FillProperty, val2);
		Storyboard val3 = new Storyboard();
		DoubleAnimation val4 = new DoubleAnimation();
		val4.From = 0.1;
		val4.To = 1.0;
		((Timeline)val4).Duration = new Duration(TimeSpan.FromMilliseconds(300.0));
		Storyboard.SetTarget((Timeline)(object)val4, (DependencyObject)(object)val);
		Storyboard.SetTargetProperty((Timeline)(object)val4, new PropertyPath(UIElement.OpacityProperty));
		((PresentationFrameworkCollection<Timeline>)(object)val3.Children).Add((Timeline)(object)val4);
		val3.Begin();
		return val;
	}

	public void BringToFront(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		Canvas.SetZIndex(element, ++x53a1bdf9bddb837c);
		((UIElement)this).UpdateLayout();
		if (x53a1bdf9bddb837c % 50 == 0)
		{
			x98ea55e2728ade45();
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Size val = new Size(double.PositiveInfinity, double.PositiveInfinity);
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if (item is Window window)
			{
				if (window.WindowState == WindowState.Maximized)
				{
					((UIElement)window).Measure(availableSize);
				}
				else
				{
					((UIElement)window).Measure(val);
				}
			}
			else
			{
				item.Measure(val);
			}
		}
		return base.MeasureOverride(availableSize);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if (item is Window x76b3d9d2638e5ecd)
			{
				x5b92362be97aac4a(x76b3d9d2638e5ecd, finalSize);
			}
			else
			{
				item.Arrange(new Rect(0.0, 0.0, finalSize.Width, finalSize.Height));
			}
		}
		return finalSize;
	}

	private void x5b92362be97aac4a(Window x76b3d9d2638e5ecd, Size x559038a612e67522)
	{
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		WindowState windowState = x76b3d9d2638e5ecd.WindowState;
		bool flag = default;
		do
		{
			switch (windowState)
			{
			case WindowState.Minimized:
				break;
			default:
				return;
			case WindowState.Maximized:
				((UIElement)x76b3d9d2638e5ecd).Arrange(new Rect(0.0, 0.0, x559038a612e67522.Width, x559038a612e67522.Height));
				return;
			case WindowState.Restored:
			{
				Size restoredSize = GetRestoredSize(x76b3d9d2638e5ecd);
				if (restoredSize.IsEmpty && x76b3d9d2638e5ecd.InitialPosition != InitialWindowPosition.CenterCanvas)
				{
					SetRestoredSize(x76b3d9d2638e5ecd, new Size(Math.Max(0.0, x559038a612e67522.Width * 0.7), Math.Max(0.0, x559038a612e67522.Height * 0.7)));
					((UIElement)x76b3d9d2638e5ecd).Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				}
				if (double.IsNaN(GetX((UIElement)(object)x76b3d9d2638e5ecd)) || double.IsNaN(GetY((UIElement)(object)x76b3d9d2638e5ecd)))
				{
					if (x76b3d9d2638e5ecd.InitialPosition == InitialWindowPosition.CenterCanvas)
					{
						xed3dc8b955c4a245((UIElement)(object)x76b3d9d2638e5ecd, new Rect(0.0, 0.0, x559038a612e67522.Width, x559038a612e67522.Height));
					}
					else if (x76b3d9d2638e5ecd.InitialPosition == InitialWindowPosition.CenterParent && x76b3d9d2638e5ecd.ParentWindow != null && ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Contains((UIElement)(object)x76b3d9d2638e5ecd.ParentWindow))
					{
						GeneralTransform val = ((UIElement)x76b3d9d2638e5ecd.ParentWindow).TransformToVisual((UIElement)(object)this);
						Point val2 = val.Transform(new Point(0.0, 0.0));
						xed3dc8b955c4a245((UIElement)(object)x76b3d9d2638e5ecd, new Rect(val2.X, val2.Y, ((FrameworkElement)x76b3d9d2638e5ecd.ParentWindow).ActualWidth, ((FrameworkElement)x76b3d9d2638e5ecd.ParentWindow).ActualHeight));
						if (8 == 0)
						{
						}
					}
					else
					{
						xf4c87af5b4426a9b((UIElement)(object)x76b3d9d2638e5ecd, x559038a612e67522, ref xad6476ebeb4ae857);
					}
				}
				else
				{
					x41203dedf272d874((UIElement)(object)x76b3d9d2638e5ecd, x559038a612e67522);
				}
				return;
			}
			}
			x3bdf415ae1a703c4(x76b3d9d2638e5ecd, x559038a612e67522);
		}
		while ((flag ? 1u : 0u) < (false ? 1u : 0u));
	}

	private void x3bdf415ae1a703c4(Window x76b3d9d2638e5ecd, Size x559038a612e67522)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (GetMinimizedPosition(x76b3d9d2638e5ecd) == x6e9aee45db0cd219)
		{
			if (xd69bc979dc89a91c == x6e9aee45db0cd219)
			{
				double height = x559038a612e67522.Height;
				Size desiredSize = ((UIElement)x76b3d9d2638e5ecd).DesiredSize;
				xd69bc979dc89a91c = new Point(0.0, height - desiredSize.Height);
			}
			double x = xd69bc979dc89a91c.X;
			Size desiredSize2 = ((UIElement)x76b3d9d2638e5ecd).DesiredSize;
			if (x + desiredSize2.Width > x559038a612e67522.Width)
			{
				xd69bc979dc89a91c.X = 0.0;
				ref Point reference = ref xd69bc979dc89a91c;
				double y = reference.Y;
				Size desiredSize3 = ((UIElement)x76b3d9d2638e5ecd).DesiredSize;
				reference.Y = y - desiredSize3.Height;
				if (xd69bc979dc89a91c.Y < 0.0)
				{
					ref Point reference2 = ref xd69bc979dc89a91c;
					double height2 = x559038a612e67522.Height;
					Size desiredSize4 = ((UIElement)x76b3d9d2638e5ecd).DesiredSize;
					reference2.Y = height2 - desiredSize4.Height;
				}
			}
			SetMinimizedPosition(x76b3d9d2638e5ecd, xd69bc979dc89a91c);
			ref Point reference3 = ref xd69bc979dc89a91c;
			double x2 = reference3.X;
			Size desiredSize5 = ((UIElement)x76b3d9d2638e5ecd).DesiredSize;
			reference3.X = x2 + desiredSize5.Width;
		}
		Point minimizedPosition = GetMinimizedPosition(x76b3d9d2638e5ecd);
		minimizedPosition.X = Math.Min(minimizedPosition.X, x559038a612e67522.Width - 12.0);
		double x3 = minimizedPosition.X;
		Size desiredSize6 = ((UIElement)x76b3d9d2638e5ecd).DesiredSize;
		minimizedPosition.X = Math.Max(x3, 12.0 - desiredSize6.Width);
		double y2 = minimizedPosition.Y;
		double height3 = x559038a612e67522.Height;
		Size desiredSize7 = ((UIElement)x76b3d9d2638e5ecd).DesiredSize;
		minimizedPosition.Y = Math.Min(y2, height3 - desiredSize7.Height);
		minimizedPosition.Y = Math.Max(minimizedPosition.Y, -10.0);
		((UIElement)x76b3d9d2638e5ecd).Arrange(new Rect(minimizedPosition, ((UIElement)x76b3d9d2638e5ecd).DesiredSize));
	}

	private void xf4c87af5b4426a9b(UIElement xde860fba55c41d76, Size x559038a612e67522, ref Point xad6476ebeb4ae857)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		double x = xad6476ebeb4ae857.X;
		Size desiredSize = xde860fba55c41d76.DesiredSize;
		if (!(x + desiredSize.Width > x559038a612e67522.Width))
		{
			double y = xad6476ebeb4ae857.Y;
			Size desiredSize2 = xde860fba55c41d76.DesiredSize;
			if (!(y + desiredSize2.Height > x559038a612e67522.Height))
			{
				goto IL_0059;
			}
		}
		xad6476ebeb4ae857 = new Point(0.0, 0.0);
		goto IL_0059;
		IL_0059:
		SetX(xde860fba55c41d76, xad6476ebeb4ae857.X);
		SetY(xde860fba55c41d76, xad6476ebeb4ae857.Y);
		xde860fba55c41d76.Arrange(new Rect(xad6476ebeb4ae857, xde860fba55c41d76.DesiredSize));
		xad6476ebeb4ae857.X += 28.0;
		xad6476ebeb4ae857.Y += 28.0;
	}

	private void xed3dc8b955c4a245(UIElement xde860fba55c41d76, Rect xefa4262da9bfb09c)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		double num = xefa4262da9bfb09c.X + xefa4262da9bfb09c.Width / 2.0;
		Size desiredSize = xde860fba55c41d76.DesiredSize;
		double num2 = num - desiredSize.Width / 2.0;
		double num3 = xefa4262da9bfb09c.Y + xefa4262da9bfb09c.Height / 2.0;
		Size desiredSize2 = xde860fba55c41d76.DesiredSize;
		double num4 = num3 - desiredSize2.Height / 2.0;
		Size desiredSize3 = xde860fba55c41d76.DesiredSize;
		double width = desiredSize3.Width;
		Size desiredSize4 = xde860fba55c41d76.DesiredSize;
		xde860fba55c41d76.Arrange(new Rect(num2, num4, width, desiredSize4.Height));
	}

	private void x41203dedf272d874(UIElement xde860fba55c41d76, Size x559038a612e67522)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		double num = GetX(xde860fba55c41d76);
		if (double.IsNaN(num))
		{
			num = 0.0;
		}
		num = Math.Min(num, x559038a612e67522.Width - 12.0);
		double val = num;
		Size desiredSize = xde860fba55c41d76.DesiredSize;
		num = Math.Max(val, 12.0 - desiredSize.Width);
		double num2 = GetY(xde860fba55c41d76);
		if (double.IsNaN(num2))
		{
			num2 = 0.0;
		}
		num2 = Math.Min(num2, x559038a612e67522.Height - 12.0);
		num2 = Math.Max(num2, -10.0);
		double num3 = num;
		double num4 = num2;
		Size desiredSize2 = xde860fba55c41d76.DesiredSize;
		double width = desiredSize2.Width;
		Size desiredSize3 = xde860fba55c41d76.DesiredSize;
		xde860fba55c41d76.Arrange(new Rect(num3, num4, width, desiredSize3.Height));
	}

	private IEnumerable<Window> x6107ca061a34ace0()
	{
		List<Window> list = new List<Window>();
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if (item is Window { IsOpen: not false } window)
			{
				list.Add(window);
			}
		}
		return list;
	}

	private static void x431aa01b770fc44b()
	{
		Grid val = xa4ad26c01345312a.xcb272c1fc1afcab6();
		if (val != null)
		{
			List<Control> list = new List<Control>();
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children)
			{
				Control val2 = (Control)(object)((item is Control) ? item : null);
				if (val2 != null)
				{
					list.Add(val2);
				}
			}
			x830068c534b5c431 = new WindowHost();
			x830068c534b5c431.ModalDisableElements = list;
			xa4ad26c01345312a.xd882b4e118d5eb7d((FrameworkElement)(object)x830068c534b5c431, 5);
			return;
		}
		throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionDefaultWindowHost);
	}

	public static Size GetRestoredSize(Window element)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (Size)((DependencyObject)element).GetValue(RestoredSizeProperty);
	}

	public static void SetRestoredSize(Window element, Size value)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(RestoredSizeProperty, (object)value);
	}

	private static void xd753e19083bd0306(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		if (x4bbc2c453c470189 is Window window)
		{
			window.x68223efdffcb6c90();
		}
	}

	public static Point GetMinimizedPosition(Window element)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (Point)((DependencyObject)element).GetValue(MinimizedPositionProperty);
	}

	public static void SetMinimizedPosition(Window element, Point value)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(MinimizedPositionProperty, (object)value);
	}

	private static void x50609a0a5e8a000e(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		if (x4bbc2c453c470189 is Window { WindowState: WindowState.Minimized } window && VisualTreeHelper.GetParent((DependencyObject)(object)window) is WindowHost windowHost)
		{
			((UIElement)windowHost).InvalidateArrange();
		}
	}

	public static double GetX(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (double)((DependencyObject)element).GetValue(XProperty);
	}

	public static void SetX(UIElement element, double value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(XProperty, (object)value);
	}

	private static void x27eadecf5c5237a9(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		FrameworkElement val = (FrameworkElement)(object)((x4bbc2c453c470189 is FrameworkElement) ? x4bbc2c453c470189 : null);
		if (val != null)
		{
			DependencyObject parent = val.Parent;
			Panel val2 = (Panel)(object)((parent is Panel) ? parent : null);
			if (val2 != null)
			{
				((UIElement)val2).InvalidateArrange();
			}
		}
		if (x4bbc2c453c470189 is Window window)
		{
			window.OnLocationChanged();
		}
	}

	public static double GetY(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (double)((DependencyObject)element).GetValue(YProperty);
	}

	public static void SetY(UIElement element, double value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(YProperty, (object)value);
	}

	internal void xc802d697ccf6fe7f(Window x76b3d9d2638e5ecd)
	{
		if (VisualTreeHelper.GetParent((DependencyObject)(object)x76b3d9d2638e5ecd) != null)
		{
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionAlreadyParented);
		}
		x7c596d2b86e1626a x7c596d2b86e1626a2 = new x7c596d2b86e1626a();
		x7c596d2b86e1626a2.xe8ac30b349d0047d = xe1532e6fcaa0d4cf();
		x7c596d2b86e1626a2.x2370723dc8f1aec9 = x76b3d9d2638e5ecd;
		x7c596d2b86e1626a2.xbc429784138401e9 = x6107ca061a34ace0();
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x7c596d2b86e1626a2.xe8ac30b349d0047d);
		BringToFront((UIElement)(object)x7c596d2b86e1626a2.xe8ac30b349d0047d);
		xf7fb675276e0bc37.Push(x7c596d2b86e1626a2);
		x76b3d9d2638e5ecd.IsModal = true;
	}

	internal void x5a2dd6235b274862(Window x76b3d9d2638e5ecd)
	{
		x7c596d2b86e1626a x7c596d2b86e1626a2 = xf7fb675276e0bc37.Peek();
		foreach (Window item in x7c596d2b86e1626a2.xbc429784138401e9)
		{
			((Control)item).IsEnabled = false;
		}
		if (xf7fb675276e0bc37.Count != 0 || ModalDisableElements == null)
		{
			return;
		}
		foreach (Control modalDisableElement in ModalDisableElements)
		{
			modalDisableElement.IsEnabled = false;
		}
	}

	internal void x28d177ae642a4e30()
	{
		x7c596d2b86e1626a x7c596d2b86e1626a2 = xf7fb675276e0bc37.Pop();
		x7c596d2b86e1626a2.x2370723dc8f1aec9.IsModal = false;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)x7c596d2b86e1626a2.xe8ac30b349d0047d);
		foreach (Window item in x7c596d2b86e1626a2.xbc429784138401e9)
		{
			((Control)item).IsEnabled = true;
		}
		if (xf7fb675276e0bc37.Count != 0 || ModalDisableElements == null)
		{
			return;
		}
		foreach (Control modalDisableElement in ModalDisableElements)
		{
			modalDisableElement.IsEnabled = true;
		}
	}

	internal void x87de34a82125ae04(Window x76b3d9d2638e5ecd)
	{
		if (x76b3d9d2638e5ecd.IsModal && xf7fb675276e0bc37.Peek().x2370723dc8f1aec9 != x76b3d9d2638e5ecd)
		{
			throw new InvalidOperationException(Divelements.SandDock.Properties.Resources.ExceptionModalContext);
		}
	}

	internal Window xc8501cdbcd13208c(Window xdb3b6d6a2bf30132)
	{
		IOrderedEnumerable<Window> orderedEnumerable = from x9d007d79b26e5331 in x6107ca061a34ace0()
			where x9d007d79b26e5331 != xdb3b6d6a2bf30132
			orderby x9d007d79b26e5331.xfc9137b6a9651dc4 descending
			select x9d007d79b26e5331;
		using (IEnumerator<Window> enumerator = orderedEnumerable.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return null;
	}

	[CompilerGenerated]
	private static DateTime x30d44a4f59695ddc(Window x9d007d79b26e5331)
	{
		return x9d007d79b26e5331.xfc9137b6a9651dc4;
	}
}
