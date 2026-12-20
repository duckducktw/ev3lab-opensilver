using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.PropertyEditing.Design;

public class BooleanToVisibilityConverter : IValueConverter
{
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "3#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	public object Convert(object value, Type targetType, object param, CultureInfo info)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if ((object)value.GetType() == typeof(bool) && (object)targetType == typeof(Visibility))
		{
			bool flag = (bool)value;
			if (param != null && param.Equals("InvertLogic"))
			{
				flag = !flag;
			}
			return (object)(!flag ? Visibility.Collapsed : Visibility.Visible);
		}
		Visibility val = (Visibility)value;
		return (int)val == 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "3#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	public object ConvertBack(object value, Type targetType, object param, CultureInfo info)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		if ((object)value.GetType() == typeof(bool))
		{
			return (object)(!(bool)value ? Visibility.Collapsed : Visibility.Visible);
		}
		Visibility val = (Visibility)value;
		return (int)val == 0;
	}
}
