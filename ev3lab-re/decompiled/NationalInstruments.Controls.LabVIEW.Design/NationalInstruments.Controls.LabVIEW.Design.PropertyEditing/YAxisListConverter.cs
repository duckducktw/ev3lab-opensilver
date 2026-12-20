using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public class YAxisListConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (value is AxisCollection axisCollection)
		{
			AxisObjectCollection axisObjectCollection = new AxisObjectCollection();
			{
				foreach (ICartesianAxis item in axisCollection)
				{
					if ((int)item.Orientation == 0)
					{
						axisObjectCollection.Add(new AxisObject((DoubleAxis)item));
					}
				}
				return axisObjectCollection;
			}
		}
		return new AxisObjectCollection();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
