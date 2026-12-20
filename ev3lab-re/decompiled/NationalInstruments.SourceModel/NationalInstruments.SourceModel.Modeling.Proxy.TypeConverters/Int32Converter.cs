using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(int))]
public class Int32Converter : ToStringSerializer<int>
{
	protected override int StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		return int.Parse(input, culture);
	}
}
