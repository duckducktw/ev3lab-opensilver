using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.GuidedHelpFramework.Model;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public class GuidedHelpSizeToViewTemplateWidth : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return ((GuidedHelpSize)value) switch
		{
			GuidedHelpSize.SmallVertical => (object)ActivitySizingHelper.SmallVerticalTemplateWidth, 
			GuidedHelpSize.SmallHorizontal => ActivitySizingHelper.SmallHorizontalTemplateWidth, 
			GuidedHelpSize.Full => double.NaN, 
			_ => ActivitySizingHelper.LargeTemplateWidth, 
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
