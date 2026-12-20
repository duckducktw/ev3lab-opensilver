using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Windows.Media;
using NationalInstruments.Windows.Media;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(FontFamily))]
public class FontFamilySerializer : ToStringSerializer<FontFamily>
{
	protected override FontFamily StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		return System.Windows.Media.Fonts.SystemFontFamilies.First((FontFamily family) => family.Source == input);
	}
}
