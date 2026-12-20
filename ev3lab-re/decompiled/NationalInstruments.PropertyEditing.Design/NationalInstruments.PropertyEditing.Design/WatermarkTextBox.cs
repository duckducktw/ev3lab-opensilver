using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.PropertyEditing.Design;

[TemplatePart(Name = "ContentElement", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "PART_Watermark", Type = typeof(FrameworkElement))]
public class WatermarkTextBox : TextBox
{
	private const string ContentElementPartName = "ContentElement";

	private const string WatermarkPartName = "PART_Watermark";

	private FrameworkElement _contentElement;

	private FrameworkElement _watermark;

	private bool _hasFocus;

	public static readonly DependencyProperty ShowWatermarkProperty = DependencyProperty.Register("ShowWatermark", typeof(bool), typeof(WatermarkTextBox), new PropertyMetadata((object)false, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is WatermarkTextBox watermarkTextBox)
		{
			watermarkTextBox.UpdateWatermarkState();
		}
	})));

	public static readonly DependencyProperty WatermarkTextProperty = DependencyProperty.Register("WatermarkText", typeof(string), typeof(WatermarkTextBox), (PropertyMetadata)null);

	public static readonly DependencyProperty WatermarkBrushProperty = DependencyProperty.Register("WatermarkBrush", typeof(Brush), typeof(WatermarkTextBox), (PropertyMetadata)null);

	public static readonly DependencyProperty FocusSelectionModeProperty = DependencyProperty.Register("FocusSelectionMode", typeof(FocusSelectionMode), typeof(WatermarkTextBox), (PropertyMetadata)null);

	public bool ShowWatermark
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowWatermarkProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowWatermarkProperty, (object)value);
		}
	}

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

	public Brush WatermarkBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(WatermarkBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WatermarkBrushProperty, (object)value);
		}
	}

	public FocusSelectionMode FocusSelectionMode
	{
		get
		{
			return (FocusSelectionMode)((DependencyObject)this).GetValue(FocusSelectionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FocusSelectionModeProperty, (object)value);
		}
	}

	public WatermarkTextBox()
	{
		base.DefaultStyleKey = typeof(WatermarkTextBox);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		_hasFocus = true;
		base.OnGotFocus(e);
		if (FocusSelectionMode != FocusSelectionMode.Caret)
		{
			((TextBox)this).SelectAll();
			((UIElement)this).ReleaseMouseCapture();
		}
		UpdateWatermarkState();
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		_hasFocus = false;
		base.OnLostFocus(e);
		UpdateWatermarkState();
	}

	private void UpdateWatermarkState()
	{
		bool flag = ShowWatermark && !_hasFocus;
		if (_watermark != null)
		{
			((UIElement)_watermark).Visibility = (!flag ? Visibility.Collapsed : Visibility.Visible);
		}
		if (_contentElement != null)
		{
			((UIElement)_contentElement).Opacity = ((!flag) ? 1 : 0);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("PART_Watermark");
		_watermark = (FrameworkElement)(object)((templateChild is FrameworkElement) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("ContentElement");
		_contentElement = (FrameworkElement)(object)((templateChild2 is FrameworkElement) ? templateChild2 : null);
		UpdateWatermarkState();
	}

	static WatermarkTextBox()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
	}
}
