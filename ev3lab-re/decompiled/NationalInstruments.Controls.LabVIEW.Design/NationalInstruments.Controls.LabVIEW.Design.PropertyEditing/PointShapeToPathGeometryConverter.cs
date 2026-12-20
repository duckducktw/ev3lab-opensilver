using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public class PointShapeToPathGeometryConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		if (value is PointShape pointShape)
		{
			PathFigure val = pointShape.CreateFigure();
			PathGeometry val2 = new PathGeometry();
			PathFigureCollection val3 = new PathFigureCollection();
			((PresentationFrameworkCollection<PathFigure>)(object)val3).Add(val);
			val2.Figures = val3;
			return val2;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
