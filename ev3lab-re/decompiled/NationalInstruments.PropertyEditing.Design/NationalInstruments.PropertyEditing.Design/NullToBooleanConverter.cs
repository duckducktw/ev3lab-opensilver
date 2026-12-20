using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.PropertyEditing.Design;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class NullToBooleanConverter : IValueConverter
{
	public object Convert(object value, Type t, object param, CultureInfo info)
	{
		if (value == null)
		{
			return true;
		}
		return false;
	}

	public object ConvertBack(object value, Type t, object param, CultureInfo info)
	{
		throw new NotSupportedException();
	}
}
