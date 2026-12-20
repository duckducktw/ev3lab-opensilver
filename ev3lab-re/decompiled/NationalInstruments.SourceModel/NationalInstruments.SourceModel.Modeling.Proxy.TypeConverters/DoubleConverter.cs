using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(double))]
public class DoubleConverter : TwoWaySerializer<double>
{
	protected override double StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		if (!(input == "Auto"))
		{
			return double.Parse(input, culture);
		}
		return double.NaN;
	}

	protected override string TypeToString(ITypeDescriptorContext context, CultureInfo culture, double input)
	{
		return input.ToString("r", CultureInfo.InvariantCulture);
	}
}
