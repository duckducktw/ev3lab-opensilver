using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(Point))]
public class PointConverter : TwoWaySerializer<Point>
{
	protected override Point StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		string[] array = input.Split(new char[1] { ',' });
		if (array.Length == 2)
		{
			return new Point(double.Parse(array[0], culture), double.Parse(array[1], culture));
		}
		return default;
	}

	protected override string TypeToString(ITypeDescriptorContext context, CultureInfo culture, Point input)
	{
		return string.Format(culture, "{0}, {1}", new object[2] { input.X, input.Y });
	}
}
