using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(FontStretch))]
public class FontStretchSerializer : ToStringSerializer<FontStretch>
{
	protected override FontStretch StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return (FontStretch)XamlHelpers.MatchPublicStaticProperty(typeof(FontStretches), input);
	}
}
