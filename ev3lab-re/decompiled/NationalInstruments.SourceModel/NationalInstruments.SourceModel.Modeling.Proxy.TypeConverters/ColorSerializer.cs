using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Media;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[ExportMetadata("ConvertedType", typeof(Color))]
[Export(typeof(TypeConverter))]
public class ColorSerializer : TwoWaySerializer<Color>
{
	protected override Color StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (input.StartsWith("#", StringComparison.Ordinal))
		{
			Regex regex = new Regex("#(([0-9a-fA-F]{2}){3,4})");
			Match match = regex.Match(input);
			if (match.Success)
			{
				byte[] array = new byte[match.Groups[2].Captures.Count];
				Color result = default;
				for (int i = 0; i < match.Groups[2].Captures.Count; i++)
				{
					array[i] = byte.Parse(match.Groups[2].Captures[i].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
				}
				if (array.Count() == 3)
				{
					return Color.FromArgb(byte.MaxValue, array[0], array[1], array[2]);
				}
				if (array.Count() == 4)
				{
					return Color.FromArgb(array[0], array[1], array[2], array[3]);
				}
				return result;
			}
			return default;
		}
		return (Color)XamlHelpers.MatchPublicStaticProperty(typeof(Colors), input);
	}

	protected override string TypeToString(ITypeDescriptorContext context, CultureInfo culture, Color input)
	{
		return string.Format(culture, "#{0}{1}{2}{3}", new object[4]
		{
			input.A.ToString("X2", culture),
			input.R.ToString("X2", culture),
			input.G.ToString("X2", culture),
			input.B.ToString("X2", culture)
		});
	}
}
