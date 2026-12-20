using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(Guid))]
public class GuidSerializer : ToStringSerializer<Guid>
{
	protected override Guid StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		return new Guid(input);
	}
}
