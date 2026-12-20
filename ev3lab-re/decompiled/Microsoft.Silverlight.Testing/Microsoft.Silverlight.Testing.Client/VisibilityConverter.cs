using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Microsoft.Silverlight.Testing.Client;

public sealed class VisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = ((!(value is bool)) ? (value != null) : ((bool)value));
		if (IsVisibilityInverted(parameter))
		{
			flag = !flag;
		}
		return (object)(!flag ? Visibility.Collapsed : Visibility.Visible);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		bool flag = (int)(Visibility)value == 0;
		if (IsVisibilityInverted(parameter))
		{
			flag = !flag;
		}
		return flag;
	}

	private static Visibility GetVisibilityMode(object parameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Visibility result = (Visibility)0;
		if (parameter != null)
		{
			if (parameter is Visibility)
			{
				result = (Visibility)parameter;
			}
			else
			{
				try
				{
					result = (Visibility)Enum.Parse(typeof(Visibility), parameter.ToString(), ignoreCase: true);
				}
				catch (FormatException innerException)
				{
					throw new FormatException("Invalid Visibility specified as the ConverterParameter. Use Visible or Collapsed.", innerException);
				}
			}
		}
		return result;
	}

	private static bool IsVisibilityInverted(object parameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)GetVisibilityMode(parameter) == 1;
	}
}
