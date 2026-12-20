using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[ExportMetadata("ConvertedType", typeof(bool))]
[Export(typeof(TypeConverter))]
public class BooleanConverter : ToStringSerializer<bool>
{
	protected override bool StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		return bool.Parse(input);
	}
}
