using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class SelectedDatasetPropertiesGridBackgroundConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		LinearGradientBrush val = new LinearGradientBrush();
		val.StartPoint = new Point(0.5, 0.0);
		val.EndPoint = new Point(0.5, 1.0);
		GradientStop val2 = new GradientStop();
		GradientStop val3 = new GradientStop();
		GradientStop val4 = new GradientStop();
		GradientStop val5 = new GradientStop();
		GradientStop val6 = new GradientStop();
		if (value is bool)
		{
			if ((bool)value)
			{
				val2.Color = Color.FromArgb(byte.MaxValue, (byte)1, (byte)149, (byte)254);
				val3.Color = Color.FromArgb(byte.MaxValue, (byte)1, (byte)149, (byte)254);
				val4.Color = Color.FromArgb(byte.MaxValue, (byte)1, (byte)149, (byte)254);
				val5.Color = Color.FromArgb(byte.MaxValue, (byte)1, (byte)149, (byte)254);
				val6.Color = Color.FromArgb(byte.MaxValue, (byte)1, (byte)149, (byte)254);
			}
			else
			{
				val2.Color = Color.FromArgb(byte.MaxValue, (byte)228, (byte)228, (byte)228);
				val3.Color = Color.FromArgb(byte.MaxValue, (byte)202, (byte)202, (byte)202);
				val4.Color = Color.FromArgb(byte.MaxValue, (byte)177, (byte)177, (byte)177);
				val5.Color = Color.FromArgb(byte.MaxValue, (byte)178, (byte)178, (byte)178);
				val6.Color = Color.FromArgb(byte.MaxValue, (byte)180, (byte)180, (byte)180);
			}
		}
		val2.Offset = 0.0;
		((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val).GradientStops).Add(val2);
		val3.Offset = 0.5;
		((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val).GradientStops).Add(val3);
		val4.Offset = 0.5;
		((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val).GradientStops).Add(val4);
		val5.Offset = 0.75;
		((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val).GradientStops).Add(val5);
		val6.Offset = 1.0;
		((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)val).GradientStops).Add(val6);
		return val;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
