using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.X3VI.Design.View.MyBlockBuilder;

public class FakeRadioButton : Button
{
	public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool), typeof(FakeRadioButton), new PropertyMetadata((object)false));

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

	static FakeRadioButton()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
	}
}
