using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

public static class PasswordHelper
{
	public static readonly DependencyProperty PasswordProperty = DependencyProperty.RegisterAttached("Password", typeof(string), typeof(PasswordHelper), (PropertyMetadata)(object)new FrameworkPropertyMetadata(string.Empty, OnPasswordPropertyChanged));

	public static readonly DependencyProperty AttachProperty = DependencyProperty.RegisterAttached("Attach", typeof(bool), typeof(PasswordHelper), new PropertyMetadata((object)false, (PropertyChangedCallback)Attach));

	private static readonly DependencyProperty _isUpdatingProperty = DependencyProperty.RegisterAttached("IsUpdating", typeof(bool), typeof(PasswordHelper), new PropertyMetadata((object)false));

	public static void SetAttach(DependencyObject dp, bool value)
	{
		dp.SetValue(AttachProperty, (object)value);
	}

	public static bool GetAttach(DependencyObject dp)
	{
		return (bool)dp.GetValue(AttachProperty);
	}

	public static string GetPassword(DependencyObject dp)
	{
		return (string)dp.GetValue(PasswordProperty);
	}

	public static void SetPassword(DependencyObject dp, string value)
	{
		dp.SetValue(PasswordProperty, (object)value);
	}

	private static bool GetIsUpdating(DependencyObject dp)
	{
		return (bool)dp.GetValue(_isUpdatingProperty);
	}

	private static void SetIsUpdating(DependencyObject dp, bool value)
	{
		dp.SetValue(_isUpdatingProperty, (object)value);
	}

	private static void OnPasswordPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		PasswordBox val = (PasswordBox)(object)((sender is PasswordBox) ? sender : null);
		if (val != null)
		{
			val.PasswordChanged -= PasswordChanged;
			if (!GetIsUpdating((DependencyObject)(object)val))
			{
				val.Password = (string)e.NewValue;
			}
			val.PasswordChanged += PasswordChanged;
		}
	}

	private static void Attach(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		PasswordBox val = (PasswordBox)(object)((sender is PasswordBox) ? sender : null);
		if (val != null)
		{
			if ((bool)e.OldValue)
			{
				val.PasswordChanged -= PasswordChanged;
			}
			if ((bool)e.NewValue)
			{
				val.PasswordChanged += PasswordChanged;
			}
		}
	}

	private static void PasswordChanged(object sender, RoutedEventArgs e)
	{
		PasswordBox val = (PasswordBox)((sender is PasswordBox) ? sender : null);
		SetIsUpdating((DependencyObject)(object)val, value: true);
		SetPassword((DependencyObject)(object)val, val.Password);
		SetIsUpdating((DependencyObject)(object)val, value: false);
	}

	static PasswordHelper()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
	}
}
