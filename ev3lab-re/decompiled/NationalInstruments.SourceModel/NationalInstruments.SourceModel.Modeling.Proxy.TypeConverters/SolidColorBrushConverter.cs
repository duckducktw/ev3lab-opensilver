using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Media;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[ExportMetadata("ConvertedType", typeof(SolidColorBrush))]
[Export(typeof(TypeConverter))]
public class SolidColorBrushConverter : TwoWaySerializer<SolidColorBrush>
{
	private static Regex _colorRegex = new Regex("#(([0-9a-fA-F]{2}){3,4})");

	protected override string TypeToString(ITypeDescriptorContext context, CultureInfo culture, SolidColorBrush input)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((object)input.Color/*cast due to constrained. prefix*/).ToString();
	}

	protected override SolidColorBrush StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		Match match = _colorRegex.Match(input);
		if (match.Success)
		{
			int count = match.Groups[2].Captures.Count;
			byte[] array = new byte[count];
			SolidColorBrush result = null;
			for (int i = 0; i < count; i++)
			{
				array[i] = byte.Parse(match.Groups[2].Captures[i].Value, NumberStyles.HexNumber, culture);
			}
			switch (count)
			{
			case 3:
				result = new SolidColorBrush(Color.FromArgb(byte.MaxValue, array[0], array[1], array[2]));
				break;
			case 4:
				result = new SolidColorBrush(Color.FromArgb(array[0], array[1], array[2], array[3]));
				break;
			}
			return result;
		}
		return null;
	}
}
