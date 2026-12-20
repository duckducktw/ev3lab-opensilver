using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.GuidedHelpFramework.Model;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public class GuidedHelpSizeToViewTemplateHeight : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return ((GuidedHelpSize)value) switch
		{
			GuidedHelpSize.SmallVertical => (object)ActivitySizingHelper.SmallVerticalTemplateHeight, 
			GuidedHelpSize.SmallHorizontal => ActivitySizingHelper.SmallHorizontalTemplateHeight, 
			GuidedHelpSize.Full => double.NaN, 
			_ => ActivitySizingHelper.LargeTemplateHeight, 
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
