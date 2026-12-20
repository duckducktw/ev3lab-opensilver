using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.Shell.Restricted;

public class WatermarkTextBox : TextBox
{
	public static readonly DependencyProperty WatermarkTextProperty = DependencyProperty.Register("WatermarkText", typeof(string), typeof(WatermarkTextBox), new PropertyMetadata((object)null, (PropertyChangedCallback)WatermarkPropertyChangedCallback));

	public static readonly DependencyProperty WatermarkForegroundProperty = DependencyProperty.Register("WatermarkForeground", typeof(Brush), typeof(WatermarkTextBox), new PropertyMetadata((object)null, (PropertyChangedCallback)WatermarkPropertyChangedCallback));

	private TextBlock _watermark;

	public string WatermarkText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(WatermarkTextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WatermarkTextProperty, (object)value);
		}
	}

	public Brush WatermarkForeground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(WatermarkForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WatermarkForegroundProperty, (object)value);
		}
	}

	public bool IsWatermarkVisible
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (_watermark != null)
			{
				return (int)((UIElement)_watermark).Visibility == 0;
			}
			return false;
		}
	}

	private static void WatermarkPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WatermarkTextBox watermarkTextBox = (WatermarkTextBox)(object)d;
		watermarkTextBox.ShowWatermark();
	}

	public WatermarkTextBox()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(WatermarkTextBox);
		((TextBox)this).TextChanged += WatermarkTextBox_TextChanged;
	}

	private void WatermarkTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		UpdateWatermark();
	}

	private void UpdateWatermark()
	{
		if (_watermark != null)
		{
			if (((TextBox)this).Text.Length == 0)
			{
				ShowWatermark();
			}
			else
			{
				HideWatermark();
			}
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		if (_watermark == null)
		{
			_watermark = (TextBlock)base.GetTemplateChild("Watermark");
		}
		UpdateWatermark();
	}

	private void HideWatermark()
	{
		((UIElement)_watermark).Visibility = (Visibility)1;
	}

	private void ShowWatermark()
	{
		if (_watermark != null && ((TextBox)this).Text.Length == 0 && WatermarkText != null)
		{
			if (WatermarkForeground != null)
			{
				_watermark.Foreground = WatermarkForeground;
			}
			_watermark.Text = WatermarkText;
			((UIElement)_watermark).Visibility = (Visibility)0;
		}
	}

	static WatermarkTextBox()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
	}
}
