using System.Windows;
using System.Windows.Controls;
using System.Windows.Interactivity;
using System.Windows.Media;

namespace NationalInstruments.X3.Base.View;

public class WatermarkBehavior : Behavior<TextBox>
{
	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(WatermarkBehavior), new PropertyMetadata((object)null, (PropertyChangedCallback)WatermarkPropertyChangedCallback));

	public static readonly DependencyProperty ForegroundProperty = DependencyProperty.Register("Foreground", typeof(Brush), typeof(WatermarkBehavior), new PropertyMetadata((object)null, (PropertyChangedCallback)WatermarkPropertyChangedCallback));

	private bool _isWatermarkVisible;

	private Brush _textBoxOriginalForeground;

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

	public Brush Foreground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(ForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ForegroundProperty, (object)value);
		}
	}

	public bool IsWatermarkVisible => _isWatermarkVisible;

	protected override void OnAttached()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		_textBoxOriginalForeground = ((Control)AssociatedObject).Foreground;
		base.OnAttached();
		ShowWatermark();
		((UIElement)AssociatedObject).GotFocus += GotFocus;
		((UIElement)AssociatedObject).LostFocus += LostFocus;
	}

	protected override void OnDetaching()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		base.OnDetaching();
		((UIElement)AssociatedObject).GotFocus -= GotFocus;
		((UIElement)AssociatedObject).LostFocus -= LostFocus;
	}

	private void LostFocus(object sender, RoutedEventArgs e)
	{
		ShowWatermark();
	}

	private void GotFocus(object sender, RoutedEventArgs e)
	{
		HideWatermark();
	}

	private void HideWatermark()
	{
		if (_isWatermarkVisible)
		{
			((Control)AssociatedObject).Foreground = _textBoxOriginalForeground;
			AssociatedObject.Text = "";
			_isWatermarkVisible = false;
		}
	}

	private static void WatermarkPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WatermarkBehavior watermarkBehavior = (WatermarkBehavior)(object)d;
		watermarkBehavior.ShowWatermark();
	}

	private void ShowWatermark()
	{
		if (AssociatedObject != null && AssociatedObject.Text.Length == 0 && Text != null && Foreground != null)
		{
			((Control)AssociatedObject).Foreground = Foreground;
			AssociatedObject.Text = Text;
			_isWatermarkVisible = true;
		}
	}

	static WatermarkBehavior()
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
