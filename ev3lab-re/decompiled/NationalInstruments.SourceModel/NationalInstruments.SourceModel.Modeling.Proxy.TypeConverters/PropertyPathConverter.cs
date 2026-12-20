using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(PropertyPath))]
public class PropertyPathConverter : TwoWaySerializer<PropertyPath>
{
	protected override PropertyPath StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		return new PropertyPath(input, new object[0]);
	}

	protected override string TypeToString(ITypeDescriptorContext context, CultureInfo culture, PropertyPath input)
	{
		return input.Path;
	}
}
