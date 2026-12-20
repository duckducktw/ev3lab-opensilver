using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.Design;

public class DataTypeToImageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		IDataType dataType = value as IDataType;
		ImageSource val = null;
		if (dataType != null)
		{
			Type compiledType = dataType.CompiledType;
			if (dataType.IsArray)
			{
				compiledType = dataType.GetElementType().CompiledType;
			}
			val = DataTypeImages.GetLargeImage(compiledType);
			if (val == null)
			{
				val = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Designer/Resources/BlockDiagram/data_type32.png");
			}
			return val;
		}
		return DataTypeImages.GetLargeMixedTypesImage();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
