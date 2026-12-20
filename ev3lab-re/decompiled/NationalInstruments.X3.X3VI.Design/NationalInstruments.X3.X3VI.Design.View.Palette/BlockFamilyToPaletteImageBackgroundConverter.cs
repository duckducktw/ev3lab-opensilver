using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Palette;

public class BlockFamilyToPaletteImageBackgroundConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		switch ((BlockFamily)value)
		{
		case BlockFamily.Action:
			return "Resources/palette-bg-action.png";
		case BlockFamily.Advanced:
			return "Resources/palette-bg-advanced.png";
		case BlockFamily.DataOperations:
			return "Resources/palette-bg-data.png";
		case BlockFamily.FlowControl:
		case BlockFamily.Common:
			return "Resources/palette-bg-flow.png";
		case BlockFamily.Sensor:
			return "Resources/palette-bg-sensor.png";
		case BlockFamily.My:
			return "Resources/palette-bg-myblocks.png";
		default:
			return "palette-bg-myblocks.png";
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
