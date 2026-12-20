using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Windows.Media.Animation;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(KeyTime))]
public class KeyTimeSerializer : ToStringSerializer<KeyTime>
{
	protected override KeyTime StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (Enumerable.Contains(input, ':'))
		{
			TimeSpan timeSpan = TimeSpan.Parse(input, CultureInfo.CurrentCulture);
			return KeyTime.FromTimeSpan(timeSpan);
		}
		if (input == "Uniform")
		{
			return KeyTime.Uniform;
		}
		throw new ArgumentException("Invalid KeyTime format.", "input");
	}
}
