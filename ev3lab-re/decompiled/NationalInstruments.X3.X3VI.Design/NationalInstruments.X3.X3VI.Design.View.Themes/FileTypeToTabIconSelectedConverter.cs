using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.DataLogExperiment.Views.Design;

namespace NationalInstruments.X3.X3VI.Design.View.Themes;

public class FileTypeToTabIconSelectedConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		if (value is DocumentRootWindow)
		{
			Document document = ((DocumentRootWindow)value).Document;
			if (document is VIDocument)
			{
				return (object)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/Resources/program-icon-blue.png", UriKind.Relative));
			}
			if (document is DataLogExperimentDocument)
			{
				return (object)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/Resources/experiment-icon-blue.png", UriKind.Relative));
			}
		}
		else if (value is WelcomeRootWindow)
		{
			return (object)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/View/Themes/Resources/tabicon_projectproperties_active.png", UriKind.Relative));
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
