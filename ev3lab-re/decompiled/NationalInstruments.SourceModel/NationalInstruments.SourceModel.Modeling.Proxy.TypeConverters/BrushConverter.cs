using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Media;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[ExportMetadata("ConvertedType", typeof(Brush))]
[Export(typeof(TypeConverter))]
public class BrushConverter : Deserializer<Brush>
{
	protected override Brush StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		if (input.StartsWith("#", StringComparison.Ordinal))
		{
			Regex regex = new Regex("#(([0-9a-fA-F]{2}){3,4})");
			Match match = regex.Match(input);
			if (match.Success)
			{
				byte[] array = new byte[match.Groups[2].Captures.Count];
				SolidColorBrush result = null;
				for (int i = 0; i < match.Groups[2].Captures.Count; i++)
				{
					array[i] = byte.Parse(match.Groups[2].Captures[i].Value, NumberStyles.HexNumber, culture);
				}
				if (array.Count() == 3)
				{
					result = new SolidColorBrush(Color.FromArgb(byte.MaxValue, array[0], array[1], array[2]));
				}
				else if (array.Count() == 4)
				{
					result = new SolidColorBrush(Color.FromArgb(array[0], array[1], array[2], array[3]));
				}
				return (Brush)(object)result;
			}
			return null;
		}
		return (Brush)XamlHelpers.MatchPublicStaticProperty(typeof(Brushes), input);
	}
}
