using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

[TemplateVisualState(GroupName = "ContentState", Name = "TextDescriptionImage")]
[TemplateVisualState(GroupName = "ContentState", Name = "Text")]
[TemplateVisualState(GroupName = "ContentState", Name = "TextDescription")]
public class ScreenTip : ToolTip
{
	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty DescriptionProperty;

	public static readonly DependencyProperty ImageProperty;

	private UIElement x11d58b056c032b03;

	internal UIElement x42f4c234c9358072
	{
		get
		{
			return x11d58b056c032b03;
		}
		set
		{
			x11d58b056c032b03 = value;
		}
	}

	public string Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TextProperty, (object)value);
		}
	}

	public string Description
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(DescriptionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DescriptionProperty, (object)value);
		}
	}

	public ImageSource Image
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageProperty, (object)value);
		}
	}

	static ScreenTip()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		TextProperty = DependencyProperty.RegisterAttached("Text", typeof(string), typeof(ScreenTip), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)x079837c35040bd58));
		DescriptionProperty = DependencyProperty.RegisterAttached("Description", typeof(string), typeof(ScreenTip), new PropertyMetadata((object)null, (PropertyChangedCallback)x079837c35040bd58));
		ImageProperty = DependencyProperty.RegisterAttached("Image", typeof(ImageSource), typeof(ScreenTip), new PropertyMetadata((object)null, (PropertyChangedCallback)x079837c35040bd58));
	}

	public ScreenTip()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(ScreenTip);
		((UIElement)this).Opacity = 0.0;
		((ToolTip)this).Opened += xfdcc32331dbee790;
		((ToolTip)this).Closed += x4672575714f62379;
	}

	private void x4672575714f62379(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		((UIElement)this).Opacity = 0.0;
	}

	private void xfdcc32331dbee790(object xe0292b9ed559da7d, RoutedEventArgs xfbf34718e704c6bc)
	{
		if (x42f4c234c9358072 != null)
		{
			DependencyObject parent = ((FrameworkElement)this).Parent;
			Popup val = (Popup)(object)((parent is Popup) ? parent : null);
			if (val != null && x2277f71fc0c0fdb9(x42f4c234c9358072, typeof(RibbonGroupChrome)) is RibbonGroupChrome xf11c55756cc48f9b)
			{
				xa264dcb7aec1b728(val, xf11c55756cc48f9b);
			}
		}
		((UIElement)this).Opacity = 1.0;
	}

	private void xa264dcb7aec1b728(Popup xd70b090e3181abff, RibbonGroupChrome xf11c55756cc48f9b)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Point val = x42f4c234c9358072.TransformToVisual(Application.Current.RootVisual).Transform(new Point(0.0, 0.0));
			double num = val.X;
			double num2 = num;
			Size renderSize = ((UIElement)this).RenderSize;
			double num3 = num2 + renderSize.Width;
			Size renderSize2 = Application.Current.RootVisual.RenderSize;
			if (num3 > renderSize2.Width)
			{
				Size renderSize3 = Application.Current.RootVisual.RenderSize;
				double width = renderSize3.Width;
				Size renderSize4 = ((UIElement)this).RenderSize;
				num = width - renderSize4.Width;
			}
			GeneralTransform val2 = ((UIElement)xf11c55756cc48f9b).TransformToVisual(Application.Current.RootVisual);
			Size renderSize5 = ((UIElement)xf11c55756cc48f9b).RenderSize;
			Point val3 = val2.Transform(new Point(0.0, renderSize5.Height));
			double verticalOffset = val3.Y + 4.0;
			xd70b090e3181abff.HorizontalOffset = num;
			xd70b090e3181abff.VerticalOffset = verticalOffset;
		}
		catch (ArgumentException)
		{
		}
	}

	private UIElement x2277f71fc0c0fdb9(UIElement xbd6c57990a2e9312, Type xd080fb3c547ae2bf)
	{
		UIElement val = xbd6c57990a2e9312;
		while (val != null)
		{
			if (xd080fb3c547ae2bf.IsAssignableFrom(((object)val).GetType()))
			{
				return val;
			}
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)val);
			val = (UIElement)(object)((parent is UIElement) ? parent : null);
		}
		return null;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		xd7de9312f3975dbb();
	}

	private void xd7de9312f3975dbb()
	{
		if (Image != null)
		{
			VisualStateManager.GoToState((Control)(object)this, "TextDescriptionImage", false);
		}
		else if (!string.IsNullOrEmpty(Description))
		{
			VisualStateManager.GoToState((Control)(object)this, "TextDescription", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Text", false);
		}
	}

	private static void x927dddb373c51588(UIElement x4bbc2c453c470189)
	{
		if (GetText(x4bbc2c453c470189) != null && GetText(x4bbc2c453c470189).Length != 0)
		{
			ScreenTip screenTip = new ScreenTip();
			screenTip.x42f4c234c9358072 = x4bbc2c453c470189;
			screenTip.Text = GetText(x4bbc2c453c470189);
			screenTip.Description = GetDescription(x4bbc2c453c470189);
			screenTip.Image = GetImage(x4bbc2c453c470189);
			ToolTipService.SetToolTip((DependencyObject)(object)x4bbc2c453c470189, (object)screenTip);
		}
		else
		{
			ToolTipService.SetToolTip((DependencyObject)(object)x4bbc2c453c470189, (object)null);
		}
	}

	public static void SetText(UIElement element, string value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(TextProperty, (object)value);
	}

	[Category("Common Properties")]
	public static string GetText(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (string)((DependencyObject)element).GetValue(TextProperty);
	}

	public static void SetDescription(UIElement element, string value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(DescriptionProperty, (object)value);
	}

	[Category("Common Properties")]
	public static string GetDescription(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (string)((DependencyObject)element).GetValue(DescriptionProperty);
	}

	public static void SetImage(UIElement element, ImageSource value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(ImageProperty, (object)value);
	}

	[Category("Common Properties")]
	public static ImageSource GetImage(UIElement element)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (ImageSource)((DependencyObject)element).GetValue(ImageProperty);
	}

	private static void x079837c35040bd58(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		if (x4bbc2c453c470189 is ScreenTip screenTip)
		{
			screenTip.xd7de9312f3975dbb();
			return;
		}
		UIElement val = (UIElement)(object)((x4bbc2c453c470189 is UIElement) ? x4bbc2c453c470189 : null);
		if (val != null)
		{
			x927dddb373c51588(val);
		}
	}
}
