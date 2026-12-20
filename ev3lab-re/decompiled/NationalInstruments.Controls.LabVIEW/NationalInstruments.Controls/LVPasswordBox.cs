using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

[DefaultProperty("Password")]
public class LVPasswordBox : Control
{
	public static readonly DependencyProperty PasswordProperty = DependencyProperty.Register("Password", typeof(string), typeof(LVPasswordBox), new PropertyMetadata((object)string.Empty));

	[Category("Value")]
	public string Password
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(PasswordProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PasswordProperty, (object)value);
		}
	}

	public LVPasswordBox()
	{
		base.DefaultStyleKey = typeof(LVPasswordBox);
	}

	static LVPasswordBox()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
	}
}
