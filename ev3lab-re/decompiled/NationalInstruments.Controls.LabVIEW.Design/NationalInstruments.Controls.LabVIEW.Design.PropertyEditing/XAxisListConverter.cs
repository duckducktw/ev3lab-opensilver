using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public class XAxisListConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if (value is AxisCollection axisCollection)
		{
			AxisObjectCollection axisObjectCollection = new AxisObjectCollection();
			{
				foreach (ICartesianAxis item in axisCollection)
				{
					if ((int)item.Orientation == 1)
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
