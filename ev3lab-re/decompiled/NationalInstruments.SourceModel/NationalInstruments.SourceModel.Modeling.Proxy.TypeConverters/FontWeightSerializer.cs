using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(FontWeight))]
public class FontWeightSerializer : ToStringSerializer<FontWeight>
{
	protected override FontWeight StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return (FontWeight)XamlHelpers.MatchPublicStaticProperty(typeof(FontWeights), input);
	}
}
