using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public class TeacherModeToColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		if (!(bool)value)
		{
			Color val = default;
			val.A = byte.MaxValue;
			val.R = 253;
			val.G = 253;
			val.B = 253;
			return (object)new SolidColorBrush(val);
		}
		Color val2 = default;
		val2.A = byte.MaxValue;
		val2.R = 65;
		val2.G = 170;
		val2.B = 205;
		return (object)new SolidColorBrush(val2);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
