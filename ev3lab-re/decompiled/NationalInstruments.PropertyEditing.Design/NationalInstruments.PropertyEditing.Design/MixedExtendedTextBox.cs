using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using NationalInstruments.Controls;

namespace NationalInstruments.PropertyEditing.Design;

public class MixedExtendedTextBox : ExtendedTextBox
{
	private bool _hasFocus;

	public static readonly DependencyProperty IsMixedProperty = DependencyProperty.Register("IsMixed", typeof(bool), typeof(MixedExtendedTextBox), new PropertyMetadata((object)false, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is MixedExtendedTextBox mixedExtendedTextBox)
		{
			mixedExtendedTextBox.ChangeVisualState(useTransitions: true);
		}
	})));

	private string _oldText;

	protected override bool WatermarkVisible
	{
		get
		{
			if (!_hasFocus)
			{
				return IsMixed;
			}
			return false;
		}
	}

	public bool IsMixed
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsMixedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsMixedProperty, (object)value);
		}
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		_oldText = ((TextBox)this).Text;
		_hasFocus = true;
		base.OnGotFocus(e);
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		_hasFocus = false;
		base.OnLostFocus(e);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if ((int)e.Key == 3)
		{
			BindingExpression bindingExpression = ((FrameworkElement)this).GetBindingExpression(TextBox.TextProperty);
			if (bindingExpression != null)
			{
				_oldText = ((TextBox)this).Text;
				bindingExpression.UpdateSource();
			}
		}
		else if ((int)e.Key == 8)
		{
			((TextBox)this).Text = _oldText;
		}
	}

	static MixedExtendedTextBox()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
	}
}
