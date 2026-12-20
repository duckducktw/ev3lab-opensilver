using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Divelements.SandRibbon;

[ContentProperty("Colors")]
public class ColorPicker : Control
{
	private class xf933a62d67a7c26a : Button
	{
		private ColorPicker xe2325f2930f1f39d;

		public xf933a62d67a7c26a(ColorPicker colorPicker)
		{
			xe2325f2930f1f39d = colorPicker;
		}

		protected override void TriggerLivePreview()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			Color color = ((SolidColorBrush)((Control)this).Background).Color;
			xcfcafcd1e90e85ff.x9834ddb0e0bd5996.xf69dc13caec6ec0f((UIElement)(object)xe2325f2930f1f39d, color);
		}
	}

	public static readonly DependencyProperty ShowGraduationsProperty;

	private Size x109baa5ba9a92823 = new Size(13.0, 13.0);

	private ColorCollection xa70c7ccd3278240f;

	private int xeea70e48563e8a32 = 5;

	private List<Button> xffd861c4fc9ace66;

	private Grid x056dda5b817ff762;

	private Grid xa57a403a6bb988ca;

	private EventHandler<ColorEventArgs> x7649a29954d5e6a5;

	private int x98a164189a127c89 => xeea70e48563e8a32;

	public ColorCollection Colors => xa70c7ccd3278240f;

	[Category("Common Properties")]
	public bool ShowGraduations
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowGraduationsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowGraduationsProperty, (object)value);
		}
	}

	public event EventHandler<ColorEventArgs> ColorPicked
	{
		add
		{
			EventHandler<ColorEventArgs> eventHandler = x7649a29954d5e6a5;
			EventHandler<ColorEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ColorEventArgs> value2 = (EventHandler<ColorEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x7649a29954d5e6a5, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<ColorEventArgs> eventHandler = x7649a29954d5e6a5;
			EventHandler<ColorEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ColorEventArgs> value2 = (EventHandler<ColorEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x7649a29954d5e6a5, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	static ColorPicker()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		ShowGraduationsProperty = DependencyProperty.Register("ShowGraduations", typeof(bool), typeof(ColorPicker), new PropertyMetadata((object)true, (PropertyChangedCallback)xfc291e734bd368d2));
	}

	public ColorPicker()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		base.DefaultStyleKey = typeof(ColorPicker);
		xa70c7ccd3278240f = new ColorCollection(this);
		xffd861c4fc9ace66 = new List<Button>();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (x056dda5b817ff762 != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)x056dda5b817ff762).Children).Clear();
		}
		if (xa57a403a6bb988ca != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)xa57a403a6bb988ca).Children).Clear();
		}
		DependencyObject templateChild = base.GetTemplateChild("StandardGrid");
		x056dda5b817ff762 = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("GraduationsGrid");
		xa57a403a6bb988ca = (Grid)(object)((templateChild2 is Grid) ? templateChild2 : null);
		x2a87a05204f8d72c();
		x4ac4fe20c6422ac0();
	}

	private void x2a87a05204f8d72c()
	{
		int i = default;
		i = default;
		if (x056dda5b817ff762 == null)
		{
			goto IL_0041;
		}
		goto IL_00e3;
		IL_00e3:
		i = default;
		if (15 != 0)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)x056dda5b817ff762).Children).Clear();
			x70eefd1967605175(x056dda5b817ff762, Colors.Count);
			if (ShowGraduations)
			{
				for (i = 0; i < Colors.Count; i++)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)x056dda5b817ff762).Children).Add((UIElement)(object)xffd861c4fc9ace66[i * (x98a164189a127c89 + 1)]);
				}
			}
			else
			{
				for (int j = 0; j < Colors.Count; j++)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)x056dda5b817ff762).Children).Add((UIElement)(object)xffd861c4fc9ace66[j]);
				}
			}
			goto IL_0041;
		}
		goto IL_004c;
		IL_0041:
		if (xa57a403a6bb988ca == null)
		{
			return;
		}
		goto IL_004c;
		IL_004c:
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)xa57a403a6bb988ca).Children).Clear();
		x70eefd1967605175(xa57a403a6bb988ca, Colors.Count);
		x70f260ed852c414b(xa57a403a6bb988ca, x98a164189a127c89);
		if (!ShowGraduations)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			if (num >= Colors.Count)
			{
				return;
			}
			int num2 = 0;
			while (num2 < x98a164189a127c89)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)xa57a403a6bb988ca).Children).Add((UIElement)(object)xffd861c4fc9ace66[num * (x98a164189a127c89 + 1) + 1 + num2]);
				num2++;
				if ((uint)(i + num2) < 0u)
				{
					goto end_IL_001d;
				}
			}
			num++;
			continue;
			end_IL_001d:
			break;
		}
		goto IL_00e3;
	}

	private void x70eefd1967605175(Grid x3040c866fac95193, int x10f4d88af727adbc)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		((PresentationFrameworkCollection<ColumnDefinition>)(object)x3040c866fac95193.ColumnDefinitions).Clear();
		for (int i = 0; i < x10f4d88af727adbc; i++)
		{
			ColumnDefinitionCollection columnDefinitions = x3040c866fac95193.ColumnDefinitions;
			ColumnDefinition val = new ColumnDefinition();
			val.Width = new GridLength(0.0, (GridUnitType)0);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions).Add(val);
		}
	}

	private void x70f260ed852c414b(Grid x3040c866fac95193, int x10f4d88af727adbc)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		((PresentationFrameworkCollection<RowDefinition>)(object)x3040c866fac95193.RowDefinitions).Clear();
		for (int i = 0; i < x10f4d88af727adbc; i++)
		{
			RowDefinitionCollection rowDefinitions = x3040c866fac95193.RowDefinitions;
			RowDefinition val = new RowDefinition();
			val.Height = new GridLength(0.0, (GridUnitType)0);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions).Add(val);
		}
	}

	protected virtual void OnColorPicked(ColorEventArgs e)
	{
		if (x7649a29954d5e6a5 != null)
		{
			x7649a29954d5e6a5(this, e);
		}
	}

	private void x23252971140ac9ba(object xe0292b9ed559da7d, ActivateEventArgs xfbf34718e704c6bc)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Button button = (Button)xe0292b9ed559da7d;
		SolidColorBrush val = (SolidColorBrush)((Control)button).Background;
		OnColorPicked(new ColorEventArgs(val.Color));
	}

	private static double x6429599b521a8553(Color x6c50a99faab7d741)
	{
		double num = (double)(int)x6c50a99faab7d741.R / 255.0;
		double num2 = (double)(int)x6c50a99faab7d741.G / 255.0;
		double num3 = (double)(int)x6c50a99faab7d741.B / 255.0;
		return 0.30000001192092896 * num + 0.5899999737739563 * num2 + 0.10999999940395355 * num3;
	}

	internal static Color x74bdc417575c0599(Color x6d9a095d183b6b50, Color x60a2487f840b534c, float x1bbdf4759107fd4a)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		double num = (double)(int)x6d9a095d183b6b50.A / 255.0;
		double num2 = (double)(int)x6d9a095d183b6b50.R / 255.0;
		double num3 = (double)(int)x6d9a095d183b6b50.G / 255.0;
		double num4 = (double)(int)x6d9a095d183b6b50.B / 255.0;
		double num5 = (double)(int)x60a2487f840b534c.A / 255.0;
		double num6 = (double)(int)x60a2487f840b534c.R / 255.0;
		double num7 = (double)(int)x60a2487f840b534c.G / 255.0;
		double num8 = (double)(int)x60a2487f840b534c.B / 255.0;
		byte b = Convert.ToByte((num + (num5 - num) * (double)x1bbdf4759107fd4a) * 255.0);
		byte b2 = Convert.ToByte((num2 + (num6 - num2) * (double)x1bbdf4759107fd4a) * 255.0);
		byte b3 = Convert.ToByte((num3 + (num7 - num3) * (double)x1bbdf4759107fd4a) * 255.0);
		byte b4 = Convert.ToByte((num4 + (num8 - num4) * (double)x1bbdf4759107fd4a) * 255.0);
		return Color.FromArgb(b, b2, b3, b4);
	}

	internal void x4ac4fe20c6422ac0()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		Color white = System.Windows.Media.Colors.White;
		Color black = System.Windows.Media.Colors.Black;
		foreach (Button item in xffd861c4fc9ace66)
		{
			item.Activate -= x23252971140ac9ba;
		}
		xffd861c4fc9ace66.Clear();
		int i = 0;
		using (IEnumerator<Color> enumerator2 = Colors.GetEnumerator())
		{
			int num2 = default;
			int k = default;
			for (; enumerator2.MoveNext(); i++)
			{
				Color current2 = enumerator2.Current;
				xffd861c4fc9ace66.Add(xd58429c596dacd51(i, current2));
				if (!ShowGraduations)
				{
					continue;
				}
				int num = 0;
				if (!(x6429599b521a8553(current2) > 0.699999988079071))
				{
					num2 = (int)Math.Floor((double)x98a164189a127c89 / 2.0);
					int num3 = (int)Math.Ceiling((double)x98a164189a127c89 / 2.0);
					for (int j = 0; j < num3; j++)
					{
						float x1bbdf4759107fd4a = (float)(j + 1) / ((float)num3 + 1f);
						xffd861c4fc9ace66.Add(x32d6fb47cdbe87ac(i, num++, x74bdc417575c0599(white, current2, x1bbdf4759107fd4a)));
					}
					k = 0;
					goto IL_0127;
				}
				int num4 = 0;
				while (num4 < x98a164189a127c89)
				{
					float num5 = (float)(num4 + 1) / ((float)x98a164189a127c89 + 1f);
					num5 *= 0.7f;
					xffd861c4fc9ace66.Add(x32d6fb47cdbe87ac(i, num++, x74bdc417575c0599(current2, black, num5)));
					num4++;
					if (-2 != 0)
					{
						continue;
					}
					goto IL_0127;
				}
				continue;
				IL_0127:
				for (; k < num2; k++)
				{
					float num6 = (float)(k + 1) / (float)num2;
					num6 *= 0.7f;
					xffd861c4fc9ace66.Add(x32d6fb47cdbe87ac(i, num++, x74bdc417575c0599(current2, black, num6)));
				}
			}
		}
		x2a87a05204f8d72c();
	}

	private Button xd58429c596dacd51(int x9d03555d151b31ec, Color x6c50a99faab7d741)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Button button = new xf933a62d67a7c26a(this);
		Rectangle val = new Rectangle();
		((Shape)val).Fill = (Brush)new SolidColorBrush(x6c50a99faab7d741);
		((ContentControl)button).Content = val;
		button.Activate += x23252971140ac9ba;
		((Control)button).Background = (Brush)new SolidColorBrush(x6c50a99faab7d741);
		((FrameworkElement)button).Width = x109baa5ba9a92823.Width;
		((FrameworkElement)button).Height = x109baa5ba9a92823.Height;
		((FrameworkElement)button).Margin = new Thickness(2.0);
		((Control)button).BorderThickness = new Thickness(1.0);
		((Control)button).BorderBrush = ((Control)this).BorderBrush;
		Grid.SetColumn((FrameworkElement)(object)button, x9d03555d151b31ec);
		return button;
	}

	private Button x32d6fb47cdbe87ac(int x9d03555d151b31ec, int xc53fe53423e29cdd, Color x6c50a99faab7d741)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		Button button = new xf933a62d67a7c26a(this);
		Rectangle val = new Rectangle();
		((Shape)val).Fill = (Brush)new SolidColorBrush(x6c50a99faab7d741);
		((ContentControl)button).Content = val;
		button.Activate += x23252971140ac9ba;
		((Control)button).Background = (Brush)new SolidColorBrush(x6c50a99faab7d741);
		((Control)button).BorderBrush = ((Control)this).BorderBrush;
		((FrameworkElement)button).Width = x109baa5ba9a92823.Width;
		((FrameworkElement)button).Height = x109baa5ba9a92823.Height;
		Grid.SetColumn((FrameworkElement)(object)button, x9d03555d151b31ec);
		Grid.SetRow((FrameworkElement)(object)button, xc53fe53423e29cdd);
		if (xc53fe53423e29cdd == 0)
		{
			((Control)button).BorderThickness = new Thickness(1.0, 1.0, 1.0, 0.0);
			((FrameworkElement)button).Margin = new Thickness(2.0, 2.0, 2.0, 0.0);
		}
		else if (xc53fe53423e29cdd < x98a164189a127c89 - 1)
		{
			((Control)button).BorderThickness = new Thickness(1.0, 0.0, 1.0, 0.0);
			((FrameworkElement)button).Margin = new Thickness(2.0, 0.0, 2.0, 0.0);
		}
		else
		{
			((Control)button).BorderThickness = new Thickness(1.0, 0.0, 1.0, 1.0);
			((FrameworkElement)button).Margin = new Thickness(2.0, 0.0, 2.0, 2.0);
		}
		return button;
	}

	private static void xfc291e734bd368d2(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ColorPicker colorPicker = (ColorPicker)(object)x800a2ad83daa6425;
		colorPicker.x4ac4fe20c6422ac0();
	}
}
