using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[ExportMetadata("ConvertedType", typeof(FontStyle))]
[Export(typeof(TypeConverter))]
public class FontStyleSerializer : ToStringSerializer<FontStyle>
{
	protected override FontStyle StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return (FontStyle)XamlHelpers.MatchPublicStaticProperty(typeof(FontStyles), input);
	}
}
