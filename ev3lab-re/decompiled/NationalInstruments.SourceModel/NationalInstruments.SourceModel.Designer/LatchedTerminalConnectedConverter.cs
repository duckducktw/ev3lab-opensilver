using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class LatchedTerminalConnectedConverter : IValueConverter
{
	private bool? _lastResult;

	private WiringTool _wiringTool;

	internal LatchedTerminalConnectedConverter(WiringTool wiringTool)
	{
		_lastResult = null;
		_wiringTool = wiringTool;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = false;
		if (_lastResult.HasValue && _wiringTool.InWireOperation)
		{
			flag = _lastResult.Value;
		}
		else
		{
			if (value is bool)
			{
				flag = (bool)value;
			}
			else if (value is bool flag2)
			{
				flag = flag2;
			}
			_lastResult = flag;
		}
		return (object)(flag ? Visibility.Collapsed : Visibility.Visible);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		return !(value is Visibility) || (int)(Visibility)value != 0;
	}
}
