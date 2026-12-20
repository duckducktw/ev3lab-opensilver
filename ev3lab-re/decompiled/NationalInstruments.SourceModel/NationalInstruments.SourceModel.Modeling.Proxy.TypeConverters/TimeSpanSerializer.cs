using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(TimeSpan))]
public class TimeSpanSerializer : ToStringSerializer<TimeSpan>
{
	protected override TimeSpan StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		return TimeSpan.Parse(input, CultureInfo.CurrentCulture);
	}
}
