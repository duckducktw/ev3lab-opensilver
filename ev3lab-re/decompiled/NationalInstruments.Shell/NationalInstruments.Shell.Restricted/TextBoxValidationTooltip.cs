using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NationalInstruments.Shell.Restricted;

public class TextBoxValidationTooltip : WatermarkTextBox
{
	private Border _validationErrorElement;

	private ToolTip _validationTooltip;

	private bool _showOnLoad;

	public static readonly DependencyProperty ValidationMessageProperty = DependencyProperty.Register("ValidationMessage", typeof(string), typeof(TextBoxValidationTooltip), new PropertyMetadata((PropertyChangedCallback)null));

	public string ValidationMessage
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ValidationMessageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValidationMessageProperty, (object)value);
		}
	}

	public TextBoxValidationTooltip()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(TextBoxValidationTooltip);
		((FrameworkElement)this).Loaded += TextBoxValidationTooltip_Loaded;
	}

	private void TextBoxValidationTooltip_Loaded(object sender, RoutedEventArgs e)
	{
		if (_showOnLoad)
		{
			_showOnLoad = false;
			ShowValidationMessage();
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_validationErrorElement = (Border)base.GetTemplateChild("ValidationErrorElement");
		_validationTooltip = (ToolTip)base.GetTemplateChild("validationTooltip");
		((UIElement)this).GotFocus += TextBoxValidationTooltip_GotFocus;
		((UIElement)this).LostFocus += TextBoxValidationTooltip_LostFocus;
	}

	private void TextBoxValidationTooltip_LostFocus(object sender, RoutedEventArgs e)
	{
		_validationTooltip.IsOpen = false;
	}

	private void TextBoxValidationTooltip_GotFocus(object sender, RoutedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((UIElement)_validationErrorElement).Visibility == 0)
		{
			_validationTooltip.IsOpen = true;
		}
	}

	public void ShowValidationMessage()
	{
		if (_validationErrorElement == null || _validationTooltip == null)
		{
			_showOnLoad = true;
			return;
		}
		_showOnLoad = false;
		((UIElement)_validationErrorElement).Visibility = (Visibility)0;
		if (FocusManager.GetFocusedElement() == this)
		{
			_validationTooltip.IsOpen = true;
		}
	}

	public void HideValidationMessage()
	{
		_showOnLoad = false;
		if (_validationErrorElement != null)
		{
			((UIElement)_validationErrorElement).Visibility = (Visibility)1;
			_validationTooltip.IsOpen = false;
		}
	}

	static TextBoxValidationTooltip()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
	}
}
