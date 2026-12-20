using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(Rect))]
public class RectConverter : TwoWaySerializer<Rect>
{
	protected override Rect StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		string[] array = input.Split(new char[1] { ',' });
		if (array.Length == 4)
		{
			double[] array2 = array.Select((string str) => double.Parse(str, culture)).ToArray();
			return new Rect(array2[0], array2[1], array2[2], array2[3]);
		}
		return default;
	}

	protected override string TypeToString(ITypeDescriptorContext context, CultureInfo culture, Rect input)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}, {1}, {2}, {3}", new object[4] { input.X, input.Y, input.Width, input.Height });
	}
}
