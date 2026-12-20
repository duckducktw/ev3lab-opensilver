using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace NationalInstruments.ShellControls;

public class PopupToggleButton : PopupButton
{
	public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool), typeof(PopupToggleButton), new PropertyMetadata((object)false, (PropertyChangedCallback)OnIsCheckedChanged));

	public bool IsChecked
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsCheckedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsCheckedProperty, (object)value);
		}
	}

	public ICheckableCommandParameter CheckableCommandParameter
	{
		get
		{
			return CommandParameter as ICheckableCommandParameter;
		}
		set
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected Obj, but got Unknown
			CommandParameter = value;
			if (value != null)
			{
				Binding val = new Binding("IsChecked");
				val.Mode = (BindingMode)3;
				val.Source = CommandParameter;
				((FrameworkElement)this).SetBinding(IsCheckedProperty, val);
			}
		}
	}

	public PopupToggleButton()
	{
		base.DefaultStyleKey = typeof(PopupToggleButton);
		CheckableCommandParameter = new CheckableCommandParameter();
	}

	private static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	protected override void OnClick()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		base.OnClick();
		BindingExpression bindingExpression = ((FrameworkElement)this).GetBindingExpression(IsCheckedProperty);
		if (bindingExpression != null && bindingExpression.ParentBinding != null && (int)bindingExpression.ParentBinding.Mode != 1)
		{
			IsChecked = !IsChecked;
		}
	}

	static PopupToggleButton()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}
