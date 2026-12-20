using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Windows.Media.Animation;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[ExportMetadata("ConvertedType", typeof(RepeatBehavior))]
[Export(typeof(TypeConverter))]
public class RepeatBehaviorConverter : ToStringSerializer<RepeatBehavior>
{
	protected override RepeatBehavior StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (input == "Forever")
		{
			return RepeatBehavior.Forever;
		}
		input = input.Replace("x", string.Empty);
		return new RepeatBehavior((double)int.Parse(input, CultureInfo.InvariantCulture));
	}
}
