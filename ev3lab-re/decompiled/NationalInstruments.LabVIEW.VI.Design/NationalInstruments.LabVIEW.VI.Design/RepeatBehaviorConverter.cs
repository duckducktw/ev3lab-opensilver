using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Animation;

namespace NationalInstruments.LabVIEW.VI.Design;

public class RepeatBehaviorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		RepeatBehavior val = (RepeatBehavior)value;
		if (val == RepeatBehavior.Forever)
		{
			return "Forever";
		}
		return val.Count.ToString(culture) + "x";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		string text = (string)value;
		if (text == "Forever")
		{
			return RepeatBehavior.Forever;
		}
		if (text.EndsWith("x", StringComparison.CurrentCulture))
		{
			text = text.Substring(0, text.Length - 1);
		}
		int result = 1;
		int.TryParse(text, NumberStyles.Integer, culture, out result);
		return (object)new RepeatBehavior((double)result);
	}
}
