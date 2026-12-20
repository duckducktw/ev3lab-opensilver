using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(Duration))]
public class DurationConverter : ToStringSerializer<Duration>
{
	protected override Duration StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		return input switch
		{
			"Automatic" => Duration.Automatic, 
			"Forever" => Duration.Forever, 
			_ => new Duration(TimeSpan.Parse(input, CultureInfo.CurrentCulture)), 
		};
	}
}
